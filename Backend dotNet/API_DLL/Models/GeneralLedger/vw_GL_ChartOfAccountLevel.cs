using System;
using System.Collections.Generic;

namespace MODELS_DLL.Models;

public partial class vw_GL_ChartOfAccountLevel
{
    public int AccountLevel { get; set; }

    public string? FirstLevelAccountCode { get; set; }

    public string? SecondLevelAccountCode { get; set; }

    public string? ThirdLevelAccountCode { get; set; }

    public string? FourthLevelAccountCode { get; set; }

    public string? FifthLevelAccountCode { get; set; }

    public string? SixthLevelAccountCode { get; set; }

    public string? SeventhLevelAccountCode { get; set; }

    public string AccountType { get; set; } = null!;

    public long CompanyID { get; set; }

    public long AccountCategoryID { get; set; }
}
