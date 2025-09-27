using System;

namespace Shared.Models
{
    public class VideoProcessingRequest
    {
        public Guid Id { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public DateTime UploadedAt { get; set; }
        public ProcessingStatus Status { get; set; } = ProcessingStatus.Queued;
    }
}

