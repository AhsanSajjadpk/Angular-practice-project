using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MODELS_DLL.Models.Purchase
{
    public class SC_tblPurGoodReceiptdetail
    {

        public long TranID { get; set; }


        public long TranDtlID { get; set; }

        [Required]
        [StringLength(50)]
        public string TransactionID { get; set; }

        public DateTime TransactionDate { get; set; }

        public long? GPID { get; set; }

        public long? GPDtlID { get; set; }

        public long POID { get; set; }

        public long PODtlID { get; set; }

        public long WarehouseID { get; set; }

        public DateTime DeliveryDate { get; set; }

        public double CommissionRate { get; set; }

        public double CommissionPerPiece { get; set; }

        public double CommissionAmount { get; set; }

        public long ItemID { get; set; }

        [StringLength(50)]
        public string? BatchNumber { get; set; }

        [StringLength(50)]
        public string? SubBatchNumber1 { get; set; }

        [StringLength(50)]
        public string? SubBatchNumber2 { get; set; }

        public DateTime? Mfgdate { get; set; }

        public DateTime? Expdate { get; set; }

        public long? StockTypeID { get; set; }

        public double BaseQuantity { get; set; }

        public double BaseQuantityUoMID { get; set; }

        public double Conversion { get; set; }

        public double Quantity { get; set; }

        public double QuantityUoMID { get; set; }

        public double GrossWeight { get; set; }

        public double TareWeight { get; set; }

        public double Quantityremain { get; set; }

        public double BaseQuantityremain { get; set; }

        public double Rate { get; set; }

        public double TotalBaseAmount { get; set; }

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

        public double DiscountedAmount { get; set; }
        public long TaxID { get; set; }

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

        public double InclTaxAmount { get; set; }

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

        public double GrossAmount { get; set; }

        public long BranchID { get; set; }

        public long CompanyID { get; set; }

    }
}
