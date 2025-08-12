using System;
using System.Collections.Generic;

namespace MODELS_DLL.Models;

public partial class GL_tblVoucherDetail
{
    public long TranID { get; set; }

    public long TranDtlID { get; set; }

    public long BranchID { get; set; }

    public long AccountID { get; set; }

    public long CostCenterID { get; set; }

    public long ProjectID { get; set; }
    public long? BeneficiaryID { get; set; }
    public double Debit { get; set; }

    public double Credit { get; set; }

    public double BaseDebitAmount { get; set; }

    public double BaseCreditAmount { get; set; }

    public string ChequeNo { get; set; } = null!;

    public DateTime? ChequeDate { get; set; }

    public string BankStatus { get; set; } = null!;

    public string Narration { get; set; } = null!;

    public bool? HeaderRow { get; set; }

    public int SortIndex { get; set; }

    public long CompanyID { get; set; }
}
