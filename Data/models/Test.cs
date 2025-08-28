using System;
using System.Collections.Generic;

namespace UnitOfWork.Data.models;

public partial class Test
{
    public string Cod { get; set; } = null!;

    public string? Nombre { get; set; }

    public string? Estado1 { get; set; }

    public string? Solicitud { get; set; }

    public string? Estado2 { get; set; }

    public string? Año { get; set; }

    public int? TestId { get; set; }
}
