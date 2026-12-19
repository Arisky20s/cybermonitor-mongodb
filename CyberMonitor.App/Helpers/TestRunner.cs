using CyberMonitor.App.Data;
using CyberMonitor.App.Models;
using CyberMonitor.App.Services;

namespace CyberMonitor.App.Helpers
{
    public class TestRunner
    {
        public static async Task RunAsync()
        {
            var context = new MongoDbContext();

            var auditService = new AuditService(context);
            var eventService = new EventService(context, auditService);
            var statisticsService = new StatisticsService(context);

            var detectionService = new DetectionService(
                context,
                auditService);

            // 1. Registrar un evento de prueba
            var testEvent = new SecurityEvent
            {
                EventType = "SUSPICIOUS_LOGIN",
                Description = "Test event from CyberMonitor application",
                SourceIp = "192.168.1.200",
                Username = "test_user",
                Severity = "MEDIUM",
                Status = "OPEN",
                Timestamp = DateTime.UtcNow
            };

            await eventService.CreateEventAsync(testEvent);

            // 2. Consultar eventos
            var events = await eventService.GetAllEventsAsync();

            // 3. Actualizar estado
            if (!string.IsNullOrEmpty(testEvent.Id))
            {
                await eventService.UpdateStatusAsync(
                    testEvent.Id, "INVESTIGATING");
            }

            // 4. Consultar estadísticas
            var statistics =
                await statisticsService.GetGeneralStatisticsAsync();

            // 5. Ejecutar detección
            int alerts = await detectionService.DetectBruteForceAsync();

            MessageBox.Show(
                $"Prueba completada.\n\n" +
                $"Evento registrado: {testEvent.Id}\n" +
                $"Eventos consultados: {events.Count}\n" +
                $"Alertas generadas: {alerts}\n\n" +
                $"Estadísticas:\n{statistics}",
                "CyberMonitor - Prueba funcional",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }
}
