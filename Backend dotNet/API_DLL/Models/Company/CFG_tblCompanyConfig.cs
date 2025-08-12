using System;
using System.Collections.Generic;

namespace MODELS_DLL.Models;

public partial class CFG_tblCompanyConfig
{
    public long ConfigID { get; set; }

    public string ConfigName { get; set; } = null!;

    public string ConfigValue { get; set; } 

    public bool ShowtoUser { get; set; }

    public string Module { get; set; } = null!;

    public string Description { get; set; } = null!;

    public string PossibleValues { get; set; } = null!;

    public long CompanyID { get; set; }
    public string Type { get; set; }
}
