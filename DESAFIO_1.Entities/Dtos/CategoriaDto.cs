using System.ComponentModel.DataAnnotations;

namespace DESAFIO_1.Entities.Dtos
{
    public class CategoriaDto
    {
        public int CategoriaID { get; set; }

        [Required(ErrorMessage = "El campo {0} es obligatorio")]
        [StringLength(100, ErrorMessage = "El campo {0} no puede tener más de {1} caracteres")]
        [Display(Name = "Nombre de la Categoría")]
        public string Nombre { get; set; } = string.Empty;
    }
}