using System.ComponentModel.DataAnnotations;

namespace DESAFIO_1.Entities.Models
{
    public class Libro
    {
        [Key]
        public int LibroID { get; set; }
        public required string Titulo { get; set; }
        public DateTime FechaPublicacion { get; set; }
        public int AutorID { get; set; }
        public int CategoriaID { get; set; }
        public string? NombreAutor { get; set; }
        public string? NombreCategoria { get; set; }
    }
}