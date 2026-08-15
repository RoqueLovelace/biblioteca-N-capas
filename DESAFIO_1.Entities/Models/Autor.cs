using System.ComponentModel.DataAnnotations;

namespace DESAFIO_1.Entities.Models
{
    public class Autor
    {
        [Key]
        public int AutorID { get; set; }
        public required string Nombre { get; set; }
        public required string Apellido { get; set; }
    }
}