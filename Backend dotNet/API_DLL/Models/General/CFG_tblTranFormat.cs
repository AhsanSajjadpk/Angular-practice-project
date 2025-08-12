using System;
using System.Collections.Generic;

namespace MODELS_DLL.Models;

public partial class CFG_tblTranFormat
{
    public long TranID { get; set; }

    public long FeatureID { get; set; }
    public long? DocumentTypeId { get; set; }


    public string TokenName { get; set; } = null!;

    public string TokenValue { get; set; } = null!;

    public string TokenType { get; set; } = null!;

    public int SortIndex { get; set; }

    public long CompanyID { get; set; }
}
