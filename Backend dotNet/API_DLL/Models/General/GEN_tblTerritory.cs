using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MODELS_DLL.Models;

    public partial class GEN_tblTerritory
    {
        public int TerritoryID { get; set; }

        public string TerritoryName { get; set; } = null!;

        public string Description { get; set; } = null!;

        public int ZoneID { get; set; }

        public bool Active { get; set; }

        public long CompanyID { get; set; }

        public long BranchID { get; set; }

        public DateTime CreatedDate { get; set; }

        public long CreatedUserID { get; set; }

        public DateTime ModifiedDate { get; set; }

        public long ModifiedUserID { get; set; }
    }

    public class TerritoryFilter
    {
        public string? TerritoryName { get; set; }
        public string? Zone { get; set; }
        public string? BranchName { get; set; }
        public bool? Active { get; set; }
        public int? PageNumber { get; set; }
        public int? PageSize { get; set; }
        public bool? isCreateLog { get; set; }

}
public class TerritoryListResult
{
    public List<GEN_tblTerritory> Territories { get; set; }
    public int TotalCount { get; set; }
}


public class DeleteTerritoryRequest
{
    public int TerritoryID { get; set; }
}