using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MODELS_DLL.Models.Company
{
    public class cls_CreateCompany
    {
        public virtual C_Currency currency { get; set; } = new C_Currency();
        public virtual C_Company company { get; set; } = new C_Company();
        public virtual C_Branch branch { get; set; } = new C_Branch();
        public virtual C_CompanyContract contract { get; set; } = new C_CompanyContract();

        //public virtual List<GL_ChartOfAccount>? objcoa { get; set; } = new List<GL_ChartOfAccount>();
        //public virtual List<GL_CostCenter>? objCostCenter { get; set; } = new List<GL_CostCenter>();
        
        //public virtual List<SC_tblItem>? objItems { get; set; } = new List<SC_tblItem>();
        //public virtual List<SC_tblParty>? objParty { get; set; } = new List<SC_tblParty>();
        //public virtual CFG_tblRole? objRole { get; set; } = new CFG_tblRole();
        //public virtual CFG_tblUser? objUser { get; set; } = new CFG_tblUser();

        //public virtual GEN_tblProject? objProject { get; set; } = new GEN_tblProject();
        //public virtual List<GEN_tblPaymentTerm>? objPaymentTerm { get; set; } = new List<GEN_tblPaymentTerm>();
        //public virtual List<GEN_tblPaymentMode>? objPaymentMode { get; set; } = new List<GEN_tblPaymentMode>();

    }

    public class C_Currency
    {  
        public string CurrencyName { get; set; }

        public string CurrencySymbol { get; set; }
        public double ExchangeRate { get; set; }
    }
    public class C_Company
    {
        public string CompanyName { get; set; }
        public string CompanyPin { get; set; }
        public string Address { get; set; }
        public string Telephone { get; set; }
        public string NTN { get; set; }
        public string STRN { get; set; }
        public string Email { get; set; }
        public string POBOX { get; set; }
        public string Website { get; set; }
        public string Fax { get; set; }
    }

    public class C_Branch
    {
        public string BranchPrefix { get; set; } = null!;
        public string BranchCode { get; set; } = null!;
        public string BranchName { get; set; } = null!;
        public string Address { get; set; }
        public string? Telephone { get; set; } = null!;
        public string? Email { get; set; } = null!;
        public string? STRN { get; set; } = null!;
        public string? NTN { get; set; } = null!;
        public string? FAX { get; set; }
        public string? POBox { get; set; }
    }
    public class C_CompanyContract
    {
        public string? ContractStartDate { get; set; }
        public string? ContractEndDate { get; set; }
    }
}
