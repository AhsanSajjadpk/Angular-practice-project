using System;
using System.Collections.Generic;

namespace MODELS_DLL.Models;

public partial class GEN_tblPaymentMode
{
    public long PaymentModeID { get; set; }

    public string PaymentModeCode { get; set; } = null!;

    public string PaymentModeName { get; set; } = null!;

    public string PaymentModeType { get; set; } = null!;

    public long AccountID { get; set; }

    public bool Active { get; set; }

    public long CompanyID { get; set; }

    public DateTime CreatedDate { get; set; }

    public long CreatedUserID { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public long ModifiedUserID { get; set; }
}
public class DeletePaymentModeRequest
{
    public long paymentModeId { get; set; }
}
public class PaymentModeFilter
{
    public string? PaymentModeName { get; set; } = null!;
    public string? PaymentModeType { get; set; } = null!;
    public bool? Active { get; set; }
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public bool? isCreateLog { get; set; }
}
public class PaymentModeResult
{
    public List<GEN_tblPaymentMode> PaymentModes { get; set; }
    public int TotalCount { get; set; }
}
