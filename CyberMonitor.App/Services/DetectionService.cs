
using CyberMonitor.App.Data;
using CyberMonitor.App.Models;
using MongoDB.Driver;

namespace CyberMonitor.App.Services
{
    public class DetectionService
    {
        private readonly MongoDbContext _context;

        private readonly AuditService _auditService;

        public DetectionService(
            MongoDbContext context,
            AuditService auditService)
        {
            _context = context;
            _auditService = auditService;
        }

        public async Task<int> DetectBruteForceAsync()
        {
            var now = DateTime.UtcNow;
            var windowStart = now.AddMinutes(-5);

            var filter = Builders<SecurityEvent>.Filter.And(
                Builders<SecurityEvent>.Filter.Eq(
                    e => e.EventType, "LOGIN_FAILED"),
                Builders<SecurityEvent>.Filter.Gte(
                    e => e.Timestamp, windowStart),
                Builders<SecurityEvent>.Filter.Lte(
                    e => e.Timestamp, now)
            );

            var failedEvents = await _context.SecurityEvents
                .Find(filter)
                .ToListAsync();

            var detections = failedEvents
                .GroupBy(e => e.SourceIp)
                .Where(group => group.Count() >= 5)
                .ToList();

            int alertsCreated = 0;

            foreach (var detection in detections)
            {
                string alertKey =
                    $"BRUTE_FORCE_{detection.Key}_{now:yyyyMMddHHmm}";

                var alert = new SecurityEvent
                {
                    EventType = "BRUTE_FORCE_DETECTED",
                    Description = "Five or more failed login attempts detected within five minutes.",
                    SourceIp = detection.Key,
                    Username = "multiple_or_unknown",
                    Severity = "HIGH",
                    Status = "OPEN",
                    Timestamp = now,
                    FailedAttempts = detection.Count(),
                    DetectionRule = "BRUTE_FORCE_5_IN_5_MINUTES",
                    AlertKey = alertKey
                };

                var filterAlert = Builders<SecurityEvent>.Filter
                    .Eq(e => e.AlertKey, alertKey);

                try
                {
                    var result = await _context.SecurityEvents.UpdateOneAsync(
                    filterAlert,
                        Builders<SecurityEvent>.Update
                            .SetOnInsert(e => e.EventType, alert.EventType)
                            .SetOnInsert(e => e.Description, alert.Description)
                            .SetOnInsert(e => e.SourceIp, alert.SourceIp)
                            .SetOnInsert(e => e.Username, alert.Username)
                            .SetOnInsert(e => e.Severity, alert.Severity)
                            .SetOnInsert(e => e.Status, alert.Status)
                            .SetOnInsert(e => e.Timestamp, alert.Timestamp)
                            .SetOnInsert(e => e.FailedAttempts, alert.FailedAttempts)
                            .SetOnInsert(e => e.DetectionRule, alert.DetectionRule)
                            .SetOnInsert(e => e.AlertKey, alert.AlertKey),
                        new UpdateOptions { IsUpsert = true });

                    if (result.UpsertedId != null)
                    {
                        alertsCreated++;

                        var createdAlert = await _context.SecurityEvents
                            .Find(filterAlert)
                            .FirstOrDefaultAsync();

                        string insertedId = createdAlert?.Id ?? alertKey;

                        await _auditService.RegisterActionAsync(
                            "SYSTEM",
                            "CREATE",
                            "SecurityEvent",
                            insertedId,
                            $"Automatic brute force detection. IP: {detection.Key}, " +
                            $"Failed attempts: {detection.Count()}");

                    }
                }
                catch (MongoWriteException ex) when (ex.WriteError?.Category == ServerErrorCategory.DuplicateKey)
                {
                    // La alerta ya existe: no se duplica.
                }
            }

            return alertsCreated;
        }
    }
}
