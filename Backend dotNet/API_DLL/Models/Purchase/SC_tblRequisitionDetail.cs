using System;

namespace MODELS_DLL.Models;

    public partial class SC_tblRequisitionDetail
    {
        public long TranID { get; set; }
        public long TransactionID { get; set; }
        public long TranDtlID { get; set; }
        public DateTime TransactionDate { get; set; }
        public long ItemID { get; set; }
        public string ItemDescription { get; set; }
        public double BaseQuantity { get; set; }
        public long QuantityUoMID { get; set; }
        public double Conversion { get; set; }
        public double Quantity { get; set; }
        public long PackUoMID { get; set; }
        public long PartyID { get; set; }
        public string Remarks { get; set; }
        public DateTime RequiredBy { get; set; }
        public long MRID { get; set; }
        public long MRDtlID { get; set; }
        public long BranchID { get; set; }
        public long CompanyID { get; set; }
    }

