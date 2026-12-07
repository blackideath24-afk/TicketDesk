using Microsoft.Playwright;

namespace TicketDesk.Tests
{
    public class TicketDeskE2ETests
    {
        private const string BaseUrl = "http://localhost:5000";

        [Fact]
        [Trait("Category", "E2E")]
        public async Task FlujoCompleto_LoginCreacionYValidacionCierre_FuncionaEnNavegador()
        {
            using var playwright = await Playwright.CreateAsync();
            await using var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = false, 
                SlowMo = 450 
            });

            var page = await browser.NewPageAsync();

            await page.GotoAsync($"{BaseUrl}/Tickets");
            Assert.Contains("/Account/Login", page.Url);

            await page.FillAsync("#correo", "admin@ticketdesk.com");
            await page.FillAsync("#password", "Admin123!");
            await page.ClickAsync("#btnLogin");
            await page.WaitForURLAsync($"{BaseUrl}/");

            await page.ClickAsync("text=Nuevo Ticket");
            string tituloPrueba = $"Prueba E2E Playwright {DateTime.Now:HHmmss}";
            await page.FillAsync("#Titulo", tituloPrueba);
            await page.SelectOptionAsync("#Categoria", "Red");
            await page.SelectOptionAsync("#Prioridad", "Crítica");
            await page.FillAsync("#Descripcion", "Incidencia generada automáticamente por suite Playwright.");
            await page.ClickAsync("#btnGuardarTicket");

            await page.WaitForURLAsync($"{BaseUrl}/Tickets");
            var contenidoTabla = await page.TextContentAsync("#tablaTickets");
            Assert.Contains(tituloPrueba, contenidoTabla);

            var fila = page.Locator("tr", new() { HasTextString = tituloPrueba });
            await fila.Locator("text=Gestionar").ClickAsync();

            await page.SelectOptionAsync("#nuevoEstado", "En Proceso");
            await page.FillAsync("#tecnicoAsignado", "Osias De Los Santos");
            await page.ClickAsync("#btnGuardarGestion");

            await page.ClickAsync("text=Gestionar Estado / Cerrar");
            await page.SelectOptionAsync("#nuevoEstado", "Resuelto");
            await page.FillAsync("#notaResolucion", "");
            await page.ClickAsync("#btnGuardarGestion");

            var alerta = await page.TextContentAsync("#alertaFlujo");
            Assert.Contains("nota de resolución obligatoria", alerta);

            await page.FillAsync("#notaResolucion", "Resuelto y verificado automáticamente por Playwright.");
            await page.ClickAsync("#btnGuardarGestion");

            var detalleHtml = await page.ContentAsync();
            Assert.Contains("Resuelto y verificado automáticamente por Playwright.", detalleHtml);
        }
    }
}