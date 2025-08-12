using System;
using System.Collections.Generic;

namespace MODELS_DLL.Models;

public partial class CFG_tblActiveUserSessions
{
    public long UserID { get; set; }
    public long CompanyID { get; set; }
    public long ConnectionID { get; set; }
    public DateTime LoginTime { get; set; }

}
