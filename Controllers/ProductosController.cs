using InventoryApi.Data;
using InventoryApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using InventoryApi.DTOs;

namespace InventoryApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductosController : ControllerBase
    {
        private readonly InventarioContext _context;

        // 2. El Constructor: .NET inyectará automáticamente la conexión a la base de datos aquí
        public ProductosController(InventarioContext context)
        {
            _context = context;
        }

        //La programacion asincrona permite recibir multiples solicitudes sin detener el servidor
        //Le indicamos al metodo con async, que este metodo contiene programacion asincrona (await)
        //Usamos task para devolver un valor despues de terminar la espera, usamos _context.Productos en lugar de una lista
        //Y usamos await justo antes de recibir el valor para que no se rompa el servidor
 
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Producto>>> GetProductos()
        {
            // Usamos _context.Productos para ir a la tabla, y ToListAsync() para traer todo
            var productos = await _context.Productos.ToListAsync();
            
            return Ok(productos);
        }

        [HttpPost]
        public async Task<ActionResult<Producto>> CreateProducto(ProductoCreateDTO productoDto)
        {
            // Validar que el nombre no sea nulo para evitar CS8601
            if (productoDto.Nombre is null)
            {
                return BadRequest("El nombre del producto no puede ser nulo.");
            }

            var nuevoProducto = new Producto
            {
                Nombre = productoDto.Nombre,
                Precio = productoDto.Precio,
                CantidadEnStock = productoDto.CantidadEnStock,
                CategoriaId = productoDto.CategoriaId,
                ProveedorId = productoDto.ProveedorId
            };

            _context.Productos.Add(nuevoProducto);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetProductos), new { id = nuevoProducto.Id }, nuevoProducto);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Producto>> GetProductoById(int id)
        {
            var buscarId = await _context.Productos.FirstOrDefaultAsync(x => x.Id == id);

            if (buscarId == null)
            {
                return NotFound(); // Devuelve un error HTTP 404
            }

            return Ok(buscarId);
        }

        //Actualizar
        [HttpPut("{id}")]
        public async Task<ActionResult> ActualizarProducto(int id, ProductoCreateDTO productoActualizadoDTO)
        {
            //Regla de seguridad: ¿El ID de la ruta coincide con el ID del objeto?
            //if (id != productoActualizadoDTO.Id)
            //{
            //   return BadRequest();
            //}

            var productoExistente = await _context.Productos.FirstOrDefaultAsync(x => x.Id == id);

            if (productoExistente == null)
            {
                return NotFound();
            }

            // Solución: Validar que productoActualizadoDTO.Nombre no sea nulo antes de asignar
            if (productoActualizadoDTO.Nombre is null)
            {
                return BadRequest("El nombre del producto no puede ser nulo.");
            }

            productoExistente.Nombre = productoActualizadoDTO.Nombre;
            productoExistente.Precio = productoActualizadoDTO.Precio;
            productoExistente.CantidadEnStock = productoActualizadoDTO.CantidadEnStock;

            await _context.SaveChangesAsync();
            return NoContent();
            
        }



        [HttpDelete("{id}")]
        public async  Task<ActionResult> DeleteProducto(int id)
        {
            var borrarId = await _context.Productos.FirstOrDefaultAsync(x => x.Id == id);

            if (borrarId == null)
            {
                return NotFound();
            }

            _context.Productos.Remove(borrarId);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}