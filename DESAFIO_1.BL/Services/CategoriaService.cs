using AutoMapper;
using DESAFIO_1.BL.Interfaces;
using DESAFIO_1.DAL.Interfaces;
using DESAFIO_1.Entities.Dtos;
using DESAFIO_1.Entities.Models;

namespace DESAFIO_1.BL.Services
{
    public class CategoriaService(
        ICategoriaRepository repository,
        IMapper mapper
        ) : ICategoriaService
    {
        public async Task<List<CategoriaDto>> GetAllCategoriasAsync()
        {
            try
            {
                var result = await repository.GetCategoriasAsync();
                return mapper.Map<List<CategoriaDto>>(result);
            }
            catch (Exception)
            {
                return new List<CategoriaDto>();
            }
        }

        public async Task<CategoriaDto?> GetCategoriaByIdAsync(int id)
        {
            try
            {
                var result = await repository.GetCategoriaByIdAsync(id);
                if (result == null) return null;
                return mapper.Map<CategoriaDto>(result);
            }
            catch (Exception)
            {
                return null;
            }
        }

        public async Task<int> InsertCategoriaAsync(CategoriaDto categoriaDto)
        {
            try
            {
                var entity = mapper.Map<Categoria>(categoriaDto);
                return await repository.InsertCategoriaAsync(entity);
            }
            catch (Exception)
            {
                return -1;
            }
        }

        public async Task<CategoriaDto?> UpdateCategoriaAsync(CategoriaDto categoriaDto)
        {
            try
            {
                var entity = mapper.Map<Categoria>(categoriaDto);
                var result = await repository.UpdateCategoriaAsync(entity);
                if (result == null) return null;
                return mapper.Map<CategoriaDto>(result);
            }
            catch (Exception)
            {
                return null;
            }
        }

        public async Task<bool> DeleteCategoriaAsync(int id)
        {
            try
            {
                return await repository.DeleteCategoriaAsync(id);
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}