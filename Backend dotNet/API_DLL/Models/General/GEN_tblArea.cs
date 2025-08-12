using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MODELS_DLL.Models;
    public partial class GEN_tblArea
    {
        public int AreaID { get; set; }

        public string AreaName { get; set; } = null!;

        public string Description { get; set; } = null!;

        public int CityID { get; set; }

        public bool Active { get; set; }

        public long CompanyID { get; set; }

        public long BranchID { get; set; }

        public DateTime CreatedDate { get; set; }

        public long CreatedUserID { get; set; }

        public DateTime ModifiedDate { get; set; }

        public long ModifiedUserID { get; set; }
    }

    public class AreaFilter
    {
        public string? AreaName { get; set; }
        public string? BranchName { get; set; }
        public bool? Active { get; set; }
        public int? PageNumber { get; set; }
        public int? PageSize { get; set; }
        public bool? isCreateLog { get; set; } = true;

    }


public class AreaListResult
{
    public List<GEN_tblArea> Areas { get; set; }
    public int TotalCount { get; set; }
}

public class DeleteAreaRequest
{
    public int AreaID { get; set; }
}