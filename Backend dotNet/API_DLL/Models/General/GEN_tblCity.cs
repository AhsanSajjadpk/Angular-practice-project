
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MODELS_DLL.Models;

    public partial class GEN_tblCity
    {
        public int CityID { get; set; }

        public string CityName { get; set; } = null!;

        public string Description { get; set; } = null!;

        public int TerritoryID { get; set; }

        public bool Active { get; set; }

        public long CompanyID { get; set; }

        public long BranchID { get; set; }

        public DateTime CreatedDate { get; set; }

        public long CreatedUserID { get; set; }

        public DateTime ModifiedDate { get; set; }

        public long ModifiedUserID { get; set; }
    }

    public class CityFilter
    {
        public string? CityName { get; set; }
        public string? Territory { get; set; }
        public string? BranchName { get; set; }
        public bool? Active { get; set; }
        public int? PageNumber { get; set; }
        public int? PageSize { get; set; }
    public bool? isCreateLog { get; set; }
}
public class CityListResult
{
    public List<GEN_tblCity> Cities { get; set; }
    public int TotalCount { get; set; }
}


public class DeleteCityRequest
{
    public int CityID { get; set; }
}