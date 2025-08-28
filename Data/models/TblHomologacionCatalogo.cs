using System;
using System.Collections.Generic;

namespace UnitOfWork.Data.models;

public partial class TblHomologacionCatalogo
{
    public string StrCodigoCbs { get; set; } = null!;

    public string StrCodigoOg { get; set; } = null!;

    public bool YnActivo { get; set; }

    public string? StrLoginCreacion { get; set; }

    public DateTime? DtFechaCreacion { get; set; }

    public string? StrLoginModificacion { get; set; }

    public DateTime? DtFechaModificacion { get; set; }

    public int? IntAnio { get; set; }

    public int? IntVersionCbs { get; set; }

    public int? IntVersionCog { get; set; }
}
