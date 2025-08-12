using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace MODELS_DLL.Models;

public partial class CFG_tblBranch
{
    public long BranchID { get; set; }

    public string BranchCode { get; set; } = null!;

    public string BranchName { get; set; } = null!;

    public string BranchPrefix { get; set; } = null!;

    public string? Address { get; set; } = null!;

    public string? Telephone { get; set; } = null!;

    public string? Fax { get; set; } = null!;

    public string? STRN { get; set; } = null!;

    public string? NTN { get; set; } = null!;

    public string? Email { get; set; } = null!;

    public string? POBOX { get; set; } = null!;

    public string? LogoURL { get; set; } = null!;

    public bool? Active { get; set; }

    public long CompanyID { get; set; }

    public DateTime? CreatedDate { get; set; }

    public long CreatedUserID { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public long ModifiedUserID { get; set; }
    public bool? IsDefault { get; set; }
    [NotMapped]
    public bool? IsInUse { get; set; }
    public long WorkFlowGroupID { get; set; }
}
public class DeleteBranchRequest
{
    public long branchId { get; set; }
}

public class BranchFilter
{
    public string? BranchCode { get; set; } = null!;
    public string? BranchName { get; set; } = null!;
    public string? Telephone { get; set; } = null!;
    public string? Email { get; set; } = null!;
    public string? STRN { get; set; } = null!;
    public string? NTN { get; set; } = null!;
    public bool? Active { get; set; }
    public int? PageNumber { get; set; }
    public int? PageSize { get; set; }
    public bool? IsDefault { get; set; }
    public bool? isCreateLog { get; set; }
}
public class BranchResult
{
    public List<CFG_tblBranch> Branches { get; set; }
    public int TotalCount { get; set; }
}