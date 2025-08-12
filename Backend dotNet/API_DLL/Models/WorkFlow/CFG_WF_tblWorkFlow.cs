using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MODELS_DLL.Models.WorkFlow
{
    #region Param Model
    public class pWorkFlowParamModel
    {
        public int pWorkFlowID { get; set; }
        public string pWorkFlowName { get; set; }
        public int pFeatureID { get; set; }
        public int pSubmitTemplateID { get; set; }
        public int pApprovedTemplateID { get; set; }
        public int pReturnTemplateID { get; set; }
        public int pRejectTemplateID { get; set; }
        public bool pIsDefault { get; set; }
        public bool pActive { get; set; }
        public int pCompanyID { get; set; }
        public int pUserID { get; set; }

    }
    public class pWorkFlowDetailParamModel
    {
        public int pTranDtlID { get; set; }
        public int pWorkFlowID { get; set; }
        public int pTaskID { get; set; }
        public int pNextTaskID { get; set; }
        public string pWFCondition { get; set; }
        public bool pActive { get; set; }
    }
    public class pWorkFlowTaskParamModel
    {
        public int pTaskID { get; set; }
        public string pTaskTitle { get; set; }
        public int pSortIndex { get; set; }
        public int pWorkFlowID { get; set; }
        public string pTaskPosition { get; set; }
        public string pTaskType { get; set; }
        public int pFeatureID { get; set; }
        public int pTemplateID { get; set; }
        public string pRoutingType { get; set; }
        public double pTaskLPos { get; set; }
        public double pTaskTPos { get; set; }
        public bool pActive { get; set; }
        public List<pWorkFlowDetailParamModel> pWorkFlowDetail { get; set; }
        public int pCompanyID { get; set; }
        public int pUserID { get; set; }
    }
    public class pTaskUGMappingParamModel
    {
        public int pTranDtlID { get; set; }
        public int pTaskID { get; set; }
        public int pWorkFlowID { get; set; }
        public int pUserGroupID { get; set; }
    }

    public class pWFTaskConditionParamModel
    {
        public int pTranDtlID { get; set; }
        public int pWorkFlowID { get; set; }
        public int pTaskID { get; set; }
        public int pFeatureID { get; set; }
        public int pNextTaskID { get; set; }
        public string pFieldName { get; set; }
        public string pCriteria { get; set; }
        public string pValue { get; set; }
    }

    #endregion

    public class CFG_WF_tblWorkFlow
    {
        public long WorkFlowID { get; set; }
        public string WorkFlowName { get; set; }
        public long FeatureID { get; set; }
        public string FeatureName { get; set; }
        public long SubmitTemplateID { get; set; }
        public string SubmitTemplateName { get; set; }
        public long ApprovedTemplateID { get; set; }
        public string ApprovedTemplateName { get; set; }
        public long ReturnTemplateID { get; set; }
        public string ReturnTemplateName { get; set; }

        public long RejectTemplateID { get; set; }
        public string RejectTemplateName { get; set; }

        public bool IsDefault { get; set; }
        public bool Active { get; set; }
        public long CompanyID { get; set; }
        public DateTime CreatedDate { get; set; }
        public long CreatedUserID { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public long ModifiedUserID { get; set; }
    }
    public class CFG_WF_tblWorkFlowDetail
    {
        public long TranDtlID { get; set; }
        public long WorkFlowID { get; set; }
        public long TaskID { get; set; }
        public long NextTaskID { get; set; }
        public string WFCondition { get; set; }
        public bool Active { get; set; }
        public long CompanyID { get; set; }
    }

    public class TaskModel
    {
        public long TaskID { get; set; }
        public string TaskTitle { get; set; }
        public int SortIndex { get; set; }
        public long WorkFlowID { get; set; }
        public string TaskPosition { get; set; }
        public string TaskType { get; set; }
        public long FeatureID { get; set; }
        public long TemplateID { get; set; }
        public string RoutingType { get; set; }
        public double TaskLPos { get; set; }
        public double TaskTPos { get; set; }
        public bool Active { get; set; }
        public long CompanyID { get; set; }
        public DateTime CreatedDate { get; set; }
        public long CreatedUserID { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public long ModifiedUserID { get; set; }
        public long TranDtlID { get; set; }
        public long NextTaskID { get; set; }
        public string WFCondition { get; set; }

    }

    public class CFG_WF_tblTask
    {
        public long TaskID { get; set; }
        public string TaskTitle { get; set; }
        public int SortIndex { get; set; }
        public long WorkFlowID { get; set; }
        public string TaskPosition { get; set; }
        public string TaskType { get; set; }
        public long FeatureID { get; set; }
        public long TemplateID { get; set; }
        public string RoutingType { get; set; }
        public double TaskLPos { get; set; }
        public double TaskTPos { get; set; }
        public bool Active { get; set; }
        public long CompanyID { get; set; }
        public DateTime CreatedDate { get; set; }
        public long CreatedUserID { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public long ModifiedUserID { get; set; }
        public List<CFG_WF_tblWorkFlowDetail> WorkFlowDetail { get; set; }

    }
    public class CFG_WF_tblTaskUGMapping
    {
        public long TranDtlID { get; set; }
        public long TaskID { get; set; }
        public long WorkFlowID { get; set; }
        public long UserGroupID { get; set; }
        public long CompanyID { get; set; }
    }
    public class CFG_WF_tblConditionColumn
    {
        public long FeatureID { get; set; }
        public string ConditionFieldTitle { get; set; }
        public string ConditionFieldName { get; set; }
        public string ConditionFieldType { get; set; }
        public bool Active { get; set; }
        public DateTime CreatedDate { get; set; }
        public long CreatedUserID { get; set; }
        public DateTime ModifiedDate { get; set; }
        public long ModifiedUserID { get; set; }
    }
    public class CFG_WF_tblCondition
    {
        public long TranDtlID { get; set; }
        public long WorkFlowID { get; set; }
        public long TaskID { get; set; }
        public long FeatureID { get; set; }
        public long NextTaskID { get; set; }
        public string FieldName { get; set; }
        public string Criteria { get; set; }
        public string Value { get; set; }
        public long CompanyID { get; set; }
    }

    public class NextTaskWFDetail {
        public long TaskID { get; set; }
        public string TaskTitle { get; set; }
        public long NextTaskID { get; set; }
        public long WorkFlowID { get; set; }

    }

    public class TaskUGMapping
    {
        public long TaskID { get; set; }
        public string TaskTitle { get; set; }
        public long UserGroupID { get; set; }
        public long WorkFlowID { get; set; }

    }
}
