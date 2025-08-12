using System;
using System.Collections.Generic;

namespace MODELS_DLL.Models;

public partial class SC_tblStockType
{
    public long StocktypeID { get; set; }

    public string StocktypeName { get; set; } = null!;

    public bool Active { get; set; }

    public long CompanyID { get; set; }

    public DateTime CreatedDate { get; set; }

    public long CreatedUserID { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public long ModifiedUserID { get; set; }
}

public partial class SC_tblStockTypeFilter
{
    public string? StocktypeName { get; set; }

    public bool? Active { get; set; }

    public int? PageNumber { get; set; }

    public int? PageSize { get; set; }

    public bool? isCreateLog { get; set; }
}

public partial class StockTypeListResult
{
    public List<SC_tblStockType> Stocktypes { get; set; }

    public int TotalCount { get; set; }
}

public class DeleteStockTypeRequest
{
    public long StocktypeID { get; set; }
}
