using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MODELS_DLL.Models
{
    public class CFG_tblDashboards
    {
        public long TranID { get; set; }
        public long FeatureID { get; set; }
        public int Row { get; set; }
        public int Col { get; set; }
        public long ChildFeatureID { get; set; }  // Nullable, assuming some rows might not have a value
        public string ColorScheme { get; set; }
    }

    public class DashboardTilesAndChartData 
    {
        public string Title { get; set; }
        public double Value { get; set; }
        public List<CustomersDetail> CustomersDetail { get; set; } = new List<CustomersDetail>();
        public List<ExpensesDetail> ExpensesDetail { get; set; } = new List<ExpensesDetail>();
        public List<ExpensesDetail> BanksDetail { get; set; } = new List<ExpensesDetail>();
        public List<ExpensesDetail> CashDetail { get; set; } = new List<ExpensesDetail>();
    }

    public class CustomersDetail
    {
        public string InvoiceNo { get; set; }
        public string InvoiceDate { get; set; }
        public string PartyCode { get; set; }
        public string PartyName { get; set; }
        public double Amount { get; set; }
    }

    public class ExpensesDetail
    {
        public string InvoiceNo { get; set; }
        public string InvoiceDate { get; set; }
        public string AccountCode { get; set; }
        public string AccountName { get; set; }
        public double Amount { get; set; }
    }
}
