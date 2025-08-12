using System;
using System.Collections.Generic;

namespace MODELS_DLL.Models;

public partial class GL_tblBeneficiary
{
    public long BeneficiaryID { get; set; }

    public string BeneficiaryCode { get; set; } = null!;

    public string BeneficiaryName { get; set; } = null!;

    public string Address { get; set; } = null!;

    public long CityID { get; set; }

    public string ContactNo { get; set; } = null!;

    public bool Active { get; set; }

    public long CompanyID { get; set; }
}
public class BeneficiaryFilter
{
    public string? BeneficiaryCode { get; set; } = null!;
    public string? BeneficiaryName { get; set; } = null!;
    public string? ContactNo { get; set; } = null!;
    public string? Address { get; set; } = null!;
    public bool? Active { get; set; }
    public int? PageNumber { get; set; }
    public int? PageSize { get; set; }
    public bool? isCreateLog { get; set; }
}
public class BeneficiaryResult
{
    public List<GL_tblBeneficiary> Beneficiaries { get; set; }
    public int TotalCount { get; set; }
}