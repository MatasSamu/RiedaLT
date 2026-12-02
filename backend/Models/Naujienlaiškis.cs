using System;
using System.Collections.Generic;

namespace RiedaLT.Api.Models;

public partial class Naujienlaiškis
{
    public string Tema { get; set; } = null!;

    public DateTime Data { get; set; }

    public string Pavadinimas { get; set; } = null!;

    public string Tekstas { get; set; } = null!;

    public int IdNaujienlaiškis { get; set; }

    public int FkDarbuotojasidDarbuotojas { get; set; }

    public virtual Darbuotojas FkDarbuotojasidDarbuotojasNavigation { get; set; } = null!;
}
