using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MODELS_DLL.Models.Messages
{
    public class CFG_tblMessage
    {
        public long TranID { get; set; }
        public string Type { get; set; }
        public long FeatureID { get; set; }
        public long RefID { get; set; }
        public string RefNo { get; set; }
        public string Message { get; set; }
        public string Recipient { get; set; }
        public string Status { get; set; }
        public long CompanyID { get; set; }
    }

    public class UnreadSummaryModel {
        public int SenderId { get; set; }
        public int UnreadCount { get; set; }
    }
}
