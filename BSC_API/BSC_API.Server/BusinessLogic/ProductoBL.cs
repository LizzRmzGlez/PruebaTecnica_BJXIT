using BSC_API.Server.Models;
using BSC_API.Server.DataAccess;

namespace BSC_API.Server.BusinessLogic
{
    public class ProductoBL
    {
        private readonly IProductoDA _Producto;

        public ProductoBL(IProductoDA repo)
        {
            _Producto = repo;
        }
        public async Task<List<Producto>> BuscarAll()
        {
            return await _Producto.BuscarAll();
        }

        public async Task<Producto> BuscarxId(int IdProducto)
        {
            return await _Producto.BuscarxId(IdProducto);
        }
        public async Task<Producto> ExisteProducto(int IdProducto)
        {
            return await _Producto.ExisteProducto(IdProducto);
        }
        public async Task<bool> Eliminar(int IdProducto)
        {
            return await _Producto.Eliminar(IdProducto);
        }
        public async Task<bool> Insertar(Producto Producto)
        {
            return await _Producto.Insertar(Producto);
        }

        public async Task<List<ExistenciasPorProducto>> Existencias()
        {
            return await _Producto.Existencias();
        }
    }
}
