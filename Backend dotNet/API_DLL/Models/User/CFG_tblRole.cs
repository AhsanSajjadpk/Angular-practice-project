using System;
using System.Collections.Generic;

namespace MODELS_DLL.Models;

public partial class CFG_tblRole
{
    public long RoleID { get; set; }

    public string RoleTilte { get; set; } = null!;

    public bool SystemDefault { get; set; }

    public bool Active { get; set; }

    public long CompanyID { get; set; }

    public DateTime? CreatedDate { get; set; }

    public long? CreatedUserID { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public long? ModifiedUserID { get; set; }
}
public class RoleFilter
{
    public string? RoleTilte { get; set; } = null!;
    public bool? Active { get; set; }
    public bool? SystemDefault { get; set; }
    public int? PageNumber { get; set; }
    public int? PageSize { get; set; }
    public bool? isCreateLog { get; set; }
}
