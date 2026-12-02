using System;
using System.Collections.Generic;

namespace RiedaLT.Api.Models;

public partial class RezervacijosPaslauga
{
    public int Kiekis { get; set; }

    public decimal Kaina { get; set; }

    public int IdRezervacijosPaslauga { get; set; }

    public int FkRezervacijaidRezervacija { get; set; }

    public int FkPaslaugaidPaslauga { get; set; }

    public virtual Paslauga FkPaslaugaidPaslaugaNavigation { get; set; } = null!;

    public virtual Rezervacija FkRezervacijaidRezervacijaNavigation { get; set; } = null!;
}
