using System;
using System.Collections.Generic;

namespace RiedaLT.Api.Models;

public partial class Automobilis
{
    public string Markė { get; set; } = null!;

    public int Metai { get; set; }

    public string Modelis { get; set; } = null!;

    public double Rida { get; set; }

    public string ValstybiniaiNumeriai { get; set; } = null!;

    public string VinKodas { get; set; } = null!;

    public decimal ParosKaina { get; set; }

    public int VietųSkaičius { get; set; }

    public double BagažinėsLitražas { get; set; }

    public double KuroSuvartojimas { get; set; }

    public int Būsena { get; set; }

    public int KuroTipas { get; set; }

    public int PavarųDėžė { get; set; }

    public int KėbuloTipas { get; set; }

    public int IdAutomobilis { get; set; }

    public string? NuotraukosFailoPavadinimas { get; set; }

    public virtual AutomobilioBūsena BūsenaNavigation { get; set; } = null!;

    public virtual KuroTipas KuroTipasNavigation { get; set; } = null!;

    public virtual KėbuloTipas KėbuloTipasNavigation { get; set; } = null!;

    public virtual PavarųDėžė PavarųDėžėNavigation { get; set; } = null!;

    public virtual ICollection<Rezervacija> Rezervacija { get; set; } = new List<Rezervacija>();

    public virtual ICollection<Darbuotojas> FkDarbuotojasidDarbuotojas { get; set; } = new List<Darbuotojas>();
}
