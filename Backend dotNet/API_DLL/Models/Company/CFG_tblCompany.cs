using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Http;

namespace MODELS_DLL.Models;

public partial class CFG_tblCompany
{
    public long CompanyID { get; set; }

    public string CompanyName { get; set; } = null!;

    public string CompanyPin { get; set; } = null!;

    public string Address { get; set; } = null!;

    public long CurrencyID { get; set; }

    public bool Active { get; set; }

    public long CountryID { get; set; }

    public string Telephone { get; set; } = null!;

    public string Fax { get; set; } = null!;

    public string NTN { get; set; } = null!;

    public string STRN { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string POBox { get; set; } = null!;

    public string Website { get; set; } = null!;

    public string LogoURL { get; set; } = null!;

    public DateTime? CreatedDate { get; set; }

    public long? CreatedUserID { get; set; }

    public DateTime? ModifiedDate { get; set; }
    public long? ModifiedUserID { get; set; }
    public string? DefaultDateFormat { get; set; }

    public virtual ICollection<CFG_tblCompanyFeature> CFG_tblCompanyFeatures { get; set; } = new List<CFG_tblCompanyFeature>();
    public string? UC { get; set; }
}
public class ConfigRequest
{
    public string? Module { get; set; }
    public string? Type { get; set; }
}
public class CompanyLogoRequest()
{
    public long CompanyId { get; set; }
    public IFormFile Logo { get; set; }
}
public class CompanyFilter
{
    public string? CompanyName { get; set; } = null!;
    public string? CompanyPin { get; set; } = null!;
    public string? Telephone { get; set; } = null!;
    public string? Email { get; set; } = null!;
    public string? STRN { get; set; } = null!;
    public string? NTN { get; set; } = null!;
    public bool? Active { get; set; }
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public bool? isCreateLog { get; set; }
}
public class CompanyFeatureDto
{
    public long FeatureID { get; set; }
    public long CompanyID { get; set; }
    public string FeatureName { get; set; }
}
public class CompanyFeaturesResponse
{
    public long CompanyID { get; set; }
    public long FeatureID { get; set; }
    public string FeatureName { get; set; }
}
public class CompanyFeatureRequest
{
    public long CompanyID { get; set; }
    public long FeatureID { get; set; }
}
public class DeleteCompanyConfigRequest
{
    public int ConfigID { get; set; }
}
public class CompanyRequest
{
    public long CompanyID { get; set; }
}
public class CompanyContractRequest
{
    public long TranID { get; set; }
}