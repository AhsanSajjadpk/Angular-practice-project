using System.Data;
using System.Data.SqlClient;
using BL_DLL.Controller.GeneralLedger;
using BL_DLL.General;
using Dapper;
using ERP_BLL.Classes;
using MODELS_DLL.Models;
using static BL_DLL.PurchaseRepo.PurchaseInvoiceRepository;
using static ERP_BLL.Classes.clsGeneralFunction;

namespace BL_DLL.GeneralRepo
{
    public class ClosingRepository
    {
        private readonly clsGeneralFunction objgeneral;
        private readonly VoucherRepository voucherRepository;

        public ClosingRepository(clsGeneralFunction general, VoucherRepository _voucherRepository)
        {
            objgeneral = general;
            voucherRepository = _voucherRepository;
        }
        #region ------------------- Month Closing Setup--------------------
        public async Task<MonthClosingResult> GetClosing(int companyId, ClosingFilter filter)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@CompanyId", companyId);
                parameters.Add("@ClosingType", string.IsNullOrWhiteSpace(filter.ClosingType) ? null : filter.ClosingType);
                parameters.Add("@ClosingMonth", filter.ClosingMonth > 0 ? filter.ClosingMonth : null);
                parameters.Add("@ClosingYear", filter.ClosingYear > 0 ? filter.ClosingYear : null);
                parameters.Add("@PageNumber", filter.PageNumber);
                parameters.Add("@PageSize", filter.PageSize);
                parameters.Add("@TotalCount", dbType: DbType.Int32, direction: ParameterDirection.Output);

                var list = db.Query<CFG_tblClosing>(
                    "sp_GetClosings",
                    parameters,
                    commandType: CommandType.StoredProcedure).ToList();

                int totalCount = parameters.Get<int>("@TotalCount");

                return new MonthClosingResult
                {
                    MonthClosing = list,
                    TotalCount = totalCount
                };
            }
        }
        public class MonthClosingResult
        {
            public List<CFG_tblClosing> MonthClosing { get; set; }
            public int TotalCount { get; set; }
        }


        public async Task<CFG_tblClosing> GetLastClosing(int companyId)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@CompanyId", companyId);
                CFG_tblClosing list = db.Query<CFG_tblClosing>("sp_GetLastClosing", parameters, null, commandType: CommandType.StoredProcedure).FirstOrDefault();
                return list;
            }
        }

        public async Task<CFG_tblClosing> GetClosingById(long id)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@TranId", id);
                CFG_tblClosing list = db.Query<CFG_tblClosing>("sp_GetClosingById", parameters, null, commandType: CommandType.StoredProcedure).FirstOrDefault();
                return list;
            }
        }

        public async Task<long> CreateClosing(CFG_tblClosing request)
        {

            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                long newId = GetMaxID(TableNames.Closing.TableName, TableNames.Closing.PrimaryKey);
                var parameters = new DynamicParameters();
                parameters.Add("@TranID", newId, DbType.Int64, ParameterDirection.InputOutput);
                parameters.Add("@ClosingDate", request.ClosingDate);
                parameters.Add("@ClosingType", request.ClosingType);
                parameters.Add("@ClosingMonth", request.ClosingMonth);
                parameters.Add("@ClosingYear", request.ClosingYear);
                parameters.Add("@CompanyId", request.CompanyID);
                parameters.Add("@CreatedDate", request.CreatedDate);
                parameters.Add("@CreatedUserID", request.CreatedUserID);
                await db.ExecuteAsync("sp_CreateClosing", parameters, commandType: CommandType.StoredProcedure);

                long newTranId = parameters.Get<long>("@TranID");
                return newTranId;
            }
        }

        public async Task<bool> UpdateClosing(CFG_tblClosing request)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@TranID", request.TranID, DbType.Int64, ParameterDirection.Input);
                parameters.Add("@ClosingType", request.ClosingType);
                parameters.Add("@ClosingMonth", request.ClosingMonth);
                parameters.Add("@ClosingYear", request.ClosingYear);
                parameters.Add("@ModifiedDate", DateTime.Now);
                parameters.Add("@ModifiedUserID", request.ModifiedUserID);

                int rowsAffected = await db.ExecuteAsync("sp_UpdateClosing", parameters, commandType: CommandType.StoredProcedure);
                return rowsAffected > 0;
            }
        }


        public async Task<long> DeleteClosing(long id)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@TranID", id);
                parameters.Add("@Result", dbType: DbType.Int64, direction: ParameterDirection.Output);

                await db.ExecuteAsync("sp_DeleteClosing", parameters, commandType: CommandType.StoredProcedure);

                return parameters.Get<long>("@Result");
            }
        }

        public async Task<bool> ExistsClosingForTransactionDate(DateTime transactionDate, long companyId)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@TransactionDate", transactionDate);
                parameters.Add("@CompanyId", companyId);

                bool exists = await db.QueryFirstOrDefaultAsync<bool>(
                    "sp_ExistsClosingForTransactionDate",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                return exists;
            }
        }

        #endregion

        #region ------------------- Year Closing Setup--------------------


        public async Task<YearClosingResult> GetYearClosings(long companyId, YearClosingFilter filter)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@CompanyId", companyId);
                parameters.Add("@TransactionStartDate", filter.TransactionStartDate);
                parameters.Add("@TransactionEndDate", filter.TransactiontEndDate);
                parameters.Add("@ClosingStartDate", filter.ClosingStartDate);
                parameters.Add("@ClosingEndDate", filter.ClosingEndDate);
                parameters.Add("@BranchName", filter.BranchName);
                parameters.Add("@CostCenterName", string.IsNullOrEmpty(filter.CostCenterName) ? null : filter.CostCenterName);
                parameters.Add("@Active", filter.Active);
                parameters.Add("@PageNumber", filter.PageNumber);
                parameters.Add("@PageSize", filter.PageSize);
                parameters.Add("@TotalCount", dbType: DbType.Int32, direction: ParameterDirection.Output);

                var result = await db.QueryAsync<CFG_tblYearClosing>(
                    "sp_GetYearClosings", parameters, commandType: CommandType.StoredProcedure);

                int totalCount = parameters.Get<int>("@TotalCount");

                return new YearClosingResult
                {
                    YearClosing = result.ToList(),
                    TotalCount = totalCount
                };
            }
        }

        
        public async Task<CFG_tblYearClosing> GetYearClosingById(long tranId)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@TranId", tranId);
                CFG_tblYearClosing res = db.Query<CFG_tblYearClosing>("sp_GetYearClosingById", parameters, null, commandType: CommandType.StoredProcedure).FirstOrDefault();
                return res;
            }
        }
        public async Task<string> CreateYearClosing(YearClosingRequest request, long companyId, long userId)
        {
            var result = "";
            foreach (var branch in request.Branches)
            {
                if (request.CostCenters.Length > 0)
                {
                    foreach (var costCenter in request.CostCenters)
                    {
                        double totalDebit = 0;
                        double totalCredit = 0;
                        double difference = 0;
                        List<GL_tblVoucherHead> costCenterVouchers = await voucherRepository.getVouchersByCostCenterId(costCenter.CostCenterID, branch.BranchID, companyId, request.ClosingDate);
                        int tranId = GetMaxID(TableNames.VoucherHead.TableName, TableNames.VoucherHead.PrimaryKey);


                        GL_tblVoucherDetail finalDetail = new GL_tblVoucherDetail();
                        if (costCenterVouchers.Count > 0)
                        {
                            List<GL_tblVoucherDetail> detailList = new List<GL_tblVoucherDetail>();
                            foreach (var voucher in costCenterVouchers)
                            {
                                foreach (var item in voucher.GL_tblVoucherDetails)
                                {
                                    GL_tblVoucherDetail detail = new GL_tblVoucherDetail();
                                    detail.TranID = tranId;
                                    detail.BranchID = item.BranchID;
                                    detail.AccountID = item.AccountID;
                                    detail.CostCenterID = item.CostCenterID;
                                    detail.ProjectID = item.ProjectID;
                                    detail.BeneficiaryID = item.BeneficiaryID;
                                    totalDebit += item.Debit;
                                    totalCredit += item.Credit;
                                    detail.Debit = item.Credit;
                                    detail.Credit = item.Debit;
                                    detail.BaseCreditAmount = item.BaseDebitAmount;
                                    detail.BaseDebitAmount = item.BaseCreditAmount;
                                    detail.ChequeNo = item.ChequeNo;
                                    detail.ChequeDate = item.ChequeDate;
                                    detail.BankStatus = item.BankStatus;
                                    detail.Narration = item.Narration;
                                    detail.HeaderRow = item.HeaderRow;
                                    detail.SortIndex = item.SortIndex;
                                    detail.CompanyID = item.CompanyID;


                                    detailList.Add(detail);
                                }

                                difference = totalDebit - totalCredit;


                            }
                            if (difference != 0)
                            {
                                GL_tblVoucherHead finalHead = new GL_tblVoucherHead();
                                int newTranId = GetMaxID(TableNames.VoucherHead.TableName, TableNames.VoucherHead.PrimaryKey);
                                finalHead.TranID = newTranId;
                                finalHead.BranchID = branch.BranchID;
                                finalHead.DivisionID = 0;
                                finalHead.VoucherID = GenerateTransactionID(Convert.ToInt64(FeatureTable.VoucherHead), companyId, DateTime.Now, request.VoucherTypeId, 0);
                                finalHead.VoucherTypeID = request.VoucherTypeId;
                                finalHead.VoucherDate = DateTime.Now;
                                finalHead.TotalDebit = difference;
                                finalHead.TotalCredit = difference;
                                finalHead.Remarks = "Closing Year";
                                finalHead.EntryType = "VE";
                                finalHead.ApprovalStatus = "Approved";
                                finalHead.CurrencyID = 1;
                                finalHead.TotalBaseCredit = difference;
                                finalHead.TotalBaseDebit = difference;
                                finalHead.ReferenceNo = "";
                                finalHead.ReferenceDate = null;
                                finalHead.ExchangeRate = 1;
                                finalHead.Source = "GL";
                                finalHead.CompanyID = companyId;
                                finalHead.CreatedDate = DateTime.Now;
                                finalHead.CreatedUserID = userId;

                                GL_tblVoucherDetail detail = new GL_tblVoucherDetail();
                                detail.TranID = newTranId;
                                detail.BranchID = branch.BranchID;
                                detail.AccountID = request.AccountId;
                                detail.CostCenterID = costCenter.CostCenterID;
                                detail.ProjectID = 0;
                                detail.BeneficiaryID = 0;
                                detail.Debit = difference > 0 ? Math.Abs(difference) : 0;
                                detail.Credit = difference < 0 ? Math.Abs(difference) : 0;
                                detail.BaseCreditAmount = difference < 0 ? Math.Abs(difference) : 0;
                                detail.BaseDebitAmount = difference > 0 ? Math.Abs(difference) : 0;
                                detail.ChequeNo = "";
                                detail.ChequeDate = null;
                                detail.BankStatus = "";
                                detail.Narration = "Closing Voucher";
                                detail.HeaderRow = true;
                                detail.SortIndex = 1;
                                detail.CompanyID = companyId;

                                detailList.Add(detail);
                                finalHead.GL_tblVoucherDetails = detailList;
                                await voucherRepository.CreateVoucherEntryWithDetails(finalHead);


                                CFG_tblYearClosing closing = new CFG_tblYearClosing();
                                closing.TranID = GetMaxID(TableNames.YearClosing.TableName, TableNames.YearClosing.PrimaryKey);
                                closing.TransactionDate = DateTime.Now;
                                closing.ClosingDate = request.ClosingDate;
                                closing.VoucherId = tranId;
                                closing.BranchId = finalHead.BranchID;
                                closing.CostCenterId = finalHead.GL_tblVoucherDetails.FirstOrDefault().CostCenterID;
                                closing.CompanyId = companyId;
                                closing.CreatedDate = DateTime.Now;
                                closing.CreatedUserId = userId;

                                var r = await InsertYearClosing(closing);
                                result = r.ToString();
                            }
                            else
                            {
                                result = AppMessages.NoVoucherForClosing;
                            }

                        }

                    }
                }
                else
                {
                    List<GL_tblVoucherHead> branchViseVouchers = await voucherRepository.getVouchersByBranchId(branch.BranchID, companyId, request.ClosingDate);
                    int tranId = GetMaxID(TableNames.VoucherHead.TableName, TableNames.VoucherHead.PrimaryKey);

                    if (branchViseVouchers.Count > 0)
                    {
                        double totalDebit = 0;
                        double totalCredit = 0;
                        double difference = 0;

                        List<GL_tblVoucherDetail> detailList = new List<GL_tblVoucherDetail>();
                        foreach (var voucher in branchViseVouchers)
                        {
                            foreach (var item in voucher.GL_tblVoucherDetails)
                            {
                                GL_tblVoucherDetail detail = new GL_tblVoucherDetail();
                                detail.TranID = tranId;
                                detail.BranchID = item.BranchID;
                                detail.AccountID = item.AccountID;
                                detail.CostCenterID = item.CostCenterID;
                                detail.ProjectID = item.ProjectID;
                                detail.BeneficiaryID = item.BeneficiaryID;
                                totalDebit += item.Debit;
                                totalCredit += item.Credit;
                                detail.Debit = item.Credit;
                                detail.Credit = item.Debit;
                                detail.BaseCreditAmount = item.BaseDebitAmount;
                                detail.BaseDebitAmount = item.BaseCreditAmount;
                                detail.ChequeNo = item.ChequeNo;
                                detail.ChequeDate = item.ChequeDate;
                                detail.BankStatus = item.BankStatus;
                                detail.Narration = item.Narration;
                                detail.HeaderRow = item.HeaderRow;
                                detail.SortIndex = item.SortIndex;
                                detail.CompanyID = item.CompanyID;

                                detailList.Add(detail);
                            }

                            difference = totalDebit - totalCredit;
                        }


                        if (difference != 0)
                        {
                            GL_tblVoucherHead finalHead = new GL_tblVoucherHead();
                            int newTranId = GetMaxID(TableNames.VoucherHead.TableName, TableNames.VoucherHead.PrimaryKey);
                            finalHead.TranID = newTranId;
                            finalHead.BranchID = branch.BranchID;
                            finalHead.DivisionID = 0;
                            finalHead.VoucherID = GenerateTransactionID(Convert.ToInt64(FeatureTable.VoucherHead), companyId, DateTime.Now, request.VoucherTypeId, 0);
                            finalHead.VoucherTypeID = request.VoucherTypeId;
                            finalHead.VoucherDate = DateTime.Now;
                            finalHead.TotalDebit = difference;
                            finalHead.TotalCredit = difference;
                            finalHead.Remarks = "Closing Year";
                            finalHead.EntryType = "VE";
                            finalHead.ApprovalStatus = "Approved";
                            finalHead.CurrencyID = 1;
                            finalHead.TotalBaseCredit = difference;
                            finalHead.TotalBaseDebit = difference;
                            finalHead.ReferenceNo = "";
                            finalHead.ReferenceDate = null;
                            finalHead.ExchangeRate = 1;
                            finalHead.Source = "GL";
                            finalHead.CompanyID = companyId;
                            finalHead.CreatedDate = DateTime.Now;
                            finalHead.CreatedUserID = userId;

                            GL_tblVoucherDetail detail = new GL_tblVoucherDetail();
                            detail.TranID = newTranId;
                            detail.BranchID = branch.BranchID;
                            detail.AccountID = request.AccountId;
                            detail.CostCenterID = 0;
                            detail.ProjectID = 0;
                            detail.BeneficiaryID = 0;
                            detail.Debit = difference > 0 ? Math.Abs(difference) : 0;
                            detail.Credit = difference < 0 ? Math.Abs(difference) : 0;
                            detail.BaseCreditAmount = difference < 0 ? Math.Abs(difference) : 0;
                            detail.BaseDebitAmount = difference > 0 ? Math.Abs(difference) : 0;
                            detail.ChequeNo = "";
                            detail.ChequeDate = null;
                            detail.BankStatus = "";
                            detail.Narration = "Closing Voucher";
                            detail.HeaderRow = true;
                            detail.SortIndex = 1;
                            detail.CompanyID = companyId;

                            detailList.Add(detail);
                            finalHead.GL_tblVoucherDetails = detailList;
                            await voucherRepository.CreateVoucherEntryWithDetails(finalHead);


                            CFG_tblYearClosing closing = new CFG_tblYearClosing();
                            closing.TranID = GetMaxID(TableNames.YearClosing.TableName, TableNames.YearClosing.PrimaryKey);
                            closing.TransactionDate = DateTime.Now;
                            closing.ClosingDate = request.ClosingDate;
                            closing.VoucherId = tranId;
                            closing.BranchId = finalHead.BranchID;
                            closing.CostCenterId = finalHead.GL_tblVoucherDetails.FirstOrDefault().CostCenterID;
                            closing.CompanyId = companyId;
                            closing.CreatedDate = DateTime.Now;
                            closing.CreatedUserId = userId;

                            var r = await InsertYearClosing(closing);
                            result = r.ToString();
                        }
                    }
                }
            }
            return result;
        }

        public async Task<long> DeleteYearClosing(long id)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@TranID", id);
                parameters.Add("@Result", dbType: DbType.Int64, direction: ParameterDirection.Output);

                await db.ExecuteAsync("sp_DeleteYearClosing", parameters, commandType: CommandType.StoredProcedure);

                return parameters.Get<long>("@Result");
            }
        }

        private async Task<long> InsertYearClosing(CFG_tblYearClosing request)
        {
            using var db = new SqlConnection(GetConnectionString());
            await db.OpenAsync();

            var parameters = new DynamicParameters();
            parameters.Add("@TransactionDate", request.TransactionDate);
            parameters.Add("@ClosingDate", request.ClosingDate);
            parameters.Add("@VoucherId", request.VoucherId);
            parameters.Add("@BranchId", request.BranchId);
            parameters.Add("@CostCenterId", request.CostCenterId);
            parameters.Add("@CompanyId", request.CompanyId);
            parameters.Add("@CreatedUserID", request.CreatedUserId);
            parameters.Add("@TranID", dbType: DbType.Int64, direction: ParameterDirection.Output);

            await db.ExecuteAsync("sp_CreateYearClosing", parameters, commandType: CommandType.StoredProcedure);

            return parameters.Get<long>("@TranID");
        }


        #endregion
    }
}