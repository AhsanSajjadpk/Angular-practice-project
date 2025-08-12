using System;
using System.Collections.Generic;

namespace MODELS_DLL.Models;

public partial class CFG_TblPwdHistory
{
    public long TranID { get; set; }

    public int SerialNo { get; set; }

    public long UserID { get; set; }

    public long CompanyID { get; set; }

    public string Password { get; set; }
    public DateTime PasswordDate { get; set; }
}
