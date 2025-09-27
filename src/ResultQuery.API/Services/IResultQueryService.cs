using Shared.Models;

namespace ResultQuery.API.Services
{
    public interface IResultQueryService
    {
        Task<ProcessingStatus> GetVideoStatusAsync(Guid videoId);
        Task<VideoProcessingResult?> GetVideoResultAsync(Guid videoId);
    }
}

