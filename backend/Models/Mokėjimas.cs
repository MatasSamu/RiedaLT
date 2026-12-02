using System;
using System.Collections.Generic;

namespace RiedaLT.Api.Models;

public partial class Mokėjimas
{
    public int MokėjimoNr { get; set; }

    public decimal Suma { get; set; }

    public DateTime Data { get; set; }

    public int MokėjimoBūdas { get; set; }

    public int IdMokėjimas { get; set; }

    public int FkRezervacijaidRezervacija { get; set; }

    public int? FkNuolaidosKodasidNuolaidosKodas { get; set; }

    public virtual NuolaidosKodas? FkNuolaidosKodasidNuolaidosKodasNavigation { get; set; }

    public virtual Rezervacija FkRezervacijaidRezervacijaNavigation { get; set; } = null!;

    public virtual MokėjimoBūdas MokėjimoBūdasNavigation { get; set; } = null!;
}
