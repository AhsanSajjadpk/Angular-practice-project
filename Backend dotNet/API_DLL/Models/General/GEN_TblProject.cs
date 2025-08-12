using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace MODELS_DLL.Models;

public partial class GEN_tblProject
{
    public long ProjectID { get; set; }

    public string ProjectCode { get; set; } = null!;

    public string ProjectName { get; set; } = null!;

    public long? BranchID { get; set; }

    public long PartyID { get; set; }

    public double ProjectCost { get; set; }

    public DateTime StartTime { get; set; }

    public DateTime EndTime { get; set; }

    public bool Active { get; set; }

    public long CompanyID { get; set; }

    public DateTime CreatedDate { get; set; }

    public long CreatedUserID { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public long ModifiedUserID { get; set; }
    public bool? IsDefault { get; set; }
    [NotMapped]
    public bool? IsInUse { get; set; }
}
public class DeleteProjectRequest
{
    public long projectId { get; set; }
}
public class ProjectFilter
{
    public string? ProjectCode { get; set; } = null!;
    public string? ProjectName { get; set; } = null!;
    public double ProjectCost { get; set; }

    public DateTime? StartTime { get; set; }

    public DateTime? EndTime { get; set; }
    public bool? IsDefault { get; set; } 
    public bool? Active { get; set; }
    public int? PageNumber { get; set; }
    public int? PageSize { get; set; }
    public bool? isCreateLog { get; set; }
}