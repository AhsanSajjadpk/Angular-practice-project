using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MODELS_DLL.Models
{
    public class CFG_tblCompanyContract
    {
        public int TranID { get; set; }
        public int CompanyID { get; set; }
        public string ContractStartDate { get; set; }
        public string ContractEndDate { get; set; }
        public bool Active { get; set; }
        public string Remarks { get; set; }
        public DateTime? CreatedDate { get; set; } 
        public int? CreatedUserID { get; set; } 
        public DateTime? ModifiedDate { get; set; } = null!;
        public int? ModifiedUserID { get; set; } = null!;
        public bool IsGraceTimeAllowed { get; set; }
        public long GraceTime { get; set; }

    }
}
