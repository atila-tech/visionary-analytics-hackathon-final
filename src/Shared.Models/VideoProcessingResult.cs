using System;
using System.Collections.Generic;

namespace Shared.Models
{
    public class VideoProcessingResult
    {
        public Guid VideoId { get; set; }
        public ProcessingStatus Status { get; set; }
        public DateTime ProcessedAt { get; set; }
        public List<QrCodeResult> QrCodes { get; set; } = new List<QrCodeResult>();
        public string? ErrorMessage { get; set; }
    }

    public class QrCodeResult
    {
        public string Content { get; set; } = string.Empty;
        public double TimestampSeconds { get; set; }
        public int FrameNumber { get; set; }
    }
}

