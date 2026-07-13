using InventoryApi.Models;

namespace InventoryApi.Repotories
{
    /// <summary>
    /// Define los métodos para la gestión de productos en el repositorio.
    /// </summary>
    public interface IProductoRepository
    {
        /// <summary>
        /// Obtiene una lista paginada de productos.
        /// </summary>
        /// <param name="pageNumber">Número de página.</param>
        /// <param name="pageSize">Tamaño de la página.</param>
        /// <returns>Una colección de productos.</returns>
        Task<IEnumerable<Producto>> GetProductosAsync(int pageNumber, int pageSize);

        /// <summary>
        /// Obtiene el número total de productos.
        /// </summary>
        /// <returns>El total de productos.</returns>
        Task<int> GetTotalProductosAsync();

        /// <summary>
        /// Obtiene un producto por su identificador.
        /// </summary>
        /// <param name="id">Identificador del producto.</param>
        /// <returns>El producto encontrado o null si no existe.</returns>
        Task<Producto> GetByIdAsync(int id);

        /// <summary>
        /// Agrega un nuevo producto al repositorio.
        /// </summary>
        /// <param name="producto">El producto a agregar.</param>
        Task<Producto> AddAsync(Producto producto);

        /// <summary>
        /// Actualiza un producto existente en el repositorio.
        /// </summary>
        /// <param name="producto">El producto con los datos actualizados.</param>
        Task UpdateAsync(Producto producto);

        /// <summary>
        /// Elimina un producto del repositorio por su identificador.
        /// </summary>
        /// <param name="id">Identificador del producto a eliminar.</param>
        Task DeleteAsync(int id);
    }
}