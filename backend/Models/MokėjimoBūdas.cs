using System;
using System.Collections.Generic;

namespace RiedaLT.Api.Models;

public partial class MokėjimoBūdas
{
    public int IdMokėjimoBūdas { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Mokėjimas> Mokėjimas { get; set; } = new List<Mokėjimas>();
}
