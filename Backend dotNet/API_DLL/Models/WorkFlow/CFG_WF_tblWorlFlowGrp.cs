using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MODELS_DLL.Models.WorkFlow
{
    public class pWorkFlowGroupParamModel
    {
        public int pWFGroupID { get; set; }
        public string pWFGroupName { get; set; }
        public bool pActive { get; set; }
        public List<pWFGroupMappingParamModel> pWFGroupMapping { get; set; }
        public int pCompanyID { get; set; }
        public int pUserID { get; set; }
    }

    public class pWFGroupMappingParamModel
    {
        public int pTranDtlID { get; set; }
        public int pUserGroupID { get; set; }

    }
    public class CFG_WF_tblWorkFlowGrp
    {
        public long WFGroupID { get; set; }
        public string WFGroupName { get; set; }
        public long UserGroupID { get; set; }
        public string UserGroupName { get; set; }
        public bool Active { get; set; }
        public string CompanyID { get; set; }
        public DateTime CreatedDate { get; set; }
        public long CreatedUserID { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public long ModifiedUserID { get; set; }
        public List<CFG_WF_tblWFGroupMapping> WFGroupMapping { get; set; } = new List<CFG_WF_tblWFGroupMapping>();
    }

    public class CFG_WF_tblWFGroupMapping
    {
        public long WFGroupID { get; set; }
        public long TranDtlID { get; set; }
        public long UserGroupID { get; set; }
        public long CompanyID { get; set; }
        public DateTime CreatedDate { get; set; }
        public long CreatedUserID { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public long ModifiedUserID { get; set; }
    }
}
