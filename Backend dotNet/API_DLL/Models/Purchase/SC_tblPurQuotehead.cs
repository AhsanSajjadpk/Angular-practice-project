using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MODELS_DLL.Models.Purchase
{
    using System;

    public class SC_tblPurQuotehead
    {
        public long TranID { get; set; }
        public long DocumentTypeID { get; set; }
        public string TransactionID { get; set; }
        public DateTime TransactionDate { get; set; }
        public long PartyID { get; set; }
        public long DepartmentID { get; set; }
        public long PaymentTermID { get; set; }
        public long PaymentModeID { get; set; }
        public DateTime ValidFrom { get; set; }
        public DateTime ValidTo { get; set; }
        public string? Narration { get; set; }
        public string? ReferenceNo { get; set; }
        public DateTime? ReferenceDate { get; set; }
        public long WorkflowID { get; set; }
        public long? ApprovedTag { get; set; }
        public long CurrencyID { get; set; }
        public double ExchangeRate { get; set; }
        public double TotalAmount { get; set; }
        public double TotalBaseAmount { get; set; }
        public double? TotalDiscount1 { get; set; }
        public double? TotalDiscount2 { get; set; }
        public double? TotalDiscount3 { get; set; }
        public double? TotalDiscount4 { get; set; }
        public double? TotalDiscount5 { get; set; }
        public double? TotalTax1 { get; set; }
        public double? TotalTax2 { get; set; }
        public double? TotalTax3 { get; set; }
        public double? TotalTax4 { get; set; }
        public double? TotalTax5 { get; set; }
        public double? TotalCharges1 { get; set; }
        public double? TotalCharges2 { get; set; }
        public double? TotalCharges3 { get; set; }
        public double? TotalCharges4 { get; set; }
        public double? TotalCharges5 { get; set; }
        public double GrossAmount { get; set; }
        public long CreatedUserID { get; set; }
        public DateTime CreatedDate { get; set; }
        public long ModifiedUserID { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public long CompanyID { get; set; }
        public long BranchID { get; set; }
        public long? DivisionID { get; set; }
        public string? Status { get; set; }
        public string? ApprovalStatus { get; set; }

        public virtual ICollection<SC_tblPurQuotedetail> SC_tblPurQuotedetails { get; set; } = new List<SC_tblPurQuotedetail>();

    }
    public class PurchaseQuotationFilter
    {
        public string? TransactionID { get; set; }

        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }
        public string? PartyName { get; set; }

        public int? PageNumber { get; set; }
        public int? PageSize { get; set; }
        public bool? isCreateLog { get; set; }
    }

    public class DeletePQRequest
    {
        public long TranID { get; set; }
    }
}
