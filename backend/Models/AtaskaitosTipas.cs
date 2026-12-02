using System;
using System.Collections.Generic;

namespace RiedaLT.Api.Models;

public partial class AtaskaitosTipas
{
    public int IdAtaskaitosTipas { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Ataskaita> Ataskaita { get; set; } = new List<Ataskaita>();
}
