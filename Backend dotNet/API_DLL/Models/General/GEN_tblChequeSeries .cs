using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MODELS_DLL.Models;

    public class GEN_tblChequeSeries
    {
        public int TranID { get; set; }
        public string TransactionID { get; set; }
        public DateTime TransactionDate { get; set; }
        public long BankID { get; set; }
        public string ChequePrefix { get; set; }
        public string ChequeNo { get; set; }
        public string Remarks { get; set; }
        public bool IsCancel { get; set; }
        public bool IsUsed { get; set; }
        public bool Active { get; set; }
        public long CompanyID { get; set; }
        public DateTime CreatedDate { get; set; }
        public long CreatedUserID { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public long? ModifiedUserID { get; set; }
    }

    public class GEN_tblChequeSeriesDTO
    {
        public string TransactionID { get; set; }
        public string ChequePrefix { get; set; }
        public long BankID { get; set; }
        public bool Active { get; set; }
        public long CompanyID { get; set; }
        public string StartChequeNo { get; set; }
        public string EndChequeNo { get; set; }
    }

public class ChequeSeriesDTOFilter
{
    public string? TransactionID { get; set; }
    public string? ChequePrefix { get; set; }
    public long? BankID { get; set; }
    public string? StartChequeNo { get; set; }
    public string? EndChequeNo { get; set; }
    public int? PageNumber { get; set; }
    public int? PageSize { get; set; }
    public bool? isCreateLog { get; set; }
}
public class ChequeSeriesFilter
{
    public string? TransactionID { get; set; }
}