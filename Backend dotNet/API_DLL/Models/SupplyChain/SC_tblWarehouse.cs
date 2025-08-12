using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MODELS_DLL.Models;

    public partial class SC_tblWarehouse
    {
        public long WarehouseID { get; set; }
        public string WarehouseName { get; set; } = null!;
        public bool Active { get; set; }
        public bool ExpiryWHTag { get; set; }
        public bool DamageWHTag { get; set; }
        public long CompanyID { get; set; }
        public long BranchID { get; set; }
        public string Address { get; set; } = null!;
        public string OldCode { get; set; } = null!;
        public bool SubWarehouseTag { get; set; }
        public DateTime CreatedDate { get; set; }
        public long CreatedUserID { get; set; }
        public DateTime ModifiedDate { get; set; }
        public long ModifiedUserID { get; set; }
    }
public partial class WareHouseFilter
{
    public string? WarehouseName { get; set; } = null!;
    public bool? Active { get; set; }
    public bool? ExpiryWHTag { get; set; }
    public bool? DamageWHTag { get; set; }
    public long? CompanyID { get; set; }
    public int? PageNumber { get; set; }
    public int? PageSize { get; set; }
    public bool? isCreateLog { get; set; }
}
public class WarehouseListResult
{
    public List<SC_tblWarehouse> Warehouses { get; set; }
    public int TotalCount { get; set; }
}
public class DeleteWarehouseRequest
{
    public long WarehouseID { get; set; }
}