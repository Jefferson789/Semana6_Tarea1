using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Semana4_Tarea1.Models
{
    public class Inventario
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Campo requerido")]
        public int ProductoId { get; set; }

        [Required(ErrorMessage = "Campo requerido")]
        public int AlmacenId { get; set; }

        [Range(0, 999999, ErrorMessage = "La cantidad no puede ser negativa")]
        [Display(Name = "Cantidad de productos en el inventario")]
        public int Cantidad { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Fecha de ingreso al inventario")]
        public DateTime FechaIngreso { get; set; } = DateTime.Now;
                
        [ForeignKey("ProductoId")]
        public virtual Producto? Producto { get; set; }

        [ForeignKey("AlmacenId")]
        public virtual Almacen? Almacen { get; set; }

        // Relacion con tabla Movimiento
        public virtual ICollection<Movimiento>? Movimientos { get; set; }

        [NotMapped]
        public string DisplayText => $"{Producto?.Nombre} - {Almacen?.CodigoAlmacen}";
    }
}
