
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace CyberMonitor.App.Models
{
    public class AuditLog
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        [BsonElement("actor")]
        public string Actor { get; set; } = string.Empty;

        [BsonElement("action")]
        public string Action { get; set; } = string.Empty;

        [BsonElement("entity")]
        public string Entity { get; set; } = string.Empty;

        [BsonElement("entityId")]
        public string EntityId { get; set; } = string.Empty;

        [BsonElement("timestamp")]
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;

        [BsonElement("details")]
        public string Details { get; set; } = string.Empty;
    }
}
