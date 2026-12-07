using TicketDesk.Web.Models;

namespace TicketDesk.Web.Services
{
    public class TicketService : ITicketService
    {
        public DateTime CalcularFechaSLA(DateTime fechaCreacion, string prioridad)
        {
            return prioridad switch
            {
                "Crítica" => fechaCreacion.AddHours(4),
                "Alta" => fechaCreacion.AddHours(12),
                "Media" => fechaCreacion.AddHours(24),
                "Baja" => fechaCreacion.AddHours(48),
                _ => fechaCreacion.AddHours(24)
            };
        }

        public (bool EsValida, string MensajeError) ValidarCambioEstado(string estadoActual, string nuevoEstado, string? notaResolucion)
        {
            if (estadoActual == "Cerrado")
            {
                return (false, "Un ticket en estado Cerrado no puede modificarse.");
            }

            if (estadoActual != nuevoEstado)
            {
                bool transicionPermitida = (estadoActual, nuevoEstado) switch
                {
                    ("Abierto", "En Proceso") => true,
                    ("En Proceso", "Resuelto") => true,
                    ("Resuelto", "Cerrado") => true,
                    _ => false
                };

                if (!transicionPermitida)
                {
                    return (false, $"Transición no válida de '{estadoActual}' a '{nuevoEstado}'. Flujo permitido: Abierto → En Proceso → Resuelto → Cerrado.");
                }
            }

            if ((nuevoEstado == "Resuelto" || nuevoEstado == "Cerrado") && string.IsNullOrWhiteSpace(notaResolucion))
            {
                return (false, "Debe ingresar una nota de resolución obligatoria antes de marcar el ticket como Resuelto o Cerrado.");
            }

            return (true, string.Empty);
        }

        public bool PuedeEditarTicket(Ticket ticket)
        {
            return ticket.Estado != "Cerrado";
        }

        public DashboardViewModel CalcularMetricasDashboard(IEnumerable<Ticket> tickets)
        {
            var lista = tickets.ToList();

            return new DashboardViewModel
            {
                TotalTickets = lista.Count,
                Abiertos = lista.Count(t => t.Estado == "Abierto"),
                EnProceso = lista.Count(t => t.Estado == "En Proceso"),
                ResueltosYCerrados = lista.Count(t => t.Estado == "Resuelto" || t.Estado == "Cerrado"),
                CriticosActivos = lista.Count(t => t.Prioridad == "Crítica" && t.Estado != "Cerrado"),
                TicketsRecientes = lista.OrderByDescending(t => t.FechaCreacion).Take(5).ToList()
            };
        }
    }
}