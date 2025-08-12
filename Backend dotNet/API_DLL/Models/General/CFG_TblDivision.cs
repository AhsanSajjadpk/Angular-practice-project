using System;
using System.Collections.Generic;

namespace MODELS_DLL.Models;

public partial class CFG_tblDivision
{
    public long DivisionID { get; set; }

    public string DivisionCode { get; set; } = null!;

    public string DivisionName { get; set; } = null!;

    public string Address { get; set; } = null!;

    public string Telephone { get; set; } = null!;

    public string Fax { get; set; } = null!;

    public string NTN { get; set; } = null!;

    public string STRN { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string POBox { get; set; } = null!;

    public string LogoURL { get; set; } = null!;

    public bool Active { get; set; }

    public long CompanyID { get; set; }

    public DateTime CreatedDate { get; set; }

    public long CreatedUserID { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public long ModifiedUserID { get; set; }
}
