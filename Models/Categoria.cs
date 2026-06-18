using InventoryApi.Models;
using System.Text.Json.Serialization;

namespace InventoryApi
{
    public class Categoria
    {
        public int CategoriaId { get; set; }
        public string? NombreCategoria { get; set; } = string.Empty;

        [JsonIgnore]
        public List<Producto> Productos { get; set; }

    }
}