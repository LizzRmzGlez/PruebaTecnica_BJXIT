using System;
using System.Collections.Generic;

namespace BSC_API.Server.Models;

public partial class Login
{
    public int IdLogin { get; set; }

    public string Nombre { get; set; } = "";

    public string Correo { get; set; } = "";

    public string? Contrasena { get; set; }

    public int? IdRol { get; set; }

    public bool? Eliminado { get; set; }

    public bool? Bloqueado { get; set; }

    public virtual Rol? IdRolNavigation { get; set; }

    public virtual ICollection<Pedido> Pedidos { get; set; } = new List<Pedido>();
}
