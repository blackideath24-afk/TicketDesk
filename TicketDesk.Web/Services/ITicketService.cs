using TicketDesk.Web.Models;

namespace TicketDesk.Web.Services
{
    public interface ITicketService
    {
        DateTime CalcularFechaSLA(DateTime fechaCreacion, string prioridad);
        (bool EsValida, string MensajeError) ValidarCambioEstado(string estadoActual, string nuevoEstado, string? notaResolucion);
        bool PuedeEditarTicket(Ticket ticket);
        DashboardViewModel CalcularMetricasDashboard(IEnumerable<Ticket> tickets);
    }
}