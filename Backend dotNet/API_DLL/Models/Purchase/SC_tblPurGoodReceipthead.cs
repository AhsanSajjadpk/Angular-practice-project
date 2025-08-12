using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MODELS_DLL.Models.Purchase
{
    public class SC_tblPurGoodReceipthead
    {

        [Key]
        public long TranID { get; set; }

        public long DocumentTypeID { get; set; }

        [Required]
        [StringLength(50)]
        public string TransactionID { get; set; }

        public DateTime TransactionDate { get; set; }

        public long PartyID { get; set; }

        public long DepartmentID { get; set; }

        public long? ReceiverWarehouseID { get; set; }

        public long PaymentTermID { get; set; }

        public long PaymentModeID { get; set; }

        [StringLength(50)]
        public string? VehicleNumber { get; set; }

        [StringLength(50)]
        public string? DriverName { get; set; }

        [StringLength(100)]
        public string? DriverAddress { get; set; }

        [StringLength(50)]
        public string? DriverContactNumber { get; set; }

        public long CurrencyID { get; set; }

        public double ExchangeRate { get; set; }

        public double TotalAmount { get; set; }

        public double TotalBaseAmount { get; set; }

        [StringLength(500)]
        public string? Narration { get; set; }

        public long EmployeeID { get; set; }

        public double CommissionRate { get; set; }

        public double CommissionPerPiece { get; set; }

        public double CommissionAmount { get; set; }

        [StringLength(50)]
        public string? Referenceno { get; set; }

        public DateTime? Referencedate { get; set; }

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

        public long VoucherTranID { get; set; }

        public bool PostedTag { get; set; }

        public long CreatedUserID { get; set; }

        public DateTime Createddate { get; set; }

        public long ModifiedUserID { get; set; }

        public DateTime Modifieddate { get; set; }

        public long CompanyID { get; set; }

        public long BranchID { get; set; }

        public long? DivisionID { get; set; }

        [Required]
        [StringLength(1)]
        public string Status { get; set; }

        public virtual ICollection<SC_tblPurGoodReceiptdetail> SC_tblPurGoodReceiptdetails { get; set; } = new List<SC_tblPurGoodReceiptdetail>();

    }

    public class PurchaseGRNFilter
    {
        public string? TransactionID { get; set; }

        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }
        public string? PartyName { get; set; }

        public int? PageNumber { get; set; }
        public int? PageSize { get; set; }
        public bool? isCreateLog { get; set; }
    }

    public class PurchaseGRNResult
    {
        public List<SC_tblPurGoodReceipthead> PurchaseGRN { get; set; }
        public int TotalCount { get; set; }
    }

    public class DeletePurchaseGRNRequest
    {
        public long TranID { get; set; }
    }
}

