using System;
using System.Collections.Generic;

namespace RiedaLT.Api.Models;

public partial class Rezervacija
{
    public DateTime Pradžia { get; set; }

    public DateTime Pabaiga { get; set; }

    public decimal BendraKaina { get; set; }

    public string RezervacijosNr { get; set; } = null!;

    public string PaėmimoVieta { get; set; } = null!;

    public string GrąžinimoVieta { get; set; } = null!;

    public int Būsena { get; set; }

    public int IdRezervacija { get; set; }

    public int FkKlientasidKlientas { get; set; }

    public int FkDarbuotojasidDarbuotojas { get; set; }

    public int FkAutomobilisidAutomobilis { get; set; }

    public virtual RezervacijosBūsena BūsenaNavigation { get; set; } = null!;

    public virtual Automobilis FkAutomobilisidAutomobilisNavigation { get; set; } = null!;

    public virtual Darbuotojas FkDarbuotojasidDarbuotojasNavigation { get; set; } = null!;

    public virtual Klientas FkKlientasidKlientasNavigation { get; set; } = null!;

    public virtual ICollection<Mokėjimas> Mokėjimas { get; set; } = new List<Mokėjimas>();

    public virtual ICollection<RezervacijosPaslauga> RezervacijosPaslauga { get; set; } = new List<RezervacijosPaslauga>();
}
