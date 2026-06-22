using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Semana4_Tarea1.Models
{
    public class Movimiento
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Campo requerido")]
        public int InventarioId { get; set; }

        [Required(ErrorMessage = "Campo requerido")]
        public int ProveedorId { get; set; }

        [Required(ErrorMessage = "Campo requerido")]
        [StringLength(20)]
        [Display(Name = "Tipo de movimiento Entrada, Salida")]
        public string TipoMovimiento { get; set; } = string.Empty; 

        [DataType(DataType.DateTime)]
        [Display(Name = "Fecha del movimiento")]
        public DateTime FechaMovimiento { get; set; } = DateTime.Now;

        // Relaciones con tablas Inventario y Proveedor
        [ForeignKey("InventarioId")]
        public virtual Inventario? Inventario { get; set; }

        [ForeignKey("ProveedorId")]
        public virtual Proveedor? Proveedor { get; set; }
    }
}
