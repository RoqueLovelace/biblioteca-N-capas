using AutoMapper;
using DESAFIO_1.BL.Interfaces;
using DESAFIO_1.DAL.Interfaces;
using DESAFIO_1.Entities.Dtos;
using DESAFIO_1.Entities.Models;

namespace DESAFIO_1.BL.Services
{
    public class AutorService(
        IAutorRepository repository,
        IMapper mapper
        ) : IAutorService
    {
        public async Task<List<AutorDto>> GetAllAutoresAsync()
        {
            try
            {
                var result = await repository.GetAutoresAsync();
                return mapper.Map<List<AutorDto>>(result);
            }
            catch (Exception)
            {
                return new List<AutorDto>();
            }
        }

        public async Task<AutorDto?> GetAutorByIdAsync(int id)
        {
            try
            {
                var result = await repository.GetAutorByIdAsync(id);
                if (result == null) return null;
                return mapper.Map<AutorDto>(result);
            }
            catch (Exception)
            {
                return null;
            }
        }

        public async Task<int> InsertAutorAsync(AutorDto autorDto)
        {
            try
            {
                var entity = mapper.Map<Autor>(autorDto);
                return await repository.InsertAutorAsync(entity);
            }
            catch (Exception)
            {
                return -1;
            }
        }

        public async Task<AutorDto?> UpdateAutorAsync(AutorDto autorDto)
        {
            try
            {
                var entity = mapper.Map<Autor>(autorDto);
                var result = await repository.UpdateAutorAsync(entity);
                if (result == null) return null;
                return mapper.Map<AutorDto>(result);
            }
            catch (Exception)
            {
                return null;
            }
        }

        public async Task<bool> DeleteAutorAsync(int id)
        {
            try
            {
                return await repository.DeleteAutorAsync(id);
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}