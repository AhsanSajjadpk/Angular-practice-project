using System;
using System.Collections.Generic;

namespace MODELS_DLL.Models;

public partial class CFG_tblActivity
{
    public long ActivityID { get; set; }

    public string ActivityName { get; set; } = null!;

    public virtual ICollection<CFG_tblFeatureDetail> CFG_tblFeatureDetails { get; set; } = new List<CFG_tblFeatureDetail>();
}
