
using CyberMonitor.App.Data;
using CyberMonitor.App.Models;
using MongoDB.Driver;

namespace CyberMonitor.App.Services
{
    public class AuditService
    {
        private readonly MongoDbContext _context;

        public AuditService(MongoDbContext context)
        {
            _context = context;
        }

        public async Task RegisterActionAsync(
            string actor,
            string action,
            string entity,
            string entityId,
            string details)
        {
            var log = new AuditLog
            {
                Actor = actor,
                Action = action,
                Entity = entity,
                EntityId = entityId,
                Timestamp = DateTime.UtcNow,
                Details = details
            };

            await _context.AuditLogs.InsertOneAsync(log);
        }

        public async Task<List<AuditLog>> GetAllLogsAsync()
        {
            return await _context.AuditLogs
                .Find(_ => true)
                .SortByDescending(log => log.Timestamp)
                .ToListAsync();
        }
    }
}
