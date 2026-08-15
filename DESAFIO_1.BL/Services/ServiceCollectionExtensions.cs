using DESAFIO_1.BL.AutoMapper;
using DESAFIO_1.BL.Interfaces;
using DESAFIO_1.DAL.Services;
using Microsoft.Extensions.DependencyInjection;

namespace DESAFIO_1.BL.Services
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddServiceConnector(this IServiceCollection services)
        {
            services.AddAutoMapper(_ => { }, typeof(AutoMapperProfile));
            services.AddTransient<IAutorService, AutorService>();
            services.AddTransient<ICategoriaService, CategoriaService>();
            services.AddTransient<ILibroService, LibroService>();
            services.AddRepositoryConnector();
            return services;
        }
    }
}