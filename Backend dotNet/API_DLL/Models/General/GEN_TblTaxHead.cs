using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MODELS_DLL.Models;

public partial class GEN_tblTaxHead
{
    public long TaxID { get; set; }

    [Display(Name = "Tax Code")]
    public string TaxCode { get; set; } = null!;

    [Display(Name = "Tax Name")]
    public string TaxName { get; set; } = null!;

    [Display(Name = "Tax Type")]
    public string TaxType { get; set; } = null!;

    public bool Active { get; set; }

    public long CompanyID { get; set; }

    public DateTime CreatedDate { get; set; }

    public long CreatedUserID { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public long ModifiedUserID { get; set; }


    public virtual ICollection<GEN_tblTaxDetail> GEN_tblTaxDetails { get; set; } = new List<GEN_tblTaxDetail>();

}
public class TaxFilter
{
    [Display(Name = "Tax Code")]
    public string? TaxCode { get; set; } = null!;

    [Display(Name = "Tax Name")]
    public string? TaxName { get; set; } = null!;

    [Display(Name = "Tax Type")]
    public string? TaxType { get; set; } = null!;

    public bool? Active { get; set; }
    public int? PageNumber { get; set; }
    public int? PageSize { get; set; }
    public bool? isCreateLog { get; set; }
}