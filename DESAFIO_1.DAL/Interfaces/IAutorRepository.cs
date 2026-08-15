using DESAFIO_1.Entities.Models;

namespace DESAFIO_1.DAL.Interfaces
{
    public interface IAutorRepository
    {
        Task<List<Autor>> GetAutoresAsync();
        Task<Autor?> GetAutorByIdAsync(int id);
        Task<int> InsertAutorAsync(Autor autor);
        Task<Autor?> UpdateAutorAsync(Autor autor);
        Task<bool> DeleteAutorAsync(int id);
    }
}