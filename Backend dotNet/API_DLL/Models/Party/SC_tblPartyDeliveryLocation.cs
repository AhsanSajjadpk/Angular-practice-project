using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MODELS_DLL.Models;
    public partial class SC_tblPartyDeliveryLocation
    {
        public long LocationID { get; set; }

        public string LocationName { get; set; } = null!;

        public bool Active { get; set; }

        public string DeliveryAddress { get; set; } = null!;

        public string PhoneNumber { get; set; } = null!;

        public string Email { get; set; } = null!;

        public long CityID { get; set; }

        public long PartyID { get; set; }

        public long DefaultTag { get; set; }

        public long PartyContactID { get; set; }

        public long CompanyID { get; set; }

        public long BranchID { get; set; }

        public DateTime CreatedDate { get; set; }

        public long CreatedUserID { get; set; }

        public DateTime ModifiedDate { get; set; }

        public long ModifiedUserID { get; set; }
    }
public class PartyDeliveryLocationFilter
{
    public string? LocationName { get; set; }
    public bool? Active { get; set; }
    public long? PartyID { get; set; }
    public long? CityID { get; set; }
    public long? BranchID { get; set; }
    public int? PageNumber { get; set; }
    public int? PageSize { get; set; }
    public bool? isCreatedLog { get; set; }
}

public class PartyDeliveryLocationListResult
{
    public List<SC_tblPartyDeliveryLocation> Locations { get; set; }
    public int TotalCount { get; set; }
}
public class DeleteLocationRequest
{
    public long LocationID { get; set; }
}