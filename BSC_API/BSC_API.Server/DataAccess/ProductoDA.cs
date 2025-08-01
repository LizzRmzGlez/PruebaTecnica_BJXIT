using BSC_API.Server.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace BSC_API.Server.DataAccess
{
    public class ProductoDA : IProductoDA
    {
        private readonly BscContext _context;

        public ProductoDA(BscContext context)
        {
            _context = context;
        }
        public async Task<List<Producto>> BuscarAll()
        {
            var productos= await _context.Productos
            .FromSqlRaw($"EXECUTE dbo.Usp_Producto_ObtAll")
            .ToListAsync();

            return productos;
        }
        public async Task<Producto> BuscarxId(int IdProducto)
        {
            return _context.Productos
            .FromSqlRaw($"EXECUTE dbo.Usp_Producto_Obt @IdProducto = {IdProducto}")
            .AsEnumerable().First();
        }
        public async Task<Producto> ExisteProducto(int IdProducto)
        {
            return _context.Productos
            .FromSqlRaw($"EXECUTE dbo.Usp_Producto_Exi @IdProducto = {IdProducto}")
            .AsEnumerable().First();
        }
        public async Task<bool> Insertar(Producto Producto)
        {
            var parametros = new[]
             {
                    new SqlParameter("@Nombre", Producto.Nombre),
                    new SqlParameter("@Clave", Producto.Clave),
                    new SqlParameter("@Cantidad", Producto.Cantidad)
                };

            var resultado = await _context.Database.ExecuteSqlRawAsync(
                "EXEC dbo.Usp_Producto_Ins @Nombre, @Clave, @Cantidad",
                parametros
            );

            return resultado > 0;
        }

        public async Task<bool> Actualizar(Producto Producto)
        {
            var parametros = new[]
             {
                    new SqlParameter("@IdProducto", Producto.IdProducto),
                    new SqlParameter("@Nombre", Producto.Nombre),
                    new SqlParameter("@Clave", Producto.Clave),
                    new SqlParameter("@Cantidad", Producto.Cantidad)
                };

            var resultado = await _context.Database.ExecuteSqlRawAsync(
                "EXEC dbo.Usp_Producto_Act @IdProducto, @Nombre, @Clave, @Cantidad",
                parametros
            );

            return resultado > 0;
        }


        public async Task<bool> Eliminar(int IdProducto)
        {
            var parametros = new[]
                 {
                    new SqlParameter("@IdProducto", IdProducto)
                };
            var existe = await _context.Productos.AnyAsync(x => x.IdProducto == IdProducto);

            if (!existe)
                return false;

            var resultado = await _context.Database.ExecuteSqlRawAsync(
                "EXEC dbo.Usp_Producto_Eli @IdProducto",
                parametros
            );

            return resultado > 0;
        }

        public async Task<List<ExistenciasPorProducto>> Existencias()
        {
            return _context.ExistenciasPorProductos
            .FromSqlRaw($"SELECT * FROM ExistenciasPorProducto")
            .ToList();
        }
    }
}
