using System.ComponentModel.DataAnnotations;

namespace Semana4_Tarea1.Models
{
    public class Proveedor
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Campo requerido")]
        [StringLength(100)]
        [Display(Name = "Nombre de la empresa")]
        public string NombreEmpresa { get; set; } = string.Empty;

        [Required(ErrorMessage = "Campo requerido")]
        [StringLength(100)]
        [Display(Name = "Nombre de la persona de contacto")]
        public string Contacto { get; set; } = string.Empty;

        [Required(ErrorMessage = "Campo requerido")]
        [EmailAddress(ErrorMessage = "Email inválido")]
        [StringLength(100)]
        [Display(Name = "Correo electrónico")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Campo requerido")]
        [Phone(ErrorMessage = "Teléfono inválido")]
        [StringLength(13)]
        [Display(Name = "Número de teléfono")]
        public string Telefono { get; set; } = string.Empty;

        // relacion con tabla Movimiento
        public virtual ICollection<Movimiento>? Movimientos { get; set; }
    }
}
