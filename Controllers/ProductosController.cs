using InventoryApi.Data;
using InventoryApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using InventoryApi.DTOs;
using FluentValidation;
using InventoryApi.Repotories;
using AutoMapper;

namespace InventoryApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductosController : ControllerBase
    {
        private readonly IProductoRepository _productoRepository;
        private readonly IMapper _mapper;

        // 2. El Constructor: .NET inyectará automáticamente la conexión a la interfaz de productoRepository
        public ProductosController(IProductoRepository productoRepository, IMapper mapper)
        {
            _productoRepository = productoRepository;
            _mapper = mapper;
        }

        //La programacion asincrona permite recibir multiples solicitudes sin detener el servidor
        //Le indicamos al metodo con async, que este metodo contiene programacion asincrona (await)
        //Usamos task para devolver un valor despues de terminar la espera, usamos _context.Productos en lugar de una lista
        //Y usamos await justo antes de recibir el valor para que no se rompa el servidor

        /// <summary>
        /// 
        /// </summary>
        /// <param name="pageNumber"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<PaginacionRespuestaDTO<Producto>>> GetProductos(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 5)
        {
            if (pageNumber < 1) pageNumber = 1;
            if (pageSize < 1) pageSize = 5;
            if (pageSize > 50) pageSize = 50;

            // 1. Contar cuántos productos hay en TOTAL en la base de datos (Ej. 12)
            var totalRegistros = await _productoRepository.GetTotalProductosAsync();

            // 2. Traer solo los productos de la página actual
            var productos = await _productoRepository.GetProductosAsync(pageNumber, pageSize);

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

        /// <summary>
        /// 
        /// </summary>
        /// <param name="productoDto"></param>
        /// <returns></returns>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<Producto>> CreateProducto(
            ProductoCreateDTO productoDto,
            [FromServices] IValidator<ProductoCreateDTO> validador)
        {
            var validacion = await validador.ValidateAsync(productoDto);

            if (!validacion.IsValid)
            {
                return BadRequest(validacion.Errors.Select(e => e.ErrorMessage));
            }

            //sustituimos asignaciones manuales por mapper
            var nuevoProducto = _mapper.Map<Producto>(productoDto);

            var productoCreado = await _productoRepository.AddAsync(nuevoProducto);

            return CreatedAtAction(nameof(GetProductoById), new { id = productoCreado.Id }, productoCreado);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<Producto>> GetProductoById(int id)
        {
            var productoExistente = await _productoRepository.GetByIdAsync(id);

            if (productoExistente == null)
            {
                return NotFound(); // Devuelve un error HTTP 404
            }

            return Ok(productoExistente);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="productoActualizadoDTO"></param>
        /// <returns></returns>
        //Actualizar
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<ActionResult> ActualizarProducto(
            int id, ProductoCreateDTO productoActualizadoDTO,
            [FromServices] IValidator<ProductoCreateDTO> validador)
        {
            //Regla de seguridad: ¿El ID de la ruta coincide con el ID del objeto?
            //if (id != productoActualizadoDTO.Id)
            //{
            //   return BadRequest();
            //}

            var productoExistente = await _productoRepository.GetByIdAsync(id); 

            if (productoExistente == null)
            {
                return NotFound();
            }

            // Solución: Validar que productoActualizadoDTO.Nombre no sea nulo antes de asignar
            var validacion = await validador.ValidateAsync(productoActualizadoDTO);

            if (!validacion.IsValid)
            {
                return BadRequest(validacion.Errors.Select(e => e.ErrorMessage));
            }

            //Le indicamos a mapper que reemplaze no que borre el objeto existente, para no perder el ID y otros campos que no se envian en el DTO
            _mapper.Map(productoActualizadoDTO, productoExistente);

            await _productoRepository.UpdateAsync(productoExistente);
            return NoContent();
            
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)] 
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async  Task<ActionResult> DeleteProducto(int id)
        {
            var borrarId = await _productoRepository.GetByIdAsync(id);

            if (borrarId == null)
            {
                return NotFound();
            }

            await _productoRepository.DeleteAsync(id);
            return NoContent();
        }
    }
}