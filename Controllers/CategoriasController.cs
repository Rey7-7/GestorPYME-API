using FluentValidation;
using InventoryApi.Data;
using InventoryApi.DTOs;
using InventoryApi.Repotories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InventoryApi.Controllers
{
    //Definimos rutas
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriasController : ControllerBase
    {
        private readonly ICategoriaRepository _categoriaRepository;

        public CategoriasController(ICategoriaRepository productoRepository)
        {
            _categoriaRepository = productoRepository;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<Categoria>>> GetCategorias()
        {
            var categorias = await _categoriaRepository.GetCategoriasAsync();
            return Ok(categorias);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="categoriaDTO"></param>
        /// <returns></returns>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<Categoria>> CreateCategoria(
            CategoriaCreateDTO categoriaDTO,
            [FromServices] IValidator<CategoriaCreateDTO> validador)
        {
            var validacion = await validador.ValidateAsync(categoriaDTO);

            if (!validacion.IsValid)
            {
                return BadRequest(validacion.Errors.Select(e => e.ErrorMessage));
            }

            var nuevaCategoria = new Categoria
            {
                //Base de datos | Lo que llego del DTO
                NombreCategoria = categoriaDTO.NombreCategoria,
            };

            var categoriaCreada = await _categoriaRepository.AddAsync(nuevaCategoria);
            return CreatedAtAction(nameof(GetCategoriaById), new { id = categoriaCreada.CategoriaId }, categoriaCreada);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<Categoria>> GetCategoriaById(int id)
        {
            var categoria = await _categoriaRepository.GetByIdAsync(id);

            if (categoria == null) 
            {
                return NotFound();
            }

            return Ok(categoria);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="categoriaActualizadaDTO"></param>
        /// <returns></returns>
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<Categoria>> ActualizarCategoria(
            int id, CategoriaCreateDTO categoriaActualizadaDTO,
            [FromServices] IValidator<CategoriaCreateDTO> validador
            )
        {

            // 1. Buscamos la categoría real en la base de datos usando el ID de la URL
            var categoriaExistente = await _categoriaRepository.GetByIdAsync(id);

            if (categoriaExistente == null)
            {
                return NotFound();
            }

            var validacion = await validador.ValidateAsync(categoriaActualizadaDTO);

            if (!validacion.IsValid)
            {
                return BadRequest(validacion.Errors.Select(e => e.ErrorMessage));
            }

            categoriaExistente.NombreCategoria = categoriaActualizadaDTO.NombreCategoria;

            await _categoriaRepository.UpdateAsync(categoriaExistente);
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
        public async Task<ActionResult<Categoria>> BorrarCategoria(int id)
        {

            var buscarCategoria = await _categoriaRepository.GetByIdAsync(id);

            if (buscarCategoria == null)
            {
                return NotFound();
            }

            await _categoriaRepository.DeleteAsync(id);
            return NoContent();
        }
    }
}