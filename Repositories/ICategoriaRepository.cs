using InventoryApi.Models;

namespace InventoryApi.Repotories
{
    /// <summary>
    /// Define los métodos para la gestión de categorías en el repositorio.
    /// </summary>
    public interface ICategoriaRepository
    {
        /// <summary>
        /// Obtiene una lista de todas las categorías.
        /// </summary>
        /// <returns>Una colección de categorías.</returns>
        Task<IEnumerable<Categoria>> GetCategoriasAsync();
        /// <summary>
        /// Obtiene una categoría por su identificador.
        /// </summary>
        /// <param name="id">Identificador de la categoría.</param>
        /// <returns>La categoría encontrada o null si no existe.</returns>
        Task<Categoria> GetByIdAsync(int id);
        /// <summary>
        /// Agrega una nueva categoría al repositorio.
        /// </summary>
        /// <param name="categoria">La categoría a agregar.</param>
        Task<Categoria> AddAsync(Categoria categoria);
        /// <summary>
        /// Actualiza una categoría existente en el repositorio.
        /// </summary>
        /// <param name="categoria">La categoría con los datos actualizados.</param>
        Task UpdateAsync(Categoria categoria);
        /// <summary>
        /// Elimina una categoría del repositorio por su identificador.
        /// </summary>
        /// <param name="id">Identificador de la categoría a eliminar.</param>
        Task DeleteAsync(int id);
    }
}