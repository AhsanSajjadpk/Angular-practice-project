using System;
using System.Collections.Generic;

namespace MODELS_DLL.Models;

public partial class CFG_tblRoleRight
{
    public long TranID { get; set; }

    public long RoleID { get; set; }

    public long FeatureID { get; set; }

    public long ActivityID { get; set; }

    public bool? Allowed { get; set; }
}
public class RoleRightDetailDTO
{

    public long RoleID { get; set; }
    public string RoleName { get; set; }
    public long FeatureID { get; set; }
    public string FeatureName { get; set; }
    public long ActivityID { get; set; }
    public string ActivityName { get; set; }
    public bool Allowed { get; set; }
    public bool? isCreateLog { get; set; }
}
