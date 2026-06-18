using System.ComponentModel.DataAnnotations.Schema;

namespace InventoryApi.Models
{
    public class Producto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        [Column(TypeName = "decimal(18,2)")]
        public decimal Precio { get; set; }
        public int CantidadEnStock { get; set; }

        // --- NUEVOS CAMPOS PARA LA RELACIÓN ---

        // 1. La Llave Foránea física en la base de datos (Foreign Key)
        public int CategoriaId { get; set; }

        // 2. Propiedad de Navegación: Un producto pertenece a UNA categoría
        public Categoria Categoria { get; set; } = null!;

        //Relacion con Proveedor
        public int ProveedorId { get; set; }
        public Proveedor Proveedor { get; set; } = null!;
    }
}