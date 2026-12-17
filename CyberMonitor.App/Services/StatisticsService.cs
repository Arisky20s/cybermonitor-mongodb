
using CyberMonitor.App.Data;
using MongoDB.Bson;
using MongoDB.Driver;

namespace CyberMonitor.App.Services
{
    public class StatisticsService
    {
        private readonly MongoDbContext _context;

        public StatisticsService(MongoDbContext context)
        {
            _context = context;
        }

        // Obtener el total de eventos
        public async Task<long> GetTotalEventsAsync()
        {
            return await _context.SecurityEvents.CountDocumentsAsync(
                Builders<Models.SecurityEvent>.Filter.Empty);
        }

        // Contar eventos según su severidad
        public async Task<long> GetEventsBySeverityAsync(string severity)
        {
            return await _context.SecurityEvents.CountDocumentsAsync(
                Builders<Models.SecurityEvent>.Filter.Eq(
                    e => e.Severity, severity));
        }

        // Contar eventos según su estado
        public async Task<long> GetEventsByStatusAsync(string status)
        {
            return await _context.SecurityEvents.CountDocumentsAsync(
                Builders<Models.SecurityEvent>.Filter.Eq(
                    e => e.Status, status));
        }

        // Obtener estadísticas generales
        public async Task<BsonDocument> GetGeneralStatisticsAsync()
        {
            var total = await GetTotalEventsAsync();

            var high = await GetEventsBySeverityAsync("HIGH");
            var critical = await GetEventsBySeverityAsync("CRITICAL");

            var open = await GetEventsByStatusAsync("OPEN");
            var investigating = await GetEventsByStatusAsync("INVESTIGATING");
            var resolved = await GetEventsByStatusAsync("RESOLVED");

            return new BsonDocument
            {
                { "totalEvents", total },
                { "highEvents", high },
                { "criticalEvents", critical },
                { "openEvents", open },
                { "investigatingEvents", investigating },
                { "resolvedEvents", resolved }
            };
        }
    }
}
