using System;
using System.Collections.Generic;

namespace MODELS_DLL.Models;

public partial class CFG_tblFiscalYear
{
    public long FiscalID { get; set; }

    public string FiscalYear { get; set; } = null!;

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public bool IsFinancialYear { get; set; }

    public bool IsLeaveYear { get; set; }

    public bool IsPayrollYear { get; set; }

    public bool IsCurrentYear { get; set; }

    public DateTime? CreatedDate { get; set; }

    public long CreatedUserID { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public long ModifiedUserID { get; set; }

    public long CompanyID { get; set; }
}
public class DeleteFiscalYearRequest
{
    public long fiscalId { get; set; }
}
public class FiscalYearFilter
{
    public string? FiscalYear { get; set; } = null!;

    public DateTime? StartDate { get; set; }

    public DateTime? EndDate { get; set; }

    public bool? IsFinancialYear { get; set; }

    public bool? IsLeaveYear { get; set; }

    public bool? IsPayrollYear { get; set; }

    public bool? IsCurrentYear { get; set; }

    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public bool? isCreateLog { get; set; }
}