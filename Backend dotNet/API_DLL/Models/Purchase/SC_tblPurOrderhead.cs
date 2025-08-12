using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MODELS_DLL.Models.Purchase
{
    using System;

    public class SC_tblPurOrderhead
    {
        public long TranID { get; set; }
        public long DocumentTypeID { get; set; }
        public string TransactionID { get; set; }
        public DateTime TransactionDate { get; set; }
        public long PartyID { get; set; }
        public long DepartmentID { get; set; }
        public long? ReceiverWarehouseID { get; set; }
        public long PaymentTermID { get; set; }
        public long PaymentModeID { get; set; }
        public long CurrencyID { get; set; }
        public double ExchangeRate { get; set; }
        public double TotalAmount { get; set; }
        public double TotalBaseAmount { get; set; }
        public string? Narration { get; set; }
        public long EmployeeID { get; set; }
        public double CommissionRate { get; set; }
        public double CommissionPerPiece { get; set; }
        public double CommissionAmount { get; set; }
        public string? Referenceno { get; set; }
        public DateTime? Referencedate { get; set; }
        public long WorkflowID { get; set; }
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
        public long CreatedUserID { get; set; }
        public DateTime Createddate { get; set; }
        public long ModifiedUserID { get; set; }
        public DateTime Modifieddate { get; set; }
        public long CompanyID { get; set; }
        public long BranchID { get; set; }
        public long? DivisionID { get; set; }
        public string Status { get; set; } = null!;
        public string ApprovalStatus { get; set; } = null!;

        public virtual ICollection<SC_tblPurOrderdetail> SC_tblPurOrderdetails { get; set; } = new List<SC_tblPurOrderdetail>();

    }
    public class PurchaseOrderFilter
    {
        public string? TransactionID { get; set; }

        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }
        public string? PartyName { get; set; }

        public int? PageNumber { get; set; }
        public int? PageSize { get; set; }
        public bool? isCreateLog { get; set; }
    }

    public class DeletePurchaseOrderRequest
    {
        public long TranID { get; set; }
    }

     public class PurchaseOrderResult
        {
            public List<SC_tblPurOrderhead> PurchaseOrders { get; set; }
            public int TotalCount { get; set; }
        }
}
