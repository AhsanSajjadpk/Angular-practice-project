using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MODELS_DLL.Models.WorkFlow
{
    public class ParamModel
    {
        public int pRefTranID { get; set; }
        public int pWorkFlowID { get; set; }
        public string pRefTransactionID { get; set; }
        public int pCompanyID { get; set; }
        public int pBranchID { get; set; }
        public string pRemarks { get; set; }
    }

    public class ParamWFTransactionModel 
    {
        public long pTranID { get; set; }
        public long pRefTranID { get; set; }
        public string pRefTransactionID { get; set; }
        public long pWorkFlowID { get; set; }
        public long pTaskID { get; set; }
        public DateTime pTaskDate { get; set; }
        public string pTaskStatus { get; set; }
        public long pUserID { get; set; }
        public long pUserGroupID { get; set; }
        public long pWFGroupID { get; set; }
        public DateTime pCompletionDate { get; set; }
        public string pTaskActivity { get; set; }
        public string pRemarks { get; set; }
        public bool pIsCompleted { get; set; }
        public long pCompanyID { get; set; }
        public DateTime pCreatedDate { get; set; }
        public long pCreatedUserID { get; set; }
        public DateTime pModifiedDate { get; set; }
        public long pModifiedUserID { get; set; }
    }

    public class ParamOldAndNewWFTransactionModel
    {
        public long pTranID { get; set; }
        public long pRefTranID { get; set; }
        public string pRefTransactionID { get; set; }
        public long pWorkFlowID { get; set; }
        public long pTaskID { get; set; }
        public DateTime pTaskDate { get; set; }
        public string pTaskStatus { get; set; }
        public long pUserID { get; set; }
        public long pUserGroupID { get; set; }
        public long pWFGroupID { get; set; }
        public DateTime? pCompletionDate { get; set; }
        public string pTaskActivity { get; set; }
        public string pRemarks { get; set; }
        public bool pIsCompleted { get; set; }
        public long pCompanyID { get; set; }
        public DateTime pCreatedDate { get; set; }
        public long pCreatedUserID { get; set; }
        public DateTime? pModifiedDate { get; set; }
        public long pModifiedUserID { get; set; }
        public long pOldTranID { get; set; }
        public long pOldRefTranID { get; set; }
        public string pOldRefTransactionID { get; set; }
        public long pOldWorkFlowID { get; set; }
        public long pOldTaskID { get; set; }
        public DateTime pOldTaskDate { get; set; }
        public string pOldTaskStatus { get; set; }
        public long pOldUserID { get; set; }
        public long pOldUserGroupID { get; set; }
        public long pOldWFGroupID { get; set; }
        public DateTime? pOldCompletionDate { get; set; }
        public string pOldTaskActivity { get; set; }
        public string pOldRemarks { get; set; }
        public bool pOldIsCompleted { get; set; }
    }

    public class CFG_WF_tblWFTransaction
    {
        public long TranID { get; set; }
        public long RefTranID { get; set; }
        public string RefTransactionID { get; set; }
        public long WorkFlowID { get; set; }
        public long TaskID { get; set; }
        public DateTime TaskDate { get; set; }
        public string TaskStatus { get; set; }
        public string TaskType { get; set; }
        public long UserID { get; set; }
        public long UserGroupID { get; set; }
        public long WFGroupID { get; set; }
        public DateTime? CompletionDate { get; set; }
        public string TaskActivity { get; set; }
        public string Remarks { get; set; }
        public bool IsCompleted { get; set; }
        public long CompanyID { get; set; }
        public DateTime CreatedDate { get; set; }
        public long CreatedUserID { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public long ModifiedUserID { get; set; }
        public long TemplateID { get; set; }
    }

    public class WFTransactionApprovalStatus
    {
        public long TranID { get; set; }
        public long RefTranID { get; set; }
        public string RefTransactionID { get; set; }
        public string TaskStatus { get; set; }
        public string CompletionDate { get; set; }
        public string Remarks { get; set; }
        public long WorkFlowID { get; set; }
        public string WorkFlowName { get; set; }
        public long WFGroupID { get; set; }
        public string WFGroupName { get; set; }
        public long SortIndex { get; set; }
        public long TaskID { get; set; }
        public string TaskName { get; set; }
        public long UserID { get; set; }
        public string UserName { get; set; }
        public long CompanyID { get; set; }
        public string TaskActivity { get; set; }
        public string TaskType { get; set; }
    }
}
