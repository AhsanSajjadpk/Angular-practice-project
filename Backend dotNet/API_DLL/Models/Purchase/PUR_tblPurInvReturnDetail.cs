using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MODELS_DLL.Models.Purchase
{
    public class PUR_tblPurInvReturnDetail
    {
        public long TranDtlID { get; set; }

        public long? TranID { get; set; }

        [MaxLength(50)]
        public string TransactionID { get; set; }

        public DateTime? TransactionDate { get; set; }

        public long? WarehouseID { get; set; }

        public DateTime? DeliveryDate { get; set; }

        public long? ItemID { get; set; }

        [MaxLength(50)]
        public string BatchNumber { get; set; }

        [MaxLength(50)]
        public string SubBatchNumber1 { get; set; }

        [MaxLength(50)]
        public string SubBatchNumber2 { get; set; }

        public DateTime? Mfgdate { get; set; }

        public DateTime? Expdate { get; set; }

        public long? StockTypeID { get; set; }

        public double? GRNBaseQuantity { get; set; }

        public double BaseQuantityReturn { get; set; }

        public double? BaseQuantityUoMID { get; set; }

        public double? Conversion { get; set; }

        public double? GRNQuantity { get; set; }

        public double? GRNQuantityUoMID { get; set; }

        public double? QuantityReturn { get; set; }

        public double? GrossWeight { get; set; }

        public double? TareWeight { get; set; }

        public double Rate { get; set; }

        public double? TotalBaseAmount { get; set; }

        public double? Amount { get; set; }

        public double? ChangedAmount { get; set; }

        public double? DiscountRate1 { get; set; }
        public double Discount1 { get; set; }

        public double? DiscountRate2 { get; set; }
        public double Discount2 { get; set; }

        public double? DiscountRate3 { get; set; }
        public double Discount3 { get; set; }

        public double? DiscountRate4 { get; set; }
        public double Discount4 { get; set; }

        public double? DiscountRate5 { get; set; }
        public double Discount5 { get; set; }

        public double? DiscountedAmount { get; set; }
        public long TaxID {  get; set; }
        public double? TaxRate1 { get; set; }
        public double Tax1 { get; set; }

        public double? TaxRate2 { get; set; }
        public double Tax2 { get; set; }

        public double? TaxRate3 { get; set; }
        public double Tax3 { get; set; }

        public double? TaxRate4 { get; set; }
        public double Tax4 { get; set; }

        public double? TaxRate5 { get; set; }
        public double Tax5 { get; set; }

        public double? InclTaxAmount { get; set; }

        public double? ChargesRate1 { get; set; }
        public double? Charges1 { get; set; }

        public double? ChargesRate2 { get; set; }
        public double? Charges2 { get; set; }

        public double? ChargesRate3 { get; set; }
        public double? Charges3 { get; set; }

        public double? ChargesRate4 { get; set; }
        public double? Charges4 { get; set; }

        public double? ChargesRate5 { get; set; }
        public double? Charges5 { get; set; }

        public double? GrossAmount { get; set; }

        public double? ChangedGrossAmount { get; set; }

        public long? BranchID { get; set; }

        public long? CompanyID { get; set; }


    }
}
