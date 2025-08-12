using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MODELS_DLL.Models;

public partial class SC_tblItemGroup
{
    public long GroupID { get; set; }

    public string GroupCode { get; set; } = null!;

    public string GroupName { get; set; } = null!;

    public bool Active { get; set; }

    public long CompanyID { get; set; }
}

public partial class SC_tblItemGroupFilter
{
    public string? GroupCode { get; set; } = null!;

    public string? GroupName { get; set; } = null!;

    public bool? Active { get; set; }
    public int? CompanyID { get; set; }


    public int? PageNumber { get; set; }

    public int? PageSize { get; set; }

    public bool? isCreateLog { get; set; }
}
public partial class ItemGroupListResult
{
    public List<SC_tblItemGroup> ItemGroups { get; set; }

    public int TotalCount { get; set; }
}
public class DeleteItemGroupRequest
{
    public long GroupID { get; set; }
}
