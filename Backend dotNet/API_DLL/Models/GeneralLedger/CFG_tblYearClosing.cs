namespace MODELS_DLL.Models;

public partial class CFG_tblYearClosing
{
    public long TranID { get; set; }
    public DateTime TransactionDate { get; set; }
    public DateTime ClosingDate { get; set; }
    public long VoucherId { get; set; }
    public long BranchId { get; set; }
    public long CostCenterId { get; set; }
    public long CompanyId { get; set; }
    public DateTime CreatedDate { get; set; }
    public long CreatedUserId { get; set; }
    public DateTime ModifiedDate { get; set; }
    public long ModifiedUserId { get; set; }
    public string? BranchName { get; set; }
    public string? CostCenterName { get; set; }
    public string? VoucherNo { get; set; }
}

public class YearClosingRequest()
{
    public long TranID { get; set; }
    public DateTime ClosingDate { get; set; }
    public long VoucherTypeId { get; set; }
    public long AccountId { get; set; }
    public CFG_tblBranch[] Branches { get; set; }
    public GL_CostCenter[]? CostCenters { get; set; }
}
public class YearClosingFilter
{
    public long? VoucherId { get; set; }
    public DateTime? TransactionStartDate { get; set; }
    public DateTime? TransactiontEndDate { get; set; }
    public DateTime? ClosingStartDate { get; set; }
    public DateTime? ClosingEndDate { get; set; }

    public string? BranchName { get; set; }
    public string? CostCenterName { get; set; }

    public bool? Active { get; set; }
    public int? PageNumber { get; set; }
    public int? PageSize { get; set; }
    public bool? isCreateLog { get; set; }
}