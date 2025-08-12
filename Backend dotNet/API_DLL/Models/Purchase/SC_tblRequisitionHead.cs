using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MODELS_DLL.Models;

public partial class SC_tblRequisitionHead
    {
        public long TranID { get; set; }
        public long DocumentTypeID { get; set; }
        public string TransactionID { get; set; }
        public DateTime Transactiondate { get; set; }
        public long DepartmentID { get; set; }
        public long ReceiverWarehouseID { get; set; }
        public long WorkflowID { get; set; }
        public string Narration { get; set; }
        public long CreatedUserID { get; set; }
        public DateTime Createddate { get; set; }
        public long ModifiedUserID { get; set; }
        public DateTime Modifieddate { get; set; }
        public long CompanyID { get; set; }
        public long BranchID { get; set; }
        public long DivisionID { get; set; }
        public string Status { get; set; }
        public string ApprovalStatus { get; set; }
    public virtual ICollection<SC_tblRequisitionDetail> SC_tblRequisitionDetail { get; set; } = new List<SC_tblRequisitionDetail>();

}

public class RequisitionResult
    {
        public List<SC_tblRequisitionHead> Requisitions { get; set; }
        public int TotalCount { get; set; }
    }

public class RequisitionFilter
{
    public long? DocumentTypeID { get; set; }
    public string? TransactionID { get; set; }
    public long? WorkflowID { get; set; }

    public DateTime? DateFrom { get; set; }
    public DateTime? DateTo { get; set; }
    public int? PageNumber { get; set; }
    public int? PageSize { get; set; }
    public bool? isCreateLog { get; set; }

}