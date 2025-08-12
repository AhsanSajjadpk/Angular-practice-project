using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using static Org.BouncyCastle.Asn1.Cmp.Challenge;

namespace MODELS_DLL.Models;

public partial class SC_tblParty
{
    public long PartyID { get; set; }

    public string PartyCode { get; set; } = null!;

    public string PartyType { get; set; } = null!;

    public string PartyName { get; set; } = null!;

    public long PartyCategoryID { get; set; }

    public string Telephone { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Address { get; set; } = null!;

    public string BillingAddress { get; set; } = null!;

    public string PartyStatus { get; set; } = null!;

    public long PaymentTermID { get; set; }

    public long PaymentModeID { get; set; }

    public string BankAccountCode { get; set; } = null!;

    public string BranchCode { get; set; } = null!;

    public string BranchName { get; set; } = null!;

    public bool IsRegistered { get; set; }

    public string STRN { get; set; } = null!;

    public bool Filer { get; set; }

    public string NIC { get; set; } = null!;

    public string NTN { get; set; } = null!;

    public long TaxID { get; set; }

    public double RegAdvTaxRate { get; set; }

    public double UnRegAdvTaxRate { get; set; }

    public long ReceivableAccountID { get; set; }

    public long AdvReceivableAccountID { get; set; }

    public long PayableAccountID { get; set; }

    public long AdvPayableAccountID { get; set; }

    public long RegAdvTaxAccountID { get; set; }

    public long UnRegAdvTaxAccountID { get; set; }

    public string OldCode { get; set; } = null!;

    public bool Active { get; set; }

    public long CompanyID { get; set; }

    public long CommissionAgentID { get; set; }
    public long PartyContactID { get; set; }
    public string NativeTag { get; set; }
    public DateTime CreatedDate { get; set; }

    public long CreatedUserID { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public long? ModifiedUserID { get; set; }
}

public class PartyDTO
{
    public string PartyCode { get; set; }
    [Required]
    public string PartyType { get; set; }
    [Required]
    public string PartyName { get; set; }

    public long PartyCategoryID { get; set; }
    [Required]
    public string PartyCategory { get; set; }

    public string Telephone { get; set; }

    public string Email { get; set; }

    public string Address { get; set; }

    public string BillingAddress { get; set; }
    [Required]
    public string PartyStatus { get; set; }

    public long PaymentTermID { get; set; }
    [Required]
    public string PaymentTerm { get; set; }

    public long PaymentModeID { get; set; }
    [Required]
    public string PaymentMode { get; set; }

    public string BankAccountCode { get; set; }

    public string BranchCode { get; set; }

    public string BranchName { get; set; }

    public bool IsRegistered { get; set; }

    public string STRN { get; set; }

    public bool Filer { get; set; }

    public string NIC { get; set; }

    public string NTN { get; set; }
    public long TaxID { get; set; }
    public string Tax { get; set; }

    public double RegAdvTaxRate { get; set; }

    public double UnRegAdvTaxRate { get; set; }

    public long ReceivableAccountID { get; set; }
    public string ReceivableAccount { get; set; }

    public long AdvReceivableAccountID { get; set; }
    public string AdvReceivableAccount { get; set; }

    public long PayableAccountID { get; set; }
    public string PayableAccount { get; set; }

    public long AdvPayableAccountID { get; set; }
    public string AdvPayableAccount { get; set; }

    public long RegAdvTaxAccountID { get; set; }

    public long UnRegAdvTaxAccountID { get; set; }

    public string OldCode { get; set; } = null!;

    public bool Active { get; set; }
}

public class PartyDownloadDTO
{
    public string PartyName { get; set; }

    public string PartyType { get; set; }


    public string PartyCategory { get; set; }

    public string Telephone { get; set; }

    public string Email { get; set; }

    public string Address { get; set; }

    public string BillingAddress { get; set; }

    public string PartyStatus { get; set; }


    public string PaymentTerm { get; set; }


    public string PaymentMode { get; set; }

    public string BankAccountCode { get; set; }

    public string BranchCode { get; set; }

    public string BranchName { get; set; }

    public bool IsRegistered { get; set; }

    public string STRN { get; set; }

    public bool Filer { get; set; }

    public string NIC { get; set; }

    public string NTN { get; set; }
    public long TaxID { get; set; }
    public string Tax { get; set; }

    public double RegAdvTaxRate { get; set; }

    public double UnRegAdvTaxRate { get; set; }


    public string ReceivableAccount { get; set; }


    public string AdvReceivableAccount { get; set; }


    public string PayableAccount { get; set; }


    public string AdvPayableAccount { get; set; }


    public string RegAdvTaxAccount { get; set; }


    public string UnRegAdvTaxAccount { get; set; }

    public string OldCode { get; set; } = null!;

    public bool Active { get; set; }
}

public partial class PartyLedgerReport
{
    public string TransactionID { get; set; }
    public string TransactionDate { get; set; }
    public string FormatedTransactionDate { get; set; }
    public int PartyID { get; set; }
    public string PartyCode { get; set; }
    public string PartyName { get; set; }
    public int BranchID { get; set; }
    public string BranchName { get; set; }
    public int CompanyID { get; set; }
    public string ReferenceNo { get; set; }
    public string ReferenceDate { get; set; }
    public string FormatedReferenceDate { get; set; }
    public string Remarks { get; set; }
    public double Debit { get; set; }
    public double Credit { get; set; }
    public double Balance { get; set; }
    public string TranType { get; set; }
    public double SEQ { get; set; }
}

public partial class PartyOutstandingReport
{
    public int PartyID { get; set; }
    public string PartyCode { get; set; }
    public string PartyName { get; set; }
    public double Opening { get; set; }
    public double Debit { get; set; }
    public double Credit { get; set; }
    public double Closing { get; set; }
}
public partial class CollectionDetailReport
{
    public string TransactionID { get; set; }
    public string TransactionDate { get; set; }
    public string BankStatus { get; set; }
    public string PartyCategoryCode { get; set; }
    public string PartyCategoryName { get; set; }
    public string PartyCode { get; set; }
    public string PartyName { get; set; }
    public string ReferenceNo { get; set; }
    public string ReferenceDate { get; set; }
    public string Remarks { get; set; }
    public string PaymentModeCode { get; set; }
    public string PaymentModeName { get; set; }
    public string BankName { get; set; }
    public string ProjectCode { get; set; }
    public string ProjectName { get; set; }
    public string CostCenterCode { get; set; }
    public string CostCenterName { get; set; }
    public string TaxCode { get; set; }
    public string TaxName { get; set; }
    public double Amount { get; set; }
    public double TaxableAmount1 { get; set; }
    public double TaxRate1 { get; set; }
    public double Tax1 { get; set; }
    public double TaxableAmount2 { get; set; }
    public double TaxRate2 { get; set; }
    public double Tax2 { get; set; }
    public double TaxableAmount3 { get; set; }
    public double TaxRate3 { get; set; }
    public double Tax3 { get; set; }
    public double TaxableAmount4 { get; set; }
    public double TaxRate4 { get; set; }
    public double Tax4 { get; set; }
    public double TaxableAmount5 { get; set; }
    public double TaxRate5 { get; set; }
    public double Tax5 { get; set; }
    public double NetAmount { get; set; }
}
public partial class CollectionSummaryReport
{
    public string TransactionID { get; set; }
    public string TransactionDate { get; set; }
    public string BankStatus { get; set; }
    public string PartyCategoryCode { get; set; }
    public string PartyCategoryName { get; set; }
    public string PartyCode { get; set; }
    public string PartyName { get; set; }
    public string ReferenceNo { get; set; }
    public string ReferenceDate { get; set; }
    public string Remarks { get; set; }
    public string PaymentModeCode { get; set; }
    public string PaymentModeName { get; set; }
    public string BankName { get; set; }
    public double Amount { get; set; }
    public double Tax1 { get; set; }
    public double Tax2 { get; set; }
    public double Tax3 { get; set; }
    public double NetAmount { get; set; }
}
public partial class PaymentDetailReport
{
    public string TransactionID { get; set; }
    public string TransactionDate { get; set; }
    public string BankStatus { get; set; }
    public string PartyCategoryCode { get; set; }
    public string PartyCategoryName { get; set; }
    public string PartyCode { get; set; }
    public string PartyName { get; set; }
    public string ReferenceNo { get; set; }
    public string ReferenceDate { get; set; }
    public string Remarks { get; set; }
    public string PaymentModeCode { get; set; }
    public string PaymentModeName { get; set; }
    public string BankName { get; set; }
    public string ProjectCode { get; set; }
    public string ProjectName { get; set; }
    public string CostCenterCode { get; set; }
    public string CostCenterName { get; set; }
    public string TaxCode { get; set; }
    public string TaxName { get; set; }
    public double Amount { get; set; }
    public double TaxableAmount1 { get; set; }
    public double TaxRate1 { get; set; }
    public double Tax1 { get; set; }
    public double TaxableAmount2 { get; set; }
    public double TaxRate2 { get; set; }
    public double Tax2 { get; set; }
    public double TaxableAmount3 { get; set; }
    public double TaxRate3 { get; set; }
    public double Tax3 { get; set; }
    public double TaxableAmount4 { get; set; }
    public double TaxRate4 { get; set; }
    public double Tax4 { get; set; }
    public double TaxableAmount5 { get; set; }
    public double TaxRate5 { get; set; }
    public double Tax5 { get; set; }
    public double NetAmount { get; set; }
}
public partial class PaymentSummaryReport
{
    public string TransactionID { get; set; }
    public string TransactionDate { get; set; }
    public string BankStatus { get; set; }
    public string PartyCategoryCode { get; set; }
    public string PartyCategoryName { get; set; }
    public string PartyCode { get; set; }
    public string PartyName { get; set; }
    public string ReferenceNo { get; set; }
    public string ReferenceDate { get; set; }
    public string Remarks { get; set; }
    public string PaymentModeCode { get; set; }
    public string PaymentModeName { get; set; }
    public string BankName { get; set; }
    public double Amount { get; set; }
    public double Tax1 { get; set; }
    public double Tax2 { get; set; }
    public double Tax3 { get; set; }
    public double NetAmount { get; set; }
}
public partial class DebitAndCreditNoteDetailReport
{
    public string TransactionID { get; set; }
    public string TransactionDate { get; set; }
    public string DocumentType { get; set; }
    public string PartyCategoryCode { get; set; }
    public string PartyCategoryName { get; set; }
    public string PartyCode { get; set; }
    public string PartyName { get; set; }
    public string ReferenceNo { get; set; }
    public string ReferenceDate { get; set; }
    public string Remarks { get; set; }
    public string ProjectCode { get; set; }
    public string ProjectName { get; set; }
    public string AccountCode { get; set; }
    public string AccountName { get; set; }
    public string CostCenterCode { get; set; }
    public string CostCenterName { get; set; }
    public string TaxCode { get; set; }
    public string TaxName { get; set; }
    public double Amount { get; set; }
    public double TaxableAmount1 { get; set; }
    public double TaxRate1 { get; set; }
    public double Tax1 { get; set; }
    public double TaxableAmount2 { get; set; }
    public double TaxRate2 { get; set; }
    public double Tax2 { get; set; }
    public double TaxableAmount3 { get; set; }
    public double TaxRate3 { get; set; }
    public double Tax3 { get; set; }
    public double TaxableAmount4 { get; set; }
    public double TaxRate4 { get; set; }
    public double Tax4 { get; set; }
    public double TaxableAmount5 { get; set; }
    public double TaxRate5 { get; set; }
    public double Tax5 { get; set; }
    public double NetAmount { get; set; }
}
public partial class DebitAndCreditNoteSummaryReport
{
    public string TransactionID { get; set; }
    public string TransactionDate { get; set; }
    public string DocType { get; set; }
    public string PartyCategoryCode { get; set; }
    public string PartyCategoryName { get; set; }
    public string PartyCode { get; set; }
    public string PartyName { get; set; }
    public string ReferenceNo { get; set; }
    public string ReferenceDate { get; set; }
    public string Remarks { get; set; }
    public double Amount { get; set; }
    public double Tax1 { get; set; }
    public double Tax2 { get; set; }
    public double Tax3 { get; set; }
    public double NetAmount { get; set; }
}

public class DebitAndCreditNoteDocumentReport
{
    public string TransactionID { get; set; }
    public string TransactionDate { get; set; }
    public string BranchName { get; set; }
    public string ReferenceNo { get; set; }
    public string ReferenceDate { get; set; }
    public string PartyName { get; set; }
    public string DocumentType { get; set; }
    public string Remarks { get; set; }
    public string Nature { get; set; }
    public string AccountCode { get; set; }
    public string AccountName { get; set; }
    public string NetAmount { get; set; }
    public string TotalNetAmount { get; set; }
}

public class PartyReceiptAndPaymentDocumentReport
{
    public int TranID { get; set; }
    public string TransactionID { get; set; }
    public string TransactionDate { get; set; }
    public string PartyCode { get; set; }
    public string PartyName { get; set; }
    public string CurrencySymbol { get; set; }
    public string TotalNetAmount { get; set; }
    public int BankID { get; set; }
    public string ReferenceNo { get; set; }
    public string ReferenceDate { get; set; }
    public string Remarks { get; set; }
    public string Nature { get; set; }
    public string BankName { get; set; }
    public string PaymentModeName { get; set; }
}
public class PartyAdjustmentReport
{
    public int TranID { get; set; }
    public string RefTransactionID { get; set; }
    public string RefTransactionDate { get; set; }
    public double RefAmount { get; set; }
    public double AdjustedAmount { get; set; }
    public string RefType { get; set; }
}

public class PartyAgingBillWiseReport
{
    public string TransactionID { get; set; }
    public string PartyName { get; set; }
    public string Date { get; set; }
    public string Trantype { get; set; }
    public string Type { get; set; }
    public double Amount { get; set; }
    public double RemainingAmount { get; set; }
    public double OverDue { get; set; }
    public int Age { get; set; }
    public int SEQ { get; set; }
}

public class PartyAgingSlabWiseReport
{
    public string PartyName { get; set; }
    public double Days_1_30 { get; set; }
    public double Days_31_60 { get; set; }
    public double Days_61_90 { get; set; }
    public double Days_Over_90 { get; set; }
    public double Total { get; set; }
    public double Advance { get; set; }
}
public class PartyFilter
{
    public string? PartyName { get; set; }

    public string? PartyCode { get; set; } = null!;

    public string? PartyType { get; set; } = null!;
    public bool? Active { get; set; }
    public int? PageNumber { get; set; }
    public int? PageSize { get; set; }
    public bool? isCreateLog { get; set; }
}
public class DeletePartyRequest { public long PartyID { get; set; } }