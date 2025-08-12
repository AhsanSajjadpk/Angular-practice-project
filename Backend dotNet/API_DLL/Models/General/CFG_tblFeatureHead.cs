using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace MODELS_DLL.Models;

public partial class CFG_tblFeatureHead
{
    public long FeatureID { get; set; }

    public string FeatureName { get; set; } = null!;

    public string? FeatureURL { get; set; } 

    public string RecordType { get; set; } = null!;

    public long ParentFeatureID { get; set; }

    public string FeatureType { get; set; } = null!;

    public string Description { get; set; } = null!;

    public string IconURL { get; set; } = null!;

    public int SortIndex { get; set; }

    public bool? Active { get; set; }
    public bool? IsWorkflow { get; set; }
    public string? ReportURL { get; set; }

    [NotMapped]
    public string? FeatureIdEnc { get; set; }
    [NotMapped]
    public string? FeatureURLEnc { get; set; }
    public string? ReportURLEnc { get; set; }

    public virtual CFG_tblCompanyFeature? CFG_tblCompanyFeature { get; set; }

    public virtual ICollection<CFG_tblFeatureDetail> CFG_tblFeatureDetails { get; set; } = new List<CFG_tblFeatureDetail>();
}
public class FeatureActivityRequest
{
    public long FeatureID { get; set; }
    public long ActivityID { get; set; }
}

public class FeatureActivitiesRequest
{
    public long FeatureID { get; set; }
    public List<long> ActivityIDs { get; set; }
}
public class FeatureRequest
{
    public List<long> FeatureID { get; set; }
}