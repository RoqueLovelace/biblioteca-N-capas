using AutoMapper;
using DESAFIO_1.Entities.Dtos;
using DESAFIO_1.Entities.Models;

namespace DESAFIO_1.BL.AutoMapper
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<Autor, AutorDto>().ReverseMap();
            CreateMap<Categoria, CategoriaDto>().ReverseMap();
            CreateMap<Libro, LibroDto>().ReverseMap();
        }
    }
}