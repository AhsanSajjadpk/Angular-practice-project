using System;
using System.Collections.Generic;

namespace MODELS_DLL.Models;

public partial class GEN_tblBank
{
    public long BankID { get; set; }

    public string BankCode { get; set; } = null!;

    public string BankName { get; set; } = null!;

    public string AccountNo { get; set; } = null!;

    public string BranchCode { get; set; } = null!;

    public string BranchName { get; set; } = null!;

    public string SwiftCode { get; set; } = null!;

    public string IBAN { get; set; } = null!;

    public string BranchAddress { get; set; } = null!;

    public long AccountID { get; set; }

    public long? CostCenterID { get; set; }

    public bool IsCompanyBank { get; set; }

    public bool Active { get; set; }

    public long BranchID { get; set; }

    public long CompanyID { get; set; }

    public DateTime CreatedDate { get; set; }

    public long CreatedUserID { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public long ModifiedUserID { get; set; }
}
public class DeleteBankRequest
{
    public long bankId { get; set; }
}


public class BankReconciliationDTO
{
    public string BankStatus { get; set; }
    public string VoucherNo { get; set; }
    public DateOnly VoucherDate { get; set; }
    public float Debit { get; set; }
    public float Credit { get; set; }
    public string Remarks { get; set; }
    public string AccountName { get; set; }
    public long AccountId { get; set; }
    public long TranId { get; set; }
    public long TranDtlId { get; set; }
}
public class BankReconciliationResponse
{
    public long TranDtlID { get; set; }
    public long TranID { get; set; }
    public DateTime BankDate { get; set; }
    public string BankStatus { get; set; }
}

public class BankFilter
{
    public string BankCode { get; set; } = null!;
    public string BankName { get; set; } = null!;
    public string AccountNo{ get; set; } = null!;
    public string SwiftCode { get; set; } = null!;
    public string BranchCode { get; set; } = null!;
    public string BranchName { get; set; } = null!;
    public bool?  Active { get; set; }
    public int? PageNumber { get; set; }
    public int? PageSize { get; set; }
    public bool? isCreateLog { get; set; }
}
public class BankReconciliationFilter
{
    public string BankStatus { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public long AccountID { get; set; }
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public bool? isCreateLog { get; set; }
}

public class BankResult
{
    public List<GEN_tblBank> Banks { get; set; }
    public int TotalCount { get; set; }
}