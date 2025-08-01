using BSC_API.Server.Models;

namespace BSC_API.Server.DataAccess
{
    public interface IProductoDA
    {
        Task<List<Producto>> BuscarAll();
        Task<Producto> BuscarxId(int IdProducto);
        Task<Producto> ExisteProducto(int IdProducto);
        Task<bool> Eliminar(int IdProducto);
        Task<bool> Insertar(Producto Producto);
        Task<bool> Actualizar(Producto Producto);
        Task<List<ExistenciasPorProducto>> Existencias();


    }
}
