using DESAFIO_1.Entities.Dtos;

namespace DESAFIO_1.BL.Interfaces
{
    public interface ICategoriaService
    {
        Task<List<CategoriaDto>> GetAllCategoriasAsync();
        Task<CategoriaDto?> GetCategoriaByIdAsync(int id);
        Task<int> InsertCategoriaAsync(CategoriaDto categoriaDto);
        Task<CategoriaDto?> UpdateCategoriaAsync(CategoriaDto categoriaDto);
        Task<bool> DeleteCategoriaAsync(int id);
    }
}