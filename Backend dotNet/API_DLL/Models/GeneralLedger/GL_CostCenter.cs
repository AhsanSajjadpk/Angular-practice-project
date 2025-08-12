using System;
using System.Collections.Generic;

namespace MODELS_DLL.Models;

public partial class GL_CostCenter
{
    public long CostCenterID { get; set; }

    public string CostCenterCode { get; set; } = null!;

    public string CostCenterName { get; set; } = null!;

    public long ParentCostCenterID { get; set; }

    public int CostCenterLevel { get; set; }

    public string CostCenterType { get; set; } = null!;

    public bool Active { get; set; }

    public long CompanyID { get; set; }

    public DateTime CreatedDate { get; set; }

    public long CreatedUserID { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public long ModifiedUserID { get; set; }
    public bool? IsDefault { get; set; }
}
public partial class GL_CCReport
{
    public string CostCenterCode { get; set; }
    public string CostCenterName { get; set; }
    public int CostCenterLevel { get; set; }
    public string CostCenterType { get; set; }
}
public class CostCenter
{
    //public long CostCenterID { get; set; }

    public string CostCenterCode { get; set; } = null!;

    public string CostCenterName { get; set; } = null!;

    public long ParentCostCenterID { get; set; }

    public int CostCenterLevel { get; set; }

    public string CostCenterType { get; set; } = null!;

    public bool Active { get; set; }

}
public class CostCenterFilter
{
    public string? CostCenterCode { get; set; } = null!;

    public string? CostCenterName { get; set; } = null!;
    public string? CostCenterType { get; set; } = null!;
    public bool? Active { get; set; }
    public bool? IsDefault { get; set; }
    public int? PageNumber { get; set; }
    public int? PageSize { get; set; }
    public bool? isCreateLog { get; set; }
}