using System;
using System.Collections.Generic;

namespace MODELS_DLL.Models;

public partial class CFG_tblSystemLog
{
    public long TranID { get; set; }

    public long ReferenceID { get; set; }

    public long FeatureID { get; set; }

    public long UserID { get; set; }

    public string AccessFrom { get; set; } = null!;

    public DateOnly AccessDate { get; set; }

    public string AccessTime { get; set; } = null!;

    public string Info { get; set; } = null!;

    public string HeaderInfo { get; set; } = null!;

    public string DetailInfo { get; set; } = null!;

    public long ActivityID { get; set; }

    public string LogType { get; set; } = null!;

    public long CompanyID { get; set; }
}
public class LogResult
{
    public List<SystemLogDTO> LogList { get; set; }
    public int TotalCount { get; set; }
}
public class SystemLogDTO
{
    public long TranID { get; set; }
    public long ReferenceID { get; set; }
    public string AccessFrom { get; set; }
    public string AccessDate { get; set; }
    public string AccessTime { get; set; }
    public string Info { get; set; }
    public string HeaderInfo { get; set; }
    public string DetailInfo { get; set; }
    public long ActivityID { get; set; }
    public string LogType { get; set; }
    public long CompanyID { get; set; }
    public string UserName { get; set; }
    public string FeatureName { get; set; }
    public string ActivityName { get; set; }
    public long FeatureId { get; set; }
}
public class SystemLogDTOFilter
{
    public string? AccessFrom { get; set; }
    public string? AccessDate { get; set; }
    public string? Info { get; set; }
    public string? UserName { get; set; }
    public string? FeatureName { get; set; }
    public string? ActivityName { get; set; }
    public string? Type { get; set; }
    public long? FeatureId { get; set; }

    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public bool? isCreateLog { get; set; }
}
public class SystemLogFilter
{

    public string? purpose { get; set; }
    public string? logtype { get; set; }
    public string? username { get; set; }
    public string? featurename { get; set; }
    public string? activity { get; set; }
    public string? accessFrom { get; set; }
    public string? info { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public int? userid { get; set; }

    public int? PageNumber { get; set; }

    public int? PageSize { get; set; }
}
