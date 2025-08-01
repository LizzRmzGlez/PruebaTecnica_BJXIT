using System;
using System.Collections.Generic;

namespace BSC_API.Server.Models;

public partial class Rol
{
    public int IdRol { get; set; }

    public string? Descripcion { get; set; }

    public bool? Eliminado { get; set; }

    public virtual ICollection<Login> Logins { get; set; } = new List<Login>();
}
