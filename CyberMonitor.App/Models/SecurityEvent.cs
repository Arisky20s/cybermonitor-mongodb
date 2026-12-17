using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace CyberMonitor.App.Models
{
    public class SecurityEvent
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        [BsonElement("eventType")]
        public string EventType { get; set; } = string.Empty;

        [BsonElement("description")]
        public string Description { get; set; } = string.Empty;

        [BsonElement("sourceIp")]
        public string SourceIp { get; set; } = string.Empty;

        [BsonElement("username")]
        public string? Username { get; set; }

        [BsonElement("severity")]
        public string Severity { get; set; } = "LOW";

        [BsonElement("status")]
        public string Status { get; set; } = "OPEN";

        [BsonElement("timestamp")]
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;

        [BsonElement("failedAttempts")]
        [BsonIgnoreIfNull]
        public int? FailedAttempts { get; set; }

        [BsonElement("detectionRule")]
        [BsonIgnoreIfNull]
        public string? DetectionRule { get; set; }

        [BsonElement("alertKey")]
        [BsonIgnoreIfNull]
        public string? AlertKey { get; set; }
    }
}
