using System;
using System.Collections.Generic;

namespace MODELS_DLL.Models;

public partial class GEN_tblTaxDetail
{
    public long TaxID { get; set; }

    public long TaxDetailID { get; set; }

    public string Description { get; set; } = null!;

    public long COAID { get; set; }

    public double TaxRate { get; set; }

    public string CalculationType { get; set; } = null!;

    public string ApplyOn { get; set; } = null!;

    public int SortIndex { get; set; }

    public long CompanyID { get; set; }
}
