using System;
using System.Collections.Generic;

namespace RiedaLT.Api.Models;

public partial class Paslauga
{
    public string Pavadinimas { get; set; } = null!;

    public decimal Kaina { get; set; }

    public int IdPaslauga { get; set; }

    public virtual ICollection<RezervacijosPaslauga> RezervacijosPaslauga { get; set; } = new List<RezervacijosPaslauga>();
}
