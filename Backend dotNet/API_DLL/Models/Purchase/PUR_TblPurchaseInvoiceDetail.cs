using System;
using System.Collections.Generic;
using Microsoft.VisualBasic;

namespace MODELS_DLL.Models;

public partial class PUR_tblPurchaseInvoiceDetail
{
    public long TranID { get; set; }

    public long TranDtlID { get; set; }

    public string TransactionID { get; set; } = null!;

    public DateTime TransactionDate { get; set; }

    public long ItemID { get; set; }

    public string Description { get; set; } = null!;

    public long CostCenterID { get; set; }

    public long ProjectID { get; set; }

    public double Quantity { get; set; }

    public double Rate { get; set; }

    public double Amount { get; set; }

    public long CurrencyID { get; set; }

    public double ExchangeRate { get; set; }

    public double TotalBaseAmount { get; set; }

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

    public double DiscountedAmount { get; set; }
    public long TaxID { get; set; }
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

    public double InclTaxAmount { get; set; }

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

    public double GrossAmount { get; set; }

    public long BranchID { get; set; }

    public long CompanyID { get; set; }

    public long? WarehouseID { get; set; }
    public double CommissionRate { get; set; }
    public double CommissionPerPiece { get; set; }
    public double CommissionAmount { get; set; }
    public double BaseQuantity { get; set; }
    public double BaseQuantityUoMID { get; set; }
    public double Conversion { get; set; }
    public long? QuantityUoMID { get; set; }
    public double GrossWeight { get; set; }
    public double TareWeight { get; set; }

}

public class PurchaseInvoiceDetailReport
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
    public string CostCenterName { get; set; }
    public string ProjectName { get; set; }
    public string BranchName { get; set; }
    public string Remarks { get; set; }
}
public class PurchaseInvoiceSummaryReport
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

public class PurchaseInvoiceDocumentReport
{
    public string TransactionID { get; set; }
    public string TransactionDate { get; set; }
    public string BillNo { get; set; }
    public string BillDate { get; set; }
    public string BranchName { get; set; }
    public string PartyCode { get; set; }
    public string PartyName { get; set; }
    public string Address { get; set; }
    public string Telephone { get; set; }
    public string Remarks { get; set; }
    public string SBNo { get; set; }
    public string ItemCode { get; set; }
    public string ItemName { get; set; }
    public string Quantity { get; set; }
    public string Rate { get; set; }
    public string Amount { get; set; }
    public string TotalDiscount { get; set; }
    public string TotalTax { get; set; }
    public string OtherCost { get; set; }
    public string TotalAmount { get; set; }
    public string TotalGrossAmount { get; set; }
    public string AdditionalDiscount { get; set; }
    public string AdditionalCost { get; set; }
    public string DiscountRate1 { get; set; }
    public string Discount1 { get; set; }
    public string DiscountRate2 { get; set; }
    public string Discount2 { get; set; }
    public string DiscountRate3 { get; set; }
    public string Discount3 { get; set; }
    public string DiscountRate4 { get; set; }
    public string Discount4 { get; set; }
    public string DiscountRate5 { get; set; }
    public string Discount5 { get; set; }
    public string TaxRate1 { get; set; }
    public string Tax1 { get; set; }
    public string TaxRate2 { get; set; }
    public string Tax2 { get; set; }
    public string TaxRate3 { get; set; }
    public string Tax3 { get; set; }
    public string TaxRate4 { get; set; }
    public string Tax4 { get; set; }
    public string TaxRate5 { get; set; }
    public string Tax5 { get; set; }

}