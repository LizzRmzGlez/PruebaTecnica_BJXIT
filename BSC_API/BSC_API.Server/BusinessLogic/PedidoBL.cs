using BSC_API.Server.Models;
using BSC_API.Server.DataAccess;

namespace BSC_API.Server.BusinessLogic
{
    public class PedidoBL
    {
        private readonly IPedidoDA _Pedido;

        public PedidoBL(IPedidoDA repo)
        {
            _Pedido = repo;
        }

        public async Task<bool> Insertar(Pedido Pedido)
        {
            return await _Pedido.Insertar(Pedido);
        }

        public async Task<List<VistaProductosPorPedido>> Listar()
        {
            return await _Pedido.Listar();
        }
    }
}
