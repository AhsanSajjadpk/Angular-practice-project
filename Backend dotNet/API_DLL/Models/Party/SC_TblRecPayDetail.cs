using System;
using System.Collections.Generic;

namespace MODELS_DLL.Models;

public partial class SC_tblRecPayDetail
{
    public long TranID { get; set; }

    public long TranDtlID { get; set; }

    public string TransactionID { get; set; }

    public DateTime TransactionDate { get; set; }

    public long BranchID { get; set; }

    public long DivisionID { get; set; }

    public long ProjectID { get; set; }

    public long CostCenterID { get; set; }

    public double Amount { get; set; }

    public long TaxID { get; set; }

    public double TaxableAmount1 { get; set; }

    public double TaxRate1 { get; set; }

    public double TaxAmount1 { get; set; }

    public double TaxableAmount2 { get; set; }

    public double TaxRate2 { get; set; }

    public double TaxAmount2 { get; set; }

    public double TaxableAmount3 { get; set; }

    public double TaxRate3 { get; set; }

    public double TaxAmount3 { get; set; }

    public double TaxableAmount4 { get; set; }

    public double TaxRate4 { get; set; }

    public double TaxAmount4 { get; set; }

    public double TaxableAmount5 { get; set; }

    public double TaxRate5 { get; set; }

    public double TaxAmount5 { get; set; }

    public double OtherDeduction1 { get; set; }

    public double OtherDeductionAccountID1 { get; set; }

    public double OtherDeduction2 { get; set; }

    public double OtherDeductionAccountID2 { get; set; }

    public double OtherDeduction3 { get; set; }

    public double OtherDeductionAccountID3 { get; set; }

    public double NetAmount { get; set; }
    public bool IsAdvancePayment { get; set; }
    public long CompanyID { get; set; }
}
