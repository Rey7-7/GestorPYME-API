using InventoryApi.Data;
using InventoryApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using InventoryApi.DTOs;
using InventoryApi.Repotories;
using FluentValidation;
using InventoryApi.Validators;

namespace InventoryApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProveedoresController : ControllerBase
    {
        private readonly IProveedorRepository _proveedorRepository;

        // 2. El Constructor: .NET inyectará automáticamente la conexión a la base de datos aquí
        public ProveedoresController(IProveedorRepository proveedorRepository)
        {
            _proveedorRepository = proveedorRepository;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<Proveedor>>> GetProveedores()
        {
            var proveedores = await _proveedorRepository.GetProveedoresAsync();

            return Ok(proveedores);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="proveedorDTO"></param>
        /// <returns></returns>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<Proveedor>> CreateProveedor(
            ProveedorCreateDTO proveedorDTO,
            [FromServices] IValidator<ProveedorCreateDTO> validator)
        {
            var validationResult = await validator.ValidateAsync(proveedorDTO);

            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors);
            }

            var nuevoProveedor = new Proveedor
            {
                NombreProveedor = proveedorDTO.NombreProveedor,
                Telefono = proveedorDTO.Telefono
            };

            var proveedorCreado = await _proveedorRepository.AddAsync(nuevoProveedor);

            return CreatedAtAction(nameof(SearchByIdProveedor), new { id = proveedorCreado.ProveedorId }, proveedorCreado);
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
        public async Task<ActionResult<Proveedor>> SearchByIdProveedor(int id)
        {
            var proveedorExistente = await _proveedorRepository.GetByIdAsync(id);

            if (proveedorExistente == null)
            {
                return NotFound();
            }

            return Ok(proveedorExistente);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="proveedorActualizadoDTO"></param>
        /// <returns></returns>
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<Proveedor>> PutProveedor(
            int id, ProveedorCreateDTO proveedorActualizadoDTO,
            [FromServices] IValidator<ProveedorCreateDTO> validator)
        {
            var proveedorExistente = await _proveedorRepository.GetByIdAsync(id);

            if (proveedorExistente == null)
            {
                return NotFound();
            }

            var validacion = await validator.ValidateAsync(proveedorActualizadoDTO);

            if (!validacion.IsValid)
            {
                return BadRequest(validacion.Errors.Select(e => e.ErrorMessage));
            }

            proveedorExistente.NombreProveedor = proveedorActualizadoDTO.NombreProveedor;
            proveedorExistente.Telefono = proveedorActualizadoDTO.Telefono;

            await _proveedorRepository.UpdateAsync(proveedorExistente); 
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
        public async Task<ActionResult<Proveedor>> DeleteByIdProveedor(int id)
        {
            var proveedorExistente = await _proveedorRepository.GetByIdAsync(id);

            if (proveedorExistente == null)
            {
                return NotFound();
            }

            await _proveedorRepository.DeleteAsync(id);
            return NoContent();
        }
    }
}