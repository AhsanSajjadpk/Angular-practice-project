using System;
using System.Collections.Generic;

namespace MODELS_DLL.Models;

public partial class GL_ChartOfAccount
{
    public long AccountID { get; set; }

    public string AccountCode { get; set; } = null!;

    public string AccountName { get; set; } = null!;

    public long ParentAccountID { get; set; }

    public int AccountLevel { get; set; }

    public long AccountCategoryID { get; set; }

    public bool Active { get; set; }

    public string AccountType { get; set; } = null!;

    public string AccountNature { get; set; } = null!;

    public bool AllowNegative { get; set; }

    public string Notes { get; set; } = null!;

    public bool Closable { get; set; }

    public string OldCode { get; set; } = null!;

    public long DefaultCostCenterID { get; set; }

    public long DefaultCurrencyID { get; set; }

    public bool ControlAccount { get; set; }

    public DateTime CreatedDate { get; set; }

    public long CreatedUserID { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public long ModifiedUserID { get; set; }

    public long CompanyID { get; set; }
}
public partial class GL_COAReport
{
    public string AccountCode { get; set; } = "";
    public string AccountName { get; set; } = "";
    public int AccountLevel { get; set; }
    public string AccountType { get; set; } = "";
    public string AccountCategoryName { get; set; } = "";
}

public class ChartOfAccountDTO
{
    // DTO for Excel import (only import-relevant fields)

    public long AccountId { get; set; }
    public long ParentAccountId { get; set; }
    public string AccountName { get; set; }
    public string AccountType { get; set; }
    public string ParentAccount { get; set; }
    public string AccountCategory { get; set; }
    public string AccountNature { get; set; }
    public bool Closable { get; set; }
    public int Level { get; set; }
    public bool AllowNegative { get; set; }
    public string Notes { get; set; }
    public long DefaultCostCenterID { get; set; }
    public string DefaultCurrency { get; set; }
    public bool ControlAccount { get; set; }
    public string OldCode { get; set; }
    public bool Active { get; set; }
}
public class ChartOfAccount
{
    public string AccountType { get; set; }
    public string AccountName { get; set; }
    public string ParentAccount { get; set; }
    public string AccountCategory { get; set; }
    public string AccountNature { get; set; }
    public bool Closable { get; set; }
    public int Level { get; set; }
    public string AllowNegative { get; set; }

    public string Notes { get; set; }
    public long DefaultCostCenterID { get; set; }

    public string DefaultCurrency { get; set; }
    public string ControlAccount { get; set; }
    public string OldCode { get; set; }
    public string Active { get; set; }

}
public class ChartOfAccountFilter
{
    public string? AccountCode { get; set; } = null!;
    public string? AccountName { get; set; }
    public int?   AccountCategoryID { get; set; } 

    public string? AccountType { get; set; } = "";
    public string? AccountNature { get; set; } = null!;
    public bool? Active { get; set; }

    public bool? AllowNegative { get; set; }
    public bool? Closable { get; set; }

    public int? PageNumber { get; set; }
    public int? PageSize { get; set; }
    public bool? isCreateLog { get; set; }
}