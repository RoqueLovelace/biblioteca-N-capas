using AutoMapper;
using DESAFIO_1.BL.Interfaces;
using DESAFIO_1.DAL.Interfaces;
using DESAFIO_1.Entities.Dtos;
using DESAFIO_1.Entities.Models;

namespace DESAFIO_1.BL.Services
{
    public class LibroService(
        ILibroRepository repository,
        IMapper mapper
        ) : ILibroService
    {
        public async Task<List<LibroDto>> GetAllLibrosAsync()
        {
            try
            {
                var result = await repository.GetLibrosAsync();
                return mapper.Map<List<LibroDto>>(result);
            }
            catch (Exception)
            {
                return new List<LibroDto>();
            }
        }

        public async Task<LibroDto?> GetLibroByIdAsync(int id)
        {
            try
            {
                var result = await repository.GetLibroByIdAsync(id);
                if (result == null) return null;
                return mapper.Map<LibroDto>(result);
            }
            catch (Exception)
            {
                return null;
            }
        }

        public async Task<int> InsertLibroAsync(LibroDto libroDto)
        {
            try
            {
                var entity = mapper.Map<Libro>(libroDto);
                return await repository.InsertLibroAsync(entity);
            }
            catch (Exception)
            {
                return -1;
            }
        }

        public async Task<LibroDto?> UpdateLibroAsync(LibroDto libroDto)
        {
            try
            {
                var entity = mapper.Map<Libro>(libroDto);
                var result = await repository.UpdateLibroAsync(entity);
                if (result == null) return null;
                return mapper.Map<LibroDto>(result);
            }
            catch (Exception)
            {
                return null;
            }
        }

        public async Task<bool> DeleteLibroAsync(int id)
        {
            try
            {
                return await repository.DeleteLibroAsync(id);
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}