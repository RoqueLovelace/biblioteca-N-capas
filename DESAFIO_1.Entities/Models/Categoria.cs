using System.ComponentModel.DataAnnotations;

namespace DESAFIO_1.Entities.Models
{
    public class Categoria
    {
        [Key]
        public int CategoriaID { get; set; }
        public required string Nombre { get; set; }
    }
}