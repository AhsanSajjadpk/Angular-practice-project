using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace MODELS_DLL.Models;

public partial class SC_tblItem
{
    public long ItemID { get; set; }

    public string ItemCode { get; set; } = null!;

    public string ItemName { get; set; } = null!;

    public long TypeID { get; set; }

    public long UOMID { get; set; }

    public string Description { get; set; } = null!;

    public long RegTaxID { get; set; }

    public long UnRegTaxID { get; set; }

    public long SalesAccountID { get; set; }

    public long SaleReturnAccountID { get; set; }

    public long PurchaseAccountID { get; set; }

    public long PurchaseReturnAccountID { get; set; }
    public long SalesDiscountAccountID { get; set; }

    //public long SalesDiscount1AccountID { get; set; }

    //public long SalesDiscount2AccountID { get; set; }

    //public long SalesDiscount3AccountID { get; set; }

    //public long SalesDiscount4AccountID { get; set; }

    public long SalesDiscount5AccountID { get; set; }

    public long PurchaseDiscountAccountID { get; set; }

    public string OldCode { get; set; } = null!;

    public bool IsSaleable { get; set; }

    public bool IsPurchasable { get; set; }

    public bool IsService { get; set; }

    public string ItemTag { get; set; } = null!;

    public bool Active { get; set; }

    public long CompanyID { get; set; }

    public long ConsumptionAccountID { get; set; }
    public long COGSAccountID { get; set; }
    public long TransitAccountID { get; set; }
    public long BuyUOMID { get; set; }
    public long SellUOMID { get; set; }
    public long StoreUOMID { get; set; }
    public float BuytoStoreConversion { get; set; }
    public float StoretoSellConversion { get; set; }
    public bool BatchNumber { get; set; }
    public float ReorderQty { get; set; }
    public float ReorderLevel { get; set; }
    public bool RequiredQC { get; set; }
    public bool FixedAssetTag { get; set; }
    public long DefaultWarehouseID { get; set; }
    public long? ClassificationID { get; set; }
    public long? GroupID { get; set; }
    public long? CategoryID { get; set; }
    public string? HSCode { get; set; } = null!;
    public long? QuarantineWarehouseID { get; set; }
    public long? DamageWarehouseID { get; set; }
    public float? DecimalCount { get; set; }
    public float? DefaultTolerance { get; set; }
    public DateTime CreatedDate { get; set; }

    public long CreatedUserID { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public long ModifiedUserID { get; set; }
}


public class ItemDTO
{

    [Required]
    public string ItemName { get; set; } = null!;
    [Required]
    public string TypeName { get; set; }
    public string? ClassificationID { get; set; }
    [Required]
    public string UnitOfMeasure { get; set; }

    public string Description { get; set; } = null!;
    [Required]
    public string RegTax { get; set; }
    [Required]
    public string UnRegTax { get; set; }
    [Required]
    public string SalesAccount { get; set; }

    public string SaleReturnAccount { get; set; }
    [Required]
    public string PurchaseAccount { get; set; }

    public string PurchaseReturnAccount { get; set; }
    public string SalesDiscountAccount { get; set; }


    public string PurchaseDiscountAccount { get; set; }

    public string OldCode { get; set; } = null!;

    public bool IsSaleable { get; set; }

    public bool IsPurchasable { get; set; }

    public bool IsService { get; set; }

    public bool Active { get; set; }

    public string ConsumptionAccount { get; set; }
    public string COGSAccount { get; set; }
    public string TransitAccount { get; set; }
    public string BuyUOM { get; set; }
    public string SellUOM { get; set; }
    public string StoreUOM { get; set; }
    public float BuytoStoreConversion { get; set; }
    public float StoretoSellConversion { get; set; }
    public string DefaultWarehouse { get; set; }

    public string? ItemGroup { get; set; }
    public string? ItemCategory { get; set; }
    public string? HSCode { get; set; } = null!;
    public string? QuarantineWarehouse { get; set; }
    public string? DamageWarehouse { get; set; }
    public float? DecimalCount { get; set; }
    public float? DefaultTolerance { get; set; }

}
public class ItemFilter
{
    public string? ItemName { get; set; } = null!;
    public string? ItemCode { get; set; } = null!;
    public long? TypeID { get; set; }

    public bool? Active { get; set; }
    public int? PageNumber { get; set; }
    public int? PageSize { get; set; }
    public bool? isCreateLog { get; set; }
}
public class DeleteItemRequest
{
    public long TranId { get; set; }
}

public class ItemListResult
{
    public List<SC_tblItem> Items { get; set; }
    public int TotalCount { get; set; }
}
