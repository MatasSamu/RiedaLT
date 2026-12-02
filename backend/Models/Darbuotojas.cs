using System;
using System.Collections.Generic;

namespace RiedaLT.Api.Models;

public partial class Darbuotojas
{
    public string Vardas { get; set; } = null!;

    public string Pavardė { get; set; } = null!;

    public int TabelioNr { get; set; }

    public double DarboStažas { get; set; }

    public string Elpaštas { get; set; } = null!;

    public string Telefonas { get; set; } = null!;

    public int Pareigos { get; set; }

    public int IdDarbuotojas { get; set; }

    public string? SlaptažodžioMaiša { get; set; }

    public virtual ICollection<Ataskaita> Ataskaita { get; set; } = new List<Ataskaita>();

    public virtual ICollection<Naujienlaiškis> Naujienlaiškis { get; set; } = new List<Naujienlaiškis>();

    public virtual ICollection<NuolaidosKodas> NuolaidosKodas { get; set; } = new List<NuolaidosKodas>();

    public virtual DarbuotojųPareigos PareigosNavigation { get; set; } = null!;

    public virtual ICollection<Rezervacija> Rezervacija { get; set; } = new List<Rezervacija>();

    public virtual ICollection<Automobilis> FkAutomobilisidAutomobilis { get; set; } = new List<Automobilis>();
}
