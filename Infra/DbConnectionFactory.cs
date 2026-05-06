using Npgsql;
using System.Configuration;


namespace GestaoOS.WinForms.Infra
{
    public class DbConnectionFactory
    {
        public NpgsqlConnection CreateConnection()
        {
            var connectionString = ConfigurationManager.ConnectionStrings["GestaoOS"].ConnectionString;

            return new NpgsqlConnection(connectionString);
        }
    }
}
