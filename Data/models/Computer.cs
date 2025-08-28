using System;
using System.Collections.Generic;

namespace UnitOfWork.Data.models;

public partial class Computer
{
    public int ComputerId { get; set; }

    public string? Motherboard { get; set; }

    public int? Cpucores { get; set; }

    public bool? HasWifi { get; set; }

    public bool? HasLte { get; set; }

    public DateTime? ReleaseDate { get; set; }

    public decimal? Price { get; set; }

    public string? VideoCard { get; set; }
}
