using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MODELS_DLL.Models.WorkFlow
{
    public class pTemplateParamModel 
    {
        public int pTemplateID { get; set; }
        public string pTemplateName { get; set; }
        public string pTemplateMethod { get; set; }
        public string pTemplateType { get; set; }
        public bool pActive { get; set; }
        public pTemplateDetailParamModel pTemplateDetail { get; set; } = null;
        public int pCompanyID { get; set; }
        public int pUserID { get; set; }
    }

    public class pTemplateDetailParamModel
    {
        public int pTranDtlID { get; set; }
        public string pSubject { get; set; }
        public string pDescription { get; set; }
    }

    public class CFG_tblTemplate
    {
        public long TemplateID { get; set; }
        public string TemplateName { get; set; }
        public string TemplateMethod { get; set; }
        public string TemplateMethodName { get; set; }
        public string TemplateType { get; set; }
        public string TemplateTypeName { get; set; }
        public bool Active { get; set; }
        public long CompanyID { get; set; }
        public DateTime CreatedDate { get; set; }
        public long CreatedUserID { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public long ModifiedUserID { get; set; }
        public CFG_tblTemplateDetail TemplateDetail { get; set; } = new CFG_tblTemplateDetail();
    }

    public class CFG_tblTemplateDetail
    {
        public long TranDtlID { get; set; }
        public long TemplateID { get; set; }
        public string Subject { get; set; }
        public string Text { get; set; }
    }
}
