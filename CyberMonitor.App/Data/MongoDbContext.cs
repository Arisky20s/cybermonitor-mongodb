
using MongoDB.Driver;
using CyberMonitor.App.Models;

namespace CyberMonitor.App.Data
{
    public class MongoDbContext
    {
        private readonly MongoClient _client;

        public IMongoDatabase Database { get; }

        public IMongoCollection<SecurityEvent> SecurityEvents { get; }

        public IMongoCollection<AuditLog> AuditLogs { get; }

        public MongoDbContext()
        {
            string connectionString =
                MongoDbSettings.GetConnectionString();

            _client = new MongoClient(connectionString);

            Database = _client.GetDatabase(
                MongoDbSettings.DatabaseName);

            SecurityEvents =
                Database.GetCollection<SecurityEvent>("security_events");

            AuditLogs =
                Database.GetCollection<AuditLog>("audit_logs");
        }

        public async Task<bool> TestConnectionAsync()
        {
            try
            {
                await Database.RunCommandAsync<MongoDB.Bson.BsonDocument>(
                    new MongoDB.Bson.BsonDocument("ping", 1));

                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
