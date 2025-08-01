using BSC_API.Server.Models;

namespace BSC_API.Server.DataAccess
{
    public interface IPedidoDA
    {
        Task<bool> Insertar(Pedido Pedido);
        Task<List<VistaProductosPorPedido>> Listar();


    }
}
