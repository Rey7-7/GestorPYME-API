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
        public async Task<ActionResult<PaginacionRespuestaDTO<Producto>>> GetProductos(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 5)
        {
            if (pageNumber < 1) pageNumber = 1;
            if (pageSize < 1) pageSize = 5;
            if (pageSize > 50) pageSize = 50;

            // 1. Contar cuántos productos hay en TOTAL en la base de datos (Ej. 12)
            var totalRegistros = await _context.Productos.CountAsync();

            // 2. Traer solo los productos de la página actual
            var productos = await _context.Productos
                .Include(p => p.Categoria)
                .Include(p => p.Proveedor)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // 3. Empaquetar todo en nuestro nuevo DTO
            var respuesta = new PaginacionRespuestaDTO<Producto>
            {
                PaginaActual = pageNumber,
                TotalRegistros = totalRegistros,
                // Ceiling redondea hacia arriba (Ej. 12 / 5 = 2.4 -> Sube a 3 páginas)
                TotalPaginas = (int)Math.Ceiling(totalRegistros / (double)pageSize),
                Items = productos
            };

            return Ok(respuesta);
        }

        [HttpPost]
        public async Task<ActionResult<Producto>> CreateProducto(ProductoCreateDTO productoDto)
        {
            // Validar que el nombre no sea nulo para evitar CS8601
            if (productoDto.Nombre is null)
            {
                return BadRequest("El nombre del producto no puede ser nulo.");
            }

            if(productoDto.CantidadEnStock <= 0)
            {
                return BadRequest("Debes ingresar un valor de stock positivo");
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
            var productoExistente = await _context.Productos
                .Include(p => p.Categoria) // Agregas esto
                .Include(p => p.Proveedor) // Y esto
                .FirstOrDefaultAsync(i => i.Id == id);

            if (productoExistente == null)
            {
                return NotFound(); // Devuelve un error HTTP 404
            }

            return Ok(productoExistente);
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

            if (productoActualizadoDTO.CantidadEnStock <= 0)
            {
                return BadRequest("Debes ingresar un valor de stock positivo");
            }

            productoExistente.Nombre = productoActualizadoDTO.Nombre;
            productoExistente.Precio = productoActualizadoDTO.Precio;
            productoExistente.CantidadEnStock = productoActualizadoDTO.CantidadEnStock;
            productoExistente.CategoriaId = productoActualizadoDTO.CategoriaId;
            productoExistente.ProveedorId = productoActualizadoDTO.ProveedorId;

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