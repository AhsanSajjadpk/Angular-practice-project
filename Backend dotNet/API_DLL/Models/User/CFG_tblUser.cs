using System;
using System.Collections.Generic;

namespace MODELS_DLL.Models;

public partial class CFG_tblUser
{
    public long UserID { get; set; }

    public string UserName { get; set; } = null!;

    public string UserFullName { get; set; } = null!;

    public string Password { get; set; } = null!;

    public long CustomeListID { get; set; }

    public string UserNature { get; set; } = null!;

    public long RoleID { get; set; }

    public string Email { get; set; } = null!;

    public long EmployeeID { get; set; }

    public long CustomerID { get; set; }

    public long SupplierID { get; set; }

    public DateTime? LastLoginDate { get; set; }

    public DateTime? LastPwdChangeDate { get; set; }

    public DateOnly ExpiryDate { get; set; }

    public string ExpiryComments { get; set; } = null!;

    public bool Disable { get; set; }

    public string DisableComments { get; set; } = null!;

    public bool Active { get; set; }
    public string? UserPicture { get; set; }

    public long CompanyID { get; set; }

    public long? CreatedUserID { get; set; }

    public DateTime CreationDate { get; set; }

    public long? ModifiedUserID { get; set; }

    public DateTime ModifiedDate { get; set; }
}
public class UserProfile
{
    public long UserID { get; set; }

    public string UserName { get; set; } = null!;

    public string UserFullName { get; set; } = null!;
    public string UserNature { get; set; } = null!;

    public long RoleID { get; set; }
    public string RoleTitle { get; set; }

    public string Email { get; set; } 

    public long EmployeeID { get; set; }

    public long CustomerID { get; set; }

    public long SupplierID { get; set; }
    public bool Disable { get; set; }

    public string DisableComments { get; set; } 

    public bool Active { get; set; }

    public long CompanyID { get; set; }
    public string CompanyName { get; set; }
    public DateOnly ExpiryDate { get; set; }

    public string ExpiryComments { get; set; }
    public string UserPicture { get; set; }
}

public class UserFilter
{
    public string? UserName { get; set; } = null!;
    public string? Email { get; set; }
    public long? RoleID { get; set; }
    public long? CustomeListID { get; set; }
    public bool? Active { get; set; }
    public int? PageNumber { get; set; }
    public int? PageSize { get; set; }
    public bool? isCreateLog { get; set; }
}
