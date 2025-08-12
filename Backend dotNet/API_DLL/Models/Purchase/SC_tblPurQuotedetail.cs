using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MODELS_DLL.Models.Purchase
{
    using System;

    public class SC_tblPurQuotedetail
    {
        public long TranID { get; set; }
        public long TranDtlID { get; set; }
        public string TransactionID { get; set; }
        public DateTime TransactionDate { get; set; }
        public string? RefDocumentTypeID { get; set; }
        public long? RefTransactionID { get; set; }
        public DateTime DeliveryDate { get; set; }
        public bool? ApprovedTag { get; set; }
        public DateTime? ApprovedDate { get; set; }
        public long ItemID { get; set; }
        public double BaseQuantity { get; set; }
        public double Quantity { get; set; }
        public double Rate { get; set; }
        public double BaseAmount { get; set; }
        public double Amount { get; set; }
        public double? QuantityRemain { get; set; }
        public double? BaseQuantityRemain { get; set; }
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
        public double? InclTaxAmount { get; set; }
        public double? ChargesRate1 { get; set; }
        public double? Charges1 { get; set; }
        public double? ChargesRate2 { get; set; }
        public double? Charges2 { get; set; }
        public double? ChargesRate3 { get; set; }
        public double? Charges3 { get; set; }
        public double? ChargesRate4 { get; set; }
        public double? Charges4 { get; set; }
        public double? ChargesRate5 { get; set; }
        public double? Charges5 { get; set; }
        public double GrossAmount { get; set; }
        public long BranchID { get; set; }
        public long CompanyID { get; set; }
    }
}