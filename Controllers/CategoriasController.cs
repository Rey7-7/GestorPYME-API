using InventoryApi.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InventoryApi.Controllers
{
    //Definimos rutas
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriasController : ControllerBase
    {
        private readonly InventarioContext _context;

        public CategoriasController(InventarioContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Categoria>>> GetCategorias()
        {
            var categorias = await _context.Categorias.ToListAsync();
            return Ok(categorias);
        }

        [HttpPost]
        public async Task<ActionResult<Categoria>> CreateCategoria(CategoriaCreateDTO categoriaDTO)
        {
            var nuevaCategoria = new Categoria
            {
                //Base de datos | Lo que llego del DTO
                NombreCategoria = categoriaDTO.NombreCategoria,
            };

            _context.Add(nuevaCategoria);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetCategorias), new { id = nuevaCategoria.CategoriaId }, nuevaCategoria);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Categoria>> GetCategoriaById(int id)
        {
            var categoria = await _context.Categorias.SingleOrDefaultAsync(c => c.CategoriaId == id);

            if (categoria == null) 
            {
                return NotFound();
            }

            return Ok(categoria);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Categoria>> ActualizarCategoria(int id, CategoriaCreateDTO categoriaActualizadaDTO)
        {

            // 1. Buscamos la categoría real en la base de datos usando el ID de la URL
            var categoriaExistente = await _context.Categorias.FindAsync(id);

            if (categoriaExistente == null)
            {
                return NotFound();
            }

            // 2. Mapeo Seguro: Pasamos SOLO las propiedades permitidas del DTO al modelo real
            categoriaExistente.NombreCategoria = categoriaActualizadaDTO.NombreCategoria;

            // 3. Confirmamos el UPDATE en SQL Server
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<Categoria>> BorrarCategoria(int id)
        {

            var buscarCategoria = await _context.Categorias.FindAsync(id);

            if (buscarCategoria == null)
            {
                return NotFound();
            }

            _context.Categorias.Remove(buscarCategoria);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}