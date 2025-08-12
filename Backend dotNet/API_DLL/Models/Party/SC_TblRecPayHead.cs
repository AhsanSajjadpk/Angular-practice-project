using System;
using System.Collections.Generic;
using Microsoft.VisualBasic;

namespace MODELS_DLL.Models;

public partial class SC_tblRecPayHead
{
    public long TranID { get; set; }

    public string TransactionID { get; set; }
    public long FeatureID { get; set; }
    public DateTime TransactionDate { get; set; }

    public long BranchID { get; set; }

    public long DivisionID { get; set; }
    public long DocumentTypeID { get; set; }
    

    public string Nature { get; set; } = null!;

    public long PartyID { get; set; }

    public string ReferenceNo { get; set; } = null!;

    public DateTime? ReferenceDate { get; set; }

    public long PaymentModeID { get; set; }

    public long BankID { get; set; }

    public string InstrumentNumber { get; set; } = null!;

    public DateTime? InstrumentDate { get; set; }

    public bool AdvancePayment { get; set; }

    public bool CrossCheque { get; set; }

    public string BankStatus { get; set; } = null!;

    public DateTime? BankDate { get; set; }

    public string Remarks { get; set; } = null!;

    public long CurrencyID { get; set; }

    public double ExchangeRate { get; set; }

    public double TotalAmount { get; set; }

    public double TotalBaseAmount { get; set; }

    public double TotalTaxAmount1 { get; set; }

    public double TotalTaxAmount2 { get; set; }
    public double TotalTaxAmount3 { get; set; }
    public double TotalTaxAmount4 { get; set; }
    public double TotalTaxAmount5 { get; set; }
    public double TotalOtherDeduction1 { get; set; }
    public double TotalOtherDeduction2 { get; set; }
    public double TotalOtherDeduction3 { get; set; }
    public double TotalNetAmount { get; set; }
    public long VoucherTranID { get; set; }

    public bool PostedTag { get; set; }

    public DateTime CreatedDate { get; set; }

    public long CreatedUserID { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public long ModifiedUserID { get; set; }

    public long CompanyID { get; set; }
    public string? VoucherNo { get; set; }
    public virtual ICollection<SC_tblRecPayDetail>? receiptPaymentDetails { get; set; } = new List<SC_tblRecPayDetail>();
    public virtual ICollection<SC_tblPartyAdjustment>? PartyAdjustmentDetails { get; set; } = new List<SC_tblPartyAdjustment>();
    public virtual ICollection<SC_tblPartyCheque>? PartyCheques { get; set; } = new List<SC_tblPartyCheque>();

}

public class GetInvoiceData
{
    public long RefId { get; set; }
    public string RefNo { get; set; }
    public string RefType { get; set; }
    public string DocumentType { get; set; }
    public DateTime TransactionDate { get;set; }
    public double Amount { get; set; }
    public double AdjustedAmount { get; set; }
    public double UnAdjustedAmount { get; set; }

}
public class ReceiptPaymentFilter
{
    public long FeatureId { get; set; }
    public string? TransactionID { get; set; }
    public int? PartyId { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string? Amount { get; set; }
    public bool? PostedTag { get; set; }
    public int? PageNumber { get; set; }
    public int? PageSize { get; set; }
    public bool? isCreateLog { get; set; }
}
public class DeleteRequest
{
    public long TranID { get; set; }
    public long FeatureId { get; set; }
}
public class DeletePamentMultipleRequest
{
    public List<long> Ids { get; set; }
    public long FeatureId { get; set; }
}
public class RecPayResult
{
    public List<SC_tblRecPayHead> RecPayList { get; set; }
    public int TotalCount { get; set; }
}
