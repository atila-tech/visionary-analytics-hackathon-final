using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;
using MongoDB.Driver;
using Shared.Models;
using System;
using System.Text.Json;
using System.Threading.Tasks;

namespace ResultQuery.API.Services
{
    public class ResultQueryService : IResultQueryService
    {
        private readonly IMongoCollection<MongoDoc> _col;

        public ResultQueryService()
        {
            var conn = Environment.GetEnvironmentVariable("MONGO_CONNECTIONSTRING") ?? "mongodb://mongo:27017";
            var client = new MongoClient(conn);
            var db = client.GetDatabase("video_results_db");
            _col = db.GetCollection<MongoDoc>("results");
        }

        public async Task<ProcessingStatus> GetVideoStatusAsync(Guid videoId)
        {
            var filter = Builders<MongoDoc>.Filter.Eq(d => d.VideoId, videoId);
            var doc = await _col.Find(filter).FirstOrDefaultAsync();
            if (doc == null) return ProcessingStatus.Queued;
            if (Enum.TryParse<ProcessingStatus>(doc.Status, out var s)) return s;
            return ProcessingStatus.Queued;
        }

        public async Task<VideoProcessingResult?> GetVideoResultAsync(Guid videoId)
        {
            var filter = Builders<MongoDoc>.Filter.Eq(d => d.VideoId, videoId);
            var doc = await _col.Find(filter).FirstOrDefaultAsync();
            if (doc == null) return null;
            try
            {
                return JsonSerializer.Deserialize<VideoProcessingResult>(doc.JsonPayload ?? "{}");
            }
            catch
            {
                return null;
            }
        }

        [BsonIgnoreExtraElements]
        private class MongoDoc
        {
            // opcional: mapear o _id caso queira acessá-lo
            [BsonId]
            public ObjectId Id { get; set; }

            public Guid VideoId { get; set; }
            public string Status { get; set; } = "Queued";
            public string? JsonPayload { get; set; }
        }
    }
}
