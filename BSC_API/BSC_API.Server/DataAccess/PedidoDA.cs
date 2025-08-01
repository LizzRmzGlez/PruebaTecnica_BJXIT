using BSC_API.Server.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages;
using System.Collections.Generic;

namespace BSC_API.Server.DataAccess
{
    public class PedidoDA : IPedidoDA
    {
        private readonly BscContext _context;

        public PedidoDA(BscContext context)
        {
            _context = context;
        }
        public async Task<bool> Insertar(Pedido Pedido)
        {
            var parametros = new[]
             {
                    new SqlParameter("@IdProducto", Pedido.IdProducto),
                    new SqlParameter("@Cantidad", Pedido.Cantidad),
                    new SqlParameter("@IdUsuarioMov", Pedido.IdUsuarioMov),
                    new SqlParameter("@Cliente", Pedido.Cliente)
                };

            var resultado = await _context.Database.ExecuteSqlRawAsync(
                "EXEC dbo.Usp_Pedido_Ins @IdProducto, @Cantidad, @IdUsuarioMov, @Cliente",
                parametros
            );

            return resultado > 0;
        }

        public async Task<List<VistaProductosPorPedido>> Listar()
        {
            var result = await _context.VistaProductosPorPedidos
            .FromSqlRaw("SELECT * FROM Vista_ProductosPorPedido")
            .Select(p => (VistaProductosPorPedido)p)
            .ToListAsync();

            return result;
        }     
    }
}
