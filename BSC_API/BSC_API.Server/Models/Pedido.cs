using System;
using System.Collections.Generic;

namespace BSC_API.Server.Models;

public partial class Pedido
{
    public int IdPedido { get; set; }

    public int Cantidad { get; set; }

    public bool? Eliminado { get; set; }

    public int? IdUsuarioMov { get; set; }

    public string? Cliente { get; set; }

    public int? IdProducto { get; set; }

    public DateTime? FechaPedido { get; set; }

    public virtual Producto? IdProductoNavigation { get; set; }

    public virtual Login? IdUsuarioMovNavigation { get; set; }
}
