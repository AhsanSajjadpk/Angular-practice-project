using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MODELS_DLL.Models.WorkFlow
{
    public class pUserGroupParamModel
    {
        public int pUserGroupID { get; set; }
        public string pUserGroupName { get; set; }
        public bool pActive { get; set; }
        public List<pUserGroupMappingParamModel> pUserGroupMapping { get; set; }
        public int pCompanyID { get; set; }
        public int pUserID { get; set; }
    }

    public class pUserGroupMappingParamModel
    {
        public int pTranDtlID { get; set; }
        public int pUserID { get; set; }
    }

    public class CFG_WF_tblUserGrp
    {
        public long UserGroupID { get; set; }
        public string UserGroupName { get; set; }
        public bool Active { get; set; }
        public long CompanyID { get; set; }
        public DateTime CreatedDate { get; set; }
        public long CreatedUserID { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public long ModifiedUserID { get; set; }
        public List<CFG_WF_tblUserGroupMapping> UserGroupMapping { get; set; } = new List<CFG_WF_tblUserGroupMapping>();
    }

    public class CFG_WF_tblUserGroupMapping
    {
        public long UserGroupID { get; set; }
        public long TranDtlID { get; set; }
        public long UserID { get; set; }
        public long CompanyID { get; set; }
        public DateTime CreatedDate { get; set; }
        public long CreatedUserID { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public long ModifiedUserID { get; set; }
    }
}
