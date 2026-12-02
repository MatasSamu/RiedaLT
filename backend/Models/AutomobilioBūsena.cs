using System;
using System.Collections.Generic;

namespace RiedaLT.Api.Models;

public partial class AutomobilioBūsena
{
    public int IdAutomobilioBūsena { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Automobilis> Automobilis { get; set; } = new List<Automobilis>();
}
