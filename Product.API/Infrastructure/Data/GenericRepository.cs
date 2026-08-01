using System.Data;
using Dapper;

namespace Product.API.Infrastructure.Data
{
    public class GenericRepository : IGenericRepository
    {
        private readonly IDbConnectionFactory _factory;

        public GenericRepository(IDbConnectionFactory factory)
        {
            _factory = factory;
        }

        public async Task<int> ExecuteAsync(string command, object? param = null, IDbTransaction? transaction = null, CommandType commandType = CommandType.Text)
        {
            using var connection = _factory.CreateConnection();
            return await connection.ExecuteAsync(command, param, transaction, commandType: commandType);
        }

        public async Task<T?> ExecuteScalarAsync<T>(string command, object? param = null, IDbTransaction? transaction = null, CommandType commandType = CommandType.Text)
        {
            using var connection = _factory.CreateConnection();
            return await connection.ExecuteScalarAsync<T>(command, param, transaction, commandType: commandType);
        }
        //List
        public async Task<IEnumerable<T>> QueryAsync<T>(string command, object? param = null, IDbTransaction? transaction = null, CommandType commandType = CommandType.Text)
        {
           using var connection = _factory.CreateConnection();
            return await connection.QueryAsync<T>(command, param, transaction, commandType: commandType);
        }

        public async Task<SqlMapper.GridReader> QueryMultipleAsync(string command, object? param = null, IDbTransaction? transaction = null, CommandType commandType = CommandType.Text)
        {
            using var connection = _factory.CreateConnection();
            return await connection.QueryMultipleAsync(command, param, transaction, commandType: commandType);
        }

        public async Task<T?> QuerySingleAsync<T>(string command, object? param = null, IDbTransaction? transaction = null, CommandType commandType = CommandType.Text)
        {
            using var connection = _factory.CreateConnection();
            return await connection.QueryFirstOrDefaultAsync<T>(command, param, transaction, commandType: commandType);

        }
    }
}
