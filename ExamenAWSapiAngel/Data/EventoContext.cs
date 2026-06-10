using ExamenAWSapiAngel.Models;
using Microsoft.EntityFrameworkCore;

namespace ExamenAWSapiAngel.Data
{
    public class EventoContext:DbContext
    {
        public EventoContext(DbContextOptions<EventoContext> options) : base(options)
        {
        }
        public DbSet<Evento> Eventos { get; set; }
        public DbSet<CategoriaEvento> Categorias { get; set; }
    }
}
