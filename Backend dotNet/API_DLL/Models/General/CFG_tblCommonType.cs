using System;
using System.Collections.Generic;

namespace MODELS_DLL.Models;

public partial class CFG_tblCommonType
{
    public long CommonTypeID { get; set; }

    public string CommonType { get; set; } = null!;

    public string FllType { get; set; } = null!;

    public int SortIndex { get; set; }
}
