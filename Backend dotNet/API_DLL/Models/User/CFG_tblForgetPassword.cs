using System;
using System.Collections.Generic;

namespace MODELS_DLL.Models;

public partial class CFG_tblForgetPassword
{
    public long ForgetPasswordID { get; set; }

    public string? Email { get; set; }

    public string? _2FA { get; set; }

    public DateTime? createdOn { get; set; }
}
