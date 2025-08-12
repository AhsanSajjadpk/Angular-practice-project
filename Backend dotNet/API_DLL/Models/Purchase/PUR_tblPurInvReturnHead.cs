using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MODELS_DLL.Models.Purchase
{
    public class PUR_tblPurInvReturnHead
    {
        public long TranID { get; set; }

        [MaxLength(50)]
        public string TransactionID { get; set; }

        public long? DocumentTypeID { get; set; }

        [Column(TypeName = "date")]
        public DateTime TransactionDate { get; set; }

        public long? PartyID { get; set; }

        public long? PaymentTermID { get; set; }

        public long? PaymentModeID { get; set; }

        [MaxLength(50)]
        public string RefNo { get; set; }

        [Column(TypeName = "date")]
        public DateTime? RefDate { get; set; }

        [MaxLength(500)]
        public string Remarks { get; set; }

        public long? VoucherTranID { get; set; }

        public bool? PostedTag { get; set; }

        public long BranchID { get; set; }

        public long CompanyID { get; set; }

        public long CreatedUserID { get; set; }

        public DateTime? Createddate { get; set; }

        public long ModifiedUserID { get; set; }

        public DateTime? ModifiedDate { get; set; }

        public long? WarehouseID { get; set; }

        [MaxLength(1)]
        [RegularExpression("C|P")] // Enforces check constraint in code
        public string Status { get; set; }

        public virtual ICollection<PUR_tblPurInvReturnDetail> PUR_tblPurInvReturnDetails { get; set; } = new List<PUR_tblPurInvReturnDetail>();

    }

    public class PurchaseInvoiceReturnFilter
    {
        public string? TransactionID { get; set; }
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }
        public string? PartyName { get; set; }
        public double? TotalGrossAmount { get; set; }
        public bool? PostedTag { get; set; }
        public int? PageNumber { get; set; }
        public int? PageSize { get; set; }
        public bool? isCreateLog { get; set; }
    }
    public class DeleteInvoiceReturnRequest
    {
        public long TranID { get; set; }
    }

    public class PurchaseInvRtnResult
    {
        public List<PUR_tblPurInvReturnHead> PurchaseInvReturn { get; set; }
        public int TotalCount { get; set; }
    }
}