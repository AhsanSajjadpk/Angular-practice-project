using System;
using System.Collections.Generic;

namespace MODELS_DLL.Models;

public partial class vw_GL_ChartOfAccountLevel7
{
    public string? Level1AccountCode { get; set; }

    public string Level1AccountName { get; set; } = null!;

    public string? Level2AccountCode { get; set; }

    public string Level2AccountName { get; set; } = null!;

    public string? Level3AccountCode { get; set; }

    public string Level3AccountName { get; set; } = null!;

    public string? Level4AccountCode { get; set; }

    public string Level4AccountName { get; set; } = null!;

    public string? Level5AccountCode { get; set; }

    public string Level5AccountName { get; set; } = null!;

    public string? Level6AccountCode { get; set; }

    public string Level6AccountName { get; set; } = null!;

    public string? AccountCode { get; set; }

    public string AccountName { get; set; } = null!;

    public long CompanyID { get; set; }

    public long AccountCategoryID { get; set; }
}
