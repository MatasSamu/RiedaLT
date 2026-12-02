using System;
using System.Collections.Generic;

namespace RiedaLT.Api.Models;

public partial class DarbuotojųPareigos
{
    public int IdDarbuotojųPareigos { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Darbuotojas> Darbuotojas { get; set; } = new List<Darbuotojas>();
}
