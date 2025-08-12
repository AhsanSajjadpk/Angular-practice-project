using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace MODELS_DLL.Models;

public partial class CFG_tblFeatureDetail
{
    public long FeatureDetailID { get; set; }

    public long FeatureID { get; set; }

    public long ActivityID { get; set; }
    [NotMapped]
    public string ActivityName { get; set; }

    public virtual CFG_tblActivity Activity { get; set; } = null!;

    public virtual CFG_tblFeatureHead Feature { get; set; } = null!;
}
