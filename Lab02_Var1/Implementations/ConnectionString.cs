using Dapper;
using Repositories;

namespace Implementations
{
    internal class ConnectionString : IConnectionString
    {
        // Замените строку подключения на вашу для PostgreSQL
        public string ConnectionStringValue => "Host=localhost;Port=5432;Username=your_username;Password=your_password;Database=your_database_name;";
    }
}
