using System;
using System.Collections.Generic;

namespace RiedaLT.Api.Models;

public partial class NuolaidosKodas
{
    public string Kodas { get; set; } = null!;

    public DateTime GaliojimoPradžia { get; set; }

    public DateTime GaliojimoPabaiga { get; set; }

    public bool Aktyvus { get; set; }

    public int Tipas { get; set; }

    public int IdNuolaidosKodas { get; set; }

    public int FkDarbuotojasidDarbuotojas { get; set; }

    public decimal? NuolaidosDydis { get; set; }

    public int? MaksimalusPanaudojimųSkaičius { get; set; }

    public virtual Darbuotojas FkDarbuotojasidDarbuotojasNavigation { get; set; } = null!;

    public virtual ICollection<Mokėjimas> Mokėjimas { get; set; } = new List<Mokėjimas>();

    public virtual NuolaidosKodoTipas TipasNavigation { get; set; } = null!;
}
