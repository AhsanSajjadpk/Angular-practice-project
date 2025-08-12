using System;
using System.Collections.Generic;

namespace MODELS_DLL.Models;

public partial class CFG_tblLevelLength
{
    public long TranID { get; set; }

    public long FeatureID { get; set; }

    public int LevelNo { get; set; }

    public int LevelLength { get; set; }

    public long CompanyID { get; set; }
}
public partial class pLevelModel
{
    public int pLevelNo { get; set; }
}