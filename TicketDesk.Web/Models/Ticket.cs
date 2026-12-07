using System.ComponentModel.DataAnnotations;

namespace TicketDesk.Web.Models
{
    public class Ticket
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El título es obligatorio.")]
        [MinLength(5, ErrorMessage = "El título debe tener al menos 5 caracteres.")]
        [MaxLength(120)]
        public string Titulo { get; set; } = string.Empty;

        [Required(ErrorMessage = "La descripción es obligatoria.")]
        [MinLength(10, ErrorMessage = "La descripción debe tener al menos 10 caracteres.")]
        [MaxLength(1000)]
        public string Descripcion { get; set; } = string.Empty;

        [Required(ErrorMessage = "Seleccione una categoría.")]
        [MaxLength(50)]
        public string Categoria { get; set; } = string.Empty;

        [Required(ErrorMessage = "Seleccione una prioridad.")]
        [MaxLength(30)]
        public string Prioridad { get; set; } = "Media";

        [Required]
        [MaxLength(30)]
        public string Estado { get; set; } = "Abierto";

        [MaxLength(100)]
        public string? TecnicoAsignado { get; set; }

        [MaxLength(1000)]
        public string? NotaResolucion { get; set; }

        [MaxLength(120)]
        public string SolicitanteCorreo { get; set; } = string.Empty;

        public DateTime FechaCreacion { get; set; } = DateTime.Now;

        public DateTime FechaLimiteSLA { get; set; }

        public DateTime? FechaActualizacion { get; set; }

        public DateTime? FechaCierre { get; set; }
    }
}