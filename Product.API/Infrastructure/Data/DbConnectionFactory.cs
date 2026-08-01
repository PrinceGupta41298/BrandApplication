using System.Data;
using System.Data.SqlClient;

namespace Product.API.Infrastructure.Data
{
    public class DbConnectionFactory : IDbConnectionFactory

    {
        private readonly IConfiguration _configuration;

        public DbConnectionFactory(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public IDbConnection CreateConnection()
        {
            return new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));
        }
    }
}
