using Shared.Models;

namespace VideoUpload.API.Services
{
    public interface IMessagePublisher
    {
        Task PublishVideoProcessingRequestAsync(VideoProcessingRequest request);
    }
}

