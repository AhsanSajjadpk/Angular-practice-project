using System;
using System.Collections.Generic;

namespace MODELS_DLL.Models;

public partial class PUR_tblPurchaseInvoiceHead
{
    public long TranID { get; set; }
    public string TransactionID { get; set; }
    public long DocumentTypeID { get; set; }    

    public DateTime TransactionDate { get; set; }

    public long PartyID { get; set; }

    public long PaymentTermID { get; set; }

    public long PaymentModeID { get; set; }

    public long CurrencyID { get; set; }

    public double ExchangeRate { get; set; }

    public string RefNo { get; set; } = null!;

    public DateTime? RefDate { get; set; }

    public string BillNo { get; set; } = null!;

    public DateTime? BillDate { get; set; }

    public string Remarks { get; set; } = null!;

    public double TotalAmount { get; set; }

    public double BaseTotalAmount { get; set; }

    public double TotalDiscount1 { get; set; }

    public double TotalDiscount2 { get; set; }

    public double TotalDiscount3 { get; set; }

    public double TotalDiscount4 { get; set; }

    public double TotalDiscount5 { get; set; }

    public double TotalTax1 { get; set; }

    public double TotalTax2 { get; set; }

    public double TotalTax3 { get; set; }

    public double TotalTax4 { get; set; }

    public double TotalTax5 { get; set; }

    public double TotalCharges1 { get; set; }

    public double TotalCharges2 { get; set; }

    public double TotalCharges3 { get; set; }

    public double TotalCharges4 { get; set; }

    public double TotalCharges5 { get; set; }
    public double RemainingAmount { get; set; }
    public double TotalGrossAmount { get; set; }

    public long VoucherTranID { get; set; }

    public bool PostedTag { get; set; }

    public long BranchID { get; set; }

    public long CompanyID { get; set; }

    public DateTime CreatedDate { get; set; }

    public long CreatedUserID { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public long ModifiedUserID { get; set; }
    public string? VoucherNo { get; set; }

    public string? VehicleNumber { get; set; }
    public string? DriverName { get; set; }
    public string? DriverAdress { get; set; }
    public string? DriverContactNumber { get; set; }
    public float? CommissionRate { get; set; }
    public float? CommissionPerPiece { get; set; }
    public float? CommissionAmount { get; set; }
    public long? ReceiverWarehouseID { get; set; }
    public string? Status { get; set; }

    public virtual ICollection<PUR_tblPurchaseInvoiceDetail> PUR_tblPurchaseInvoiceDetails { get; set; } = new List<PUR_tblPurchaseInvoiceDetail>();

}
public class PurchaseInvoiceFilter
{
    public string? TransactionID { get; set; }
    public DateTime? DateFrom { get; set; }
    public DateTime? DateTo { get; set; }
    public string? PartyName { get; set; }
    public double? TotalGrossAmount { get; set; }
    public bool? PostedTag { get; set; }
    public int? PageNumber { get; set; }
    public int? PageSize { get; set; }
    public bool? isCreateLog { get; set; }
}
public class DeletePurchaseInvoiceRequest
{
    public long TranID { get; set; }
}