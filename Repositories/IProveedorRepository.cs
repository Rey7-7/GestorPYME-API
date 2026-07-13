using InventoryApi.Models;

namespace InventoryApi.Repotories
{
    /// <summary>
    /// Define los métodos para la gestión de categorías en el repositorio.
    /// </summary>
    public interface IProveedorRepository
    {
        /// <summary>
        /// Obtiene el número total de proveedores.
        /// </summary>
        /// <returns>El total de proveedores.</returns>
        Task<IEnumerable<Proveedor>> GetProveedoresAsync();
        /// <summary>
        /// Obtiene un proveedor por su identificador.
        /// </summary>
        /// <param name="id">Identificador del proveedor.</param>
        /// <returns>El proveedor encontrado o null si no existe.</returns>
        Task<Proveedor> GetByIdAsync(int id);
        /// <summary>
        /// Agrega un nuevo proveedor al repositorio.
        /// </summary>
        /// <param name="proveedor">El proveedor a agregar.</param>
        Task<Proveedor> AddAsync(Proveedor proveedor);
        /// <summary>
        /// Actualiza un proveedor existente en el repositorio.
        /// </summary>
        /// <param name="proveedor">El proveedor con los datos actualizados.</param>
        Task UpdateAsync(Proveedor proveedor);
        /// <summary>
        /// Elimina un proveedor del repositorio por su identificador.
        /// </summary>
        /// <param name="id">Identificador del proveedor a eliminar.</param>
        Task DeleteAsync(int id);
    }
}