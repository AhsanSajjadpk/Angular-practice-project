using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MODELS_DLL.Models;

    public partial class SC_tblItemCategory
    {
        public long CategoryID { get; set; }

        public string CategoryCode { get; set; } = null!;

        public string CategoryName { get; set; } = null!;

        public bool Active { get; set; }

        public long CompanyID { get; set; }
    }
public partial class ItemCategoryFilter
{
  

    public string? CategoryCode { get; set; } = null!;

    public string? CategoryName { get; set; } = null!;

    public bool? Active { get; set; }

    public long? CompanyID { get; set; }
    public int? PageNumber { get; set; }
    public int? PageSize { get; set; }
    public bool? isCreateLog { get; set; }
}
public class ItemCategoryListResult
{
    public List<SC_tblItemCategory> Categories { get; set; }
    public int? TotalCount { get; set; }
}
public class DeleteProductCategoryRequest
{
    public long CategoryID { get; set; }
}
