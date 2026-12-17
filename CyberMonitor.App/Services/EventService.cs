using CyberMonitor.App.Data;
using CyberMonitor.App.Models;
using CyberMonitor.App.Services;
using MongoDB.Driver;

namespace CyberMonitor.App.Services
{
    public class EventService
    {
        private readonly MongoDbContext _context;
        private readonly AuditService _auditService;

        public EventService(
            MongoDbContext context,
            AuditService auditService)
        {
            _context = context;
            _auditService = auditService;
        }

        // Registrar un evento
        public async Task CreateEventAsync(SecurityEvent securityEvent)
        {
            await _context.SecurityEvents.InsertOneAsync(securityEvent);

            await _auditService.RegisterActionAsync(
                "SYSTEM",
                "CREATE",
                "SecurityEvent",
                securityEvent.Id ?? "",
                $"Event registered: {securityEvent.EventType}");
        }

        // Obtener todos los eventos
        public async Task<List<SecurityEvent>> GetAllEventsAsync()
        {
            return await _context.SecurityEvents
                .Find(_ => true)
                .SortByDescending(e => e.Timestamp)
                .ToListAsync();
        }

        // Buscar eventos por IP
        public async Task<List<SecurityEvent>> GetEventsByIpAsync(string ip)
        {
            return await _context.SecurityEvents
                .Find(e => e.SourceIp == ip)
                .SortByDescending(e => e.Timestamp)
                .ToListAsync();
        }

        // Filtrar por severidad
        public async Task<List<SecurityEvent>> GetEventsBySeverityAsync(string severity)
        {
            return await _context.SecurityEvents
                .Find(e => e.Severity == severity)
                .SortByDescending(e => e.Timestamp)
                .ToListAsync();
        }

        // Actualizar estado de un evento
        public async Task<bool> UpdateStatusAsync(string id, string newStatus)
        {
            var filter = Builders<SecurityEvent>.Filter.Eq(e => e.Id, id);

            var update = Builders<SecurityEvent>.Update
                .Set(e => e.Status, newStatus);

            var result = await _context.SecurityEvents.UpdateOneAsync(
                filter, update);

            if (result.ModifiedCount > 0)
            {
                await _auditService.RegisterActionAsync(
                    "SYSTEM",
                    "UPDATE_STATUS",
                    "SecurityEvent",
                    id,
                    $"New status: {newStatus}");

                return true;
            }

            return false;
        }

        // Eliminar un evento
        public async Task<bool> DeleteEventAsync(string id)
        {
            var result = await _context.SecurityEvents.DeleteOneAsync(
                e => e.Id == id);

            if (result.DeletedCount > 0)
            {
                await _auditService.RegisterActionAsync(
                    "SYSTEM",
                    "DELETE",
                    "SecurityEvent",
                    id,
                    "Security event deleted");

                return true;
            }

            return false;
        }
    }
}
