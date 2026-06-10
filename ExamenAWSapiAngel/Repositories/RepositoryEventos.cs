using ExamenAWSapiAngel.Data;
using ExamenAWSapiAngel.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ExamenAWSapiAngel.Repositories
{
    public class RepositoryEventos
    {
        private readonly EventoContext _context;

        public RepositoryEventos(EventoContext context)
        {
            _context = context;
        }

        public async Task CreateEventoAsync(string nombre, string artista, int idCategoria, string imagen)
        {
            int nextId = await _context.Eventos.AnyAsync() 
                ? await _context.Eventos.MaxAsync(e => e.IdEvento) + 1 
                : 1;

            Evento evento = new Evento
            {
                IdEvento = nextId,
                Nombre = nombre,
                Artista = artista,
                IdCategoria = idCategoria,
                Imagen = imagen
            };

            _context.Eventos.Add(evento);
            await _context.SaveChangesAsync();
        }

        public async Task<List<Evento>> GetEventosAsync()
        {
            return await _context.Eventos.ToListAsync();
        }

        public async Task<List<CategoriaEvento>> GetCategoriasAsync()
        {
            return await _context.Categorias.ToListAsync();
        }

        public async Task<Evento> GetEventoByIdAsync(int id)
        {
            return await _context.Eventos.FirstOrDefaultAsync(e => e.IdEvento == id);
        }

        public async Task<List<Evento>> GetEventosByCategoriaAsync(int idCategoria)
        {
            return await _context.Eventos
                .Where(e => e.IdCategoria == idCategoria)
                .ToListAsync();
        }
    }
}
