using Microsoft.AspNetCore.Identity;
using TicketDesk.Web.Models;
using TicketDesk.Web.Services;

namespace TicketDesk.Web.Data
{
    public static class DbInitializer
    {
        public static void Seed(AppDbContext context)
        {
            if (!context.Usuarios.Any())
            {
                var hasher = new PasswordHasher<Usuario>();

                var admin = new Usuario
                {
                    NombreCompleto = "Osias De Los Santos",
                    Correo = "admin@ticketdesk.com",
                    Rol = "Administrador"
                };
                admin.PasswordHash = hasher.HashPassword(admin, "Admin123!");

                var tecnico = new Usuario
                {
                    NombreCompleto = "Soporte Nivel 1",
                    Correo = "soporte@ticketdesk.com",
                    Rol = "Tecnico"
                };
                tecnico.PasswordHash = hasher.HashPassword(tecnico, "Soporte123!");

                context.Usuarios.AddRange(admin, tecnico);
                context.SaveChanges();
            }

            if (!context.Tickets.Any())
            {
                var service = new TicketService();
                var ahora = DateTime.Now;

                var ticketsIniciales = new List<Ticket>
                {
                    new Ticket
                    {
                        Titulo = "Caída de enlace principal en Laboratorio 3",
                        Descripcion = "Los equipos del laboratorio 3 no tienen salida a internet ni acceso a servidores internos.",
                        Categoria = "Red",
                        Prioridad = "Crítica",
                        Estado = "Abierto",
                        SolicitanteCorreo = "admin@ticketdesk.com",
                        FechaCreacion = ahora.AddHours(-1),
                        FechaLimiteSLA = service.CalcularFechaSLA(ahora.AddHours(-1), "Crítica")
                    },
                    new Ticket
                    {
                        Titulo = "Error de permisos al acceder al portal académico",
                        Descripcion = "Varios estudiantes reportan error 403 al intentar descargar comprobantes de inscripción.",
                        Categoria = "Accesos",
                        Prioridad = "Alta",
                        Estado = "En Proceso",
                        TecnicoAsignado = "Osias De Los Santos",
                        SolicitanteCorreo = "soporte@ticketdesk.com",
                        FechaCreacion = ahora.AddHours(-4),
                        FechaLimiteSLA = service.CalcularFechaSLA(ahora.AddHours(-4), "Alta"),
                        FechaActualizacion = ahora.AddHours(-2)
                    },
                    new Ticket
                    {
                        Titulo = "Actualización de SQL Server Management Studio",
                        Descripcion = "Se requiere instalar SSMS 20 en las estaciones de trabajo del área de desarrollo.",
                        Categoria = "Software",
                        Prioridad = "Media",
                        Estado = "Cerrado",
                        TecnicoAsignado = "Soporte Nivel 1",
                        NotaResolucion = "Paquete instalado y verificado en las 12 estaciones asignadas.",
                        SolicitanteCorreo = "admin@ticketdesk.com",
                        FechaCreacion = ahora.AddDays(-2),
                        FechaLimiteSLA = service.CalcularFechaSLA(ahora.AddDays(-2), "Media"),
                        FechaActualizacion = ahora.AddDays(-1),
                        FechaCierre = ahora.AddDays(-1)
                    }
                };

                context.Tickets.AddRange(ticketsIniciales);
                context.SaveChanges();
            }
        }
    }
}