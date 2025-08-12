using System;
using System.Collections.Generic;

namespace MODELS_DLL.Models;

public partial class CFG_tblUserPeriodSetting
{
    public long TranID { get; set; }

    public long PeriodID { get; set; }

    public long BranchID { get; set; }

    public long UserID { get; set; }

    public DateTime EntryFromDate { get; set; }

    public DateTime EntryToDate { get; set; }

    public long FeatureID { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public bool Active { get; set; }

    public long CompanyID { get; set; }
}
