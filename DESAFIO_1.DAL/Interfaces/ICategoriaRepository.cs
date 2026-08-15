using DESAFIO_1.Entities.Models;

namespace DESAFIO_1.DAL.Interfaces
{
    public interface ICategoriaRepository
    {
        Task<List<Categoria>> GetCategoriasAsync();
        Task<Categoria?> GetCategoriaByIdAsync(int id);
        Task<int> InsertCategoriaAsync(Categoria categoria);
        Task<Categoria?> UpdateCategoriaAsync(Categoria categoria);
        Task<bool> DeleteCategoriaAsync(int id);
    }
}