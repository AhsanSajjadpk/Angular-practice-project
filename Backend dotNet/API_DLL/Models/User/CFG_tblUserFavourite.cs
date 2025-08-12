using System;
using System.Collections.Generic;

namespace MODELS_DLL.Models;

public partial class CFG_tblUserFavourite
{
    public long UserID { get; set; }

    public long FeatureID { get; set; }

    public int SortIndex { get; set; }
}
