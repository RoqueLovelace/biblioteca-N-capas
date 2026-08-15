using DESAFIO_1.DAL.Interfaces;
using DESAFIO_1.DAL.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace DESAFIO_1.DAL.Services
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddRepositoryConnector(this IServiceCollection services)
        {
            services.AddTransient<IDatabaseRepository, DatabaseRepository>();
            services.AddTransient<IAutorRepository, AutorRepository>();
            services.AddTransient<ICategoriaRepository, CategoriaRepository>();
            services.AddTransient<ILibroRepository, LibroRepository>();
            return services;
        }
    }
}