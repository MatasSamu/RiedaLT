using System;
using System.Collections.Generic;

namespace RiedaLT.Api.Models;

public partial class Klientas
{
    public string Pavardė { get; set; } = null!;

    public string Vardas { get; set; } = null!;

    public string ElPaštas { get; set; } = null!;

    public string Telefonas { get; set; } = null!;

    public DateTime GimimoData { get; set; }

    public int IdKlientas { get; set; }

    public string? SlaptažodžioMaiša { get; set; }

    public virtual ICollection<Atsiliepimas> Atsiliepimas { get; set; } = new List<Atsiliepimas>();

    public virtual ICollection<Rezervacija> Rezervacija { get; set; } = new List<Rezervacija>();
}
