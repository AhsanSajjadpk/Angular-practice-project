using System;
using System.Collections.Generic;
using MODELS_DLL.Models;

namespace MODELS_DLL.Models;

public partial class CFG_tblClosing
{
    public long TranID { get; set; }
    public DateTime ClosingDate { get; set; }

    public string ClosingType { get; set; } 

    public int ClosingMonth { get; set; } 
    public int ClosingYear { get; set; }
    public long CompanyID { get; set; }

    public DateTime CreatedDate { get; set; }

    public long CreatedUserID { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public long ModifiedUserID { get; set; }
}
public class ClosingFilter
{
    public string? ClosingType { get; set; }

    public int? ClosingMonth { get; set; }
    public int? ClosingYear { get; set; }
    public int? PageNumber { get; set; }
    public int PageSize { get; set; }
    public bool? isCreateLog { get; set; }
}
public class YearClosingResult
{
    public List<CFG_tblYearClosing> YearClosing { get; set; }
    public int TotalCount { get; set; }
}