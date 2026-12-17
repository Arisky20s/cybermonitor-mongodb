
using CyberMonitor.App.Data;

namespace CyberMonitor.App
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            try
            {
                var context = new MongoDbContext();

                bool connected = context.TestConnectionAsync()
                    .GetAwaiter()
                    .GetResult();

                MessageBox.Show(
                    connected
                        ? "Conexión exitosa con MongoDB Atlas."
                        : "No se pudo conectar con MongoDB Atlas.",
                    "CyberMonitor",
                    MessageBoxButtons.OK,
                    connected ? MessageBoxIcon.Information
                              : MessageBoxIcon.Error
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Error de conexión",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }

            Application.Run(new Form1());
            
        }
    }
}
