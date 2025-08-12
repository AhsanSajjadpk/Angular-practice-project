using System;
using System.Collections.Generic;

namespace MODELS_DLL.Models;

public partial class vw_GL_ChartOfAccountLevel2
{
    public string? Level1AccountCode { get; set; }

    public string Level1AccountName { get; set; } = null!;

    public string? AccountCode { get; set; }

    public string AccountName { get; set; } = null!;

    public long CompanyID { get; set; }

    public long AccountCategoryID { get; set; }
}
