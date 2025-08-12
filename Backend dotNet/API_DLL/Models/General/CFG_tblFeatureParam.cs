using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MODELS_DLL.Models
{
    public class pParamModel
    {
        public string pFeatureID { get; set; } = "";
        public string pFrx { get; set; } = "";
        public int pCompanyID { get; set; } = -1;
        public List<int> AccountsCategory { get; set; } = new List<int>();
        public string BetweenFromDate { get; set; } = "1900-01-01";
        public string BetweenToDate { get; set; } = "1900-01-01";
        public string pTxtDate { get; set; } = "1900-01-01";
        public int ChartOfAccount_from { get; set; } = -1;
        public int ChartOfAccount_to { get; set; } = -1;
        public int CostCenter_from { get; set; } = -1;
        public int CostCenter_to { get; set; } = -1;
        public List<int> Currency { get; set; } = new List<int>();
        public int OpeningBalanceOption { get; set; } = -1;
        public List<int> VoucherType { get; set; } = new List<int>();
        public List<int> Branch { get; set; } = new List<int>();
        public int AcCategoryFrom { get; set; } = -1;
        public int AcCategoryTo { get; set; } = -1;
        public int BranchIDFrom { get; set; } = -1;
        public int BranchIDTo { get; set; } = -1;
        public int pLevel { get; set; } = -1;
        public string pStatus { get; set; } = "";
        public List<string> pVNo { get; set; } = new List<string>();
        public int PartyIDFrom { get; set; } = -1;
        public int PartyIDTo { get; set; } = -1;
        public List<int> Party { get; set; } = new List<int>();
        public string pPartyType { get; set; } = "";
        public string pDocumentType { get; set; } = "";
        public List<int> pDocumentTypeList { get; set; } = new List<int>();
        public List<int> pItemList { get; set; } = new List<int>();
        public int ItemIDFrom { get; set; } = -1;
        public int ItemIDTo { get; set; } = -1;
        public string Nature { get; set; } = "";
        public int pNetOption { get; set; } = -1;
        public List<string> pTransactioNo { get; set; } = new List<string>();
        public List<int> pRoles { get; set; } = new List<int>();

    }

    public class pFeatureParamModel 
    {
        public long pParameterID { get; set; }
        public string pParameterTitle { get; set; }
        public string pParameterType { get; set; }
        public long pPMID { get; set; }
        public long pFeatureID { get; set; }
        public string pDefaultOperator { get; set; }
        public string pDefaultValue { get; set; }
        public long pSortIndex { get; set; }
        public string pCustomFillType { get; set; }
        public string pWhereClause { get; set; }

    }

    public class CFG_tblFeatureParam
    {
        public long ParameterID { get; set; }
        public string ParameterTitle { get; set; }
        public string ParameterType { get; set; }
        public string CustomFillType { get; set; }
    }

    public class CFG_tblFeatureColumn
    {
        public long FeatureColumnID { get; set; }
        public long FeatureID { get; set; }
        public string FeatureColumnName { get; set; }
        public string FeatureColumnTitle { get; set; }
        public string HeaderClasses { get; set; }
        public string BodyClasses { get; set; }
        public string FooterClasses { get; set; }
        public string ColumnWidth { get; set; }
        public long SortIndex { get; set; }
        public bool IsShowInSubTotal { get; set; }
        public bool IsShowInGrandTotal { get; set; }
        public bool IsGroupBy { get; set; }
        public bool IsVisible { get; set; }
    }
}
