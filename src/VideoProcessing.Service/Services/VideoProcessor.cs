using FFMpegCore;
using FFMpegCore.Enums;
using Shared.Models;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using ZXing;
using ZXing.ImageSharp;

namespace VideoProcessing.Service.Services
{
    public class VideoProcessor : IVideoProcessor
    {
        private readonly ILogger<VideoProcessor> _logger;
        private readonly ZXing.ImageSharp.BarcodeReader<Rgba32> _barcodeReader;

        public VideoProcessor(ILogger<VideoProcessor> logger)
        {
            _logger = logger;
            _barcodeReader = new ZXing.ImageSharp.BarcodeReader<Rgba32>
            {
                AutoRotate = true,
                Options = new ZXing.Common.DecodingOptions
                {
                    TryHarder = true,
                    PossibleFormats = new List<BarcodeFormat> { BarcodeFormat.QR_CODE }
                }
            };
        }

        public async Task<VideoProcessingResult> ProcessVideoAsync(VideoProcessingRequest request)
        {
            var result = new VideoProcessingResult
            {
                VideoId = request.Id,
                Status = ProcessingStatus.Processing
            };

            try
            {
                _logger.LogInformation($"Starting video processing for {request.Id}");

                if (!File.Exists(request.FilePath))
                {
                    throw new FileNotFoundException($"Video file not found: {request.FilePath}");
                }

                // Get video information
                var videoInfo = await FFProbe.AnalyseAsync(request.FilePath);
                var duration = videoInfo.Duration;
                var frameRate = videoInfo.PrimaryVideoStream?.FrameRate ?? 25;

                _logger.LogInformation($"Video duration: {duration}, Frame rate: {frameRate}");

                // Create temporary directory for frames
                var tempDir = Path.Combine(Path.GetTempPath(), $"video_frames_{request.Id}");
                Directory.CreateDirectory(tempDir);

                try
                {
                    // Extract frames every second
                    var frameInterval = TimeSpan.FromSeconds(1);
                    var currentTime = TimeSpan.Zero;
                    var frameNumber = 0;

                    while (currentTime < duration)
                    {
                        var framePath = Path.Combine(tempDir, $"frame_{frameNumber:D6}.png");
                        
                        // Extract frame at specific time
                        await FFMpeg.SnapshotAsync(request.FilePath, framePath, null, currentTime);

                        // Process frame for QR codes
                        await ProcessFrameForQrCodes(framePath, currentTime.TotalSeconds, frameNumber, result);

                        currentTime = currentTime.Add(frameInterval);
                        frameNumber++;
                    }

                    result.Status = ProcessingStatus.Completed;
                    result.ProcessedAt = DateTime.UtcNow;
                    
                    _logger.LogInformation($"Video processing completed for {request.Id}. Found {result.QrCodes.Count} QR codes.");
                }
                finally
                {
                    // Clean up temporary files
                    if (Directory.Exists(tempDir))
                    {
                        Directory.Delete(tempDir, true);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error processing video {request.Id}");
                result.Status = ProcessingStatus.Failed;
                result.ErrorMessage = ex.Message;
                result.ProcessedAt = DateTime.UtcNow;
            }

            return result;
        }

        private async Task ProcessFrameForQrCodes(string framePath, double timestampSeconds, int frameNumber, VideoProcessingResult result)
        {
            try
            {
                if (!File.Exists(framePath))
                {
                    return;
                }

                using var image = await Image.LoadAsync<Rgba32>(framePath);
                var qrResult = _barcodeReader.Decode(image);

                if (qrResult != null && !string.IsNullOrEmpty(qrResult.Text))
                {
                    // Check if we already found this QR code content recently (within 2 seconds)
                    var recentQr = result.QrCodes.LastOrDefault(q => 
                        q.Content == qrResult.Text && 
                        Math.Abs(q.TimestampSeconds - timestampSeconds) < 2);

                    if (recentQr == null)
                    {
                        result.QrCodes.Add(new QrCodeResult
                        {
                            Content = qrResult.Text,
                            TimestampSeconds = timestampSeconds,
                            FrameNumber = frameNumber
                        });

                        _logger.LogInformation($"QR Code found at {timestampSeconds}s: {qrResult.Text}");
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, $"Error processing frame {framePath}");
            }
        }
    }
}

