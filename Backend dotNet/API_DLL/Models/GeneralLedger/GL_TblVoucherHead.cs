using System;
using System.Collections.Generic;

namespace MODELS_DLL.Models;

public partial class GL_tblVoucherHead
{
    public long TranID { get; set; }

    public long BranchID { get; set; }

    public long DivisionID { get; set; }

    public long VoucherTypeID { get; set; }

    public string VoucherID { get; set; } = null!;

    public DateTime VoucherDate { get; set; }
    
    public string EntryType { get; set; } = null!;

    public string ApprovalStatus { get; set; } = null!;

    public long CurrencyID { get; set; }

    public double TotalDebit { get; set; }

    public double TotalCredit { get; set; }

    public double TotalBaseDebit { get; set; }

    public double TotalBaseCredit { get; set; }

    public string Remarks { get; set; } = null!;

    public string ReferenceNo { get; set; } = null!;

    public DateTime? ReferenceDate { get; set; }

    public DateTime CreatedDate { get; set; }

    public long CreatedUserID { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public long ModifiedUserID { get; set; }

    public string Source { get; set; } = null!;

    public long CompanyID { get; set; }

    public double? ExchangeRate { get; set; }
    public long WorkFlowID { get; set; }

    public virtual ICollection<GL_tblVoucherDetail> GL_tblVoucherDetails { get; set; } = new List<GL_tblVoucherDetail>();
}

public partial class LedgerReport
{
    public string VoucherID { get; set; }
    public DateTime VoucherDate { get; set; }
    public string VoucherTitle { get; set; }
    public string BranchName { get; set; }
    public string RefNo { get; set; }
    public string Narration { get; set; }
    public string CostCenterName { get; set; }
    public DateTime RefDate { get; set; }
    public double Debit { get; set; }
    public double Credit { get; set; }
    public double Bal { get; set; }
    public string AccountCode { get; set; }
    public string AccountName { get; set; }
}

public partial class AuditTrialReport
{
    public string VoucherID { get; set; }
    public string VoucherDate { get; set; }
    public string ChequeNo { get; set; }
    public string ChequeDate { get; set; }
    public string AccountCode { get; set; }
    public string AccountName { get; set; }
    public string Narration { get; set; }
    public double Debit { get; set; }
    public double Credit { get; set; }
    public string CostCenterCode { get; set; }
    public string CostCenterName { get; set; }
    public string ReferenceNo { get; set; }
    public string VoucherType { get; set; }
}

public partial class JVDocumentReport
{
    public string VoucherID { get; set; }
    public string VoucherName { get; set; }
    public string BranchName { get; set; }
    public string Remarks { get; set; }
    public DateTime VoucherDate { get; set; }
    public long TranDtlID { get; set; }
    public string Narration { get; set; }
    public string AccountCode { get; set; }
    public string AccountName { get; set; }
    public double Debit { get; set; }
    public double Credit { get; set; }
    public string VoucherTypeName { get; set; }
    public long VoucherTypeID { get; set; }
    public string ChequeNo { get; set; }
    public DateTime ChequeDate { get; set; }
    public string CostCenterCode { get; set; }
    public string CostCenterName { get; set; }
    public string ReferenceNo { get; set; }
    public string UserName { get; set; }
    public string ProjectName { get; set; }
}

public partial class PandLReport
{
    public string VoucherID { get; set; }
    public string VoucherDate { get; set; }
    public string FormattedVoucherDate { get; set; }
    public string ChequeNo { get; set; }
    public string ChequeDate { get; set; }
    public string FormattedChequeDate { get; set; }
    public string AccountCode { get; set; }
    public string AccountName { get; set; }
    public string Narration { get; set; }
    public double Debit { get; set; }
    public double Credit { get; set; }
    public string CostCenterCode { get; set; }
    public string CostCenterName { get; set; }
    public string ReferenceNo { get; set; }
    public string VoucherType { get; set; }
}

public partial class VoucherParamModel
{
    public string pVoucherID { get; set; }
    public List<long> pVoucherTypeID { get; set; }
    public int pCompanyID { get; set; }
}
public class VoucherHeadFilter
{
    public string? VoucherID { get; set; } = null!;
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public int? VoucherTypeID { get; set; }
    public double? TotalDebit { get; set; }
    public double? TotalCredit { get; set; } 
    public string? ApprovalStatus { get; set; } = null!;
    public string EntryType { get; set; }
    public int? PageNumber { get; set; }
    public int? PageSize { get; set; }
    public bool? isCreateLog { get; set; }
}
public class VoucherRequest
{
    public long TranID { get; set; }
}

public class VoucherDetailRequest
{
    public long TranDtlID { get; set; }
}