using DESAFIO_1.Entities.Models;

namespace DESAFIO_1.DAL.Interfaces
{
    public interface ILibroRepository
    {
        Task<List<Libro>> GetLibrosAsync();
        Task<Libro?> GetLibroByIdAsync(int id);
        Task<int> InsertLibroAsync(Libro libro);
        Task<Libro?> UpdateLibroAsync(Libro libro);
        Task<bool> DeleteLibroAsync(int id);
    }
}