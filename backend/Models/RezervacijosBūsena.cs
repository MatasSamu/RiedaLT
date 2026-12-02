using System;
using System.Collections.Generic;

namespace RiedaLT.Api.Models;

public partial class RezervacijosBūsena
{
    public int IdRezervacijosBūsena { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Rezervacija> Rezervacija { get; set; } = new List<Rezervacija>();
}
