using System;
using System.Collections.Generic;

namespace MODELS_DLL.Models;

public partial class SC_TblPartyCategory
{
    public long PartyCategoryID { get; set; }

    public string PartyCategoryCode { get; set; } = null!;

    public string PartyCategoryName { get; set; } = null!;

    public bool Active { get; set; }

    public long CompanyID { get; set; }

    public DateTime CreatedDate { get; set; }

    public long CreatedUserID { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public long ModifiedUserID { get; set; }
}
public class PartyCategoryFilter
{
    public string? PartyCategoryName { get; set; } = null!;
    public string? PartyCategoryCode { get; set; } = null!;
    public bool? Active { get; set; }
    public int? PageNumber { get; set; }
    public int? PageSize { get; set; }
    public bool? isCreateLog { get; set; }
}
public class DeletePartyCategoryRequest
{
    public long PartyCategoryId { get; set; }
}