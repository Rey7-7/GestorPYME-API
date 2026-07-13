using InventoryApi.Data;
using InventoryApi.Models;
using Microsoft.EntityFrameworkCore;

namespace InventoryApi.Repotories
{
    public class ProveedorRepository : IProveedorRepository
    {
        private readonly InventarioContext _context;
        public ProveedorRepository(InventarioContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Proveedor>> GetProveedoresAsync()
        {
            return await _context.Proveedores.ToListAsync();
        }
        public async Task<Proveedor> GetByIdAsync(int id)
        {
            return await _context.Proveedores.FindAsync(id);
        }
        public async Task<Proveedor> AddAsync(Proveedor proveedor)
        {
            await _context.Proveedores.AddAsync(proveedor);
            await _context.SaveChangesAsync();
            return proveedor;
        }
        public async Task UpdateAsync(Proveedor proveedor)
        {
            _context.Proveedores.Update(proveedor);
            await _context.SaveChangesAsync();
        }
        public async Task DeleteAsync(int id)
        {
            var proveedor = await GetByIdAsync(id);
            if (proveedor != null)
            {
                _context.Proveedores.Remove(proveedor);
                await _context.SaveChangesAsync();
            }
        }
    }
    
}