using Shared.Models;

namespace VideoProcessing.Service.Services
{
    public interface IResultStorage
    {
        Task StoreResultAsync(VideoProcessingResult result);
        Task UpdateStatusAsync(Guid videoId, ProcessingStatus status);
        Task<VideoProcessingResult?> GetResultAsync(Guid videoId);
        Task<ProcessingStatus> GetStatusAsync(Guid videoId);
    }
}

