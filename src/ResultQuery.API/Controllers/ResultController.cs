using Microsoft.AspNetCore.Mvc;
using ResultQuery.API.Services;
using Shared.Models;

namespace ResultQuery.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ResultController : ControllerBase
    {
        private readonly IResultQueryService _resultQueryService;
        private readonly ILogger<ResultController> _logger;

        public ResultController(IResultQueryService resultQueryService, ILogger<ResultController> logger)
        {
            _resultQueryService = resultQueryService;
            _logger = logger;
        }

        [HttpGet("status/{videoId}")]
        public async Task<IActionResult> GetVideoStatus(Guid videoId)
        {
            try
            {
                var status = await _resultQueryService.GetVideoStatusAsync(videoId);
                
                return Ok(new 
                { 
                    VideoId = videoId, 
                    Status = status.ToString(),
                    Message = GetStatusMessage(status)
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error getting status for video {videoId}");
                return StatusCode(500, "Internal server error occurred while getting video status.");
            }
        }

        [HttpGet("result/{videoId}")]
        public async Task<IActionResult> GetVideoResult(Guid videoId)
        {
            try
            {
                var result = await _resultQueryService.GetVideoResultAsync(videoId);
                
                if (result == null)
                {
                    return NotFound($"No result found for video {videoId}");
                }

                if (result.Status != ProcessingStatus.Completed)
                {
                    return BadRequest(new 
                    { 
                        VideoId = videoId,
                        Status = result.Status.ToString(),
                        Message = "Video processing is not yet completed. Please check status first.",
                        ErrorMessage = result.ErrorMessage
                    });
                }

                return Ok(new
                {
                    VideoId = result.VideoId,
                    Status = result.Status.ToString(),
                    ProcessedAt = result.ProcessedAt,
                    QrCodesFound = result.QrCodes.Count,
                    QrCodes = result.QrCodes.Select(qr => new
                    {
                        Content = qr.Content,
                        TimestampSeconds = qr.TimestampSeconds,
                        FrameNumber = qr.FrameNumber
                    }).ToList()
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error getting result for video {videoId}");
                return StatusCode(500, "Internal server error occurred while getting video result.");
            }
        }

        private static string GetStatusMessage(ProcessingStatus status)
        {
            return status switch
            {
                ProcessingStatus.Queued => "Video is queued for processing",
                ProcessingStatus.Processing => "Video is currently being processed",
                ProcessingStatus.Completed => "Video processing completed successfully",
                ProcessingStatus.Failed => "Video processing failed",
                _ => "Unknown status"
            };
        }
    }
}

