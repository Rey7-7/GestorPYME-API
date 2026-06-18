namespace InventoryApi.DTOs
{
    // La <T> significa "Type" (Tipo). Esta clase puede envolver Productos, Proveedores, etc.
    public class PaginacionRespuestaDTO<T>
    {
        public int PaginaActual { get; set; }
        public int TotalPaginas { get; set; }
        public int TotalRegistros { get; set; }
        public IEnumerable<T> Items { get; set; } = new List<T>();
    }
}