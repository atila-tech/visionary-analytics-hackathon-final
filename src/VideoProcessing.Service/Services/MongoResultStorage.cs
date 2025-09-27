using MongoDB.Driver;
using System.Text.Json;
using Shared.Models;
using System;
using System.Threading.Tasks;

namespace VideoProcessing.Service.Services
{
    public class MongoResultStorage : IResultStorage, IDisposable
    {
        private readonly IMongoCollection<MongoResultDocument> _col;
        private readonly MongoClient _client;

        public MongoResultStorage(string connectionString, string dbName = "video_results_db")
        {
            _client = new MongoClient(connectionString);
            var db = _client.GetDatabase(dbName);
            _col = db.GetCollection<MongoResultDocument>("results");
            var idx = Builders<MongoResultDocument>.IndexKeys.Ascending(d => d.VideoId);
            _col.Indexes.CreateOne(new CreateIndexModel<MongoResultDocument>(idx));
        }

        public Task StoreResultAsync(VideoProcessingResult result)
        {
            var doc = new MongoResultDocument
            {
                VideoId = result.VideoId,
                Status = result.Status.ToString(),
                ProcessedAt = result.ProcessedAt,
                ErrorMessage = result.ErrorMessage,
                JsonPayload = JsonSerializer.Serialize(result)
            };
            var filter = Builders<MongoResultDocument>.Filter.Eq(d => d.VideoId, doc.VideoId);
            _col.ReplaceOne(filter, doc, new ReplaceOptions { IsUpsert = true });
            return Task.CompletedTask;
        }

        public Task UpdateStatusAsync(Guid videoId, ProcessingStatus status)
        {
            var filter = Builders<MongoResultDocument>.Filter.Eq(d => d.VideoId, videoId);
            var update = Builders<MongoResultDocument>.Update.Set(d => d.Status, status.ToString());
            _col.UpdateOne(filter, update, new UpdateOptions { IsUpsert = true });
            return Task.CompletedTask;
        }

        public Task<VideoProcessingResult?> GetResultAsync(Guid videoId)
        {
            var filter = Builders<MongoResultDocument>.Filter.Eq(d => d.VideoId, videoId);
            var doc = _col.Find(filter).FirstOrDefault();
            if (doc == null) return Task.FromResult<VideoProcessingResult?>(null);
            try
            {
                var res = JsonSerializer.Deserialize<VideoProcessingResult>(doc.JsonPayload ?? "{}");
                return Task.FromResult<VideoProcessingResult?>(res);
            }
            catch
            {
                return Task.FromResult<VideoProcessingResult?>(null);
            }
        }

        public Task<ProcessingStatus> GetStatusAsync(Guid videoId)
        {
            var filter = Builders<MongoResultDocument>.Filter.Eq(d => d.VideoId, videoId);
            var doc = _col.Find(filter).FirstOrDefault();
            if (doc == null) return Task.FromResult(ProcessingStatus.Queued);
            if (Enum.TryParse<ProcessingStatus>(doc.Status, out var s)) return Task.FromResult(s);
            return Task.FromResult(ProcessingStatus.Queued);
        }

        public void Dispose()
        {
            // no-op
        }

        private class MongoResultDocument
        {
            public Guid VideoId { get; set; }
            public string Status { get; set; } = ProcessingStatus.Queued.ToString();
            public DateTime? ProcessedAt { get; set; }
            public string? ErrorMessage { get; set; }
            public string? JsonPayload { get; set; }
        }
    }
}
