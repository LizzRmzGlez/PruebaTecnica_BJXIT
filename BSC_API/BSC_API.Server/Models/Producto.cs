using System;
using System.Collections.Generic;

namespace BSC_API.Server.Models;

public partial class Producto
{
    public int IdProducto { get; set; }

    public string? Nombre { get; set; }

    public string Clave { get; set; } = null!;

    public int Cantidad { get; set; }

    public bool? Eliminado { get; set; }

    public virtual ICollection<Pedido> Pedidos { get; set; } = new List<Pedido>();
}
