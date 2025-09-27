using Shared.Models;

namespace VideoProcessing.Service.Services
{
    public interface IVideoProcessor
    {
        Task<VideoProcessingResult> ProcessVideoAsync(VideoProcessingRequest request);
    }
}

