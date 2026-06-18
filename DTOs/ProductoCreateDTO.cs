namespace InventoryApi.DTOs
{
    // Esta clase SOLO contiene lo que el usuario tiene permitido enviar
    public class ProductoCreateDTO
    {
        public string? Nombre { get; set; }
        public decimal Precio { get; set; }
        public int CantidadEnStock { get; set; }
        public int CategoriaId { get; set; }
        public int ProveedorId { get; set; }

    }
}