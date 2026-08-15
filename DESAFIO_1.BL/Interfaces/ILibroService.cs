using DESAFIO_1.Entities.Dtos;

namespace DESAFIO_1.BL.Interfaces
{
    public interface ILibroService
    {
        Task<List<LibroDto>> GetAllLibrosAsync();
        Task<LibroDto?> GetLibroByIdAsync(int id);
        Task<int> InsertLibroAsync(LibroDto libroDto);
        Task<LibroDto?> UpdateLibroAsync(LibroDto libroDto);
        Task<bool> DeleteLibroAsync(int id);
    }
}