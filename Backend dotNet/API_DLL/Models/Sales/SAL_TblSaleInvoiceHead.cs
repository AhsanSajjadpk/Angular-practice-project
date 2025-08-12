using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace MODELS_DLL.Models;

public partial class SAL_tblSaleInvoiceHead
{
    public long TranID { get; set; }
    
    public string DocumentTypeID { get; set; } 

    public string TransactionID { get; set; } 

    public DateTime TransactionDate { get; set; }

    public long PartyID { get; set; }

    public long PaymentTermID { get; set; }

    public DateTime DueDate { get; set; }

    public long PaymentModeID { get; set; }

    public long CurrencyID { get; set; }

    public double ExchangeRate { get; set; }

    public string RefNo { get; set; } 

    public DateTime? RefDate { get; set; }

    public string Remarks { get; set; } = null!;

    public double TotalBaseAmount { get; set; }

    public double TotalAmount { get; set; }

    public double TotalDiscount1 { get; set; }

    public double TotalDiscount2 { get; set; }

    public double TotalDiscount3 { get; set; }

    public double TotalDiscount4 { get; set; }

    public double TotalDiscount5 { get; set; }

    public double TotalTax1 { get; set; }

    public double TotalTax2 { get; set; }

    public double TotalTax3 { get; set; }

    public double TotalTax4 { get; set; }

    public double TotalTax5 { get; set; }

    public double TotalCharges1 { get; set; }

    public double TotalCharges2 { get; set; }

    public double TotalCharges3 { get; set; }

    public double TotalCharges4 { get; set; }

    public double TotalCharges5 { get; set; }

    public double TotalGrossAmount { get; set; }
    public double RemainingAmount { get; set; }
    public long VoucherTranID { get; set; }

    public bool PostedTag { get; set; }

    public long BranchID { get; set; }

    public long CompanyID { get; set; }

    public DateTime CreatedDate { get; set; }

    public long CreatedUserID { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public long ModifiedUserID { get; set; }
    public string? VoucherNo { get; set; }

    public virtual ICollection<SAL_tblSaleInvoiceDetail> SAL_tblSaleInvoiceDetails { get; set; } = new List<SAL_tblSaleInvoiceDetail>();
}

public class SaleInvoiceDetailReport
{
    public string InvoiceNo { get; set; }
    public string InvoiceDate { get; set; }
    public string DueDate { get; set; }
    public string PartyName { get; set; }
    public string ProductName { get; set; }
    public double Quantity { get; set; }
    public double Rate { get; set; }
    public string Status { get; set; }
    public string InvoiceType { get; set; }
    public string CurrencyName { get; set; }
    public double AmountBeforeTax { get; set; }
    public double Tax1 { get; set; }
    public double Tax2 { get; set; }
    public double Tax3 { get; set; }
    public double Tax4 { get; set; }
    public double Tax5 { get; set; }
    public double TotalAmount { get; set; }
    public double GrossAmount { get; set; }
    public string CostCenterName { get; set; }
    public string ProjectName { get; set; }
    public string BranchName { get; set; }
    public string Remarks { get; set; }

}
public class SaleInvoiceSummaryReport
{

    public string InvoiceNo { get; set; }
    public string InvoiceDate { get; set; }
    public string DueDate { get; set; }
    public string PartyName { get; set; }
    public string Status { get; set; }
    public string InvoiceType { get; set; }
    public string CurrencyName { get; set; }
    public double AmountBeforeTax { get; set; }
    public double Tax1 { get; set; }
    public double Tax2 { get; set; }
    public double Tax3 { get; set; }
    public double Tax4 { get; set; }
    public double Tax5 { get; set; }
    public double TotalAmount { get; set; }
    public double AmountPaid { get; set; }
    public double AmountDue { get; set; }
    public string PaymentStatus { get; set; }
    public string ReferenceBillNo { get; set; }
    public string CostCenterName { get; set; }
    public string ProjectName { get; set; }
    public string BranchName { get; set; }
    public string Remarks { get; set; }
}

public class SaleInvoiceDocumentReport {
    public string TransactionID {get; set;}
    public string TransactionDate {get; set;}
    public string PartyName {get; set;}
    public string Telephone {get; set;}
    public string BillingAddress {get; set;}
    public string Remarks {get; set;}
    public string ItemCode {get; set;}
    public string ItemName {get; set;}
    public string UOMCode {get; set;}
    public string UOMName {get; set;}
    public double Quantity {get; set;}
    public double Rate {get; set;}
    public double Amount {get; set;}
    public double TotalAmount {get; set;}
    public double TotalDiscountedAmount {get; set;}
    public double TotalExclTaxAmount {get; set;}
    public double TotalTaxAmount {get; set;}
    public double TotalGrossAmount {get; set;}
    public string Address {get; set;}
    public string Address1 {get; set;}
    public double DiscountRate1 {get; set;}
    public double Discount1 {get; set;}
    public double DiscountRate2 {get; set;}
    public double Discount2 {get; set;}
    public double DiscountRate3 {get; set;}
    public double Discount3 {get; set;}
    public double DiscountRate4 {get; set;}
    public double Discount4 {get; set;}
    public double DiscountRate5 {get; set;}
    public double Discount5 {get; set;}
    public double TaxRate1 {get; set;}
    public double Tax1 {get; set;}
    public double TaxRate2 {get; set;}
    public double Tax2 {get; set;}
    public double TaxRate3 {get; set;}
    public double Tax3 {get; set;}
    public double TaxRate4 {get; set;}
    public double Tax4 {get; set;}
    public double TaxRate5 {get; set;}
    public double Tax5 {get; set;}
    public string BranchName { get; set; }
}

public class AccountPostingDTO
{
    public long TranID { get; set; }
    public string TransactionID { get; set; }
    public string? TransactionDate { get; set; }
    
    public string? Source { get; set; }
    public long? SourceID { get; set; }
    public long? COAID { get; set; }
    public long? CCID { get; set; }
    public string? AccountTitle { get; set; }
    public string? CostCenter { get; set; }
    public float?     Debit { get; set; }
    public float? Credit { get; set; }
    public int? SEQ { get; set; }
    public string? Remarks { get; set; }
    public string? PartyName { get; set; }
    public string? VoucherTypeName { get; set; }
    public string? VoucherPrefix { get; set; }
    public string? EntryType { get; set; }
    public long? VoucherTypeID { get; set; }
    public long? CompanyId { get; set; }
    public long? BranchID { get; set; }
    public string? BranchName { get; set; }
    public long? DocumentTypeID { get; set; }

}

public class SalesOrderFilter
{
    public string TransactionID { get; set; }
    public string? TransactionDate { get; set; }
    public string? PartyName { get; set; }
    public double TotalGrossAmount { get; set; }
    public bool PostedTag { get; set; }
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
}

public class SalesOrderDTO
{
    [Required]
    public string DocumentType { get; set; }
    [Required]
    public string BranchName { get; set; }
    [Required]
    public string PartyName { get; set; }
    [Required]

    public string PaymentTerm { get; set; }


    [Required]
    public string PaymentMode { get; set; }
    [Required]
    public string CurrencyName { get; set; }

    public double ExchangeRate { get; set; }

    public string RefNo { get; set; }

    public DateTime? RefDate { get; set; }

    public string Remarks { get; set; } = null!;
    [Required]
    public DateTime TransactionDate { get; set; }
    public DateTime DueDate { get; set; }
    [Required]
    public double TotalAmount { get; set; }
    [Required]
    public double TotalGrossAmount { get; set; }
    

    
    public DateTime DeliveryDate { get; set; }
    [Required]
    public string CostCenter { get; set; }
    [Required]
    public string ProjectName { get; set; }

    public string ItemCode { get; set; }
    [Required]
    public string ItemName { get; set; }

    public string Description { get; set; } = null!;
    [Required]
    public double Quantity { get; set; }
    [Required]
    public double Rate { get; set; }
    [Required]
    public double Amount { get; set; }
    

    public double DiscountRate1 { get; set; }

    public double Discount1 { get; set; }

    public double DiscountRate2 { get; set; }

    public double Discount2 { get; set; }

    public double DiscountRate3 { get; set; }

    public double Discount3 { get; set; }

    public double DiscountRate4 { get; set; }

    public double Discount4 { get; set; }

    public double DiscountRate5 { get; set; }

    public double Discount5 { get; set; }
    public string TaxName { get; set; }
    public double TaxRate1 { get; set; }

    public double Tax1 { get; set; }

    public double TaxRate2 { get; set; }

    public double Tax2 { get; set; }

    public double TaxRate3 { get; set; }

    public double Tax3 { get; set; }

    public double TaxRate4 { get; set; }

    public double Tax4 { get; set; }

    public double TaxRate5 { get; set; }

    public double Tax5 { get; set; }


    public double ChargesRate1 { get; set; }

    public double Charges1 { get; set; }

    public double ChargesRate2 { get; set; }

    public double Charges2 { get; set; }

    public double ChargesRate3 { get; set; }

    public double Charges3 { get; set; }

    public double ChargesRate4 { get; set; }

    public double Charges4 { get; set; }

    public double ChargesRate5 { get; set; }

    public double Charges5 { get; set; }

}
public class SaleInvoiceFilter
{
    public string? TransactionID { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    public long? PartyID { get; set; }
    public double? TotalAmount { get; set; }
    public bool? PostedTag { get; set; }

    public int? PageNumber { get; set; }
    public int? PageSize { get; set; }
    public bool? isCreateLog { get; set; }
}
public class DeleteSalesInvoiceRequest
{
    public long TranID { get; set; }
}