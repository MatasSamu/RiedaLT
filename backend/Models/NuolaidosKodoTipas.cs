using System;
using System.Collections.Generic;

namespace RiedaLT.Api.Models;

public partial class NuolaidosKodoTipas
{
    public int IdNuolaidosKodoTipas { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<NuolaidosKodas> NuolaidosKodas { get; set; } = new List<NuolaidosKodas>();
}
