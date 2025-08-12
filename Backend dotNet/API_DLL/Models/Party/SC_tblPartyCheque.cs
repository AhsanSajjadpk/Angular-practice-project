using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MODELS_DLL.Models
{
    public class SC_tblPartyCheque
    {
        public long TranID { get; set; }
        public long TranDtlID { get; set; }
        public long BankID { get; set; }
        public string ChequeNo { get; set; }
        public DateTime ChequeDate { get; set; }
        public bool CrossCheque { get; set; }
        public decimal Amount { get; set; }
        public bool IsAdvance { get; set; }
        public DateTime CreatedDate { get; set; }
        public long CreatedUserID { get; set; }
    }

}
