using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace MODELS_DLL.Models;

public partial class GL_VoucherType
{
    public long VoucherTypeID { get; set; }

    public string VoucherTypeName { get; set; } = null!;

    public string VoucherPrefix { get; set; } = null!;

    public string VoucherCategory { get; set; } = null!;
    [NotMapped]
    public string? VoucherCategoryName { get; set; }
    [NotMapped]
    public bool? IsInUse { get; set; }

    public string EntryType { get; set; } = null!;

    public bool Active { get; set; }

    public string LastVoucherNumber { get; set; } = null!;

    public long DefaultAccountID { get; set; }

    public long DefaultCostCenterID { get; set; }

    public long DefaultCurrencyID { get; set; }

    public DateTime CreatedDate { get; set; }

    public long CreatedUserID { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public long ModifiedUserID { get; set; }

    public long CompanyID { get; set; }
}
public class VoucherTypeFilter
{
    public string? VoucherTypeName { get; set; } = null!;
    public string? VoucherCategory { get; set; } = null!;
    public string? EntryType { get; set; } = null!;
    public string? LastVoucherNumber { get; set; } = null!;

    public bool? Active { get; set; }
    public int? PageNumber { get; set; }
    public int? PageSize { get; set; }
    public bool? isCreateLog { get; set; }
}
public class VoucherTypeRequest
{
    public long VoucherTypeID { get; set; }
    public string? EntryType { get; set; }
    public int? PageNumber { get; set; }
    public int? RecordCount { get; set; }
}

