using DESAFIO_1.DAL.Interfaces;
using DESAFIO_1.Entities.Models;
using Dapper;

namespace DESAFIO_1.DAL.Repositories
{
    public class CategoriaRepository(IDatabaseRepository databaseRepository) : ICategoriaRepository
    {
        public async Task<List<Categoria>> GetCategoriasAsync()
        {
            var query = "SELECT * FROM Categorias";
            return await databaseRepository.GetDataByQueryAsync<Categoria>(query);
        }

        public async Task<Categoria?> GetCategoriaByIdAsync(int id)
        {
            var query = "SELECT * FROM Categorias WHERE CategoriaID = @Id";
            var parameters = new DynamicParameters();
            parameters.Add("@Id", id);
            return (await databaseRepository.GetDataByQueryAsync<Categoria>(query, parameters)).FirstOrDefault();
        }

        public async Task<int> InsertCategoriaAsync(Categoria categoria)
        {
            var query = "INSERT INTO Categorias (Nombre) VALUES (@Nombre); SELECT CAST(SCOPE_IDENTITY() AS INT);";
            var parameters = new DynamicParameters();
            parameters.Add("@Nombre", categoria.Nombre);
            return await databaseRepository.InsertAsync(query, parameters);
        }
        public async Task<Categoria?> UpdateCategoriaAsync(Categoria categoria)
        {
            var query = "UPDATE Categorias SET Nombre = @Nombre WHERE CategoriaID = @CategoriaID";
            var parameters = new DynamicParameters();
            parameters.Add("@CategoriaID", categoria.CategoriaID);
            parameters.Add("@Nombre", categoria.Nombre);
            await databaseRepository.UpdateAsync<Categoria>(query, parameters);
            return categoria;
        }

        public async Task<bool> DeleteCategoriaAsync(int id)
        {
            var query = "DELETE FROM Categorias WHERE CategoriaID = @Id";
            var parameters = new DynamicParameters();
            parameters.Add("@Id", id);
            return await databaseRepository.DeleteAsync(query, parameters);
        }
    }
}