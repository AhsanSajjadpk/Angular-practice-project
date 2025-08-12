using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MODELS_DLL.Models.WorkFlow
{
    public class WorkFlowUtilityModel
    {
    }

    public class UserInfo
    {
        public long UserID { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public string UserFullName { get; set; }
    }

    public class WFEmailSchema
    {
        public string RefTransactionID { get; set; } = string.Empty;
        public long TranID { get; set; }
        public long WorkFlowGroupID { get; set; }
        public int WFID { get; set; }
        public long TaskID { get; set; }
        public long EmailID { get; set; }
        public long UserID { get; set; }
        public long CompanyID { get; set; }
        public long TemplateID { get; set; }
        public long WFGroupID { get; set; }
        public long UserGroupID { get; set; }
        public string TaskType { get; set; }
    }

    public class EmailInfo
    {
        public string RefTransactionId { get; set; }
        public long TranId { get; set; }
        public long WFId { get; set; }
        public long EmailID { get; set; }
        public long UserID { get; set; }
        public long CompanyID { get; set; }
    }

    public class EmailUserInfo
    {
        public long UserID { get; set; }
        public string Email { get; set; } = string.Empty;
        public string UserFullName { get; set; } = string.Empty;
        public int LanguageID { get; set; } = 1;
    }

    public class EmailMessage
    {
        public string From { get; set; } = string.Empty;
        public string To { get; set; } = string.Empty;
        public string Subject { get; set; } = string.Empty;
        public string Body { get; set; } = string.Empty;
    }

    public class EmailTemplateResult
    {
        public string Subject { get; set; } = string.Empty;
        public string TemplateText { get; set; } = string.Empty;
    }

    public class EmailSchema
    {
        public string FromEmail { get; set; } = string.Empty;
        public string Recepient { get; set; } = string.Empty;
        public string EmailSubject { get; set; } = string.Empty;
        public string EmailText { get; set; } = string.Empty;
    }

    public class JobModel
    {
        public long JobID { get; set; }
        public string JobType { get; set; } = string.Empty;
    }

    public class JobData
    {
        public string JobType { get; set; }
        public int NextJobID { get; set; }
        public int TemplateID { get; set; }
        public string RoutingType { get; set; }
        public string WFCondition { get; set; }
    }

    public class JobInfo
    {
        public string JobType { get; set; }
        public int JobID { get; set; }
        public int TemplateID { get; set; }
        public string RefTransactionID { get; set; }
        public long TranID { get; set; }
        public long WorkFlowGroupID { get; set; }
        public int WFID { get; set; }
        public long CompanyID { get; set; }
    }

    public class TaskRoute
    {
        public int NextTaskID { get; set; }
        public string RouteCondition { get; set; }
    }
}
