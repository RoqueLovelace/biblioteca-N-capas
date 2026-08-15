using DESAFIO_1.DAL.Interfaces;
using DESAFIO_1.Entities.Models;
using Dapper;

namespace DESAFIO_1.DAL.Repositories
{
    public class LibroRepository(IDatabaseRepository databaseRepository) : ILibroRepository
    {
        public async Task<List<Libro>> GetLibrosAsync()
        {
            var query = @"
                SELECT l.LibroID, l.Titulo, l.FechaPublicacion, l.AutorID, l.CategoriaID,
                       CONCAT(a.Nombre, ' ', a.Apellido) AS NombreAutor,
                       c.Nombre AS NombreCategoria
                FROM Libros l
                INNER JOIN Autores a ON l.AutorID = a.AutorID
                INNER JOIN Categorias c ON l.CategoriaID = c.CategoriaID";
            return await databaseRepository.GetDataByQueryAsync<Libro>(query);
        }

        public async Task<Libro?> GetLibroByIdAsync(int id)
        {
            var query = @"
                SELECT l.LibroID, l.Titulo, l.FechaPublicacion, l.AutorID, l.CategoriaID,
                       CONCAT(a.Nombre, ' ', a.Apellido) AS NombreAutor,
                       c.Nombre AS NombreCategoria
                FROM Libros l
                INNER JOIN Autores a ON l.AutorID = a.AutorID
                INNER JOIN Categorias c ON l.CategoriaID = c.CategoriaID
                WHERE l.LibroID = @Id";
            var parameters = new DynamicParameters();
            parameters.Add("@Id", id);
            return (await databaseRepository.GetDataByQueryAsync<Libro>(query, parameters)).FirstOrDefault();
        }

        public async Task<int> InsertLibroAsync(Libro libro)
        {
            var query = "INSERT INTO Libros (Titulo, FechaPublicacion, AutorID, CategoriaID) VALUES (@Titulo, @FechaPublicacion, @AutorID, @CategoriaID); SELECT CAST(SCOPE_IDENTITY() AS INT);";
            var parameters = new DynamicParameters();
            parameters.Add("@Titulo", libro.Titulo);
            parameters.Add("@FechaPublicacion", libro.FechaPublicacion);
            parameters.Add("@AutorID", libro.AutorID);
            parameters.Add("@CategoriaID", libro.CategoriaID);
            return await databaseRepository.InsertAsync(query, parameters);
        }

        public async Task<Libro?> UpdateLibroAsync(Libro libro)
        {
            var query = @"
                UPDATE Libros 
                SET Titulo = @Titulo, FechaPublicacion = @FechaPublicacion, AutorID = @AutorID, CategoriaID = @CategoriaID
                WHERE LibroID = @LibroID";
            var parameters = new DynamicParameters();
            parameters.Add("@LibroID", libro.LibroID);
            parameters.Add("@Titulo", libro.Titulo);
            parameters.Add("@FechaPublicacion", libro.FechaPublicacion);
            parameters.Add("@AutorID", libro.AutorID);
            parameters.Add("@CategoriaID", libro.CategoriaID);
            await databaseRepository.UpdateAsync<Libro>(query, parameters);
            return libro;
        }

        public async Task<bool> DeleteLibroAsync(int id)
        {
            var query = "DELETE FROM Libros WHERE LibroID = @Id";
            var parameters = new DynamicParameters();
            parameters.Add("@Id", id);
            return await databaseRepository.DeleteAsync(query, parameters);
        }
    }
}