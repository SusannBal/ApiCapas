using Api_Capas.Data;
using Api_Capas.Models;
using Api_Capas.Models.DTOs;
using Api_Capas.Repositories;
using Microsoft.EntityFrameworkCore;
using System;

namespace Api_Capas.Services
{
    public class ProductoService : IProductoRepository
    {
        private readonly IProductoRepository _repo;
        public ProductoService(IProductoRepository repo) => _repo = repo;

        public async Task<List<ProductoCreateDto>> GetAllAsync()
        {
            var productos = await _repo.GetAllAsync();
            return productos.Select(MapToResponse).ToList();
        }

        public async Task<ProductoCreateDto> GetByIdAsync(int id)
        {
            var producto = await _repo.GetByIdAsync(id)
                ?? throw new KeyNotFoundException($"Producto {id} no encontrado");
            return MapToResponse(producto);
        }

        public async Task<ProductoCreateDto> CreateAsync(ProductoCreateDto dto)
        {
            var producto = new Producto
            {
                codigo = dto.Codigo,
                descripcion = dto.Descripcion,
                precio = (int)dto.Precio,
                Stock = dto.Stock,
                IdCategoria = dto.IdCategoria
            };

            await _repo.AddAsync(producto);
            return MapToResponse(producto);
        }

        Task<List<Producto>> IProductoRepository.GetAllAsync()
        {
            throw new NotImplementedException();
        }

        Task<Producto?> IProductoRepository.GetByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<bool> ExisteCodigoAsync(string codigo, int? excludeId = null)
        {
            throw new NotImplementedException();
        }

        public Task AddAsync(Producto producto)
        {
            throw new NotImplementedException();
        }

        public Task SaveChangesAsync()
        {
            throw new NotImplementedException();
        }

        private static ProductoCreateDto MapToResponse(Producto p) => new()
        {

            Codigo = p.codigo,
            Descripcion = p.descripcion,
            Precio = p.precio,
            Stock = p.Stock,
            IdCategoria = p.IdCategoria,
        };

        public Task AddAsync(ProductoCreateDto dto)
        {
            throw new NotImplementedException();
        }
    }
}
