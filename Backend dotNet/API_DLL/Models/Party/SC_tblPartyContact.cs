using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MODELS_DLL.Models;

    public partial class SC_tblPartyContact
    {
        public long PartyContactID { get; set; }

        public string PartyContactCode { get; set; } = null!;

        public string PartyContactName { get; set; } = null!;

        public bool Active { get; set; }

        public string Designation { get; set; } = null!;

        public long DepartmentID { get; set; }

        public string ContactPhoneNumber { get; set; } = null!;

        public string ContactCellNumber { get; set; } = null!;

        public string Email { get; set; } = null!;

        public long CompanyID { get; set; }

        public long BranchID { get; set; }

        public DateTime CreatedDate { get; set; }

        public long CreatedUserID { get; set; }

        public DateTime ModifiedDate { get; set; }

        public long ModifiedUserID { get; set; }
    }


public class DeletePartyContactRequest
{
    public long PartyContactID { get; set; }
}
public partial class PartyContactFilter
{
    public string? PartyContactCode { get; set; } = null!;

    public string? PartyContactName { get; set; } = null!;

    public bool? Active { get; set; }

    public long? DepartmentID { get; set; }

    public string? ContactPhoneNumber { get; set; } = null!;

    public string? Email { get; set; } = null!;
    public long? BranchID { get; set; }

    public int? PageNumber { get; set; }

    public int? PageSize { get; set; }

    public bool? isCreatedLog { get; set; }
}
public partial class PartyContactListResult {
    public List<SC_tblPartyContact> PartyContacts { get; set; }
    public int TotalCount { get; set; }
}