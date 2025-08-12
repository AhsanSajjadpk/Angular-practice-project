using System;
using System.Collections.Generic;

namespace MODELS_DLL.Models;

public partial class CFG_tblCompanyFeature
{
    public long FeatureID { get; set; }

    public long CompanyID { get; set; }

    public virtual CFG_tblCompany Company { get; set; } = null!;

    public virtual CFG_tblFeatureHead Feature { get; set; } = null!;
}
