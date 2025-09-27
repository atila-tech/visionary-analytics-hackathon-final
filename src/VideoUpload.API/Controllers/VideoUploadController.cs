using Microsoft.AspNetCore.Mvc;
using Shared.Models;
using VideoUpload.API.Services;

namespace VideoUpload.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VideoUploadController : ControllerBase
    {
        private readonly IMessagePublisher _messagePublisher;
        private readonly ILogger<VideoUploadController> _logger;
        private readonly string _uploadPath;

        public VideoUploadController(IMessagePublisher messagePublisher, ILogger<VideoUploadController> logger, IConfiguration configuration)
        {
            _messagePublisher = messagePublisher;
            _logger = logger;
            _uploadPath = configuration["UploadPath"] ?? Path.Combine(Directory.GetCurrentDirectory(), "uploads");
            
            // Ensure upload directory exists
            if (!Directory.Exists(_uploadPath))
            {
                Directory.CreateDirectory(_uploadPath);
            }
        }

        [HttpPost("upload")]
        public async Task<IActionResult> UploadVideo(IFormFile videoFile)
        {
            try
            {
                // Validate file
                if (videoFile == null || videoFile.Length == 0)
                {
                    return BadRequest("No file uploaded.");
                }

                // Validate file extension
                var allowedExtensions = new[] { ".mp4", ".avi" };
                var fileExtension = Path.GetExtension(videoFile.FileName).ToLowerInvariant();
                
                if (!allowedExtensions.Contains(fileExtension))
                {
                    return BadRequest("Only .mp4 and .avi files are allowed.");
                }

                // Generate unique ID and file path
                var videoId = Guid.NewGuid();
                var fileName = $"{videoId}{fileExtension}";
                var filePath = Path.Combine(_uploadPath, fileName);

                // Save file to disk
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await videoFile.CopyToAsync(stream);
                }

                // Create processing request
                var processingRequest = new VideoProcessingRequest
                {
                    Id = videoId,
                    FileName = videoFile.FileName,
                    FilePath = filePath,
                    UploadedAt = DateTime.UtcNow,
                    Status = ProcessingStatus.Queued
                };

                // Publish to queue
                await _messagePublisher.PublishVideoProcessingRequestAsync(processingRequest);

                _logger.LogInformation($"Video uploaded successfully. ID: {videoId}");

                return Ok(new { VideoId = videoId, Status = "Queued", Message = "Video uploaded and queued for processing." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error uploading video");
                return StatusCode(500, "Internal server error occurred while uploading video.");
            }
        }
    }
}

