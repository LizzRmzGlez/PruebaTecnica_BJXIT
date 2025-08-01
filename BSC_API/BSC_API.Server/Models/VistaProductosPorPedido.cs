using System;
using System.Collections.Generic;

namespace BSC_API.Server.Models;

public partial class VistaProductosPorPedido
{
    public int NoPedido { get; set; }

    public string Usuario { get; set; } = null!;

    public string? Cliente { get; set; }

    public string? Producto { get; set; }

    public string Clave { get; set; } = null!;

    public int Cantidad { get; set; }

    public DateTime? Fecha { get; set; }
}
