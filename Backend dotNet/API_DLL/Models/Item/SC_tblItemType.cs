using System;
using System.Collections.Generic;

namespace MODELS_DLL.Models;

public partial class SC_tblItemType
{
    public long TypeID { get; set; }

    public string TypeCode { get; set; } = null!;

    public string TypePrefix { get; set; } = null!;

    public string TypeName { get; set; } = null!;

    public bool Active { get; set; }

    public long CompanyID { get; set; }
}
public class ItemTypeFilter
{
    public string? TypeName { get; set; } = null!;
    public string? TypeCode { get; set; } = null!;
    public string? TypePrefix { get; set; } = null!;
    public bool? Active { get; set; }
    public int? PageNumber { get; set; }
    public int? PageSize { get; set; }
    public bool? isCreateLog { get; set; }
}
public class DeleteTypeRequest
{
    public int TypeId { get; set; }
}
public class ITemTypeResult
{
    public List<SC_tblItemType> ItemTypeList { get; set; }
    public int TotalCount { get; set; }
}