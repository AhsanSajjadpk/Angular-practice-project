using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MODELS_DLL.Models;

    public partial class SC_tblItemClassification
    {

        public long ClassificationID { get; set; }

        public string ClassificationCode { get; set; } = null!;

        public string ClassificationName { get; set; } = null!;
        public bool Active { get; set; }

        public long CompanyID { get; set; }
   }
public partial class ItemClassificationFilter
{
    public string? ClassificationCode { get; set; } = null!;

    public string? ClassificationName { get; set; } = null!;
    public bool? Active { get; set; }

    public long? CompanyID { get; set; }
    public int? PageNumber { get; set; }
    public int? PageSize { get; set; }
    public bool? isCreateLog { get; set; }
}
public class ItemClassificationListResult
{
    public List<SC_tblItemClassification> Classifications { get; set; }
    public int? TotalCount { get; set; }
}
public class DeleteProductClassificationRequest
{
    public long ClassificationID { get; set; }
}
