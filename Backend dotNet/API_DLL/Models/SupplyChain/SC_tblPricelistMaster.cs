using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MODELS_DLL.Models
{
    public partial class SC_tblPricelistMaster
    {
        public long TranID { get; set; }

        public string TranType { get; set; }

        

        public string PriceListTitle { get; set; } = null!;

        public DateTime Effectfrom { get; set; }

        public DateTime Effectto { get; set; }

        public string Narration { get; set; } = null!;

        public long PartyID { get; set; }

        public bool Active { get; set; }

        public long CreatedUserID { get; set; }

        public DateTime CreatedDate { get; set; }

        public long ModifiedUserID { get; set; }

        public DateTime ModifiedDate { get; set; }

        public long CompanyID { get; set; }

        public long BranchID { get; set; }

        public long DivisionID { get; set; }
        public virtual ICollection<SC_tblPricelistDetail> SC_tblPricelistDetail { get; set; } = new List<SC_tblPricelistDetail>();

    }
    public class DeletePricelistRequest
    {
        public long ZoneID { get; set; }
    }
    public class PriceListFilter
    {
        public string? PriceListTitle { get; set; } = null!;

        public DateTime? Effectfrom { get; set; }

        public DateTime? Effectto { get; set; }
        public long? PartyID { get; set; }
        public int? PageNumber { get; set; }
        public int? PageSize { get; set; }
    }

    public class PriceListResult
    {
        public List<SC_tblPricelistMaster> PriceList { get; set; }
        public int TotalCount { get; set; }
    }
}
