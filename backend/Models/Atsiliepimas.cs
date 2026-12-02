using System;
using System.Collections.Generic;

namespace RiedaLT.Api.Models;

public partial class Atsiliepimas
{
    public string Tekstas { get; set; } = null!;

    public double Įvertinimas { get; set; }

    public DateTime Data { get; set; }

    public int IdAtsiliepimas { get; set; }

    public int FkKlientasidKlientas { get; set; }

    public virtual Klientas FkKlientasidKlientasNavigation { get; set; } = null!;
}
