using InventoryApi.Data;
using InventoryApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using InventoryApi.DTOs;

namespace InventoryApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProveedoresController : ControllerBase
    {
        private readonly InventarioContext _context;

        // 2. El Constructor: .NET inyectará automáticamente la conexión a la base de datos aquí
        public ProveedoresController(InventarioContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Proveedor>>> GetProveedores()
        {
            var proveedores = await _context.Proveedores.ToListAsync();

            return Ok(proveedores);
        }

        [HttpPost]
        public async Task<ActionResult<Proveedor>> CreateProveedor(ProveedorCreateDTO proveedorDTO)
        {
            var nuevoProveedor = new Proveedor
            {
                NombreProveedor = proveedorDTO.NombreProveedor,
                Telefono = proveedorDTO.Telefono
            };

            _context.Proveedores.Add(nuevoProveedor);
            
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(SearchByIdProveedor), new { id = nuevoProveedor.ProveedorId }, nuevoProveedor);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Proveedor>> SearchByIdProveedor(int id)
        {
            var proveedorExistente = await _context.Proveedores.FirstOrDefaultAsync(i => i.ProveedorId == id);
            
            if (proveedorExistente == null)
            {
                return NotFound();
            }
            
            return Ok(proveedorExistente);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Proveedor>> PutProveedor(int id, ProveedorCreateDTO proveedorActualizadoDTO)
        {
            var proveedorExistente = await _context.Proveedores.FirstOrDefaultAsync(i => i.ProveedorId == id);

            if (proveedorExistente == null)
            {
                return NotFound();
            }

            if (proveedorActualizadoDTO.NombreProveedor is null)
            {
                return BadRequest("El nombre del proveedor no puede ser nulo.");
            }

            proveedorExistente.NombreProveedor = proveedorActualizadoDTO.NombreProveedor;
            proveedorExistente.Telefono = proveedorActualizadoDTO.Telefono;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<Proveedor>> DeleteByIdProveedor(int id)
        {
            var proveedorExistente = await _context.Proveedores.FirstOrDefaultAsync(i => i.ProveedorId == id);

            if (proveedorExistente == null)
            {
                return NotFound();
            }

            _context.Proveedores.Remove(proveedorExistente);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}