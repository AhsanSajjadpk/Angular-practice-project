using System;
using System.Collections.Generic;

namespace MODELS_DLL.Models;

public partial class SC_tblPartyAdjustment

{
    public long PartyAdjustmentId { get; set; }
    public long TranID { get; set; }

    public long RefID { get; set; }
    public string RefType { get; set; }
    public long? DocumentTypeID { get; set; }
    public DateTime AdjustmentDate { get; set; }

    public double AdjustmentAmount { get; set; }

    public long VoucherTranID { get; set; }

    public bool PostedTag { get; set; }

    public long CompanyID { get; set; }
    public bool? IsManual { get; set; }

    public DateTime? CreatedDate { get; set; }

    public long CreatedUserID { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public long ModifiedUserID { get; set; }
    public string? TransactionID { get; set; }
    public string? VoucherID { get; set; }
    public string? Nature { get; set; }
    public long PartyID { get; set; }
}
