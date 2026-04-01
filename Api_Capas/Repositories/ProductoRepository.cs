using Api_Capas.Data;
using Api_Capas.Models;
using Api_Capas.Models.DTOs;
using Microsoft.EntityFrameworkCore;
using System;

namespace Api_Capas.Repositories
{
    public interface IProductoRepository
    {
        Task<List<Producto>> GetAllAsync();
        Task<Producto?> GetByIdAsync(int id);
        Task<bool> ExisteCodigoAsync(string codigo, int? excludeId = null);
        Task AddAsync(Producto producto);
        Task SaveChangesAsync();
        Task AddAsync(ProductoCreateDto dto);
    }

    public class ProductoRepository : IProductoRepository
    {
        private readonly BdContext _context;

        public ProductoRepository(BdContext context) => _context = context;

        public Task<List<Producto>> GetAllAsync() =>
            _context.Productos.Include(p => p.categoria).ToListAsync();

        public Task<Producto?> GetByIdAsync(int id) =>
            _context.Productos.Include(p => p.categoria)
                              .FirstOrDefaultAsync(p => p.Id == id);

        public Task<bool> ExisteCodigoAsync(string codigo, int? excludeId = null) =>
            _context.Productos.AnyAsync(p => p.codigo == codigo && p.Id != excludeId);

        public async Task AddAsync(Producto producto) =>
            await _context.Productos.AddAsync(producto);

        public Task SaveChangesAsync() => _context.SaveChangesAsync();

        public Task AddAsync(ProductoCreateDto dto)
        {
            throw new NotImplementedException();
        }
    }
}

