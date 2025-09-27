using Newtonsoft.Json;
using Shared.Models;
using System.Collections.Concurrent;
using System.Text.Json.Serialization;

namespace VideoProcessing.Service.Services
{
    public class InMemoryResultStorage : IResultStorage
    {
        private readonly ConcurrentDictionary<Guid, VideoProcessingResult> _results = new();
        private readonly ConcurrentDictionary<Guid, ProcessingStatus> _statuses = new();
        private readonly ILogger<InMemoryResultStorage> _logger;

        public InMemoryResultStorage(ILogger<InMemoryResultStorage> logger)
        {
            _logger = logger;
        }

        public Task StoreResultAsync(VideoProcessingResult result)
        {
            _logger.LogInformation($"result {JsonConvert.SerializeObject(result)}");

            _logger.LogInformation($"Atualizando status para {result.Status}");

            _results.AddOrUpdate(result.VideoId, result, (key, oldValue) => result);
            _statuses.AddOrUpdate(result.VideoId, result.Status, (key, oldValue) => result.Status);

            _logger.LogInformation($"Status atualizado para {result.Status}");

            return Task.CompletedTask;
        }

        public Task UpdateStatusAsync(Guid videoId, ProcessingStatus status)
        {
            _logger.LogInformation($"Atualizando status para {status}");

            _statuses.AddOrUpdate(videoId, status, (key, oldValue) => status);
            
            // Also update the result if it exists
            if (_results.TryGetValue(videoId, out var result))
            {
                result.Status = status;
            }

            _logger.LogInformation($"Status atualizado para {status}");


            return Task.CompletedTask;
        }

        public Task<VideoProcessingResult?> GetResultAsync(Guid videoId)
        {
            _results.TryGetValue(videoId, out var result);
            return Task.FromResult(result);
        }

        public Task<ProcessingStatus> GetStatusAsync(Guid videoId)
        {
            return Task.FromResult(_statuses.GetValueOrDefault(videoId, ProcessingStatus.Queued));
        }
    }
}

