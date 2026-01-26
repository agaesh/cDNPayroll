using System.Data;

namespace cDNPayroll.Infrastructure.Persistence
{
    using System.Data;
    using MySql.Data.MySqlClient;  // <-- required for MySqlConnection
    using Microsoft.Extensions.Configuration;
    public class DapperContext
    {
        private readonly string _connectionString;

        // Constructor gets the connection string from appsettings.json
        public DapperContext(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("MysqlConnection")
                ?? throw new InvalidOperationException("Connection string 'MySqlConnection' not found.");
        }

        // Method to create a new MySQL connection
        public IDbConnection CreateConnection()
        {
            return new MySqlConnection(_connectionString);
        }
    }
}
