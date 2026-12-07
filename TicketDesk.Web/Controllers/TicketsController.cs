using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TicketDesk.Web.Data;
using TicketDesk.Web.Models;
using TicketDesk.Web.Services;

namespace TicketDesk.Web.Controllers
{
    [Authorize]
    public class TicketsController : Controller
    {
        private readonly AppDbContext _context;
        private readonly ITicketService _ticketService;

        public TicketsController(AppDbContext context, ITicketService ticketService)
        {
            _context = context;
            _ticketService = ticketService;
        }

        // GET: /Tickets
        public async Task<IActionResult> Index(string? estado, string? prioridad, string? busqueda)
        {
            var query = _context.Tickets.AsQueryable();

            if (!string.IsNullOrWhiteSpace(estado))
            {
                query = query.Where(t => t.Estado == estado);
            }

            if (!string.IsNullOrWhiteSpace(prioridad))
            {
                query = query.Where(t => t.Prioridad == prioridad);
            }

            if (!string.IsNullOrWhiteSpace(busqueda))
            {
                string filtro = busqueda.Trim();
                query = query.Where(t => t.Titulo.Contains(filtro) || t.Descripcion.Contains(filtro));
            }

            ViewBag.EstadoSeleccionado = estado;
            ViewBag.PrioridadSeleccionada = prioridad;
            ViewBag.Busqueda = busqueda;

            var tickets = await query.OrderByDescending(t => t.FechaCreacion).ToListAsync();
            return View(tickets);
        }

        // GET: /Tickets/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var ticket = await _context.Tickets.FindAsync(id);
            if (ticket == null) return NotFound();
            return View(ticket);
        }

        // GET: /Tickets/Create
        public IActionResult Create()
        {
            return View(new Ticket());
        }

        // POST: /Tickets/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Ticket ticket)
        {
            if (!ModelState.IsValid)
            {
                return View(ticket);
            }

            ticket.Estado = "Abierto";
            ticket.FechaCreacion = DateTime.Now;
            ticket.FechaLimiteSLA = _ticketService.CalcularFechaSLA(ticket.FechaCreacion, ticket.Prioridad);
            ticket.SolicitanteCorreo = User.FindFirstValue(ClaimTypes.Email) ?? "admin@ticketdesk.com";

            _context.Tickets.Add(ticket);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Ticket #{ticket.Id} creado correctamente. Fecha límite SLA: {ticket.FechaLimiteSLA:dd/MM/yyyy HH:mm}.";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Tickets/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var ticket = await _context.Tickets.FindAsync(id);
            if (ticket == null) return NotFound();

            if (!_ticketService.PuedeEditarTicket(ticket))
            {
                TempData["Error"] = "No se puede editar un ticket que ya está en estado Cerrado.";
                return RedirectToAction(nameof(Details), new { id });
            }

            return View(ticket);
        }

        // POST: /Tickets/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Ticket modelo)
        {
            var ticket = await _context.Tickets.FindAsync(id);
            if (ticket == null) return NotFound();

            if (!_ticketService.PuedeEditarTicket(ticket))
            {
                TempData["Error"] = "No se puede editar un ticket en estado Cerrado.";
                return RedirectToAction(nameof(Details), new { id });
            }

            if (!ModelState.IsValid)
            {
                return View(modelo);
            }

            bool cambioPrioridad = ticket.Prioridad != modelo.Prioridad;

            ticket.Titulo = modelo.Titulo;
            ticket.Descripcion = modelo.Descripcion;
            ticket.Categoria = modelo.Categoria;
            ticket.Prioridad = modelo.Prioridad;
            ticket.FechaActualizacion = DateTime.Now;

            if (cambioPrioridad)
            {
                ticket.FechaLimiteSLA = _ticketService.CalcularFechaSLA(ticket.FechaCreacion, ticket.Prioridad);
            }

            await _context.SaveChangesAsync();
            TempData["Success"] = $"Ticket #{ticket.Id} actualizado correctamente.";
            return RedirectToAction(nameof(Details), new { id = ticket.Id });
        }

        // GET: /Tickets/Manage/5 (Flujo de estado, técnico y cierre)
        public async Task<IActionResult> Manage(int id)
        {
            var ticket = await _context.Tickets.FindAsync(id);
            if (ticket == null) return NotFound();

            if (!_ticketService.PuedeEditarTicket(ticket))
            {
                TempData["Error"] = "Este ticket ya se encuentra Cerrado y no admite cambios.";
                return RedirectToAction(nameof(Details), new { id });
            }

            return View(ticket);
        }

        // POST: /Tickets/Manage/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Manage(int id, string nuevoEstado, string? tecnicoAsignado, string? notaResolucion)
        {
            var ticket = await _context.Tickets.FindAsync(id);
            if (ticket == null) return NotFound();

            var validacion = _ticketService.ValidarCambioEstado(ticket.Estado, nuevoEstado, notaResolucion);
            if (!validacion.EsValida)
            {
                ViewBag.Error = validacion.MensajeError;
                ticket.TecnicoAsignado = tecnicoAsignado;
                ticket.NotaResolucion = notaResolucion;
                return View(ticket);
            }

            ticket.Estado = nuevoEstado;
            ticket.TecnicoAsignado = string.IsNullOrWhiteSpace(tecnicoAsignado) ? null : tecnicoAsignado.Trim();
            ticket.NotaResolucion = string.IsNullOrWhiteSpace(notaResolucion) ? null : notaResolucion.Trim();
            ticket.FechaActualizacion = DateTime.Now;

            if (nuevoEstado == "Cerrado")
            {
                ticket.FechaCierre = DateTime.Now;
            }

            await _context.SaveChangesAsync();
            TempData["Success"] = $"Estado del ticket #{ticket.Id} actualizado a '{ticket.Estado}'.";
            return RedirectToAction(nameof(Details), new { id = ticket.Id });
        }
    }
}