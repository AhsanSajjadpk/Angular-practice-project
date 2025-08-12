using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MODELS_DLL.Models;

    public partial class GEN_tblZone
    {
        public int ZoneID { get; set; }

        public string ZoneName { get; set; } = null!;

        public string Description { get; set; } = null!;

        public int RegionID { get; set; }

        public bool Active { get; set; }

        public long CompanyID { get; set; }

        public long BranchID { get; set; }

        public DateTime CreatedDate { get; set; }

        public long CreatedUserID { get; set; }

        public DateTime ModifiedDate { get; set; }

        public long ModifiedUserID { get; set; }
    }

    public class ZoneFilter
    {
        public string? ZoneName { get; set; }
        public string? BranchName { get; set; }
        public string? Region { get; set; }
        public bool? Active { get; set; }
        public int? PageNumber { get; set; }
        public int? PageSize { get; set; }
        public bool? isCreateLog { get; set; }

    }

public class ZoneListResult
{
    public List<GEN_tblZone> Zones { get; set; }
    public int TotalCount { get; set; }
}
public class DeleteZoneRequest
{
    public int ZoneID { get; set; }
}