using Microsoft.EntityFrameworkCore;
using TicketDesk.Web.Models;

namespace TicketDesk.Web.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Usuario> Usuarios => Set<Usuario>();
        public DbSet<Ticket> Tickets => Set<Ticket>();
    }
}