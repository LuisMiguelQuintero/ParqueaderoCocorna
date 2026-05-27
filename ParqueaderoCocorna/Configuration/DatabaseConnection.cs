using System;
using System.Data;
using System.Data.SqlClient;

namespace ParqueaderoCocorna.Configuration
{
    public sealed class DatabaseConnection
    {
        private static readonly Lazy<DatabaseConnection> _instance =
            new Lazy<DatabaseConnection>(() => new DatabaseConnection());

        public static DatabaseConnection Instance => _instance.Value;

        private readonly string _connectionString =
            "Server=MIGUEL;Database=ParqueaderoCocorna;Trusted_Connection=true;";

        private DatabaseConnection()
        {
            try
            {
                // Probar la conexión
                using (var conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    System.Diagnostics.Debug.WriteLine("✅ BD conectada exitosamente");
                    conn.Close();
                }
            }
            catch (System.Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ Error al conectar: {ex.Message}");
                throw;
            }
        }

        public SqlConnection GetConnection()
        {
            var connection = new SqlConnection(_connectionString);
            try
            {
                connection.Open();
                return connection;
            }
            catch (System.Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ Error en GetConnection: {ex.Message}");
                connection?.Dispose();
                throw;
            }
        }
    }
}