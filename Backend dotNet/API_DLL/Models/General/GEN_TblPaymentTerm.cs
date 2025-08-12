using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace MODELS_DLL.Models;

public partial class GEN_tblPaymentTerm
{
    public int PaymentTermID { get; set; }

    public string PaymentTermCode { get; set; } = null!;

    public string PaymentTermName { get; set; } = null!;

    public int CreditDays { get; set; }

    public bool Active { get; set; }

    public int CompanyID { get; set; }

    public DateTime CreatedDate { get; set; }

    public long CreatedUserID { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public long ModifiedUserID { get; set; }
    [NotMapped]
    public bool? IsInUse { get; set; }
}
public class DeletePaymentTermRequest
{
    public long paymentTermId { get; set; }
}

public class PaymentTermFilter
{
    public string? PaymentTermCode { get; set; } = null!;

    public string? PaymentTermName { get; set; } = null!;

    public bool? Active { get; set; }
    public int? PageNumber { get; set; }
    public int? PageSize { get; set; }
    public bool? isCreateLog { get; set; }

}
public class PeymentTermResult
{
    public List<GEN_tblPaymentTerm> PaymentTerms { get; set; }
    public int TotalCount { get; set; }
}
