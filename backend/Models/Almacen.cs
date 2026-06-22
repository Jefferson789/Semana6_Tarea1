using System.ComponentModel.DataAnnotations;

namespace Semana4_Tarea1.Models
{
    public class Almacen
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Campo requerido")]
        [StringLength(20)]
        [Display(Name = "Nombre de la Bodega Bodega1, Bodega2, etc")]
        public string CodigoAlmacen { get; set; } = string.Empty;

        [Required(ErrorMessage = "Campo requerido")]
        [StringLength(100)]
        [Display(Name = "Direccion Avenida")]
        public string Ubicacion { get; set; } = string.Empty;

        [Range(1, 999999, ErrorMessage = "La capacidad debe ser mayor a 0")]
        [Display(Name = "Capacidad M3")]
        public int CapacidadMaxima { get; set; }

        [Required]
        [StringLength(20)]
        [Display(Name = "Estado Activo, Inactivo")] 
        public string Estado { get; set; } = "Activo";

        // relacion con tabla Inventario
        public virtual ICollection<Inventario>? Inventarios { get; set; }
    }
}
