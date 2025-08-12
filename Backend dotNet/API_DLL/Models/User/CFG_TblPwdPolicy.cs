using System;
using System.Collections.Generic;

namespace MODELS_DLL.Models;

public partial class CFG_tblPwdPolicy
{
    public long TranID { get; set; }

    public int MinimumCharacter { get; set; }

    public int UpperCase { get; set; }

    public int LowerCase { get; set; }

    public int MinimumDigits { get; set; }

    public int SpecialCharacters { get; set; }

    public int IdenticalPasswordCount { get; set; }

    public int PasswordValidityDays { get; set; }

    public int FailedLoginAttempts { get; set; }

    public long CompanyID { get; set; }

    public DateTime CreatedDate { get; set; }

    public long CreatedUserID { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public long ModifiedUserID { get; set; }
}
