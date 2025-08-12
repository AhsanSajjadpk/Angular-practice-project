using System;
using System.Collections.Generic;

namespace MODELS_DLL.Models;

public partial class CFG_tblUserMapping
{
    public long TranID { get; set; }

    public long UserID { get; set; }

    public long BranchID { get; set; }

    public long DivisionID { get; set; }

    public long WarehouseID { get; set; }

    public long DepartmentID { get; set; }

    public long VoucherTypeID { get; set; }

    public long MapUserID { get; set; }

    public long ItemTypeID { get; set; }

    public long PartyCategoryID { get; set; }
    public long? DocumentTypeID { get; set; }

    public long CompanyID { get; set; }
}

public partial class RightsMatrixUserWiseReport
{
    public string RoleTilte {get; set;}
    public string FeatureName {get; set;}
    public string FeatureType {get; set;}
    public string Description {get; set;}
    public bool CreateAllowed {get; set;}
    public bool DeleteAllowed {get; set;}
    public bool EditAllowed {get; set;}
    public bool ViewAllowed {get; set;} 
    public bool PrintAllowed {get; set;} 
    public bool ExportAllowed {get; set;}  
    public bool ImportAllowed {get; set;}
    public bool EmailAllowed {get; set;}   
    public bool CopyAllowed {get; set;}
    public bool DateSelectionAllowed {get; set;}  
    public bool UserLogAllowed {get; set;}
    public bool ExceptionLogAllowed {get; set;} 
    public bool test1Allowed { get;  set;}
}