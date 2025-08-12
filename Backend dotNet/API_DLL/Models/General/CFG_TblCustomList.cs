using System;
using System.Collections.Generic;

namespace MODELS_DLL.Models;

public partial class CFG_tblCustomList
{
    public long CustomListID { get; set; }

    public string CustomListName { get; set; } = null!;

    public string CustomListValue { get; set; } = null!;

    public string FillType { get; set; } = null!;

    public int SortIndex { get; set; }
}
