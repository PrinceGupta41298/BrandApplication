using System.Data;
using Dapper;

namespace Product.API.Infrastructure.Data

{
    public interface IGenericRepository
    {

        Task<IEnumerable<T>> QueryAsync<T>(string command,object? param = null,IDbTransaction? transaction = null,CommandType commandType = CommandType.Text);

        Task<T?> QuerySingleAsync<T>(string command,object? param = null,IDbTransaction? transaction = null,CommandType commandType = CommandType.Text);

        Task<int> ExecuteAsync(string command,object? param = null,IDbTransaction? transaction = null,CommandType commandType = CommandType.Text);

        Task<T?> ExecuteScalarAsync<T>(string command,object? param = null,IDbTransaction? transaction = null,CommandType commandType = CommandType.Text);

        Task<SqlMapper.GridReader> QueryMultipleAsync(string command,object? param = null,IDbTransaction? transaction = null,CommandType commandType = CommandType.Text);
    }
}
