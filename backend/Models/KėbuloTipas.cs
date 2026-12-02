using System;
using System.Collections.Generic;

namespace RiedaLT.Api.Models;

public partial class KėbuloTipas
{
    public int IdKėbuloTipas { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Automobilis> Automobilis { get; set; } = new List<Automobilis>();
}
