using System;
using System.Collections.Generic;

namespace BSC_API.Server.Models;

public partial class ExistenciasPorProducto
{
    public int IdProducto { get; set; }

    public string? Producto { get; set; }

    public string Clave { get; set; } = null!;

    public int Cantidad { get; set; }
}
