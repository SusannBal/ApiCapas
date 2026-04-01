using Api_Capas.Data;
using Api_Capas.Models;
using System;

namespace Api_Capas.Services
{
    public class PedidoService
    {
        private readonly BdContext _context;

        public PedidoService(BdContext context)
        {
            _context = context;
        }
        public async Task CrearPedido(Pedido pedido)
        {
            foreach (var item in pedido.Detalles)
            {
                var producto = await _context.Productos.FindAsync(item.ProductoId);

                if (producto == null)
                    throw new Exception("Producto no existe");

                if (producto.Stock < item.Cantidad)
                    throw new Exception("Stock insuficiente");

                producto.Stock -= item.Cantidad;
                item.Subtotal = item.Cantidad * producto.precio;
            }
            pedido.Total = pedido.Detalles.Sum(d => d.Subtotal);
            _context.Pedidos.Add(pedido);
            await _context.SaveChangesAsync();
        }

    }
}
