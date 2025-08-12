using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MODELS_DLL.Models;

public partial class SC_tblDrCrHead
{
    public long TranID { get; set; }

    public string TransactionID { get; set; }

    public DateTime TransactionDate { get; set; }

    public long BranchID { get; set; }

    public long DivisionID { get; set; }

    public long DocumentTypeID { get; set; }
    public string Type { get; set; }

    public string Nature { get; set; } = null!;

    public long PartyID { get; set; }

    public string ReferenceNo { get; set; } = null!;

    public DateTime? ReferenceDate { get; set; }

    public string Remarks { get; set; } = null!;

    public long CurrencyID { get; set; }

    public double ExchangeRate { get; set; }

    public double TotalAmount { get; set; }

    public double TotalBaseAmount { get; set; }
    public double TotalTaxAmount1 { get; set; }
    public double TotalTaxAmount2 { get; set; }
    public double TotalTaxAmount3 { get; set; }
    public double TotalTaxAmount4 { get; set; }
    public double TotalTaxAmount5 { get; set; }
    public double TotalNetAmount { get; set; }
    public double RemainingAmount { get; set; }

    public long VoucherTranID { get; set; }

    public bool PostedTag { get; set; }

    public DateTime CreatedDate { get; set; }

    public long CreatedUserID { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public long ModifiedUserID { get; set; }

    public long CompanyID { get; set; }
    public string? VoucherNo { get; set; }
    public virtual ICollection<SC_tblDrCrDetail> SC_tblDrCrDetails { get; set; } = new List<SC_tblDrCrDetail>();
}
public class DrCrHeadFilter
{
    public string? TransactionID { get; set; }
    public string? Type { get; set; }
    public string? Nature { get; set; } = null!;
    public bool? PostedTag { get; set; }
    public int? PageNumber { get; set; }
    public int? PageSize { get; set; }
    public bool? isCreateLog { get; set; }
}


public class DebitCreditDTO
{
    [Required]
    public string DocumentType { get; set; }
    [Required]
    public string BranchName { get; set; }
    [Required]
    public string PartyName { get; set; }

    [Required]
    public string CurrencyName { get; set; }
    public double ExchangeRate { get; set; }
    public string RefNo { get; set; }

    public DateTime? RefDate { get; set; }

    public string Remarks { get; set; } = null!;
    [Required]
    public DateTime TransactionDate { get; set; }
    public DateTime DueDate { get; set; }
    [Required]
    public double TotalAmount { get; set; }
    [Required]
    public double TotalGrossAmount { get; set; }

    public DateTime DeliveryDate { get; set; }
    [Required]
    public string CostCenter { get; set; }
    [Required]
    public string ProjectName { get; set; }

    public string ItemCode { get; set; }
    [Required]
    public string ItemName { get; set; }

    [Required]
    public string Nature { get; set; }

    public string Description { get; set; } = null!;
    [Required]
    public double Quantity { get; set; }
    [Required]
    public double Rate { get; set; }
    [Required]
    public double Amount { get; set; }
    public double DiscountRate1 { get; set; }
    public double Discount1 { get; set; }
    public double DiscountRate2 { get; set; }
    public double Discount2 { get; set; }
    public double DiscountRate3 { get; set; }
    public double Discount3 { get; set; }
    public double DiscountRate4 { get; set; }
    public double Discount4 { get; set; }
    public double DiscountRate5 { get; set; }
    public double Discount5 { get; set; }
    public string TaxName { get; set; }
    public double TaxRate1 { get; set; }
    public double Tax1 { get; set; }
    public double TaxRate2 { get; set; }
    public double Tax2 { get; set; }
    public double TaxRate3 { get; set; }
    public double Tax3 { get; set; }
    public double TaxRate4 { get; set; }
    public double Tax4 { get; set; }
    public double TaxRate5 { get; set; }
    public double Tax5 { get; set; }
    public double ChargesRate1 { get; set; }
    public double Charges1 { get; set; }
    public double ChargesRate2 { get; set; }
    public double Charges2 { get; set; }
    public double ChargesRate3 { get; set; }
    public double Charges3 { get; set; }
    public double ChargesRate4 { get; set; }
    public double Charges4 { get; set; }
    public double ChargesRate5 { get; set; }
    public double Charges5 { get; set; }
}
public class SalesPostingDTO
{
    public List<AccountPostingDTO> list { get; set; }
    public bool PostedTag { get; set; }
}
public class DeleteDrCrRequest
{
    public long TranID { get; set; }
}
public class DebitCreditResult
{
    public List<SC_tblDrCrHead> DebitCreditList { get; set; }
    public int TotalCount { get; set; }
}