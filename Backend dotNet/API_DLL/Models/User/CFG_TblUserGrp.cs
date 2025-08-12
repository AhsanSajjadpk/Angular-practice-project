using System;
using System.Collections.Generic;

namespace MODELS_DLL.Models;

public partial class CFG_tblUserGrp
{
    public long UserGroupID { get; set; }

    public string UserGroupName { get; set; } = null!;

    public bool Active { get; set; }

    public long CompanyID { get; set; }

    public DateTime CreatedDate { get; set; }

    public long CreatedUserID { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public long ModifiedUserID { get; set; }
}
