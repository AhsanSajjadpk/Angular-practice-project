using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MODELS_DLL.Models;

    public partial class SC_tblPartyGroup
    {
        public long PartyGroupID { get; set; }

        public string PartyGroupName { get; set; } = null!;

        public bool Active { get; set; }

        public long CompanyID { get; set; }

        public long BranchID { get; set; }

        public DateTime CreatedDate { get; set; }

        public long CreatedUserID { get; set; }

        public DateTime ModifiedDate { get; set; }

        public long ModifiedUserID { get; set; }
    }

public class DeletePartyGroupRequest
{
    public long PartyGroupID { get; set; }
}
public class SC_tblPartyGroupFilter
{
    public string? PartyGroupName { get; set; }
    public bool? Active { get; set; }
    public int? BranchID { get; set; }
    public int? PageNumber { get; set; }
    public int? PageSize { get; set; }
    public bool? isCreatedLog { get; set; }
}
public class PartyGroupListResult
{
    public List<SC_tblPartyGroup> PartyGroups { get; set; }
    public int TotalCount { get; set; }
}
