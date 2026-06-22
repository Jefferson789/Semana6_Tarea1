using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Semana4_Tarea1.Models
{
    public class Producto
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Campo requerido")]
        [StringLength(100)]
        [Display(Name = "Nombre Producto")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "Campo requerido")]
        [StringLength(100)]
        [Display(Name = "Descripcion del Producto")]
        public string Descripcion { get; set; } = string.Empty;

        [Required(ErrorMessage = "Campo requerido")]
        [StringLength(100)]
        [Display(Name = "Categoria Alimentos, Ropa, etc ")]
        public string Categoria { get; set; } = string.Empty;

        [Required(ErrorMessage = "Campo requerido")]
        [Column(TypeName = "decimal(10,2)")]
        [Range(0.01, 99999.99, ErrorMessage = "El peso debe ser mayor a 0")]
        [Display(Name = "Peso en kg")]
        public decimal PesoKg { get; set; }

        // relacon con tabla Inventario
        public virtual ICollection<Inventario>? Inventarios { get; set; }
    }
}
