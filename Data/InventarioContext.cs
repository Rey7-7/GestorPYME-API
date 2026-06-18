using InventoryApi.Models;
using Microsoft.EntityFrameworkCore;

namespace InventoryApi.Data
{
    // 1. Heredamos de DbContext (la clase base de Entity Framework)
    public class InventarioContext : DbContext
    {
        // 2. El constructor recibe las opciones de conexión (las configuraremos más adelante)
        public InventarioContext(DbContextOptions<InventarioContext> options) : base(options)
        {
        }

        // 3. DbSet es la representación de tu Tabla en la base de datos
        // Le decimos: "Toma el modelo Producto y crea una tabla llamada Productos"
        public DbSet<Producto> Productos { get; set; }
        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Proveedor> Proveedores { get; set; }
    }
}