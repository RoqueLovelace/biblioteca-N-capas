using DESAFIO_1.Entities.Dtos;

namespace DESAFIO_1.BL.Interfaces
{
    public interface IAutorService
    {
        Task<List<AutorDto>> GetAllAutoresAsync();
        Task<AutorDto?> GetAutorByIdAsync(int id);
        Task<int> InsertAutorAsync(AutorDto autor);
        Task<AutorDto?> UpdateAutorAsync(AutorDto autor);
        Task<bool> DeleteAutorAsync(int id);
    }
}