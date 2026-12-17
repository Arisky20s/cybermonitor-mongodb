
namespace CyberMonitor.App.Data
{
    public static class MongoDbSettings
    {
        public static string GetConnectionString()
        {
            string? connectionString =
                Environment.GetEnvironmentVariable("CYBERMONITOR_MONGODB_URI");

            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException(
                    "No se encontró la variable de entorno CYBERMONITOR_MONGODB_URI.");
            }

            return connectionString;
        }

        public const string DatabaseName = "CyberMonitorDB";
    }
}
