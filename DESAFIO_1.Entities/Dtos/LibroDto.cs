using System.ComponentModel.DataAnnotations;

namespace DESAFIO_1.Entities.Dtos
{
    public class LibroDto
    {
        public int LibroID { get; set; }

        [Required(ErrorMessage = "El campo {0} es obligatorio")]
        [StringLength(200, ErrorMessage = "El campo {0} no puede tener más de {1} caracteres")]
        [Display(Name = "Título")]
        public string Titulo { get; set; } = string.Empty;

        [Required(ErrorMessage = "El campo {0} es obligatorio")]
        [DataType(DataType.Date)]
        [Display(Name = "Fecha de Publicación")]
        public DateTime FechaPublicacion { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "Debe seleccionar un autor")]
        [Display(Name = "Autor")]
        public int AutorID { get; set; }

        [Required(ErrorMessage = "Debe seleccionar una categoría")]
        [Display(Name = "Categoría")]
        public int CategoriaID { get; set; }

        public string? NombreAutor { get; set; }
        public string? NombreCategoria { get; set; }
    }
}