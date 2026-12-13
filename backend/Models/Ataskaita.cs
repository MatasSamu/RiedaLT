using System;
using System.Collections.Generic;

namespace RiedaLT.Api.Models;

public partial class Ataskaita
{
    public string Pavadinimas { get; set; } = null!;

    public DateTime Data { get; set; }

    public int Tipas { get; set; }

    public int IdAtaskaita { get; set; }

    public int FkDarbuotojasidDarbuotojas { get; set; }

    public DateTime? LaikotarpioPradžia { get; set; }

    public DateTime? LaikotarpioPabaiga { get; set; }

    public string? Turinys { get; set; }

    public virtual Darbuotojas FkDarbuotojasidDarbuotojasNavigation { get; set; } = null!;

    public virtual AtaskaitosTipas TipasNavigation { get; set; } = null!;
}
