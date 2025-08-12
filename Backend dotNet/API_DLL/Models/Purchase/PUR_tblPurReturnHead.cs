using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MODELS_DLL.Models.Purchase
{
    public class PUR_tblPurReturnHead
    {
        public long TranID { get; set; }
        public string TransactionID { get; set; }
        public long? DocumentTypeID { get; set; }
        public DateTime TransactionDate { get; set; }
        public long? PartyID { get; set; }
        public long? PaymentTermID { get; set; }
        public long? PaymentModeID { get; set; }
        public string? RefNo { get; set; }
        public DateTime? RefDate { get; set; }
        public string? Remarks { get; set; }
        public long? VoucherTranID { get; set; }
        public bool? PostedTag { get; set; }
        public long BranchID { get; set; }
        public long CompanyID { get; set; }
        public long? CreatedUserID { get; set; }
        public DateTime? Createddate { get; set; }
        public long? ModifiedUserID { get; set; }
        public DateTime? Modifieddate { get; set; }
        public long? WarehouseID { get; set; }
        public string? Status { get; set; }
        public virtual ICollection<PUR_tblPurReturnDetail> PUR_tblPurReturnDetails { get; set; } = new List<PUR_tblPurReturnDetail>();

    }
    public class POReturnFilter
    {
        public string? TransactionID { get; set; }

        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }
        public string? PartyName { get; set; }

        public int? PageNumber { get; set; }
        public int? PageSize { get; set; }
        public bool? isCreateLog { get; set; }
    }

    public class DeletePOReturnRequest
    {
        public long TranID { get; set; }
    }

    public class POReturnResult
    {
        public List<PUR_tblPurReturnHead> POReturn { get; set; }
        public int TotalCount { get; set; }
    }
}
