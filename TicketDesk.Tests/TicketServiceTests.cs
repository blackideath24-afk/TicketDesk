using TicketDesk.Web.Models;
using TicketDesk.Web.Services;

namespace TicketDesk.Tests
{
    public class TicketServiceTests
    {
        private readonly TicketService _service = new();

        [Theory]
        [InlineData("Crítica", 4)]
        [InlineData("Alta", 12)]
        [InlineData("Media", 24)]
        [InlineData("Baja", 48)]
        public void CalcularFechaSLA_SegunPrioridad_SumaHorasEsperadas(string prioridad, int horasEsperadas)
        {
            var inicio = new DateTime(2026, 12, 1, 10, 0, 0);

            var sla = _service.CalcularFechaSLA(inicio, prioridad);

            Assert.Equal(inicio.AddHours(horasEsperadas), sla);
        }

        [Fact]
        public void ValidarCambioEstado_CerrarSinNotaResolucion_RetornaFalso()
        {
            var resultado = _service.ValidarCambioEstado("Resuelto", "Cerrado", "");

            Assert.False(resultado.EsValida);
            Assert.Contains("nota de resolución obligatoria", resultado.MensajeError);
        }

        [Fact]
        public void ValidarCambioEstado_CerrarConNotaValida_RetornaVerdadero()
        {
            var resultado = _service.ValidarCambioEstado("Resuelto", "Cerrado", "Se reinició el servicio y se verificó conectividad.");

            Assert.True(resultado.EsValida);
            Assert.Equal(string.Empty, resultado.MensajeError);
        }

        [Fact]
        public void ValidarCambioEstado_SaltoDeEstadoInvalido_RetornaFalso()
        {
            var resultado = _service.ValidarCambioEstado("Abierto", "Cerrado", "Nota cualquiera");

            Assert.False(resultado.EsValida);
            Assert.Contains("Transición no válida", resultado.MensajeError);
        }

        [Fact]
        public void PuedeEditarTicket_CuandoEstaCerrado_RetornaFalso()
        {
            var ticket = new Ticket { Id = 1, Estado = "Cerrado" };

            Assert.False(_service.PuedeEditarTicket(ticket));
        }

        [Fact]
        public void CalcularMetricasDashboard_CalculaTotalesCorrectamente()
        {
            var lista = new List<Ticket>
            {
                new Ticket { Id = 1, Estado = "Abierto", Prioridad = "Crítica", FechaCreacion = DateTime.Now },
                new Ticket { Id = 2, Estado = "En Proceso", Prioridad = "Alta", FechaCreacion = DateTime.Now },
                new Ticket { Id = 3, Estado = "Cerrado", Prioridad = "Crítica", FechaCreacion = DateTime.Now }
            };

            var dashboard = _service.CalcularMetricasDashboard(lista);

            Assert.Equal(3, dashboard.TotalTickets);
            Assert.Equal(1, dashboard.Abiertos);
            Assert.Equal(1, dashboard.EnProceso);
            Assert.Equal(1, dashboard.ResueltosYCerrados);
            Assert.Equal(1, dashboard.CriticosActivos);
        }
    }
}