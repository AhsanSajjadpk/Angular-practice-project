using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MODELS_DLL.Models;

    public partial class SC_tblTransporter
    {
        public long TranID { get; set; }

        public string TransporterCode { get; set; }

        public string TransporterName { get; set; } = null!;

        public string ContactPerson { get; set; } = null!;

        public string PhoneNumber { get; set; } = null!;

        public string Email { get; set; } = null!;

        public string Address { get; set; } = null!;

        public long City { get; set; }

        public string Gst_number { get; set; } = null!;

        public bool IsActive { get; set; }

        public long CreatedUserID { get; set; }

        public DateTime CreatedDate { get; set; }

        public long ModifiedUserID { get; set; }

        public DateTime ModifiedDate { get; set; }

        public string Narration { get; set; } = null!;
        public long CompanyID { get; set; }

    }

    public class DeleteTransportRequest
    {
        public long TranID { get; set; }
    }

    public class TransporterFilter
    {
        public string? TransporterCode { get; set; }
        public string? TransporterName { get; set; }
        public string? ContactPerson { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }
        public long? City { get; set; }
        public bool? Active { get; set; }
        public int? PageNumber { get; set; }
        public int? PageSize { get; set; }
        public bool? isCreatedLog { get; set; }

}

public class TransporterListResult
{
    public List<SC_tblTransporter> Transporters { get; set; }
    public int TotalCount { get; set; }
}
