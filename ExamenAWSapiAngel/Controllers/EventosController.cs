using ExamenAWSapiAngel.Models;
using ExamenAWSapiAngel.Repositories;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ExamenAWSapiAngel.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EventosController : ControllerBase
    {
        private readonly RepositoryEventos _repo;

        public EventosController(RepositoryEventos repo)
        {
            _repo = repo;
        }

        [HttpGet]
        public async Task<ActionResult<List<Evento>>> GetEventos()
        {
            return await _repo.GetEventosAsync();
        }

        [HttpGet("categorias")]
        public async Task<ActionResult<List<CategoriaEvento>>> GetCategorias()
        {
            return await _repo.GetCategoriasAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Evento>> FindEvento(int id)
        {
            return await _repo.GetEventoByIdAsync(id);
        }

        [HttpGet("categoria/{idCategoria}")]
        public async Task<ActionResult<List<Evento>>> FindEventosByCategoria(int idCategoria)
        {
            return await _repo.GetEventosByCategoriaAsync(idCategoria);
        }
    }
}
