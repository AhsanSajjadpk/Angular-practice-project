using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MODELS_DLL.Models;

    public partial class GEN_tblRegion
    {
        public int RegionID { get; set; }

        public string RegionName { get; set; } = null!;

        public string Description { get; set; } = null!;

        public bool Active { get; set; }

        public long CountryID { get; set; }

        public long CityID { get; set; }

        public long CompanyID { get; set; }

        public long BranchID { get; set; }

        public DateTime CreatedDate { get; set; }

        public long CreatedUserID { get; set; }

        public DateTime ModifiedDate { get; set; }

        public long ModifiedUserID { get; set; }
    }

    public class RegionFilter
    {
        public string? RegionName { get; set; }
        public string? BranchName { get; set; }
        public string? CityName { get; set; }
        public bool? Active { get; set; }
        public int? PageNumber { get; set; }
        public int? PageSize { get; set; }
    public bool? isCreateLog { get; set; }

}
public partial class RegionListResult
{

    public List<GEN_tblRegion> Region { get; set; }
    public int TotalCount { get; set; }
}


public class DeleteRegionRequest
{
    public int RegionID { get; set; }
}