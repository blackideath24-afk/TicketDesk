namespace TicketDesk.Web.Models
{
    public class DashboardViewModel
    {
        public int TotalTickets { get; set; }
        public int Abiertos { get; set; }
        public int EnProceso { get; set; }
        public int ResueltosYCerrados { get; set; }
        public int CriticosActivos { get; set; }
        public List<Ticket> TicketsRecientes { get; set; } = new();
    }
}