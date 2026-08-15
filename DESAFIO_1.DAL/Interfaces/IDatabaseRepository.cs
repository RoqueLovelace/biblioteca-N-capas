using Dapper;

namespace DESAFIO_1.DAL.Interfaces
{
    public interface IDatabaseRepository
    {
        Task<List<T>> GetDataByQueryAsync<T>(string query, DynamicParameters? parameters = null);
        Task<int> InsertAsync(string query, DynamicParameters? parameters = null);
        Task<T?> UpdateAsync<T>(string query, DynamicParameters? parameters = null);
        Task<bool> DeleteAsync(string query, DynamicParameters? parameters = null);
    }
}