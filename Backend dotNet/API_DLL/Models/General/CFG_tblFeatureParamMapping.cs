using System;
using System.Collections.Generic;

namespace MODELS_DLL.Models;

public partial class CFG_tblFeatureParamMapping
{
    public long PMID { get; set; }

    public long FeatureID { get; set; }

    public long ParameterID { get; set; }

    public string DefaultOperator { get; set; } = null!;
    public string WhereClause { get; set; } = "";

    public string DefaultValue { get; set; } = null!;

    public long SortIndex { get; set; }
}
