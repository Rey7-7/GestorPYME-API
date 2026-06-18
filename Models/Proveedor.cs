using System.Text.Json.Serialization;

namespace InventoryApi.Models
{
    public class Proveedor
    {
        public int ProveedorId { get; set; }
        public string NombreProveedor { get; set; } = string.Empty;
        public string Telefono {  get; set; } = string.Empty;

        [JsonIgnore]
        public List<Producto> Productos { get; set; }
    }
}