using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MODELS_DLL.Models
{
    public partial class SC_tblPricelistDetail
    {
        public long TranID { get; set; }


        public long TranDtlID { get; set; } 

        public long ItemID { get; set; }

        public long ItemUoMID { get; set; }

        public float RetailPrice { get; set; }

        public float TradePrice { get; set; }

        public float Discountrate { get; set; }

        public float Discountperunit { get; set; }

        public string Remarks { get; set; } = null!;
    }
}
