using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MODELS_DLL.Models
{
    public partial class HR_tblEmployee
    {
        public long EmployeeID { get; set; }

        public string EmployeeName { get; set; } = null!;

        public int? EmployeeType { get; set; }   // 1 = Sales, 2 = Purchase, 3 = Both

        public int? CommissionType { get; set; } // 1 = Per Qty, 2 = Per Pack, 3 = Amount

        public float CommissionRate { get; set; }

        public bool Active { get; set; }

        public long CompanyID { get; set; }

        public long BranchID { get; set; }

        public DateTime CreatedDate { get; set; }

        public long CreatedUserID { get; set; }

        public DateTime ModifiedDate { get; set; }

        public long ModifiedUserID { get; set; }
    }

    public class DeleteEmployeeRequest
    {
        public long EmployeeID { get; set; }
    }

    public class EmployeeFilter
    {
        public string? EmployeeName { get; set; }
        public string? EmployeeType { get; set; }
        public string? CommissionType { get; set; }
        public decimal CommissionRate { get; set; }
        public string? BranchName { get; set; }
        public bool? Active { get; set; }
        public int? PageNumber { get; set; }
        public int? PageSize { get; set; }
        public bool? isCreateLog { get; set; }
    }
}
