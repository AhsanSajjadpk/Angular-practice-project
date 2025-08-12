using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BL_DLL.General;
using Dapper;
using DocumentFormat.OpenXml.Drawing.Diagrams;
using DocumentFormat.OpenXml.Office2010.ExcelAc;
using DocumentFormat.OpenXml.Wordprocessing;
using ERP_BLL.Classes;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Identity.Client;
using MODELS_DLL.Data;
using MODELS_DLL.Models;
using static BL_DLL.Controller.GeneralLedger.VoucherRepository;
using static BL_DLL.GeneralRepo.ClosingRepository;
using static ERP_BLL.Classes.clsGeneralFunction;

namespace BL_DLL.Controller.GeneralLedger
{
    public class GLRepository
    {
        private readonly SqlConnection _con;
        private readonly clsGeneralFunction objgeneral;
        public GLRepository(clsGeneralFunction general)
        {
            objgeneral = general;

            _con = new SqlConnection(GetConnectionString());
        }
        #region ---------------------Account Category------------------

        public async Task<AccountCategoryResult> getAccountCategories(int companyid, AccountCategoryFilter filter)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@companyId", companyid);
                parameters.Add("@active", filter.Active.HasValue ? (object)filter.Active.Value : null);
                parameters.Add("@AccountCategoryName", string.IsNullOrEmpty(filter.AccountCategoryName) ? null : filter.AccountCategoryName);
                parameters.Add("@AccountGroup", string.IsNullOrEmpty(filter.AccountGroup) ? null : filter.AccountGroup);
                parameters.Add("@PageNumber", filter.PageNumber);
                parameters.Add("@PageSize", filter.PageSize);
                parameters.Add("@TotalCount", dbType: DbType.Int32, direction: ParameterDirection.Output);

                List<GL_AccountCategory> list = db.Query<GL_AccountCategory>(
                    "sp_GetAccountCategories",
                    parameters,
                    commandType: CommandType.StoredProcedure).ToList();

                int totalCount = parameters.Get<int>("@TotalCount");

                return new AccountCategoryResult
                {
                    AccType = list,
                    TotalCount = totalCount
                };
            }
        }
        public class AccountCategoryResult
        {
            public List<GL_AccountCategory> AccType { get; set; }
            public int TotalCount { get; set; }
        }

        public async Task<GL_AccountCategory> GetAccountCategory(long id)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@Id", id);

                GL_AccountCategory record = db.Query<GL_AccountCategory>("sp_GetAccountCategoryById", parameters, null, commandType: CommandType.StoredProcedure).FirstOrDefault();
                return record;
            }
        }

        public async Task<int> DeleteAccountCategory(long accountCategoryId)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@AccountCategoryID", accountCategoryId);

                return await db.ExecuteAsync("sp_DeleteAccountCategory", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<int> updateAccountCategory(GL_AccountCategory category)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();

                parameters.Add("@AccountCategoryID", category.AccountCategoryID);
                parameters.Add("@AccountCategoryName", category.AccountCategoryName);
                parameters.Add("@AccountGroup", category.AccountGroup);
                parameters.Add("@Active", category.Active);
                parameters.Add("@CompanyID", category.CompanyID);
                parameters.Add("@ModifiedDate", DateTime.Now);
                parameters.Add("@ModifiedUserID", category.ModifiedUserID);

                return await db.ExecuteAsync("sp_UpdateAccountCategory", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<long> createAccountCategory(GL_AccountCategory category)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();

                long newId = GetMaxID(TableNames.AccountCategory.TableName, TableNames.AccountCategory.PrimaryKey);
                category.AccountCategoryID = newId;

                parameters.Add("@AccountCategoryID", newId, DbType.Int64, ParameterDirection.InputOutput);
                parameters.Add("@AccountCategoryName", category.AccountCategoryName);
                parameters.Add("@AccountGroup", category.AccountGroup);
                parameters.Add("@Active", category.Active);
                parameters.Add("@CompanyID", category.CompanyID);
                parameters.Add("@CreatedDate", DateTime.Now);
                parameters.Add("@CreatedUserID", category.CreatedUserID);

                await db.ExecuteAsync("sp_InsertAccountCategory", parameters, commandType: CommandType.StoredProcedure);

                return newId;
            }
        }

        #endregion
        public async Task<List<BankReconciliationDTO>> GetBankReconciliation(BankReconciliationFilter filter, long CompanyId)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();

                parameters.Add("@StartDate", filter.StartDate);
                parameters.Add("@EndDate", filter.EndDate);
                parameters.Add("@BankStatus", string.IsNullOrEmpty(filter.BankStatus) ? null : filter.BankStatus);
                parameters.Add("@AccountId", filter.AccountID > 0 ? filter.AccountID : null);
                parameters.Add("@CompanyId", CompanyId);
                parameters.Add("@PageNumber", filter.PageNumber);
                parameters.Add("@PageSize", filter.PageSize);

                var result = await db.QueryAsync<BankReconciliationDTO>(
                    "sp_GetBankReconciliation", parameters, commandType: CommandType.StoredProcedure);

                return result.ToList();
            }
        }


        public async Task<bool> UpdateChequeSeriesAsync(List<GEN_tblChequeSeries> cheques, long companyId, int userId)
        {
            using var connection = new SqlConnection(GetConnectionString());
            await connection.OpenAsync();
            using var transaction = connection.BeginTransaction();

            try
            {
                foreach (var item in cheques)
                {
                    using var command = new SqlCommand("dbo.UpdateChequeSeriesByTranID", connection, transaction)
                    {
                        CommandType = CommandType.StoredProcedure
                    };

                    command.Parameters.AddWithValue("@TranID", item.TranID);
                    command.Parameters.AddWithValue("@TransactionID", item.TransactionID ?? (object)DBNull.Value);
                    command.Parameters.AddWithValue("@TransactionDate", item.TransactionDate);
                    command.Parameters.AddWithValue("@BankID", item.BankID);
                    command.Parameters.AddWithValue("@ChequePrefix", item.ChequePrefix ?? string.Empty);
                    command.Parameters.AddWithValue("@ChequeNo", item.ChequeNo ?? string.Empty);
                    command.Parameters.AddWithValue("@Remarks", item.Remarks ?? string.Empty);
                    command.Parameters.AddWithValue("@IsCancel", item.IsCancel);
                    command.Parameters.AddWithValue("@IsUsed", item.IsUsed);
                    command.Parameters.AddWithValue("@Active", item.Active);
                    command.Parameters.AddWithValue("@CompanyID", companyId);
                    command.Parameters.AddWithValue("@ModifiedUserID", userId);

                    await command.ExecuteNonQueryAsync();
                }

                await transaction.CommitAsync();
                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                return false;
            }
        }


        public async Task<GEN_tblChequeSeries> GetChequeSeriesById(long TranId, long CompanyId)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();

                parameters.Add("@TranID", TranId);
                parameters.Add("@CompanyId", CompanyId);

                GEN_tblChequeSeries bank = db.QueryAsync<GEN_tblChequeSeries>("sp_GetChequeSeriesById", parameters, commandType: CommandType.StoredProcedure).Result.FirstOrDefault();

                return bank;
            }
        }

        public async Task<int> DeleteChequeSeriesById(string TransactionId, long CompanyId)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();

                parameters.Add("@TransactionID", TransactionId);
                parameters.Add("@CompanyId", CompanyId);

                int chq = db.QueryAsync<int>("sp_DeleteChequeSeriesById", parameters, commandType: CommandType.StoredProcedure).Result.FirstOrDefault();

                return chq;
            }
        }

        public async Task<List<GEN_tblChequeSeries>> GetChequeSeries(string TransactionId, long CompanyId)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();

                parameters.Add("@TransactionId", TransactionId);
                parameters.Add("@CompanyId", CompanyId);

                List<GEN_tblChequeSeries> bank = db.QueryAsync<GEN_tblChequeSeries>("sp_GetChequeSeries", parameters, commandType: CommandType.StoredProcedure).Result.ToList();

                return bank;
            }
        }
        public class ChequeSeriesResult
        {
            public List<GEN_tblChequeSeries> ChequeSeries { get; set; }
            public int TotalCount { get; set; }
        }



        public async Task<ChequeSeriesAllResult> GetAllChequeSeries(long companyId, ChequeSeriesDTOFilter filter)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@CompanyId", companyId);
                parameters.Add("@TransactionID", string.IsNullOrEmpty(filter.TransactionID) ? null : filter.TransactionID);
                parameters.Add("@ChequePrefix", string.IsNullOrEmpty(filter.ChequePrefix) ? null : filter.ChequePrefix);
                parameters.Add("@BankID", filter.BankID > 0 ? filter.BankID : null);
                parameters.Add("@StartChequeNo", string.IsNullOrEmpty(filter.StartChequeNo) ? null : filter.StartChequeNo);
                parameters.Add("@EndChequeNo", string.IsNullOrEmpty(filter.EndChequeNo) ? null : filter.EndChequeNo);
                parameters.Add("@PageNumber", filter.PageNumber);
                parameters.Add("@PageSize", filter.PageSize);
                parameters.Add("@TotalCount", dbType: DbType.Int32, direction: ParameterDirection.Output);


                var result = await db.QueryAsync<GEN_tblChequeSeriesDTO>(
                    "sp_GetAllCheque",
                    parameters,
                    commandType: CommandType.StoredProcedure);


                int totalCount = parameters.Get<int>("@TotalCount");

                return new ChequeSeriesAllResult
                {
                    ChequeSeries = result.ToList(),
                    TotalCount = totalCount
                };
            }
        }
        public class ChequeSeriesAllResult
        {
            public List<GEN_tblChequeSeriesDTO> ChequeSeries { get; set; }
            public int TotalCount { get; set; }
        }
        public async Task<List<GEN_tblChequeSeries>> GetChequeSeriesByBank(long bankid, long CompanyId)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@BankID", bankid);
                parameters.Add("@CompanyId", CompanyId);

                List<GEN_tblChequeSeries> bank = db.QueryAsync<GEN_tblChequeSeries>("sp_GetChequeSeriesByBank", parameters, commandType: CommandType.StoredProcedure).Result.ToList();

                return bank;
            }
        }

        public async Task<long> SaveBankReconciliation(List<BankReconciliationResponse> request, long CompanyId)
        {
            var result = 0;

            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                foreach (var item in request)
                {
                    var parameters = new DynamicParameters();

                    parameters.Add("@TranId", item.TranID);
                    parameters.Add("@TranDtlID", item.TranDtlID);
                    parameters.Add("@BankStatus", item.BankStatus);
                    parameters.Add("@BankDate", item.BankDate);
                    parameters.Add("@CompanyId", CompanyId);

                    result = await db.ExecuteAsync("sp_SaveBankReconciliation", parameters, commandType: CommandType.StoredProcedure);

                }
            }
            return result;
        }


        #region Use Dapper For Reports

        public List<LedgerReport> GetLedger(pParamModel pParamModel)
        {
            List<LedgerReport> dt_LedgerReport = new List<LedgerReport>();
            try
            {
                string strQuery = "", pWhereClause = "", pWhereClause2 = "";
                bool hasWhere1 = false, hasWhere2 = false;

                var parameters = new Dictionary<string, object>
                {
                    ["@CompanyID"] = pParamModel.pCompanyID
                };

                // Dates
                string fromDate = DateTime.TryParse(pParamModel.BetweenFromDate, out DateTime dtFr) && pParamModel.BetweenFromDate != "01-01-1900"
                    ? dtFr.ToString(ServerDateFormat)
                    : string.Empty;

                string toDate = DateTime.TryParse(pParamModel.BetweenToDate, out DateTime dtTo) && pParamModel.BetweenToDate != "01-01-1900"
                    ? dtTo.ToString(ServerDateFormat)
                    : string.Empty;

                // --- Date Filter (FromDate & ToDate) ---
                if (!string.IsNullOrEmpty(fromDate) && !string.IsNullOrEmpty(toDate))
                {
                    pWhereClause += hasWhere1 ? " AND " : " WHERE ";
                    pWhereClause += "GL_tblVoucherHead.VoucherDate > @FromDate ";
                    hasWhere1 = true;

                    pWhereClause2 += hasWhere2 ? " AND " : " WHERE ";
                    pWhereClause2 += "GL_tblVoucherHead.VoucherDate BETWEEN @FromDate AND @ToDate ";
                    hasWhere2 = true;

                    parameters.Add("@FromDate", fromDate);
                    parameters.Add("@ToDate", toDate);
                }

                // --- Account Filter (AccountID) ---
                if (pParamModel.ChartOfAccount_from > 0 && pParamModel.ChartOfAccount_to > 0)
                {
                    string fromCOACode = GetDefaultOneValue<string>(GetOneValue("GL_ChartOfAccount", "AccountCode", $"Where AccountID = {pParamModel.ChartOfAccount_from} AND CompanyID = {pParamModel.pCompanyID} "));
                    string toCOACode = GetDefaultOneValue<string>(GetOneValue("GL_ChartOfAccount", "AccountCode", $"Where AccountID = {pParamModel.ChartOfAccount_to} AND CompanyID = {pParamModel.pCompanyID} "));

                    pWhereClause += hasWhere1 ? " AND " : " WHERE ";
                    pWhereClause += $"LEFT(GL_ChartOfAccount.AccountCode,LEN({fromCOACode})) BETWEEN @ChartFrom AND @ChartTo";
                    hasWhere1 = true;

                    pWhereClause2 += hasWhere2 ? " AND " : " WHERE ";
                    pWhereClause2 += $"LEFT(GL_ChartOfAccount.AccountCode,LEN({fromCOACode})) BETWEEN @ChartFrom AND @ChartTo";
                    hasWhere2 = true;

                    parameters.Add("@ChartFrom", fromCOACode);
                    parameters.Add("@ChartTo", toCOACode);
                }

                // --- Cost Center ---
                if (pParamModel.CostCenter_from > 0 && pParamModel.CostCenter_to > 0)
                {
                    string costFilter = "GL_tblVoucherDetail.CostCenterID BETWEEN @CostCenterFrom AND @CostCenterTo";
                    pWhereClause += hasWhere1 ? " AND " : " WHERE ";
                    pWhereClause2 += hasWhere2 ? " AND " : " WHERE ";
                    pWhereClause += costFilter;
                    pWhereClause2 += costFilter;
                    hasWhere1 = hasWhere2 = true;

                    parameters.Add("@CostCenterFrom", pParamModel.CostCenter_from);
                    parameters.Add("@CostCenterTo", pParamModel.CostCenter_to);
                }

                // --- Account Category ---
                if (pParamModel.AccountsCategory?.Any() == true)
                {
                    string clause = "GL_ChartOfAccount.AccountCategoryID IN @AccountCategories";
                    pWhereClause += hasWhere1 ? " AND " : " WHERE ";
                    pWhereClause2 += hasWhere2 ? " AND " : " WHERE ";
                    pWhereClause += clause;
                    pWhereClause2 += clause;
                    hasWhere1 = hasWhere2 = true;

                    parameters.Add("@AccountCategories", pParamModel.AccountsCategory);
                }

                // --- Voucher Type ---
                if (pParamModel.VoucherType?.Any() == true)
                {
                    string clause = "GL_VoucherType.VoucherTypeID IN @VoucherTypes";
                    pWhereClause += hasWhere1 ? " AND " : " WHERE ";
                    pWhereClause2 += hasWhere2 ? " AND " : " WHERE ";
                    pWhereClause += clause;
                    pWhereClause2 += clause;
                    hasWhere1 = hasWhere2 = true;

                    parameters.Add("@VoucherTypes", pParamModel.VoucherType);
                }

                // --- Currency ---
                if (pParamModel.Currency?.Any() == true)
                {
                    string clause = "GL_tblVoucherHead.CurrencyID IN @CurrencyList";
                    pWhereClause += hasWhere1 ? " AND " : " WHERE ";
                    pWhereClause2 += hasWhere2 ? " AND " : " WHERE ";
                    pWhereClause += clause;
                    pWhereClause2 += clause;
                    hasWhere1 = hasWhere2 = true;

                    parameters.Add("@CurrencyList", pParamModel.Currency);
                }

                // --- Branch ---
                if (pParamModel.OpeningBalanceOption == 2 && pParamModel.Branch?.Any() == true)
                {
                    string clause = "GL_tblVoucherHead.BranchID IN @BranchIDs ";
                    pWhereClause += hasWhere1 ? " AND " : " WHERE ";
                    pWhereClause2 += hasWhere2 ? " AND " : " WHERE ";
                    pWhereClause += clause;
                    pWhereClause2 += clause;

                    parameters.Add("@BranchIDs", pParamModel.Branch);
                }

                //string strQuery = "", pWhereClause = "", pWhereClause2 = "";

                //if (!pWhereClause.Contains("Where") && !string.IsNullOrWhiteSpace(pParamModel.BetweenFromDate) &&
                //    !pParamModel.BetweenFromDate.Equals("1900-01-01") && pParamModel.ChartOfAccount_from > 0 && pParamModel.ChartOfAccount_to > 0)
                //{
                //    pWhereClause += @$" Where GL_tblVoucherHead.VoucherDate > '{pParamModel.BetweenFromDate}' AND GL_ChartOfAccount.AccountID BETWEEN {pParamModel.ChartOfAccount_from} 
                //             AND {pParamModel.ChartOfAccount_to} ";
                //}
                //else if (pWhereClause.Contains("Where") && !string.IsNullOrWhiteSpace(pParamModel.BetweenFromDate) &&
                //    !pParamModel.BetweenFromDate.Equals("1900-01-01") && pParamModel.ChartOfAccount_from > 0 && pParamModel.ChartOfAccount_to > 0)
                //{
                //    pWhereClause += @$" AND GL_tblVoucherHead.VoucherDate > '{pParamModel.BetweenFromDate}' AND GL_ChartOfAccount.AccountID BETWEEN {pParamModel.ChartOfAccount_from} 
                //             AND {pParamModel.ChartOfAccount_to} ";
                //}

                //if (!pWhereClause2.Contains("Where") && !string.IsNullOrWhiteSpace(pParamModel.BetweenFromDate) &&
                //    !pParamModel.BetweenFromDate.Equals("1900-01-01") && !string.IsNullOrWhiteSpace(pParamModel.BetweenToDate) &&
                //    !pParamModel.BetweenToDate.Equals("1900-01-01") && pParamModel.ChartOfAccount_from > 0 && pParamModel.ChartOfAccount_to > 0)
                //{
                //    pWhereClause2 += @$" Where GL_tblVoucherHead.VoucherDate BETWEEN '{pParamModel.BetweenFromDate}' AND '{pParamModel.BetweenToDate}'
                //             AND GL_ChartOfAccount.AccountID BETWEEN {pParamModel.ChartOfAccount_from} AND {pParamModel.ChartOfAccount_to} ";
                //}
                //else if (pWhereClause2.Contains("Where") && !string.IsNullOrWhiteSpace(pParamModel.BetweenFromDate) &&
                //    !pParamModel.BetweenFromDate.Equals("1900-01-01") && pParamModel.ChartOfAccount_from > 0 && pParamModel.ChartOfAccount_to > 0)
                //{
                //    pWhereClause2 += @$" AND GL_tblVoucherHead.VoucherDate BETWEEN '{pParamModel.BetweenFromDate}' AND '{pParamModel.BetweenToDate}'
                //             AND GL_ChartOfAccount.AccountID BETWEEN {pParamModel.ChartOfAccount_from} AND {pParamModel.ChartOfAccount_to} ";
                //}

                //if (!pWhereClause2.Contains("Where") && pParamModel.CostCenter_from > 0 && pParamModel.CostCenter_to > 0)
                //{
                //    pWhereClause += @$" Where GL_tblVoucherDetail.CostCenterID BETWEEN {pParamModel.CostCenter_from} AND {pParamModel.CostCenter_to} ";
                //    pWhereClause2 += @$" Where GL_tblVoucherDetail.CostCenterID BETWEEN {pParamModel.CostCenter_from} AND {pParamModel.CostCenter_to} ";
                //}
                //else if (pWhereClause2.Contains("Where") && pParamModel.CostCenter_from > 0 && pParamModel.CostCenter_to > 0)
                //{
                //    pWhereClause += @$" AND GL_tblVoucherDetail.CostCenterID BETWEEN {pParamModel.CostCenter_from} AND {pParamModel.CostCenter_to} ";
                //    pWhereClause2 += @$" AND GL_tblVoucherDetail.CostCenterID BETWEEN {pParamModel.CostCenter_from} AND {pParamModel.CostCenter_to} ";
                //}

                //if (!pWhereClause2.Contains("Where") && pParamModel.AccountsCategory.Count() > 0)
                //{
                //    string commaSeparated = string.Join(",", pParamModel.AccountsCategory);
                //    pWhereClause += @$" Where GL_ChartOfAccount.AccountCategoryID IN ({commaSeparated}) ";
                //    pWhereClause2 += @$" Where GL_ChartOfAccount.AccountCategoryID IN ({commaSeparated}) ";
                //}
                //else if (pWhereClause2.Contains("Where") && pParamModel.AccountsCategory.Count() > 0)
                //{
                //    string commaSeparated = string.Join(",", pParamModel.AccountsCategory);
                //    pWhereClause += @$" AND GL_ChartOfAccount.AccountCategoryID IN ({commaSeparated}) ";
                //    pWhereClause2 += @$" AND GL_ChartOfAccount.AccountCategoryID IN ({commaSeparated}) ";
                //}

                //if (!pWhereClause2.Contains("Where") && pParamModel.VoucherType.Count() > 0)
                //{
                //    string commaSeparated = string.Join(",", pParamModel.VoucherType);
                //    pWhereClause += @$" Where GL_VoucherType.VoucherTypeID IN ({commaSeparated}) ";
                //    pWhereClause2 += @$" Where GL_VoucherType.VoucherTypeID IN ({commaSeparated}) ";
                //}
                //else if (pWhereClause2.Contains("Where") && pParamModel.VoucherType.Count() > 0)
                //{
                //    string commaSeparated = string.Join(",", pParamModel.VoucherType);
                //    pWhereClause += @$" AND GL_VoucherType.VoucherTypeID IN ({commaSeparated}) ";
                //    pWhereClause2 += @$" AND GL_VoucherType.VoucherTypeID IN ({commaSeparated}) ";
                //}

                //if (!pWhereClause2.Contains("Where") && pParamModel.Currency.Count() > 0)
                //{
                //    string commaSeparated = string.Join(",", pParamModel.Currency);
                //    pWhereClause += @$" Where GL_tblVoucherHead.CurrencyID IN ({commaSeparated}) ";
                //    pWhereClause2 += @$" Where GL_tblVoucherHead.CurrencyID IN ({commaSeparated}) ";
                //}
                //else if (pWhereClause2.Contains("Where") && pParamModel.Currency.Count() > 0)
                //{
                //    string commaSeparated = string.Join(",", pParamModel.Currency);
                //    pWhereClause += @$" AND GL_tblVoucherHead.CurrencyID IN ({commaSeparated}) ";
                //    pWhereClause2 += @$" AND GL_tblVoucherHead.CurrencyID IN ({commaSeparated}) ";
                //}

                //if (!pWhereClause.Contains("Where") && !pWhereClause2.Contains("Where") && pParamModel.OpeningBalanceOption.Equals(2))
                //{
                //    string commaSeparated = string.Join(",", pParamModel.Branch);
                //    pWhereClause += @$" WHERE GL_tblVoucherHead.BranchID IN ({commaSeparated})";
                //    pWhereClause2 += @$" WHERE GL_tblVoucherHead.BranchID IN ({commaSeparated})";
                //}
                //else if (pWhereClause.Contains("Where") && pWhereClause2.Contains("Where") && pParamModel.OpeningBalanceOption.Equals(2))
                //{
                //    string commaSeparated = string.Join(",", pParamModel.Branch);
                //    pWhereClause += @$" AND GL_tblVoucherHead.BranchID IN ({commaSeparated})";
                //    pWhereClause2 += @$" AND GL_tblVoucherHead.BranchID IN ({commaSeparated})";
                //}

                if (_con.State == System.Data.ConnectionState.Closed)
                    _con.Open();

                strQuery = @$"SELECT VoucherID, VoucherDate, VoucherTitle, BranchName, RefNo, Narration, CostCenterName, RefDate, Debit, Credit, 
             SUM(Bal) OVER (PARTITION BY AccountCode ORDER BY VoucherDate, BranchName, SEQ, VoucherID) AS Bal, AccountCode, AccountName, TranType, SEQ
                     FROM (
                        SELECT '' AS VoucherID,'' AS VoucherDate, '' AS VoucherTitle, '' AS BranchName, '' AS RefNo, 'Opening Balance' AS Narration,
                         '' AS CostCenterName, '' AS RefDate, SUM(GL_tblVoucherDetail.Debit) AS Debit, SUM(GL_tblVoucherDetail.Credit) AS Credit,
                         SUM(GL_tblVoucherDetail.Debit - GL_tblVoucherDetail.Credit) AS Bal, GL_ChartOfAccount.AccountCode, GL_ChartOfAccount.AccountName,
                         'Opening' AS TranType, 0 AS SEQ
                     FROM GL_tblVoucherHead
                     INNER JOIN GL_tblVoucherDetail ON GL_tblVoucherHead.TranID = GL_tblVoucherDetail.TranID 
                     INNER JOIN GL_CostCenter ON GL_tblVoucherDetail.CostCenterID = GL_CostCenter.CostCenterID
                     INNER JOIN GL_ChartOfAccount ON GL_tblVoucherDetail.AccountID = GL_ChartOfAccount.AccountID
                     INNER JOIN CFG_tblBranch ON GL_tblVoucherHead.BranchID = CFG_tblBranch.BranchID
                     INNER JOIN CFG_tblCompany ON GL_tblVoucherHead.CompanyID = CFG_tblCompany.CompanyID
                     INNER JOIN GL_AccountCategory ON GL_ChartOfAccount.AccountCategoryID = GL_AccountCategory.AccountCategoryID
                     INNER JOIN GL_VoucherType ON GL_tblVoucherHead.VoucherTypeID = GL_VoucherType.VoucherTypeID
                     INNER JOIN GEN_tblCurrency ON GL_tblVoucherHead.CurrencyID = GEN_tblCurrency.CurrencyID
                      {pWhereClause} 
                     GROUP BY GL_ChartOfAccount.AccountCode, GL_ChartOfAccount.AccountName
                     
                     UNION ALL
                     
                     SELECT GL_tblVoucherHead.VoucherID, GL_tblVoucherHead.VoucherDate, GL_VoucherType.VoucherTypeName AS VoucherTitle, CFG_tblBranch.BranchName, ISNULL(GL_tblVoucherDetail.ChequeNo, '') AS RefNo,
                         GL_tblVoucherDetail.Narration, GL_CostCenter.CostCenterName, GL_tblVoucherDetail.ChequeDate AS RefDate,
                         SUM(GL_tblVoucherDetail.Debit) AS Debit, SUM(GL_tblVoucherDetail.Credit) AS Credit, SUM(GL_tblVoucherDetail.Debit - GL_tblVoucherDetail.Credit) AS Bal,
                         GL_ChartOfAccount.AccountCode, GL_ChartOfAccount.AccountName, 'Transaction' AS TranType, 1 AS SEQ
                     FROM GL_tblVoucherHead
                     INNER JOIN GL_tblVoucherDetail ON GL_tblVoucherHead.TranID = GL_tblVoucherDetail.TranID 
                     INNER JOIN GL_CostCenter ON GL_tblVoucherDetail.CostCenterID = GL_CostCenter.CostCenterID
                     INNER JOIN GL_ChartOfAccount ON GL_tblVoucherDetail.AccountID = GL_ChartOfAccount.AccountID
                     INNER JOIN CFG_tblBranch ON GL_tblVoucherHead.BranchID = CFG_tblBranch.BranchID
                     INNER JOIN CFG_tblCompany ON GL_tblVoucherHead.CompanyID = CFG_tblCompany.CompanyID
                     INNER JOIN GL_AccountCategory ON GL_ChartOfAccount.AccountCategoryID = GL_AccountCategory.AccountCategoryID
                     INNER JOIN GL_VoucherType ON GL_tblVoucherHead.VoucherTypeID = GL_VoucherType.VoucherTypeID
                     INNER JOIN GEN_tblCurrency ON GL_tblVoucherHead.CurrencyID = GEN_tblCurrency.CurrencyID
                     {pWhereClause2} 
                     GROUP BY GL_tblVoucherHead.VoucherID, GL_tblVoucherHead.VoucherDate, GL_VoucherType.VoucherTypeName, CFG_tblBranch.BranchName, 
                              GL_tblVoucherDetail.ChequeNo, GL_tblVoucherDetail.Narration, 
                              GL_CostCenter.CostCenterName, GL_tblVoucherDetail.ChequeDate, 
                              GL_ChartOfAccount.AccountCode, GL_ChartOfAccount.AccountName
                     ) AS tbltemp
         ";

                dt_LedgerReport = _con.Query<LedgerReport>(strQuery, parameters).OrderBy(x => x.VoucherDate).ToList();
                _con.Close();
            }
            catch (Exception)
            {
                _con.Close();
                dt_LedgerReport = new List<LedgerReport>();
            }

            return dt_LedgerReport;
        }

        public DataTable TrialBalance(pParamModel pParamModel, int intFeatureID, int intCompanyID)
        {
            DataTable dt = new DataTable();
            try
            {
                string strFrDate = "", strToDate = "", strAccountCodeFrom = "", strAccountCodeTo = "", strUnitIDFrom = "",
                    strUnitIDTo = "", strLevel = "", strStatus = "", strAcCategoryFrom = "", strAcCategoryTo = "";

                string strSQL = "", strStatusWhere = "", strNetOption = "";
                int[] intLevelLength = new int[7];

                DataTable dtSource = new DataTable();
                DataTable dtTrailPeriod = new DataTable();
                DataTable dtTrailUpdate = new DataTable();
                DataTable dtTrailClosing = new DataTable();
                DataTable bsRptSource;

                // Get Criteria
                DataSet pds = new DataSet();
                pds.Tables.Clear();

                string accountCodeFrom = GetDefaultOneValue<string>(GetOneValue("GL_ChartOfAccount", "AccountCode", $"Where AccountID = {pParamModel.ChartOfAccount_from}"));
                string accountCodeTo = GetDefaultOneValue<string>(GetOneValue("GL_ChartOfAccount", "AccountCode", $"Where AccountID = {pParamModel.ChartOfAccount_to}"));

                // Extract values from DataSet
                strFrDate = pParamModel.BetweenFromDate; //pds.Tables[0].Rows[0][0]?.ToString() ?? "";
                if (DateTime.TryParse(strFrDate, out DateTime parsedFromDate))
                    strFrDate = parsedFromDate.ToString(ServerDateFormat); //clsSmartUtility.ConvertToServerFormat(strFrDate, serverDateFormat).ToString("MM/dd/yyyy");
                else
                    strFrDate = "";

                strToDate = pParamModel.BetweenToDate; //pds.Tables[0].Rows[0][1]?.ToString() ?? "";
                if (DateTime.TryParse(strToDate, out DateTime parsedToDate))
                    strToDate = parsedToDate.ToString(ServerDateFormat); //clsSmartUtility.ConvertToServerFormat(strToDate, serverDateFormat).ToString("MM/dd/yyyy");
                else
                    strToDate = "";

                strAcCategoryFrom = pParamModel.AcCategoryFrom.ToString() ?? "";
                strAcCategoryTo = pParamModel.AcCategoryTo.ToString() ?? "";
                strAccountCodeFrom = accountCodeFrom ?? "";
                strAccountCodeTo = accountCodeTo ?? "";
                strUnitIDFrom = pParamModel.BranchIDFrom.ToString() ?? "";
                strUnitIDTo = pParamModel.BranchIDTo.ToString() ?? "";
                strLevel = pParamModel.pLevel.ToString() ?? "";
                strStatus = pParamModel.pStatus.ToString() ?? "";
                strNetOption = pParamModel.pNetOption.ToString() ?? "";

                // Get level lengths
                intLevelLength[0] = GetLevelLength(intFeatureID, 1, intCompanyID);
                intLevelLength[1] = GetLevelLength(intFeatureID, 2, intCompanyID);
                intLevelLength[2] = GetLevelLength(intFeatureID, 3, intCompanyID);
                intLevelLength[3] = GetLevelLength(intFeatureID, 4, intCompanyID);
                intLevelLength[4] = GetLevelLength(intFeatureID, 5, intCompanyID);
                intLevelLength[5] = GetLevelLength(intFeatureID, 6, intCompanyID);
                intLevelLength[6] = GetLevelLength(intFeatureID, 7, intCompanyID);

                // Determine status filter
                if (strStatus == "All")
                    strStatusWhere = " AND ApprovalStatus NOT IN ('Draft','Return','Reject')";
                else if (strStatus == "Pending")
                    strStatusWhere = " AND ApprovalStatus='Submit' ";
                else if (strStatus == "Approved")
                    strStatusWhere = " AND ApprovalStatus='Approved' ";

                if (strLevel == "1")
                {
                    strSQL = @$"SELECT AccountID,AccountCode, AccountName FROM GL_ChartOfAccount   
                                WHERE AccountLevel = {strLevel} 
                                AND GL_ChartOfAccount.AccountCategoryID BETWEEN {strAcCategoryFrom} AND {strAcCategoryTo} 
                                AND AccountCode BETWEEN '{strAccountCodeFrom}' AND '{strAccountCodeTo}' 
                                AND CompanyID = {intCompanyID} 
                                ORDER BY AccountCode";
                }
                else if (strLevel == "2")
                {
                    strSQL = @$"SELECT Level1AccountCode, Level1AccountName,AccountID, AccountCode, AccountName FROM vw_GL_ChartOfAccountLevel2 
                                WHERE AccountCategoryID BETWEEN {strAcCategoryFrom} AND {strAcCategoryTo} 
                                AND AccountCode BETWEEN '{strAccountCodeFrom}' AND '{strAccountCodeTo}' 
                                AND CompanyID = {intCompanyID} 
                                ORDER BY AccountCode";
                }
                else if (strLevel == "3")
                {
                    strSQL = @$"SELECT Level1AccountCode, Level1AccountName, Level2AccountCode, Level2AccountName,AccountID, AccountCode, AccountName 
                                FROM vw_GL_ChartOfAccountLevel3 
                                WHERE AccountCategoryID BETWEEN {strAcCategoryFrom} AND {strAcCategoryTo} 
                                  AND AccountCode BETWEEN '{strAccountCodeFrom}' AND '{strAccountCodeTo}' 
                                  AND CompanyID = {intCompanyID} 
                                ORDER BY AccountCode";
                }
                else if (strLevel == "4")
                {
                    strSQL = @$"SELECT Level1AccountCode, Level1AccountName, Level2AccountCode, Level2AccountName,Level3AccountCode,
                                Level3AccountName, AccountID,
                                AccountCode, AccountName FROM vw_GL_ChartOfAccountLevel4 
                                WHERE AccountCategoryID BETWEEN {strAcCategoryFrom} AND {strAcCategoryTo} 
                                  AND AccountCode BETWEEN '{strAccountCodeFrom}' AND '{strAccountCodeTo}' 
                                  AND CompanyID = {intCompanyID} 
                                ORDER BY AccountCode";
                }
                else if (strLevel == "5")
                {
                    strSQL = @$"SELECT Level1AccountCode, Level1AccountName, Level2AccountCode, Level2AccountName, Level3AccountCode, 
                                Level3AccountName, Level4AccountCode, Level4AccountName,AccountID, AccountCode, AccountName 
                                FROM vw_GL_ChartOfAccountLevel5 
                                WHERE AccountCategoryID BETWEEN {strAcCategoryFrom} AND {strAcCategoryTo} 
                                  AND AccountCode BETWEEN '{strAccountCodeFrom}' AND '{strAccountCodeTo}' 
                                  AND CompanyID = {intCompanyID} 
                                ORDER BY AccountCode";
                }
                else if (strLevel == "6")
                {
                    strSQL = @$"SELECT Level1AccountCode, Level1AccountName,Level2AccountCode, Level2AccountName, Level3AccountCode,
                                Level3AccountName,Level4AccountCode, Level4AccountName,Level5AccountCode, Level5AccountName,AccountID, AccountCode,
                                AccountName FROM vw_GL_ChartOfAccountLevel6 
                                WHERE AccountCategoryID BETWEEN {strAcCategoryFrom} AND {strAcCategoryTo} 
                                  AND AccountCode BETWEEN '{strAccountCodeFrom}' AND '{strAccountCodeTo}' 
                                  AND CompanyID = {intCompanyID} 
                                ORDER BY AccountCode";
                }
                else if (strLevel == "7")
                {
                    strSQL = @$"SELECT Level1AccountCode, Level1AccountName, Level2AccountCode, Level2AccountName, Level3AccountCode,
                                Level3AccountName, Level4AccountCode, Level4AccountName, Level5AccountCode, Level5AccountName, 
                                Level6AccountCode, Level6AccountName,AccountID, AccountCode, AccountName FROM vw_GL_ChartOfAccountLevel7 
                                WHERE AccountCategoryID BETWEEN {strAcCategoryFrom} AND {strAcCategoryTo} 
                                  AND AccountCode BETWEEN '{strAccountCodeFrom}' AND '{strAccountCodeTo}' 
                                  AND CompanyID = {intCompanyID} 
                                ORDER BY AccountCode";
                }
                else
                {
                    strSQL = @$"SELECT AccountID, AccountCode, AccountName FROM GL_ChartOfAccount 
                                WHERE GL_ChartOfAccount.AccountType = 'D' 
                                  AND GL_ChartOfAccount.AccountCategoryID BETWEEN {strAcCategoryFrom} AND {strAcCategoryTo} 
                                  AND AccountCode BETWEEN '{strAccountCodeFrom}' AND '{strAccountCodeTo}' 
                                  AND CompanyID = {intCompanyID} 
                                ORDER BY AccountCode";
                }

                // Load data
                dtSource = LoadDataTable("", strSQL);

                //ds.Tables.Add("Table");
                //var table = dt.Tables["Table"];

                dt.Columns.Add("VoucherTitle", typeof(string)).DefaultValue = "";
                dt.Columns.Add("AccountLevel", typeof(double)).DefaultValue = 0;
                dt.Columns.Add("Level1AccountCode", typeof(string)).DefaultValue = "";
                dt.Columns.Add("Level1AccountName", typeof(string)).DefaultValue = "";
                dt.Columns.Add("Level2AccountCode", typeof(string)).DefaultValue = "";
                dt.Columns.Add("Level2AccountName", typeof(string)).DefaultValue = "";
                dt.Columns.Add("Level3AccountCode", typeof(string)).DefaultValue = "";
                dt.Columns.Add("Level3AccountName", typeof(string)).DefaultValue = "";
                dt.Columns.Add("Level4AccountCode", typeof(string)).DefaultValue = "";
                dt.Columns.Add("Level4AccountName", typeof(string)).DefaultValue = "";
                dt.Columns.Add("Level5AccountCode", typeof(string)).DefaultValue = "";
                dt.Columns.Add("Level5AccountName", typeof(string)).DefaultValue = "";
                dt.Columns.Add("Level6AccountCode", typeof(string)).DefaultValue = "";
                dt.Columns.Add("Level6AccountName", typeof(string)).DefaultValue = "";
                dt.Columns.Add("AccountID", typeof(string)).DefaultValue = "";
                dt.Columns.Add("AccountCode", typeof(string)).DefaultValue = "";
                dt.Columns.Add("AccountName", typeof(string)).DefaultValue = "";
                dt.Columns.Add("OPBDr", typeof(double)).DefaultValue = 0;
                dt.Columns.Add("OPBCr", typeof(double)).DefaultValue = 0;
                dt.Columns.Add("PeriodDr", typeof(double)).DefaultValue = 0;
                dt.Columns.Add("PeriodCr", typeof(double)).DefaultValue = 0;
                dt.Columns.Add("ClosingDr", typeof(double)).DefaultValue = 0;
                dt.Columns.Add("ClosingCr", typeof(double)).DefaultValue = 0;

                // Initialize BindingSource
                bsRptSource = new DataTable();

                if (dtSource.Rows.Count > 0)
                {
                    //Opening
                    strSQL = $@"SELECT CASE WHEN {strLevel} = 1 THEN UPPER(LEFT(AccountCode, {intLevelLength[0]})) 
                                            ELSE CASE WHEN {strLevel} = 2 THEN UPPER(LEFT(AccountCode, {intLevelLength[1]})) 
                                            ELSE CASE WHEN {strLevel} = 3 THEN UPPER(LEFT(AccountCode, {intLevelLength[2]})) 
                                            ELSE CASE WHEN {strLevel} = 4 THEN UPPER(LEFT(AccountCode, {intLevelLength[3]})) 
                                            ELSE CASE WHEN {strLevel} = 5 THEN UPPER(LEFT(AccountCode, {intLevelLength[4]})) 
                                            ELSE CASE WHEN {strLevel} = 6 THEN UPPER(LEFT(AccountCode, {intLevelLength[5]})) 
                                            ELSE UPPER(LEFT(AccountCode, {intLevelLength[6]})) END END END END END END AS AccountCode, 
                                       SUM(Debit) AS Debit, 
                                       SUM(Credit) AS Credit  
                                FROM (
                                    SELECT GL_ChartOfAccount.AccountCode AS AccountCode, 
                                           CASE WHEN SUM(Debit) - SUM(Credit) > 0 THEN SUM(Debit) - SUM(Credit) ELSE 0 END AS Debit,  
                                           CASE WHEN SUM(Credit) - SUM(Debit) > 0 THEN SUM(Credit) - SUM(Debit) ELSE 0 END AS Credit 
                                    FROM GL_tblVoucherHead  
                                    INNER JOIN GL_tblVoucherDetail ON GL_tblVoucherHead.TranID = GL_tblVoucherDetail.TranID 
                                    INNER JOIN GL_ChartOfAccount ON GL_tblVoucherDetail.AccountID = GL_ChartOfAccount.AccountID 
                                    WHERE CASE WHEN {strLevel} = 1 THEN UPPER(LEFT(AccountCode, {intLevelLength[0]})) 
                                               ELSE CASE WHEN {strLevel} = 2 THEN UPPER(LEFT(AccountCode, {intLevelLength[1]})) 
                                               ELSE CASE WHEN {strLevel} = 3 THEN UPPER(LEFT(AccountCode, {intLevelLength[2]})) 
                                               ELSE CASE WHEN {strLevel} = 4 THEN UPPER(LEFT(AccountCode, {intLevelLength[3]})) 
                                               ELSE CASE WHEN {strLevel} = 5 THEN UPPER(LEFT(AccountCode, {intLevelLength[4]})) 
                                               ELSE CASE WHEN {strLevel} = 6 THEN UPPER(LEFT(AccountCode, {intLevelLength[5]})) 
                                               ELSE UPPER(LEFT(AccountCode, {intLevelLength[6]})) END END END END END END 
                                          BETWEEN '{strAccountCodeFrom}' AND '{strAccountCodeTo}' 
                                      AND GL_tblVoucherHead.VoucherDate < '{strFrDate}' 
                                      {strStatusWhere} 
                                      AND (GL_tblVoucherHead.BranchID BETWEEN '{strUnitIDFrom}' AND '{strUnitIDTo}') 
                                      AND GL_tblVoucherHead.CompanyID = {intCompanyID} 
                                    GROUP BY GL_ChartOfAccount.AccountCode
                                ) AS Temp  
                                GROUP BY CASE WHEN {strLevel} = 1 THEN UPPER(LEFT(AccountCode, {intLevelLength[0]})) 
                                              ELSE CASE WHEN {strLevel} = 2 THEN UPPER(LEFT(AccountCode, {intLevelLength[1]})) 
                                              ELSE CASE WHEN {strLevel} = 3 THEN UPPER(LEFT(AccountCode, {intLevelLength[2]})) 
                                              ELSE CASE WHEN {strLevel} = 4 THEN UPPER(LEFT(AccountCode, {intLevelLength[3]})) 
                                              ELSE CASE WHEN {strLevel} = 5 THEN UPPER(LEFT(AccountCode, {intLevelLength[4]})) 
                                              ELSE CASE WHEN {strLevel} = 6 THEN UPPER(LEFT(AccountCode, {intLevelLength[5]})) 
                                              ELSE UPPER(LEFT(AccountCode, {intLevelLength[6]})) END END END END END END 
                                HAVING (SUM(Debit) <> 0 OR SUM(Credit) <> 0)  
                                ORDER BY CASE WHEN {strLevel} = 1 THEN UPPER(LEFT(AccountCode, {intLevelLength[0]})) 
                                              ELSE CASE WHEN {strLevel} = 2 THEN UPPER(LEFT(AccountCode, {intLevelLength[1]})) 
                                              ELSE CASE WHEN {strLevel} = 3 THEN UPPER(LEFT(AccountCode, {intLevelLength[2]})) 
                                              ELSE CASE WHEN {strLevel} = 4 THEN UPPER(LEFT(AccountCode, {intLevelLength[3]})) 
                                              ELSE CASE WHEN {strLevel} = 5 THEN UPPER(LEFT(AccountCode, {intLevelLength[4]})) 
                                              ELSE CASE WHEN {strLevel} = 6 THEN UPPER(LEFT(AccountCode, {intLevelLength[5]})) 
                                              ELSE UPPER(LEFT(AccountCode, {intLevelLength[6]})) END END END END END END";

                    dtTrailUpdate = LoadDataTable("", strSQL);

                    //Period Transaction
                    strSQL = $@"SELECT CASE WHEN {strLevel} = 1 THEN UPPER(LEFT(AccountCode, {intLevelLength[0]})) 
                                               ELSE CASE WHEN {strLevel} = 2 THEN UPPER(LEFT(AccountCode, {intLevelLength[1]})) 
                                               ELSE CASE WHEN {strLevel} = 3 THEN UPPER(LEFT(AccountCode, {intLevelLength[2]})) 
                                               ELSE CASE WHEN {strLevel} = 4 THEN UPPER(LEFT(AccountCode, {intLevelLength[3]})) 
                                               ELSE CASE WHEN {strLevel} = 5 THEN UPPER(LEFT(AccountCode, {intLevelLength[4]})) 
                                               ELSE CASE WHEN {strLevel} = 6 THEN UPPER(LEFT(AccountCode, {intLevelLength[5]})) 
                                               ELSE UPPER(LEFT(AccountCode, {intLevelLength[6]})) END END END END END END AS AccountCode, 
                                          SUM(Debit) AS Debit, 
                                          SUM(Credit) AS Credit 
                                   FROM (
                                       SELECT GL_ChartOfAccount.AccountCode AS AccountCode,  
                                              SUM(Debit) AS Debit, 
                                              SUM(Credit) AS Credit 
                                       FROM GL_tblVoucherHead  
                                       INNER JOIN GL_tblVoucherDetail ON GL_tblVoucherHead.TranID = GL_tblVoucherDetail.TranID 
                                       INNER JOIN GL_ChartOfAccount ON GL_tblVoucherDetail.AccountID = GL_ChartOfAccount.AccountID 
                                       WHERE CASE WHEN {strLevel} = 1 THEN UPPER(LEFT(AccountCode, {intLevelLength[0]})) 
                                                  ELSE CASE WHEN {strLevel} = 2 THEN UPPER(LEFT(AccountCode, {intLevelLength[1]})) 
                                                  ELSE CASE WHEN {strLevel} = 3 THEN UPPER(LEFT(AccountCode, {intLevelLength[2]})) 
                                                  ELSE CASE WHEN {strLevel} = 4 THEN UPPER(LEFT(AccountCode, {intLevelLength[3]})) 
                                                  ELSE CASE WHEN {strLevel} = 5 THEN UPPER(LEFT(AccountCode, {intLevelLength[4]})) 
                                                  ELSE CASE WHEN {strLevel} = 6 THEN UPPER(LEFT(AccountCode, {intLevelLength[5]})) 
                                                  ELSE UPPER(LEFT(AccountCode, {intLevelLength[6]})) END END END END END END 
                                             BETWEEN '{strAccountCodeFrom}' AND '{strAccountCodeTo}' 
                                         AND GL_tblVoucherHead.VoucherDate BETWEEN '{strFrDate}' AND '{strToDate}' 
                                         AND GL_tblVoucherHead.CompanyID = {intCompanyID} 
                                         AND (GL_tblVoucherHead.BranchID BETWEEN '{strUnitIDFrom}' AND '{strUnitIDTo}') 
                                         {strStatusWhere} 
                                       GROUP BY GL_ChartOfAccount.AccountCode 
                                   ) AS Temp 
                                   GROUP BY CASE WHEN {strLevel} = 1 THEN UPPER(LEFT(AccountCode, {intLevelLength[0]})) 
                                                 ELSE CASE WHEN {strLevel} = 2 THEN UPPER(LEFT(AccountCode, {intLevelLength[1]})) 
                                                 ELSE CASE WHEN {strLevel} = 3 THEN UPPER(LEFT(AccountCode, {intLevelLength[2]})) 
                                                 ELSE CASE WHEN {strLevel} = 4 THEN UPPER(LEFT(AccountCode, {intLevelLength[3]})) 
                                                 ELSE CASE WHEN {strLevel} = 5 THEN UPPER(LEFT(AccountCode, {intLevelLength[4]})) 
                                                 ELSE CASE WHEN {strLevel} = 6 THEN UPPER(LEFT(AccountCode, {intLevelLength[5]})) 
                                                 ELSE UPPER(LEFT(AccountCode, {intLevelLength[6]})) END END END END END END 
                                   HAVING (SUM(Debit) <> 0 OR SUM(Credit) <> 0) 
                                   ORDER BY CASE WHEN {strLevel} = 1 THEN UPPER(LEFT(AccountCode, {intLevelLength[0]})) 
                                                 ELSE CASE WHEN {strLevel} = 2 THEN UPPER(LEFT(AccountCode, {intLevelLength[1]})) 
                                                 ELSE CASE WHEN {strLevel} = 3 THEN UPPER(LEFT(AccountCode, {intLevelLength[2]})) 
                                                 ELSE CASE WHEN {strLevel} = 4 THEN UPPER(LEFT(AccountCode, {intLevelLength[3]})) 
                                                 ELSE CASE WHEN {strLevel} = 5 THEN UPPER(LEFT(AccountCode, {intLevelLength[4]})) 
                                                 ELSE CASE WHEN {strLevel} = 6 THEN UPPER(LEFT(AccountCode, {intLevelLength[5]})) 
                                                 ELSE UPPER(LEFT(AccountCode, {intLevelLength[6]})) END END END END END END";

                    dtTrailPeriod = LoadDataTable("", strSQL);

                    //bsRptSource = clsReports.ConvertToReportTable(dtSource, dtTrailUpdate, dtTrailPeriod, "4", "1");

                    #region Old Logic Commit

                    bsRptSource.Columns.Add("AccountLevel");
                    bsRptSource.Columns.Add("AccountID");
                    bsRptSource.Columns.Add("AccountCode");
                    bsRptSource.Columns.Add("AccountName");

                    for (int i = 1; i <= 6; i++)
                    {
                        bsRptSource.Columns.Add($"Level{i}AccountCode");
                        bsRptSource.Columns.Add($"Level{i}AccountName");
                    }

                    bsRptSource.Columns.Add("OPBDr", typeof(decimal));
                    bsRptSource.Columns.Add("OPBCr", typeof(decimal));
                    bsRptSource.Columns.Add("PeriodDr", typeof(decimal));
                    bsRptSource.Columns.Add("PeriodCr", typeof(decimal));
                    bsRptSource.Columns.Add("ClosingDr", typeof(decimal));
                    bsRptSource.Columns.Add("ClosingCr", typeof(decimal));

                    for (int i = 0; i < dtSource.Rows.Count; i++)
                    {
                        var newRow = bsRptSource.NewRow();

                        newRow["AccountLevel"] = strLevel;
                        newRow["AccountCode"] = dtSource.Rows[i]["AccountCode"];
                        newRow["AccountID"] = dtSource.Rows[i]["AccountID"];
                        newRow["AccountName"] = dtSource.Rows[i]["AccountName"];

                        if (strLevel == "2")
                        {
                            newRow["Level1AccountCode"] = dtSource.Rows[i]["Level1AccountCode"];
                            newRow["Level1AccountName"] = dtSource.Rows[i]["Level1AccountName"];
                        }
                        else if (strLevel == "3")
                        {
                            newRow["Level2AccountCode"] = dtSource.Rows[i]["Level2AccountCode"];
                            newRow["Level2AccountName"] = dtSource.Rows[i]["Level2AccountName"];
                            newRow["Level1AccountCode"] = dtSource.Rows[i]["Level1AccountCode"];
                            newRow["Level1AccountName"] = dtSource.Rows[i]["Level1AccountName"];
                        }
                        else if (strLevel == "4")
                        {
                            newRow["Level3AccountCode"] = dtSource.Rows[i]["Level3AccountCode"];
                            newRow["Level3AccountName"] = dtSource.Rows[i]["Level3AccountName"];
                            newRow["Level2AccountCode"] = dtSource.Rows[i]["Level2AccountCode"];
                            newRow["Level2AccountName"] = dtSource.Rows[i]["Level2AccountName"];
                            newRow["Level1AccountCode"] = dtSource.Rows[i]["Level1AccountCode"];
                            newRow["Level1AccountName"] = dtSource.Rows[i]["Level1AccountName"];
                        }
                        else if (strLevel == "5")
                        {
                            newRow["Level4AccountCode"] = dtSource.Rows[i]["Level4AccountCode"];
                            newRow["Level4AccountName"] = dtSource.Rows[i]["Level4AccountName"];
                            newRow["Level3AccountCode"] = dtSource.Rows[i]["Level3AccountCode"];
                            newRow["Level3AccountName"] = dtSource.Rows[i]["Level3AccountName"];
                            newRow["Level2AccountCode"] = dtSource.Rows[i]["Level2AccountCode"];
                            newRow["Level2AccountName"] = dtSource.Rows[i]["Level2AccountName"];
                            newRow["Level1AccountCode"] = dtSource.Rows[i]["Level1AccountCode"];
                            newRow["Level1AccountName"] = dtSource.Rows[i]["Level1AccountName"];
                        }
                        else if (strLevel == "6")
                        {
                            newRow["Level5AccountCode"] = dtSource.Rows[i]["Level5AccountCode"];
                            newRow["Level5AccountName"] = dtSource.Rows[i]["Level5AccountName"];
                            newRow["Level4AccountCode"] = dtSource.Rows[i]["Level4AccountCode"];
                            newRow["Level4AccountName"] = dtSource.Rows[i]["Level4AccountName"];
                            newRow["Level3AccountCode"] = dtSource.Rows[i]["Level3AccountCode"];
                            newRow["Level3AccountName"] = dtSource.Rows[i]["Level3AccountName"];
                            newRow["Level2AccountCode"] = dtSource.Rows[i]["Level2AccountCode"];
                            newRow["Level2AccountName"] = dtSource.Rows[i]["Level2AccountName"];
                            newRow["Level1AccountCode"] = dtSource.Rows[i]["Level1AccountCode"];
                            newRow["Level1AccountName"] = dtSource.Rows[i]["Level1AccountName"];
                        }
                        else if (strLevel == "7")
                        {
                            newRow["Level6AccountCode"] = dtSource.Rows[i]["Level6AccountCode"];
                            newRow["Level6AccountName"] = dtSource.Rows[i]["Level6AccountName"];
                            newRow["Level5AccountCode"] = dtSource.Rows[i]["Level5AccountCode"];
                            newRow["Level5AccountName"] = dtSource.Rows[i]["Level5AccountName"];
                            newRow["Level4AccountCode"] = dtSource.Rows[i]["Level4AccountCode"];
                            newRow["Level4AccountName"] = dtSource.Rows[i]["Level4AccountName"];
                            newRow["Level3AccountCode"] = dtSource.Rows[i]["Level3AccountCode"];
                            newRow["Level3AccountName"] = dtSource.Rows[i]["Level3AccountName"];
                            newRow["Level2AccountCode"] = dtSource.Rows[i]["Level2AccountCode"];
                            newRow["Level2AccountName"] = dtSource.Rows[i]["Level2AccountName"];
                            newRow["Level1AccountCode"] = dtSource.Rows[i]["Level1AccountCode"];
                            newRow["Level1AccountName"] = dtSource.Rows[i]["Level1AccountName"];
                        }

                        newRow["OPBDr"] = 0;
                        newRow["OPBCr"] = 0;

                        // Opening Balance (Before Period Transaction)
                        for (int x = 0; x < dtTrailUpdate.Rows.Count; x++)
                        {
                            if (dtSource.Rows[i]["AccountCode"].ToString() == dtTrailUpdate.Rows[x]["AccountCode"].ToString())
                            {
                                newRow["OPBDr"] = Convert.ToDecimal(newRow["OPBDr"]) + Convert.ToDecimal(dtTrailUpdate.Rows[x]["Debit"]);
                                newRow["OPBCr"] = Convert.ToDecimal(newRow["OPBCr"]) + Convert.ToDecimal(dtTrailUpdate.Rows[x]["Credit"]);
                            }
                        }

                        // Opening Balance Netting
                        if (strNetOption == "1")
                        {
                            decimal opbDr = Convert.ToDecimal(newRow["OPBDr"]);
                            decimal opbCr = Convert.ToDecimal(newRow["OPBCr"]);
                            if (opbDr > opbCr)
                            {
                                newRow["OPBDr"] = opbDr - opbCr;
                                newRow["OPBCr"] = 0;
                            }
                            else
                            {
                                newRow["OPBCr"] = opbCr - opbDr;
                                newRow["OPBDr"] = 0;
                            }
                        }

                        newRow["PeriodDr"] = 0;
                        newRow["PeriodCr"] = 0;

                        // Between Period Transaction Update
                        for (int y = 0; y < dtTrailPeriod.Rows.Count; y++)
                        {
                            if (newRow["AccountCode"].ToString() == dtTrailPeriod.Rows[y]["AccountCode"].ToString())
                            {
                                newRow["PeriodDr"] = dtTrailPeriod.Rows[y]["Debit"];
                                newRow["PeriodCr"] = dtTrailPeriod.Rows[y]["Credit"];
                            }
                        }

                        // Closing Balance Update (After Period Transaction)
                        decimal totalDr = Convert.ToDecimal(newRow["OPBDr"]) + Convert.ToDecimal(newRow["PeriodDr"]);
                        decimal totalCr = Convert.ToDecimal(newRow["OPBCr"]) + Convert.ToDecimal(newRow["PeriodCr"]);

                        newRow["ClosingDr"] = totalDr;
                        newRow["ClosingCr"] = totalDr; // same as Dr, will be adjusted if netting applies

                        // Closing Balance Netting
                        if (strNetOption == "1")
                        {
                            if (totalDr > totalCr)
                            {
                                newRow["ClosingDr"] = totalDr - totalCr;
                                newRow["ClosingCr"] = 0;
                            }
                            else
                            {
                                newRow["ClosingDr"] = 0;
                                newRow["ClosingCr"] = totalCr - totalDr;
                            }
                        }

                        if (Convert.ToDecimal(newRow["OPBDr"]) > 0 || Convert.ToDecimal(newRow["OPBCr"]) > 0 || Convert.ToDecimal(newRow["PeriodDr"]) > 0
                            || Convert.ToDecimal(newRow["PeriodCr"]) > 0 || Convert.ToDecimal(newRow["ClosingDr"]) > 0 || Convert.ToDecimal(newRow["ClosingCr"]) > 0)
                            bsRptSource.Rows.Add(newRow);

                        //bsRptSource.EndEdit();

                    }
                    #endregion
                }

                // ====== Report Options  ========
                if (bsRptSource.Rows.Count > 0)
                    dt = bsRptSource;

            }
            catch (Exception ex)
            {
                // Log the exception if needed
                // For now, optionally add the exception info to the DataSet for debugging
                DataTable errorTable = new DataTable("Error");
                errorTable.Columns.Add("Message", typeof(string));
                errorTable.Rows.Add(ex.Message);
                dt = errorTable;
            }

            return dt;
        }

        public List<AuditTrialReport> GetAuditTrail(pParamModel pParamModel)
        {
            List<AuditTrialReport> dt_AuditTrailReport = new List<AuditTrialReport>();
            try
            {
                string strQuery = "", pWhereClause = "";
                List<string> whereConditions = new List<string>();

                if (!string.IsNullOrWhiteSpace(pParamModel.BetweenFromDate) &&
            !pParamModel.BetweenFromDate.Equals("1900-01-01"))
                {
                    whereConditions.Add($"VoucherDate BETWEEN @FromDate AND @ToDate ");
                }

                if (pParamModel.VoucherType != null && pParamModel.VoucherType.Any())
                {
                    string commaSeparated = string.Join(",", pParamModel.VoucherType);
                    whereConditions.Add($"VoucherTypeID IN ({commaSeparated})");
                }

                pWhereClause = whereConditions.Count > 0
                    ? " WHERE " + string.Join(" AND ", whereConditions)
                    : "";

                if (_con.State == System.Data.ConnectionState.Closed)
                    _con.Open();

                strQuery = @$"SELECT  AccountCode, AccountName, CONVERT(VARCHAR, ChequeDate, 103) AS ChequeDate, ChequeNo, CostCenterCode,
            CostCenterName,Credit, Debit,Narration, ReferenceNo, CONVERT(VARCHAR, VoucherDate, 103) AS VoucherDate,VoucherID,VoucherType 
            FROM vw_GL_AuditTrail {pWhereClause}";

                dt_AuditTrailReport = _con.Query<AuditTrialReport>(strQuery, new
                {
                    @FromDate = pParamModel.BetweenFromDate,
                    @ToDate = pParamModel.BetweenToDate
                }).ToList();
                _con.Close();
            }
            catch (Exception)
            {
                _con.Close();
                dt_AuditTrailReport = new List<AuditTrialReport>();
            }

            return dt_AuditTrailReport;
        }

        public DataTable GetYearlyProfitAndLossStatement(pParamModel pParamModel, bool isComparisonReport = false)
        {
            DataTable dt = new DataTable("Table");
            try
            {
                string strToDate, strFrDate;
                DateTime dtFrDate, dtToDate, asOnDate;
                string strYTDFrDate, strYTDToDate;
                string strPrvYTDFrDate, strPrvYTDToDate;
                string strStatusWhere = "";
                string strStatus;
                int intLevel;
                int intLevelWidth = 0, intCompanyID = 0, intFeatureID = 0;
                string strSQL = "";
                DateTime dtYTDFrDate, dtYTDToDate, dtPrvYTDFrDate, dtPrvYTDToDate;

                DataTable dtSource = new DataTable();
                DataTable dtReport = new DataTable();
                DataTable bsRptSource;
                DataSet ds = new DataSet();

                // Get Criteria
                strFrDate = pParamModel.BetweenFromDate; //pds.Tables[0].Rows[0][0].ToString();
                strToDate = !isComparisonReport ? pParamModel.pTxtDate : pParamModel.BetweenToDate; //pds.Tables[0].Rows[0][1].ToString();
                intLevel = pParamModel.pLevel; //Convert.ToInt32(pds.Tables[0].Rows[0][3]);
                strStatus = pParamModel.pStatus; //pds.Tables[0].Rows[0][8].ToString();
                intCompanyID = pParamModel.pCompanyID;
                intFeatureID = GetDefaultOneValue<int>(GetOneValue("CFG_tblFeatureHead", "FeatureID", $"Where FeatureName = 'Chart of Account'"));

                if (!isComparisonReport)
                {
                    DateTime.TryParse(pParamModel.pTxtDate, out asOnDate);
                    strFrDate = LoadFiscalYear(intCompanyID, asOnDate, "FSD");
                }
                else
                {
                    if (DateTime.TryParse(strFrDate, out dtFrDate))
                        strFrDate = dtFrDate.ToString(ServerDateFormat);
                    else
                        strFrDate = "";

                }

                if (DateTime.TryParse(strToDate, out dtToDate))
                    strToDate = dtToDate.ToString(ServerDateFormat);
                else
                    strToDate = "";

                if (DateTime.TryParse(strFrDate, out dtFrDate))
                    strYTDFrDate = LoadFiscalYear(intCompanyID, dtFrDate, "FSD");
                else
                    strYTDFrDate = "";

                if (DateTime.TryParse(strToDate, out dtToDate))
                    strYTDToDate = LoadFiscalYear(intCompanyID, dtToDate, "FED");
                else
                    strYTDToDate = "";

                //strYTDFrDate = objgeneral.LoadFiscalYear(intCompanyID, dtFrDate, "FSD");
                //strYTDToDate = objgeneral.LoadFiscalYear(intCompanyID, dtToDate, "FED");

                // Previous Fiscal Year Dates
                if (DateTime.TryParse(strYTDFrDate, out dtYTDFrDate))
                    strPrvYTDFrDate = dtYTDFrDate.AddYears(-1).ToString(ServerDateFormat);
                else
                    strPrvYTDFrDate = "";

                if (DateTime.TryParse(strYTDToDate, out dtYTDToDate))
                    strPrvYTDToDate = dtYTDToDate.AddYears(-1).ToString(ServerDateFormat);
                else
                    strPrvYTDToDate = "";

                if (strStatus == "All")
                    strStatusWhere = " AND vw_GL_Transaction.ApprovalStatus NOT IN ('Draft','Return','Reject') ";
                else if (strStatus == "Pending")
                    strStatusWhere = " AND vw_GL_Transaction.ApprovalStatus ='Submit' ";
                else if (strStatus == "Approved")
                    strStatusWhere = " AND vw_GL_Transaction.ApprovalStatus ='Approved' ";

                if (intLevel == 0)
                    intLevel = 7;

                intLevelWidth = GetLevelLength(intFeatureID, intLevel, intCompanyID);

                switch (intLevel)
                {
                    case 1:
                        strSQL = "SELECT AccountCode, AccountName " +
                                 "FROM GL_ChartOfAccount " +
                                 "INNER JOIN GL_AccountCategory ON GL_ChartOfAccount.AccountCategoryID = GL_AccountCategory.AccountCategoryID " +
                                 $"WHERE AccountLevel = {intLevel} AND AccountGroup IN ('Revenue','CostofGoods','Expenses','OtherIncome') AND GL_ChartOfAccount.CompanyID = {intCompanyID} ORDER BY AccountCode";
                        break;
                    case 2:
                        strSQL = $"SELECT Level1AccountCode, Level1AccountName, AccountCode, AccountName FROM vw_GL_ChartOfAccountLevel2 WHERE AccountGroup IN ('Revenue','CostofGoods','Expenses','OtherIncome') AND CompanyID = {intCompanyID} ORDER BY AccountCode";
                        break;
                    case 3:
                        strSQL = $"SELECT Level1AccountCode, Level1AccountName, Level2AccountCode, Level2AccountName, AccountCode, AccountName FROM vw_GL_ChartOfAccountLevel3 WHERE AccountGroup IN ('Revenue','CostofGoods','Expenses','OtherIncome') AND CompanyID = {intCompanyID} ORDER BY AccountCode";
                        break;
                    case 4:
                        strSQL = $"SELECT Level1AccountCode, Level1AccountName, Level2AccountCode, Level2AccountName, Level3AccountCode, Level3AccountName, AccountCode, AccountName FROM vw_GL_ChartOfAccountLevel4 WHERE AccountGroup IN ('Revenue','CostofGoods','Expenses','OtherIncome') AND CompanyID = {intCompanyID} ORDER BY AccountCode";
                        break;
                    case 5:
                        strSQL = $"SELECT Level1AccountCode, Level1AccountName, Level2AccountCode, Level2AccountName, Level3AccountCode, Level3AccountName, Level4AccountCode, Level4AccountName, AccountCode, AccountName FROM vw_GL_ChartOfAccountLevel5 WHERE AccountGroup IN ('Revenue','CostofGoods','Expenses','OtherIncome') AND CompanyID = {intCompanyID} ORDER BY AccountCode";
                        break;
                    case 6:
                        strSQL = $"SELECT Level1AccountCode, Level1AccountName, Level2AccountCode, Level2AccountName, Level3AccountCode, Level3AccountName, Level4AccountCode, Level4AccountName, Level5AccountCode, Level5AccountName, AccountCode, AccountName FROM vw_GL_ChartOfAccountLevel6 WHERE AccountGroup IN ('Revenue','CostofGoods','Expenses','OtherIncome') AND CompanyID = {intCompanyID} ORDER BY AccountCode";
                        break;
                    case 7:
                    default:
                        strSQL = $"SELECT Level1AccountCode, Level1AccountName, Level2AccountCode, Level2AccountName, Level3AccountCode, Level3AccountName, Level4AccountCode, Level4AccountName, Level5AccountCode, Level5AccountName, Level6AccountCode, Level6AccountName, AccountCode, AccountName FROM vw_GL_ChartOfAccountLevel7 WHERE AccountGroup IN ('Revenue','CostofGoods','Expenses','OtherIncome') AND CompanyID = {intCompanyID} ORDER BY AccountCode";
                        break;
                }

                dtSource = LoadDataTable("", strSQL);

                // Initialize final DataTable
                string[] columns = new string[]
                {
            "AccountLevel", "IncomeGroup", "AccountCategoryName",
            "Level1AccountCode", "Level1AccountName", "Level2AccountCode", "Level2AccountName",
            "Level3AccountCode", "Level3AccountName", "Level4AccountCode", "Level4AccountName",
            "Level5AccountCode", "Level5AccountName", "Level6AccountCode", "Level6AccountName",
            "AccountCode", "AccountName", "Amount", "PreviousAmount", "YTDAmount", "PreviousYTDAmount"
                };

                foreach (string col in columns)
                {
                    Type type = (col.Contains("Amount")) ? typeof(double) : typeof(string);
                    dt.Columns.Add(col, type).DefaultValue = (type == typeof(string)) ? "" : 0.0;
                }

                //--Current Periodic
                strSQL = "";

                strSQL = $@"SELECT  IncomeGroup, AccountCategoryName, tblTemp.AccountCode,  SUM(Amount) AS Amount, SUM(PreviousAmount) AS PreviousAmount, SUM(YTDAmount) AS YTDAmount, SUM(PreviousYTDAmount) AS PreviousYTDAmount 
                FROM (SELECT 
                        CASE 
                            WHEN vw_GL_Transaction.AccountGroup = 'Revenue' THEN '1-GROSS PROFIT' 
                            WHEN vw_GL_Transaction.AccountGroup = 'CostofGoods' THEN '1-GROSS PROFIT' 
                            WHEN vw_GL_Transaction.AccountGroup = 'Expenses' THEN '3-EXPENSE' 
                            WHEN vw_GL_Transaction.AccountGroup = 'OtherIncome' THEN '2-OTHER' 
                            ELSE '' 
                        END AS IncomeGroup,
                        AccountCategoryName, 
                        LEFT(vw_GL_Transaction.AccountCode, {intLevelWidth}) AS AccountCode,
                        SUM(CASE 
                            WHEN vw_GL_Transaction.AccountGroup IN ('Revenue','CostofGoods','Expenses','OtherIncome') 
                            THEN Credit - Debit 
                            ELSE 0 
                        END) AS Amount,
                        0 AS PreviousAmount, 
                        0 AS YTDAmount, 
                        0 AS PreviousYTDAmount
                FROM vw_GL_Transaction 
                WHERE vw_GL_Transaction.VoucherDate BETWEEN '{strFrDate}' AND '{strToDate}' 
                    {strStatusWhere} 
                    AND vw_GL_Transaction.CompanyID = {intCompanyID} 
                    AND vw_GL_Transaction.AccountGroup IN ('Revenue','CostofGoods','Expenses','OtherIncome') 
                    AND LEN(LEFT(vw_GL_Transaction.AccountCode, {intLevelWidth})) <= {intLevelWidth}
                GROUP BY 
                    vw_GL_Transaction.AccountGroup, 
                    AccountCategoryName, 
                    LEFT(vw_GL_Transaction.AccountCode, {intLevelWidth}) ";

                //--Previous Periodic
                strSQL += $@" UNION ALL 
                        SELECT 
                            CASE 
                                WHEN vw_GL_Transaction.AccountGroup = 'Revenue' THEN '1-GROSS PROFIT' 
                                WHEN vw_GL_Transaction.AccountGroup = 'CostofGoods' THEN '1-GROSS PROFIT' 
                                WHEN vw_GL_Transaction.AccountGroup = 'Expenses' THEN '3-EXPENSE' 
                                WHEN vw_GL_Transaction.AccountGroup = 'OtherIncome' THEN '2-OTHER' 
                                ELSE '' 
                            END AS IncomeGroup,
                            AccountCategoryName, 
                            LEFT(vw_GL_Transaction.AccountCode, {intLevelWidth}) AS AccountCode,
                            0 AS Amount,
                            SUM(CASE 
                                WHEN vw_GL_Transaction.AccountGroup IN ('Revenue','CostofGoods','Expenses','OtherIncome') 
                                THEN Credit - Debit 
                                ELSE 0 
                            END) AS PreviousAmount,
                            0 AS YTDAmount, 
                            0 AS PreviousYTDAmount
                        FROM vw_GL_Transaction 
                        WHERE vw_GL_Transaction.VoucherDate BETWEEN DATEADD(YEAR, -1, '{strFrDate}') AND DATEADD(YEAR, -1, '{strToDate}')
                            {strStatusWhere}
                            AND vw_GL_Transaction.CompanyID = {intCompanyID}
                            AND vw_GL_Transaction.AccountGroup IN ('Revenue','CostofGoods','Expenses','OtherIncome')
                            AND LEN(LEFT(vw_GL_Transaction.AccountCode, {intLevelWidth})) <= {intLevelWidth}
                        GROUP BY 
                            vw_GL_Transaction.AccountGroup, 
                            AccountCategoryName, 
                            LEFT(vw_GL_Transaction.AccountCode, {intLevelWidth}) ";

                //--Current YTD
                strSQL += $@" UNION ALL
                        SELECT 
                              CASE 
                                  WHEN vw_GL_Transaction.AccountGroup = 'Revenue' THEN '1-GROSS PROFIT' 
                                  WHEN vw_GL_Transaction.AccountGroup = 'CostofGoods' THEN '1-GROSS PROFIT' 
                                  WHEN vw_GL_Transaction.AccountGroup = 'Expenses' THEN '3-EXPENSE' 
                                  WHEN vw_GL_Transaction.AccountGroup = 'OtherIncome' THEN '2-OTHER' 
                                  ELSE '' 
                              END AS IncomeGroup,
                              AccountCategoryName, 
                              LEFT(vw_GL_Transaction.AccountCode, {intLevelWidth}) AS AccountCode,
                              0 AS Amount,
                              0 AS PreviousAmount,
                              SUM(CASE 
                                  WHEN vw_GL_Transaction.AccountGroup IN ('Revenue','CostofGoods','Expenses','OtherIncome') 
                                  THEN Credit - Debit 
                                  ELSE 0 
                              END) AS YTDAmount,
                              0 AS PreviousYTDAmount
                          FROM vw_GL_Transaction 
                          WHERE vw_GL_Transaction.VoucherDate BETWEEN '{strYTDFrDate}' AND '{strYTDToDate}'
                              {strStatusWhere}
                              AND vw_GL_Transaction.CompanyID = {intCompanyID}
                              AND vw_GL_Transaction.AccountGroup IN ('Revenue','CostofGoods','Expenses','OtherIncome')
                              AND LEN(LEFT(vw_GL_Transaction.AccountCode, {intLevelWidth})) <= {intLevelWidth}
                          GROUP BY 
                              vw_GL_Transaction.AccountGroup, 
                              AccountCategoryName, 
                              LEFT(vw_GL_Transaction.AccountCode, {intLevelWidth}) ";

                //--Previous YTD
                strSQL += $@" UNION ALL
                        SELECT 
                                CASE 
                                    WHEN vw_GL_Transaction.AccountGroup = 'Revenue' THEN '1-GROSS PROFIT' 
                                    WHEN vw_GL_Transaction.AccountGroup = 'CostofGoods' THEN '1-GROSS PROFIT' 
                                    WHEN vw_GL_Transaction.AccountGroup = 'Expenses' THEN '3-EXPENSE' 
                                    WHEN vw_GL_Transaction.AccountGroup = 'OtherIncome' THEN '2-OTHER' 
                                    ELSE '' 
                                END AS IncomeGroup,
                                AccountCategoryName, 
                                LEFT(vw_GL_Transaction.AccountCode, {intLevelWidth}) AS AccountCode,
                                0 AS Amount,
                                0 AS PreviousAmount,
                                0 AS YTDAmount,
                                SUM(CASE 
                                    WHEN vw_GL_Transaction.AccountGroup IN ('Revenue','CostofGoods','Expenses','OtherIncome') 
                                    THEN Credit - Debit 
                                    ELSE 0 
                                END) AS PreviousYTDAmount
                            FROM vw_GL_Transaction 
                            WHERE vw_GL_Transaction.VoucherDate BETWEEN '{strPrvYTDFrDate}' AND '{strPrvYTDToDate}'
                                {strStatusWhere}
                                AND vw_GL_Transaction.CompanyID = {intCompanyID}
                                AND vw_GL_Transaction.AccountGroup IN ('Revenue','CostofGoods','Expenses','OtherIncome')
                                AND LEN(LEFT(vw_GL_Transaction.AccountCode, {intLevelWidth})) <= {intLevelWidth}
                            GROUP BY 
                                vw_GL_Transaction.AccountGroup, 
                                AccountCategoryName, 
                                LEFT(vw_GL_Transaction.AccountCode, {intLevelWidth})
                        ) tblTemp 
                        GROUP BY 
                            IncomeGroup, 
                            AccountCategoryName, 
                            tblTemp.AccountCode";


                dtReport = LoadDataTable("", strSQL);

                // Initialize BindingSource
                bsRptSource = new DataTable("Table");

                // Add columns as needed (same as original VB.NET logic)
                bsRptSource.Columns.Add("AccountLevel", typeof(string));
                bsRptSource.Columns.Add("IncomeGroup", typeof(string));
                bsRptSource.Columns.Add("AccountCategoryName", typeof(string));
                bsRptSource.Columns.Add("Level1AccountCode", typeof(string));
                bsRptSource.Columns.Add("Level1AccountName", typeof(string));
                bsRptSource.Columns.Add("Level2AccountCode", typeof(string));
                bsRptSource.Columns.Add("Level2AccountName", typeof(string));
                bsRptSource.Columns.Add("Level3AccountCode", typeof(string));
                bsRptSource.Columns.Add("Level3AccountName", typeof(string));
                bsRptSource.Columns.Add("Level4AccountCode", typeof(string));
                bsRptSource.Columns.Add("Level4AccountName", typeof(string));
                bsRptSource.Columns.Add("Level5AccountCode", typeof(string));
                bsRptSource.Columns.Add("Level5AccountName", typeof(string));
                bsRptSource.Columns.Add("Level6AccountCode", typeof(string));
                bsRptSource.Columns.Add("Level6AccountName", typeof(string));
                bsRptSource.Columns.Add("AccountCode", typeof(string));
                bsRptSource.Columns.Add("AccountName", typeof(string));
                bsRptSource.Columns.Add("Amount", typeof(double));
                bsRptSource.Columns.Add("PreviousAmount", typeof(double));
                bsRptSource.Columns.Add("YTDAmount", typeof(double));
                bsRptSource.Columns.Add("PreviousYTDAmount", typeof(double));

                // Fill final table from dtSource and dtReport
                for (int i = 0; i < dtSource.Rows.Count; i++)
                {
                    string accountCode = dtSource.Rows[i]["AccountCode"].ToString();
                    dtReport.DefaultView.RowFilter = $"AccountCode = '{accountCode}'";

                    if (dtReport.DefaultView.Count > 0)
                    {
                        var newRow = bsRptSource.NewRow();

                        newRow["AccountLevel"] = intLevel;
                        newRow["AccountCode"] = accountCode;
                        newRow["AccountName"] = dtSource.Rows[i]["AccountName"];

                        // Handle levels (similar to original logic)
                        for (int level = 1; level <= intLevel - 1; level++)
                        {
                            newRow[$"Level{level}AccountCode"] = dtSource.Rows[i][$"Level{level}AccountCode"];
                            newRow[$"Level{level}AccountName"] = dtSource.Rows[i][$"Level{level}AccountName"];
                        }

                        // Fill amounts from dtReport
                        foreach (DataRow row in dtReport.Select($"AccountCode = '{accountCode}'"))
                        {
                            newRow["IncomeGroup"] = row["IncomeGroup"];
                            newRow["AccountCategoryName"] = row["AccountCategoryName"];
                            newRow["Amount"] = row["Amount"];
                            newRow["PreviousAmount"] = row["PreviousAmount"];
                            newRow["YTDAmount"] = row["YTDAmount"];
                            newRow["PreviousYTDAmount"] = row["PreviousYTDAmount"];
                        }

                        bsRptSource.Rows.Add(newRow);
                    }
                }

                // ====== Report Options  ========
                if (bsRptSource.Rows.Count > 0)
                    dt = bsRptSource;
                else
                    dt = new DataTable();
            }
            catch (Exception ex)
            {
                DataTable errorTable = new DataTable("Error");
                errorTable.Columns.Add("Message", typeof(string));
                errorTable.Rows.Add(ex.Message);
                dt = errorTable;
            }

            return dt;
        }

        public DataTable GetMonthlyProfitAndLossStatement(pParamModel pParamModel)
        {
            DataTable dt = new DataTable("Table");
            try
            {
                string strToDate, strFrDate;
                DateTime dtFrDate, dtToDate;
                string strYTDFrDate, strYTDToDate;
                string strPrvYTDFrDate, strPrvYTDToDate;
                string strStatusWhere = "";
                string strStatus;
                string strFiscalStartMonth, strMonths;
                int intLevel;
                int intLevelWidth = 0, intCompanyID = 0, intFeatureID = 0;
                string strSQL = "";
                DateTime dtYTDFrDate, dtYTDToDate, dtPrvYTDFrDate, dtPrvYTDToDate;

                DataTable dtSource = new DataTable();
                DataTable dtReport = new DataTable();
                DataTable bsRptSource;
                DataSet ds = new DataSet();

                // Get Criteria
                strFrDate = pParamModel.BetweenFromDate; //pds.Tables[0].Rows[0][0].ToString();
                strToDate = pParamModel.BetweenToDate; //pds.Tables[0].Rows[0][1].ToString();
                intLevel = pParamModel.pLevel; //Convert.ToInt32(pds.Tables[0].Rows[0][3]);
                strStatus = pParamModel.pStatus; //pds.Tables[0].Rows[0][8].ToString();
                intCompanyID = pParamModel.pCompanyID;

                if (DateTime.TryParse(strFrDate, out dtFrDate))
                    strFrDate = dtFrDate.ToString(ServerDateFormat);
                else
                    strFrDate = "";

                if (DateTime.TryParse(strToDate, out dtToDate))
                    strToDate = dtToDate.ToString(ServerDateFormat);
                else
                    strToDate = "";

                // TryParse for YTD dates
                if (DateTime.TryParse(strFrDate, out dtYTDFrDate))
                    strYTDFrDate = dtYTDFrDate.ToString(ServerDateFormat); //clsSmartUtility.ConvertToServerFormat(strYTDFrDate, "MM/dd/yyyy");
                else
                    strYTDFrDate = "";

                if (DateTime.TryParse(strToDate, out dtYTDToDate))
                    strYTDToDate = dtYTDToDate.ToString(ServerDateFormat); //clsSmartUtility.ConvertToServerFormat(strYTDToDate, "MM/dd/yyyy");
                else
                    strYTDToDate = "";

                string ytdFromDate = LoadFiscalYear(intCompanyID, dtFrDate);
                string ytdToDate = LoadFiscalYear(intCompanyID, dtToDate);
                //DateTime ytdFromDate = ;
                //DateTime ytdToDate = ;

                // Previous Fiscal Year Dates
                if (DateTime.TryParse(strYTDFrDate, out dtYTDFrDate))
                    strPrvYTDFrDate = dtYTDFrDate.AddYears(-1).ToString(ServerDateFormat);
                else
                    strPrvYTDFrDate = "";

                if (DateTime.TryParse(strYTDToDate, out dtYTDToDate))
                    strPrvYTDToDate = dtYTDToDate.AddYears(-1).ToString(ServerDateFormat);
                else
                    strPrvYTDToDate = "";



                // Compare year portion
                if (dtYTDFrDate.ToString("yyyy") == dtYTDToDate.ToString("yyyy"))
                {
                    strFiscalStartMonth = "JAN";
                    strMonths = "[January],[February],[March],[April],[May],[June],[July],[August],[September],[October],[November],[December]";
                }
                else
                {
                    strFiscalStartMonth = "JUL";
                    strMonths = "[July],[August],[September],[October],[November],[December]," +
                                "[January],[February],[March],[April],[May],[June]";
                }

                // Previous YTD dates
                strPrvYTDFrDate = dtYTDFrDate.AddYears(-1).ToString(ServerDateFormat);
                strPrvYTDToDate = dtYTDToDate.AddYears(-1).ToString(ServerDateFormat);

                intFeatureID = GetDefaultOneValue<int>(GetOneValue("CFG_tblFeatureHead", "FeatureID", $"Where FeatureName = 'Chart of Account'"));

                if (strStatus == "All")
                    strStatusWhere = " AND vw_GL_Transaction.ApprovalStatus NOT IN ('Draft','Return','Reject') ";
                else if (strStatus == "Pending")
                    strStatusWhere = " AND vw_GL_Transaction.ApprovalStatus ='Submit' ";
                else if (strStatus == "Approved")
                    strStatusWhere = " AND vw_GL_Transaction.ApprovalStatus ='Approved' ";

                if (intLevel == 0)
                    intLevel = 7;

                intLevelWidth = GetLevelLength(intFeatureID, intLevel, intCompanyID);

                string companyFilter = " AND CompanyID = @CompanyID ORDER BY AccountCode";

                // Choose SQL based on level
                switch (intLevel)
                {
                    case 1:
                        strSQL = @$"SELECT AccountCode, AccountName 
                                    FROM GL_ChartOfAccount  
                                INNER JOIN GL_AccountCategory ON GL_ChartOfAccount.AccountCategoryID = GL_AccountCategory.AccountCategoryID  
                                WHERE AccountLevel = {intLevel} AND AccountGroup IN ('Revenue','CostOfGoods','Expenses','OtherIncome') AND GL_ChartOfAccount.CompanyID = @CompanyID ORDER BY AccountCode";
                        break;
                    case 2:
                        strSQL = $@"SELECT Level1AccountCode, Level1AccountName, AccountCode, AccountName FROM vw_GL_ChartOfAccountLevel2 WHERE AccountGroup IN ('Revenue','CostOfGoods','Expenses','OtherIncome') " + companyFilter;
                        break;
                    case 3:
                        strSQL = $@"SELECT Level1AccountCode, Level1AccountName, Level2AccountCode, Level2AccountName, AccountCode, AccountName FROM vw_GL_ChartOfAccountLevel3 WHERE AccountGroup IN ('Revenue','CostOfGoods','Expenses','OtherIncome')  " + companyFilter;
                        break;
                    case 4:
                        strSQL = $@"SELECT Level1AccountCode, Level1AccountName, Level2AccountCode, Level2AccountName, Level3AccountCode, Level3AccountName, AccountCode, AccountName FROM vw_GL_ChartOfAccountLevel4 WHERE AccountGroup IN ('Revenue','CostOfGoods','Expenses','OtherIncome')  " + companyFilter;
                        break;
                    case 5:
                        strSQL = $@"SELECT Level1AccountCode, Level1AccountName, Level2AccountCode, Level2AccountName, Level3AccountCode, Level3AccountName, Level4AccountCode, Level4AccountName, AccountCode, AccountName FROM vw_GL_ChartOfAccountLevel5 WHERE AccountGroup IN ('Revenue','CostOfGoods','Expenses','OtherIncome')  " + companyFilter;
                        break;
                    case 6:
                        strSQL = $@"SELECT Level1AccountCode, Level1AccountName, Level2AccountCode, Level2AccountName, Level3AccountCode, Level3AccountName, Level4AccountCode, Level4AccountName, Level5AccountCode, Level5AccountName, AccountCode, AccountName FROM vw_GL_ChartOfAccountLevel6 WHERE AccountGroup IN ('Revenue','CostOfGoods','Expenses','OtherIncome')  " + companyFilter;
                        break;
                    case 7:
                    default:
                        strSQL = $@"SELECT Level1AccountCode, Level1AccountName, Level2AccountCode, Level2AccountName, Level3AccountCode, Level3AccountName, Level4AccountCode, Level4AccountName, Level5AccountCode, Level5AccountName, Level6AccountCode, Level6AccountName, AccountCode, AccountName FROM vw_GL_ChartOfAccountLevel7 WHERE AccountGroup IN ('Revenue','CostOfGoods','Expenses','OtherIncome')  " + companyFilter;
                        break;
                }

                var parameters = new Dictionary<string, object> { { "@CompanyID", intCompanyID } };
                dtSource = LoadDataTableWithParams(strSQL, parameters);

                DataTable table = new DataTable("Table");

                table.Columns.Add("AccountLevel", typeof(string)).DefaultValue = "";
                table.Columns.Add("IncomeGroup", typeof(string)).DefaultValue = "";
                table.Columns.Add("AccountCategoryName", typeof(string)).DefaultValue = "";

                table.Columns.Add("Level1AccountCode", typeof(string)).DefaultValue = "";
                table.Columns.Add("Level1AccountName", typeof(string)).DefaultValue = "";
                table.Columns.Add("Level2AccountCode", typeof(string)).DefaultValue = "";
                table.Columns.Add("Level2AccountName", typeof(string)).DefaultValue = "";
                table.Columns.Add("Level3AccountCode", typeof(string)).DefaultValue = "";
                table.Columns.Add("Level3AccountName", typeof(string)).DefaultValue = "";
                table.Columns.Add("Level4AccountCode", typeof(string)).DefaultValue = "";
                table.Columns.Add("Level4AccountName", typeof(string)).DefaultValue = "";
                table.Columns.Add("Level5AccountCode", typeof(string)).DefaultValue = "";
                table.Columns.Add("Level5AccountName", typeof(string)).DefaultValue = "";
                table.Columns.Add("Level6AccountCode", typeof(string)).DefaultValue = "";
                table.Columns.Add("Level6AccountName", typeof(string)).DefaultValue = "";

                table.Columns.Add("AccountCode", typeof(string)).DefaultValue = "";
                table.Columns.Add("AccountName", typeof(string)).DefaultValue = "";

                for (int i = 1; i <= 12; i++)
                {
                    table.Columns.Add($"M{i}Amount", typeof(double)).DefaultValue = 0.0;
                }

                strSQL = "";

                strSQL = "SELECT IncomeGroup,AccountCategoryName,AccountCode, " + strMonths + " FROM ( " +
                "SELECT MonthName,IncomeGroup,AccountCategoryName,tblTemp.AccountCode, SUM(Amount) As Amount FROM ( " +
                "SELECT DateName(month, DateAdd(month , Month(VoucherDate) , 0 ) - 1 ) As MonthName, " +
                "CASE WHEN vw_GL_Transaction.AccountGroup='Revenue' THEN '1-GROSS PROFIT' " +
                "ELSE CASE WHEN vw_GL_Transaction.AccountGroup='CostOfGoods' THEN '1-GROSS PROFIT' " +
                "ELSE CASE WHEN vw_GL_Transaction.AccountGroup='Expenses' THEN '3-EXPENSE' " +
                "ELSE CASE WHEN vw_GL_Transaction.AccountGroup='OtherIncome' THEN '2-OTHER' ELSE '' END END END END AS IncomeGroup, " +
                "AccountCategoryName, LEFT(vw_GL_Transaction.AccountCode, " + intLevelWidth + ") AS AccountCode, " +
                "CASE WHEN vw_GL_Transaction.AccountGroup='Revenue' THEN SUM(Credit-Debit) " +
                "ELSE CASE WHEN vw_GL_Transaction.AccountGroup='CostOfGoods' THEN SUM(Credit-Debit) " +
                "ELSE CASE WHEN vw_GL_Transaction.AccountGroup='Expenses' THEN SUM(Credit-Debit) " +
                "ELSE CASE WHEN vw_GL_Transaction.AccountGroup='OtherIncome' THEN SUM(Credit-Debit) END END END END AS Amount " +
                "FROM vw_GL_Transaction " +
                "WHERE vw_GL_Transaction.VoucherDate BETWEEN '" + strFrDate + "' AND '" + strToDate + "' " +
                "AND dbo.vw_GL_Transaction.CompanyID = " + intCompanyID + " " +
                strStatusWhere + " " +
                "AND vw_GL_Transaction.AccountGroup IN ('Revenue','CostOfGoods','Expenses','OtherIncome') " +
                "AND LEN(LEFT(vw_GL_Transaction.AccountCode, " + intLevelWidth + ")) <= " + intLevelWidth + " " +
                "GROUP BY vw_GL_Transaction.AccountGroup, AccountCategoryName, LEFT(vw_GL_Transaction.AccountCode, " + intLevelWidth + "), VoucherDate " +
                ") AS tblTemp " +
                "GROUP BY IncomeGroup, AccountCategoryName, tblTemp.AccountCode, MonthName " +
                ") AS T " +
                "PIVOT(SUM(Amount) FOR MonthName IN (" + strMonths + ")) AS p";


                var parameters2 = new Dictionary<string, object>
                                    {
                                        { "@FromDate", Convert.ToDateTime(strFrDate) },
                                        { "@ToDate", Convert.ToDateTime(strToDate) },
                                        { "@CompanyID", intCompanyID }
                                    };

                dtReport = LoadDataTableWithParams(strSQL, parameters2);


                // Initialize BindingSource
                bsRptSource = new DataTable("Table");

                bsRptSource.Columns.Add("AccountLevel", typeof(string));
                bsRptSource.Columns.Add("IncomeGroup", typeof(string));
                bsRptSource.Columns.Add("AccountCategoryName", typeof(string));
                bsRptSource.Columns.Add("Level1AccountCode", typeof(string));
                bsRptSource.Columns.Add("Level1AccountName", typeof(string));
                bsRptSource.Columns.Add("Level2AccountCode", typeof(string));
                bsRptSource.Columns.Add("Level2AccountName", typeof(string));
                bsRptSource.Columns.Add("Level3AccountCode", typeof(string));
                bsRptSource.Columns.Add("Level3AccountName", typeof(string));
                bsRptSource.Columns.Add("Level4AccountCode", typeof(string));
                bsRptSource.Columns.Add("Level4AccountName", typeof(string));
                bsRptSource.Columns.Add("Level5AccountCode", typeof(string));
                bsRptSource.Columns.Add("Level5AccountName", typeof(string));
                bsRptSource.Columns.Add("Level6AccountCode", typeof(string));
                bsRptSource.Columns.Add("Level6AccountName", typeof(string));
                bsRptSource.Columns.Add("AccountCode", typeof(string));
                bsRptSource.Columns.Add("AccountName", typeof(string));

                for (int i = 1; i <= 12; i++)
                    bsRptSource.Columns.Add($"M{i}Amount", typeof(double));

                // Fill the table
                foreach (DataRow srcRow in dtSource.Rows)
                {
                    string accountCode = srcRow["AccountCode"].ToString();
                    dtReport.DefaultView.RowFilter = $"AccountCode = '{accountCode}'";

                    if (dtReport.DefaultView.Count > 0)
                    {
                        DataRow newRow = bsRptSource.NewRow();

                        newRow["AccountLevel"] = intLevel;
                        newRow["AccountCode"] = srcRow["AccountCode"];
                        newRow["AccountName"] = srcRow["AccountName"];

                        if (intLevel == 2)
                        {
                            newRow["Level1AccountCode"] = srcRow["Level1AccountCode"];
                            newRow["Level1AccountName"] = srcRow["Level1AccountName"];
                        }
                        else if (intLevel == 3)
                        {
                            newRow["Level2AccountCode"] = srcRow["Level2AccountCode"];
                            newRow["Level2AccountName"] = srcRow["Level2AccountName"];
                            newRow["Level1AccountCode"] = srcRow["Level1AccountCode"];
                            newRow["Level1AccountName"] = srcRow["Level1AccountName"];
                        }
                        else if (intLevel == 4)
                        {
                            newRow["Level3AccountCode"] = srcRow["Level3AccountCode"];
                            newRow["Level3AccountName"] = srcRow["Level3AccountName"];
                            newRow["Level2AccountCode"] = srcRow["Level2AccountCode"];
                            newRow["Level2AccountName"] = srcRow["Level2AccountName"];
                            newRow["Level1AccountCode"] = srcRow["Level1AccountCode"];
                            newRow["Level1AccountName"] = srcRow["Level1AccountName"];
                        }
                        else if (intLevel == 5)
                        {
                            newRow["Level4AccountCode"] = srcRow["Level4AccountCode"];
                            newRow["Level4AccountName"] = srcRow["Level4AccountName"];
                            newRow["Level3AccountCode"] = srcRow["Level3AccountCode"];
                            newRow["Level3AccountName"] = srcRow["Level3AccountName"];
                            newRow["Level2AccountCode"] = srcRow["Level2AccountCode"];
                            newRow["Level2AccountName"] = srcRow["Level2AccountName"];
                            newRow["Level1AccountCode"] = srcRow["Level1AccountCode"];
                            newRow["Level1AccountName"] = srcRow["Level1AccountName"];
                        }
                        else if (intLevel == 6)
                        {
                            newRow["Level5AccountCode"] = srcRow["Level5AccountCode"];
                            newRow["Level5AccountName"] = srcRow["Level5AccountName"];
                            newRow["Level4AccountCode"] = srcRow["Level4AccountCode"];
                            newRow["Level4AccountName"] = srcRow["Level4AccountName"];
                            newRow["Level3AccountCode"] = srcRow["Level3AccountCode"];
                            newRow["Level3AccountName"] = srcRow["Level3AccountName"];
                            newRow["Level2AccountCode"] = srcRow["Level2AccountCode"];
                            newRow["Level2AccountName"] = srcRow["Level2AccountName"];
                            newRow["Level1AccountCode"] = srcRow["Level1AccountCode"];
                            newRow["Level1AccountName"] = srcRow["Level1AccountName"];
                        }
                        else if (intLevel == 7)
                        {
                            newRow["Level6AccountCode"] = srcRow["Level6AccountCode"];
                            newRow["Level6AccountName"] = srcRow["Level6AccountName"];
                            newRow["Level5AccountCode"] = srcRow["Level5AccountCode"];
                            newRow["Level5AccountName"] = srcRow["Level5AccountName"];
                            newRow["Level4AccountCode"] = srcRow["Level4AccountCode"];
                            newRow["Level4AccountName"] = srcRow["Level4AccountName"];
                            newRow["Level3AccountCode"] = srcRow["Level3AccountCode"];
                            newRow["Level3AccountName"] = srcRow["Level3AccountName"];
                            newRow["Level2AccountCode"] = srcRow["Level2AccountCode"];
                            newRow["Level2AccountName"] = srcRow["Level2AccountName"];
                            newRow["Level1AccountCode"] = srcRow["Level1AccountCode"];
                            newRow["Level1AccountName"] = srcRow["Level1AccountName"];
                        }

                        foreach (DataRow rptRow in dtReport.Select($"AccountCode = '{accountCode}'"))
                        {
                            newRow["IncomeGroup"] = rptRow["IncomeGroup"];
                            newRow["AccountCategoryName"] = rptRow["AccountCategoryName"];

                            if (strFiscalStartMonth == "JAN")
                            {
                                newRow["M1Amount"] = rptRow["January"];
                                newRow["M2Amount"] = rptRow["February"];
                                newRow["M3Amount"] = rptRow["March"];
                                newRow["M4Amount"] = rptRow["April"];
                                newRow["M5Amount"] = rptRow["May"];
                                newRow["M6Amount"] = rptRow["June"];
                                newRow["M7Amount"] = rptRow["July"];
                                newRow["M8Amount"] = rptRow["August"];
                                newRow["M9Amount"] = rptRow["September"];
                                newRow["M10Amount"] = rptRow["October"];
                                newRow["M11Amount"] = rptRow["November"];
                                newRow["M12Amount"] = rptRow["December"];
                            }
                            else
                            {
                                newRow["M1Amount"] = rptRow["July"];
                                newRow["M2Amount"] = rptRow["August"];
                                newRow["M3Amount"] = rptRow["September"];
                                newRow["M4Amount"] = rptRow["October"];
                                newRow["M5Amount"] = rptRow["November"];
                                newRow["M6Amount"] = rptRow["December"];
                                newRow["M7Amount"] = rptRow["January"];
                                newRow["M8Amount"] = rptRow["February"];
                                newRow["M9Amount"] = rptRow["March"];
                                newRow["M10Amount"] = rptRow["April"];
                                newRow["M11Amount"] = rptRow["May"];
                                newRow["M12Amount"] = rptRow["June"];
                            }
                        }

                        bsRptSource.Rows.Add(newRow);
                    }
                }

                // Return final dataset
                if (bsRptSource.Rows.Count > 0)
                    dt = bsRptSource;
                else
                    dt = new DataTable();

            }
            catch (Exception ex)
            {
                DataTable errorTable = new DataTable("Error");
                errorTable.Columns.Add("Message", typeof(string));
                errorTable.Rows.Add(ex.Message);
                dt = errorTable;
            }

            return dt;
        }

        public DataTable GetBalanceSheet(pParamModel pParamModel, bool isComparisonReport = false)
        {
            try
            {
                DataTable dtReport = new DataTable();
                string strAsOnDate;
                int intLevel;
                int intLevelWidth, intCompanyID, intFeatureID;
                int[] intLevelLength = new int[7];
                double dblNP = 0;
                double dblNP_PRV = 0;
                string strSQL, strNPSQL;
                string fiscalStartDate = "";

                strAsOnDate = pParamModel.pTxtDate;
                intLevel = pParamModel.pLevel;
                intCompanyID = pParamModel.pCompanyID;
                intFeatureID = GetDefaultOneValue<int>(GetOneValue("CFG_tblFeatureHead", "FeatureID", $"Where FeatureName = 'Chart of Account'"));

                var parameters = new Dictionary<string, object> { ["@CompanyID"] = intCompanyID };

                DateTime.TryParse(strAsOnDate, out DateTime asOnDate);
                strAsOnDate = asOnDate.ToString(ServerDateFormat);

                if (isComparisonReport)
                {
                    DateTime.TryParse(pParamModel.pTxtDate, out DateTime FSD);
                    fiscalStartDate = LoadFiscalYear(intCompanyID, FSD, "FSD");

                    parameters["@FiscalStartDate"] = fiscalStartDate;
                    if (!string.IsNullOrEmpty(strAsOnDate)) parameters["@AsOnDate"] = strAsOnDate;
                }
                else
                {
                    if (!string.IsNullOrEmpty(strAsOnDate)) parameters["@AsOnDate"] = strAsOnDate;
                }


                // Get level lengths
                intLevelLength[0] = GetLevelLength(intFeatureID, 1, intCompanyID);
                intLevelLength[1] = GetLevelLength(intFeatureID, 2, intCompanyID);
                intLevelLength[2] = GetLevelLength(intFeatureID, 3, intCompanyID);
                intLevelLength[3] = GetLevelLength(intFeatureID, 4, intCompanyID);
                intLevelLength[4] = GetLevelLength(intFeatureID, 5, intCompanyID);
                intLevelLength[5] = GetLevelLength(intFeatureID, 6, intCompanyID);
                intLevelLength[6] = GetLevelLength(intFeatureID, 7, intCompanyID);

                intLevelWidth = GetLevelLength(intFeatureID, intLevel, intCompanyID);

                //'ASSETS -- Current Year
                strSQL = $@"Select  '1' As AccountCategoryName, 
                 (SELECT tblCOA.AccountName from GL_ChartOfAccount tblCOA LEFT JOIN CFG_tblCompany ON tblCOA.CompanyID=CFG_tblCompany.CompanyID Where tblCOA.CompanyID={intCompanyID} AND tblCOA.AccountCode = LEFT(GL_ChartOfAccount.AccountCode,{intLevelLength[0]})) Level1Account,
                 (SELECT tblCOA.AccountName from GL_ChartOfAccount tblCOA LEFT JOIN CFG_tblCompany ON tblCOA.CompanyID=CFG_tblCompany.CompanyID Where tblCOA.CompanyID={intCompanyID} AND tblCOA.AccountCode = LEFT(GL_ChartOfAccount.AccountCode,{intLevelLength[1]})) Level2Account,
                 (SELECT tblCOA.AccountName from GL_ChartOfAccount tblCOA LEFT JOIN CFG_tblCompany ON tblCOA.CompanyID=CFG_tblCompany.CompanyID Where tblCOA.CompanyID={intCompanyID} AND tblCOA.AccountCode = LEFT(GL_ChartOfAccount.AccountCode,{intLevelLength[2]})) Level3Account,
                 (SELECT tblCOA.AccountName from GL_ChartOfAccount tblCOA LEFT JOIN CFG_tblCompany ON tblCOA.CompanyID=CFG_tblCompany.CompanyID Where tblCOA.CompanyID={intCompanyID} AND tblCOA.AccountCode = LEFT(GL_ChartOfAccount.AccountCode,{intLevelLength[3]})) Level4Account,
                 (SELECT tblCOA.AccountName from GL_ChartOfAccount tblCOA LEFT JOIN CFG_tblCompany ON tblCOA.CompanyID=CFG_tblCompany.CompanyID Where tblCOA.CompanyID={intCompanyID} AND tblCOA.AccountCode = LEFT(GL_ChartOfAccount.AccountCode,{intLevelLength[4]})) Level5Account,
                 (SELECT tblCOA.AccountName from GL_ChartOfAccount tblCOA LEFT JOIN CFG_tblCompany ON tblCOA.CompanyID=CFG_tblCompany.CompanyID Where tblCOA.CompanyID={intCompanyID} AND tblCOA.AccountCode = LEFT(GL_ChartOfAccount.AccountCode,{intLevelLength[5]})) Level6Account,
                 (SELECT tblCOA.AccountName from GL_ChartOfAccount tblCOA LEFT JOIN CFG_tblCompany ON tblCOA.CompanyID=CFG_tblCompany.CompanyID Where tblCOA.CompanyID={intCompanyID} AND tblCOA.AccountCode = LEFT(GL_ChartOfAccount.AccountCode,{intLevelLength[6]})) Level7Account,
                 Sum(Debit-Credit) As 'Amount ',0 AS 'PrvYearAmount ' From vw_GL_Transaction 
                 LEFT join GL_ChartOfAccount On GL_ChartOfAccount.AccountCode = LEFT(vw_GL_Transaction.AccountCode,{intLevelWidth})  
                 AND GL_ChartOfAccount.AccountCategoryID=vw_GL_Transaction.AccountCategoryID 
                 Where {(isComparisonReport ? "VoucherDate BETWEEN @FiscalStartDate AND @AsOnDate " : "VoucherDate <= @AsOnDate ")} 
                  AND dbo.vw_GL_Transaction.CompanyID=@CompanyID 
                  AND AccountGroup ='Assets' AND Len(LEFT(dbo.vw_GL_Transaction.AccountCode,{intLevelWidth})) <= {intLevelWidth}
                  Group by AccountGroup, GL_ChartOfAccount.AccountName,GL_ChartOfAccount.AccountCode HAVING Sum(Debit-Credit)<>0 ";

                //'ASSETS -- Previous Year
                strSQL += $@" UNION ALL Select  '1' As AccountCategoryName, 
                 (SELECT tblCOA.AccountName from GL_ChartOfAccount tblCOA LEFT JOIN CFG_tblCompany ON tblCOA.CompanyID=CFG_tblCompany.CompanyID Where tblCOA.CompanyID={intCompanyID} AND tblCOA.AccountCode = LEFT(GL_ChartOfAccount.AccountCode,{intLevelLength[0]})) Level1Account,
                 (SELECT tblCOA.AccountName from GL_ChartOfAccount tblCOA LEFT JOIN CFG_tblCompany ON tblCOA.CompanyID=CFG_tblCompany.CompanyID Where tblCOA.CompanyID={intCompanyID} AND tblCOA.AccountCode = LEFT(GL_ChartOfAccount.AccountCode,{intLevelLength[1]})) Level2Account,
                 (SELECT tblCOA.AccountName from GL_ChartOfAccount tblCOA LEFT JOIN CFG_tblCompany ON tblCOA.CompanyID=CFG_tblCompany.CompanyID Where tblCOA.CompanyID={intCompanyID} AND tblCOA.AccountCode = LEFT(GL_ChartOfAccount.AccountCode,{intLevelLength[2]})) Level3Account,
                 (SELECT tblCOA.AccountName from GL_ChartOfAccount tblCOA LEFT JOIN CFG_tblCompany ON tblCOA.CompanyID=CFG_tblCompany.CompanyID Where tblCOA.CompanyID={intCompanyID} AND tblCOA.AccountCode = LEFT(GL_ChartOfAccount.AccountCode,{intLevelLength[3]})) Level4Account,
                 (SELECT tblCOA.AccountName from GL_ChartOfAccount tblCOA LEFT JOIN CFG_tblCompany ON tblCOA.CompanyID=CFG_tblCompany.CompanyID Where tblCOA.CompanyID={intCompanyID} AND tblCOA.AccountCode = LEFT(GL_ChartOfAccount.AccountCode,{intLevelLength[4]})) Level5Account,
                 (SELECT tblCOA.AccountName from GL_ChartOfAccount tblCOA LEFT JOIN CFG_tblCompany ON tblCOA.CompanyID=CFG_tblCompany.CompanyID Where tblCOA.CompanyID={intCompanyID} AND tblCOA.AccountCode = LEFT(GL_ChartOfAccount.AccountCode,{intLevelLength[5]})) Level6Account,
                 (SELECT tblCOA.AccountName from GL_ChartOfAccount tblCOA LEFT JOIN CFG_tblCompany ON tblCOA.CompanyID=CFG_tblCompany.CompanyID Where tblCOA.CompanyID={intCompanyID} AND tblCOA.AccountCode = LEFT(GL_ChartOfAccount.AccountCode,{intLevelLength[6]})) Level7Account,
                 0 As 'Amount ',Sum(Debit-Credit) AS 'PrvYearAmount '  From vw_GL_Transaction 
                 LEFT join GL_ChartOfAccount On GL_ChartOfAccount.AccountCode = LEFT(vw_GL_Transaction.AccountCode,{intLevelWidth})  
                 AND GL_ChartOfAccount.AccountCategoryID=vw_GL_Transaction.AccountCategoryID 
                 Where VoucherDate <=DATEADD(Year,-1,@AsOnDate) 
                  AND dbo.vw_GL_Transaction.CompanyID=@CompanyID 
                  AND AccountGroup ='Assets' AND Len(LEFT(dbo.vw_GL_Transaction.AccountCode,{intLevelWidth})) <={intLevelWidth} 
                  Group by AccountGroup, GL_ChartOfAccount.AccountName,GL_ChartOfAccount.AccountCode HAVING Sum(Debit-Credit)<>0 ";

                //'LIABILITIES -- Current Year
                strSQL += $@" UNION ALL Select  '2' As AccountCategoryName, 
                 (SELECT tblCOA.AccountName from GL_ChartOfAccount tblCOA LEFT JOIN CFG_tblCompany ON tblCOA.CompanyID=CFG_tblCompany.CompanyID Where tblCOA.CompanyID={intCompanyID} AND tblCOA.AccountCode = LEFT(GL_ChartOfAccount.AccountCode,{intLevelLength[0]})) Level1Account,
                 (SELECT tblCOA.AccountName from GL_ChartOfAccount tblCOA LEFT JOIN CFG_tblCompany ON tblCOA.CompanyID=CFG_tblCompany.CompanyID Where tblCOA.CompanyID={intCompanyID} AND tblCOA.AccountCode = LEFT(GL_ChartOfAccount.AccountCode,{intLevelLength[1]})) Level2Account,
                 (SELECT tblCOA.AccountName from GL_ChartOfAccount tblCOA LEFT JOIN CFG_tblCompany ON tblCOA.CompanyID=CFG_tblCompany.CompanyID Where tblCOA.CompanyID={intCompanyID} AND tblCOA.AccountCode = LEFT(GL_ChartOfAccount.AccountCode,{intLevelLength[2]})) Level3Account,
                 (SELECT tblCOA.AccountName from GL_ChartOfAccount tblCOA LEFT JOIN CFG_tblCompany ON tblCOA.CompanyID=CFG_tblCompany.CompanyID Where tblCOA.CompanyID={intCompanyID} AND tblCOA.AccountCode = LEFT(GL_ChartOfAccount.AccountCode,{intLevelLength[3]})) Level4Account,
                 (SELECT tblCOA.AccountName from GL_ChartOfAccount tblCOA LEFT JOIN CFG_tblCompany ON tblCOA.CompanyID=CFG_tblCompany.CompanyID Where tblCOA.CompanyID={intCompanyID} AND tblCOA.AccountCode = LEFT(GL_ChartOfAccount.AccountCode,{intLevelLength[4]})) Level5Account,
                 (SELECT tblCOA.AccountName from GL_ChartOfAccount tblCOA LEFT JOIN CFG_tblCompany ON tblCOA.CompanyID=CFG_tblCompany.CompanyID Where tblCOA.CompanyID={intCompanyID} AND tblCOA.AccountCode = LEFT(GL_ChartOfAccount.AccountCode,{intLevelLength[5]})) Level6Account,
                 (SELECT tblCOA.AccountName from GL_ChartOfAccount tblCOA LEFT JOIN CFG_tblCompany ON tblCOA.CompanyID=CFG_tblCompany.CompanyID Where tblCOA.CompanyID={intCompanyID} AND tblCOA.AccountCode = LEFT(GL_ChartOfAccount.AccountCode,{intLevelLength[6]})) Level7Account,
                 Sum(Debit-Credit) As 'Amount ',0 AS 'PrvYearAmount ' From vw_GL_Transaction 
                 LEFT join GL_ChartOfAccount On GL_ChartOfAccount.AccountCode = LEFT(vw_GL_Transaction.AccountCode,{intLevelWidth})  
                 AND GL_ChartOfAccount.AccountCategoryID=vw_GL_Transaction.AccountCategoryID 
                 Where {(isComparisonReport ? "VoucherDate BETWEEN @FiscalStartDate AND @AsOnDate " : "VoucherDate <= @AsOnDate ")} 
                  AND dbo.vw_GL_Transaction.CompanyID=@CompanyID 
                  AND AccountGroup ='Liabilities' AND Len(LEFT(dbo.vw_GL_Transaction.AccountCode,{intLevelWidth})) <={intLevelWidth} 
                  Group by AccountGroup, GL_ChartOfAccount.AccountName,GL_ChartOfAccount.AccountCode ";

                //'LIABILITIES -- Previous Year
                strSQL += $@" UNION ALL Select  '2' As AccountCategoryName, 
                 (SELECT tblCOA.AccountName from GL_ChartOfAccount tblCOA LEFT JOIN CFG_tblCompany ON tblCOA.CompanyID=CFG_tblCompany.CompanyID Where tblCOA.CompanyID={intCompanyID} AND tblCOA.AccountCode = LEFT(GL_ChartOfAccount.AccountCode,{intLevelLength[0]})) Level1Account,
                 (SELECT tblCOA.AccountName from GL_ChartOfAccount tblCOA LEFT JOIN CFG_tblCompany ON tblCOA.CompanyID=CFG_tblCompany.CompanyID Where tblCOA.CompanyID={intCompanyID} AND tblCOA.AccountCode = LEFT(GL_ChartOfAccount.AccountCode,{intLevelLength[1]})) Level2Account,
                 (SELECT tblCOA.AccountName from GL_ChartOfAccount tblCOA LEFT JOIN CFG_tblCompany ON tblCOA.CompanyID=CFG_tblCompany.CompanyID Where tblCOA.CompanyID={intCompanyID} AND tblCOA.AccountCode = LEFT(GL_ChartOfAccount.AccountCode,{intLevelLength[2]})) Level3Account,
                 (SELECT tblCOA.AccountName from GL_ChartOfAccount tblCOA LEFT JOIN CFG_tblCompany ON tblCOA.CompanyID=CFG_tblCompany.CompanyID Where tblCOA.CompanyID={intCompanyID} AND tblCOA.AccountCode = LEFT(GL_ChartOfAccount.AccountCode,{intLevelLength[3]})) Level4Account,
                 (SELECT tblCOA.AccountName from GL_ChartOfAccount tblCOA LEFT JOIN CFG_tblCompany ON tblCOA.CompanyID=CFG_tblCompany.CompanyID Where tblCOA.CompanyID={intCompanyID} AND tblCOA.AccountCode = LEFT(GL_ChartOfAccount.AccountCode,{intLevelLength[4]})) Level5Account,
                 (SELECT tblCOA.AccountName from GL_ChartOfAccount tblCOA LEFT JOIN CFG_tblCompany ON tblCOA.CompanyID=CFG_tblCompany.CompanyID Where tblCOA.CompanyID={intCompanyID} AND tblCOA.AccountCode = LEFT(GL_ChartOfAccount.AccountCode,{intLevelLength[5]})) Level6Account,
                 (SELECT tblCOA.AccountName from GL_ChartOfAccount tblCOA LEFT JOIN CFG_tblCompany ON tblCOA.CompanyID=CFG_tblCompany.CompanyID Where tblCOA.CompanyID={intCompanyID} AND tblCOA.AccountCode = LEFT(GL_ChartOfAccount.AccountCode,{intLevelLength[6]})) Level7Account,
                 0 As 'Amount ',Sum(Debit-Credit) AS 'PrvYearAmount '  From vw_GL_Transaction 
                 LEFT join GL_ChartOfAccount On GL_ChartOfAccount.AccountCode = LEFT(vw_GL_Transaction.AccountCode,{intLevelWidth})  
                 AND GL_ChartOfAccount.AccountCategoryID=vw_GL_Transaction.AccountCategoryID 
                 Where VoucherDate <=DATEADD(Year,-1,@AsOnDate) 
                  AND dbo.vw_GL_Transaction.CompanyID=@CompanyID 
                  AND AccountGroup ='Liabilities' AND Len(LEFT(dbo.vw_GL_Transaction.AccountCode,{intLevelWidth})) <={intLevelWidth} 
                  Group by AccountGroup, GL_ChartOfAccount.AccountName,GL_ChartOfAccount.AccountCode ";

                //'EQUITY -- Current Year
                strSQL += $@" UNION ALL Select  '3' As AccountCategoryName, 
                 (SELECT tblCOA.AccountName from GL_ChartOfAccount tblCOA LEFT JOIN CFG_tblCompany ON tblCOA.CompanyID=CFG_tblCompany.CompanyID Where tblCOA.CompanyID={intCompanyID} AND tblCOA.AccountCode = LEFT(GL_ChartOfAccount.AccountCode,{intLevelLength[0]})) Level1Account,
                 (SELECT tblCOA.AccountName from GL_ChartOfAccount tblCOA LEFT JOIN CFG_tblCompany ON tblCOA.CompanyID=CFG_tblCompany.CompanyID Where tblCOA.CompanyID={intCompanyID} AND tblCOA.AccountCode = LEFT(GL_ChartOfAccount.AccountCode,{intLevelLength[1]})) Level2Account,
                 (SELECT tblCOA.AccountName from GL_ChartOfAccount tblCOA LEFT JOIN CFG_tblCompany ON tblCOA.CompanyID=CFG_tblCompany.CompanyID Where tblCOA.CompanyID={intCompanyID} AND tblCOA.AccountCode = LEFT(GL_ChartOfAccount.AccountCode,{intLevelLength[2]})) Level3Account,
                 (SELECT tblCOA.AccountName from GL_ChartOfAccount tblCOA LEFT JOIN CFG_tblCompany ON tblCOA.CompanyID=CFG_tblCompany.CompanyID Where tblCOA.CompanyID={intCompanyID} AND tblCOA.AccountCode = LEFT(GL_ChartOfAccount.AccountCode,{intLevelLength[3]})) Level4Account,
                 (SELECT tblCOA.AccountName from GL_ChartOfAccount tblCOA LEFT JOIN CFG_tblCompany ON tblCOA.CompanyID=CFG_tblCompany.CompanyID Where tblCOA.CompanyID={intCompanyID} AND tblCOA.AccountCode = LEFT(GL_ChartOfAccount.AccountCode,{intLevelLength[4]})) Level5Account,
                 (SELECT tblCOA.AccountName from GL_ChartOfAccount tblCOA LEFT JOIN CFG_tblCompany ON tblCOA.CompanyID=CFG_tblCompany.CompanyID Where tblCOA.CompanyID={intCompanyID} AND tblCOA.AccountCode = LEFT(GL_ChartOfAccount.AccountCode,{intLevelLength[5]})) Level6Account,
                 (SELECT tblCOA.AccountName from GL_ChartOfAccount tblCOA LEFT JOIN CFG_tblCompany ON tblCOA.CompanyID=CFG_tblCompany.CompanyID Where tblCOA.CompanyID={intCompanyID} AND tblCOA.AccountCode = LEFT(GL_ChartOfAccount.AccountCode,{intLevelLength[6]})) Level7Account,
                 Sum(Debit-Credit) As 'Amount ',0 AS 'PrvYearAmount ' From vw_GL_Transaction 
                 LEFT join GL_ChartOfAccount On GL_ChartOfAccount.AccountCode = LEFT(vw_GL_Transaction.AccountCode,{intLevelWidth})  
                 AND GL_ChartOfAccount.AccountCategoryID=vw_GL_Transaction.AccountCategoryID 
                 Where {(isComparisonReport ? "VoucherDate BETWEEN @FiscalStartDate AND @AsOnDate " : "VoucherDate <= @AsOnDate ")} 
                  AND dbo.vw_GL_Transaction.CompanyID=@CompanyID 
                  AND AccountGroup ='Equity' AND Len(LEFT(dbo.vw_GL_Transaction.AccountCode,{intLevelWidth})) <={intLevelWidth} 
                  Group by AccountGroup, GL_ChartOfAccount.AccountName,GL_ChartOfAccount.AccountCode";

                //'EQUITY -- Previous Year
                strSQL += $@" UNION ALL Select '3' As AccountCategoryName, 
                 (SELECT tblCOA.AccountName from GL_ChartOfAccount tblCOA LEFT JOIN CFG_tblCompany ON tblCOA.CompanyID=CFG_tblCompany.CompanyID Where tblCOA.CompanyID={intCompanyID} AND tblCOA.AccountCode = LEFT(GL_ChartOfAccount.AccountCode,{intLevelLength[0]})) Level1Account,
                 (SELECT tblCOA.AccountName from GL_ChartOfAccount tblCOA LEFT JOIN CFG_tblCompany ON tblCOA.CompanyID=CFG_tblCompany.CompanyID Where tblCOA.CompanyID={intCompanyID} AND tblCOA.AccountCode = LEFT(GL_ChartOfAccount.AccountCode,{intLevelLength[1]})) Level2Account,
                 (SELECT tblCOA.AccountName from GL_ChartOfAccount tblCOA LEFT JOIN CFG_tblCompany ON tblCOA.CompanyID=CFG_tblCompany.CompanyID Where tblCOA.CompanyID={intCompanyID} AND tblCOA.AccountCode = LEFT(GL_ChartOfAccount.AccountCode,{intLevelLength[2]})) Level3Account,
                 (SELECT tblCOA.AccountName from GL_ChartOfAccount tblCOA LEFT JOIN CFG_tblCompany ON tblCOA.CompanyID=CFG_tblCompany.CompanyID Where tblCOA.CompanyID={intCompanyID} AND tblCOA.AccountCode = LEFT(GL_ChartOfAccount.AccountCode,{intLevelLength[3]})) Level4Account,
                 (SELECT tblCOA.AccountName from GL_ChartOfAccount tblCOA LEFT JOIN CFG_tblCompany ON tblCOA.CompanyID=CFG_tblCompany.CompanyID Where tblCOA.CompanyID={intCompanyID} AND tblCOA.AccountCode = LEFT(GL_ChartOfAccount.AccountCode,{intLevelLength[4]})) Level5Account,
                 (SELECT tblCOA.AccountName from GL_ChartOfAccount tblCOA LEFT JOIN CFG_tblCompany ON tblCOA.CompanyID=CFG_tblCompany.CompanyID Where tblCOA.CompanyID={intCompanyID} AND tblCOA.AccountCode = LEFT(GL_ChartOfAccount.AccountCode,{intLevelLength[5]})) Level6Account,
                 (SELECT tblCOA.AccountName from GL_ChartOfAccount tblCOA LEFT JOIN CFG_tblCompany ON tblCOA.CompanyID=CFG_tblCompany.CompanyID Where tblCOA.CompanyID={intCompanyID} AND tblCOA.AccountCode = LEFT(GL_ChartOfAccount.AccountCode,{intLevelLength[6]})) Level7Account,
                 0 As 'Amount ',Sum(Debit-Credit) AS 'PrvYearAmount '  From vw_GL_Transaction 
                 LEFT join GL_ChartOfAccount On GL_ChartOfAccount.AccountCode = LEFT(vw_GL_Transaction.AccountCode,{intLevelWidth})  
                 AND GL_ChartOfAccount.AccountCategoryID=vw_GL_Transaction.AccountCategoryID 
                 Where VoucherDate <=DATEADD(Year,-1,@AsOnDate) 
                  AND dbo.vw_GL_Transaction.CompanyID=@CompanyID 
                  AND AccountGroup ='Equity' AND Len(LEFT(dbo.vw_GL_Transaction.AccountCode,{intLevelWidth})) <={intLevelWidth} 
                  Group by AccountGroup, GL_ChartOfAccount.AccountName,GL_ChartOfAccount.AccountCode";

                //'Get Profit
                strNPSQL = $@"SELECT IsNull(Sum(Credit-Debit),0) As 'TOTAL NET PROFIT BEFORE TAX' FROM vw_GL_Transaction 
                   LEFT JOIN GL_ChartOfAccount On GL_ChartOfAccount.AccountCode=LEFT(vw_GL_Transaction.AccountCode,{intLevelWidth})
                   AND GL_ChartOfAccount.AccountCategoryID=vw_GL_Transaction.AccountCategoryID 
                   Where {(isComparisonReport ? "VoucherDate BETWEEN @FiscalStartDate AND @AsOnDate " : "VoucherDate <= @AsOnDate ")} 
                   AND dbo.vw_GL_Transaction.CompanyID=@CompanyID 
                    AND AccountGroup IN ('Revenue','CostOfGoods','Expenses','OtherIncome')
                   AND Len(LEFT(dbo.vw_GL_Transaction.AccountCode,{intLevelWidth})) <= {intLevelWidth} ";

                dblNP = GetDefaultOneValue<double>(LoadSingleWithParams(strNPSQL, parameters));

                strNPSQL = $@"SELECT IsNull(Sum(Credit-Debit),0) As 'TOTAL NET PROFIT BEFORE TAX' FROM vw_GL_Transaction 
                   LEFT JOIN GL_ChartOfAccount On GL_ChartOfAccount.AccountCode=LEFT(vw_GL_Transaction.AccountCode,{intLevelWidth})
                   AND GL_ChartOfAccount.AccountCategoryID=vw_GL_Transaction.AccountCategoryID 
                   Where VoucherDate <=DATEADD(Year,-1, @AsOnDate) 
                   AND dbo.vw_GL_Transaction.CompanyID=@CompanyID 
                    AND AccountGroup IN ('Revenue','CostOfGoods','Expenses','OtherIncome')
                   AND Len(LEFT(dbo.vw_GL_Transaction.AccountCode,{intLevelWidth})) <={intLevelWidth} ";

                dblNP_PRV = GetDefaultOneValue<double>(LoadSingleWithParams(strNPSQL, parameters));

                //'PROFIT -- Current Year
                strSQL += $@" UNION ALL SELECT '3' AS AccountCategoryName, 
                 'EQUITY' AS  Level1Account, 'NET PROFIT' AS  Level2Account, 'NET PROFIT' AS Level3Account, 
                 'NET PROFIT' AS  Level4Account, 'NET PROFIT' AS  Level5Account, 'NET PROFIT' AS Level6Account, 
                 'NET PROFIT' AS  Level7Account, {dblNP} As 'Amount ', 0 AS 'PrvYearAmount ' ";

                //'PROFIT -- Previous Year
                strSQL += $@" UNION ALL SELECT '3' AS AccountCategoryName, 
                 'EQUITY' AS  Level1Account, 'NET PROFIT' AS  Level2Account, 'NET PROFIT' AS Level3Account, 
                 'NET PROFIT' AS  Level4Account, 'NET PROFIT' AS  Level5Account, 'NET PROFIT' AS Level6Account, 
                 'NET PROFIT' AS  Level7Account, 0 As 'Amount ',{dblNP_PRV} AS 'PrvYearAmount ' ";

                dtReport = LoadDataTableWithParams(strSQL, parameters);

                if (dtReport.Rows.Count > 0)
                    return dtReport;
                else
                    return new DataTable();

            }
            catch (Exception ex)
            {
                DataTable errorTable = new DataTable("Error");
                errorTable.Columns.Add("Message", typeof(string));
                errorTable.Rows.Add(ex.Message);
                return errorTable;
            }
        }

        public List<DashboardTilesAndChartData> DashboardTopExpenses(pParamModel pParamModel)
        {
            var result = new List<DashboardTilesAndChartData>();
            try
            {
                string strSQL = "", pWhereClause = "";

                if (_con.State == System.Data.ConnectionState.Closed)
                    _con.Open();

                string fromDate = DateTime.TryParse(pParamModel.BetweenFromDate, out var dtFr) && pParamModel.BetweenFromDate != "1900-01-01"
               ? dtFr.ToString(ServerDateFormat)
               : string.Empty;

                string toDate = DateTime.TryParse(pParamModel.BetweenToDate, out var dtTo) && pParamModel.BetweenToDate != "1900-01-01"
                    ? dtTo.ToString(ServerDateFormat)
                    : string.Empty;

                string whereClause = "";
                if (!string.IsNullOrEmpty(fromDate) && !string.IsNullOrEmpty(toDate))
                    whereClause += " AND GL_tblVoucherHead.VoucherDate BETWEEN @FromDate AND @ToDate";

                if (pParamModel.Branch?.Any() == true)
                    whereClause += " AND GL_tblVoucherHead.BranchID IN @BranchID";

                strSQL = $@"SELECT GL_tblVoucherHead.VoucherID AS InvoiceNo, CONVERT(VARCHAR, GL_tblVoucherHead.VoucherDate, 103) AS InvoiceDate,  GL_ChartOfAccount.AccountCode, GL_ChartOfAccount.AccountName,
                            ISNULL(SUM(ROUND(GL_tblVoucherDetail.Debit - GL_tblVoucherDetail.Credit, 2)), 0)  AS Amount 
                            FROM GL_tblVoucherHead
                            INNER JOIN GL_tblVoucherDetail ON GL_tblVoucherHead.TranID = GL_tblVoucherDetail.TranID
                            INNER JOIN GL_ChartOfAccount ON GL_tblVoucherDetail.AccountID = GL_ChartOfAccount.AccountID
                            INNER JOIN GL_AccountCategory ON GL_ChartOfAccount.AccountCategoryID = GL_AccountCategory.AccountCategoryID
                            WHERE GL_AccountCategory.AccountGroup = 'Expenses' AND GL_tblVoucherHead.CompanyID = @CompanyID {pWhereClause} 
                            GROUP BY GL_tblVoucherHead.VoucherID, GL_tblVoucherHead.VoucherDate, GL_ChartOfAccount.AccountCode,GL_ChartOfAccount.AccountName 
                            ORDER BY Amount DESC ";

                var parameters = new Dictionary<string, object>
                {
                    ["@CompanyID"] = pParamModel.pCompanyID
                };
                if (!string.IsNullOrEmpty(fromDate)) parameters["@FromDate"] = fromDate;
                if (!string.IsNullOrEmpty(toDate)) parameters["@ToDate"] = toDate;
                if (pParamModel.Branch?.Any() == true) parameters["@BranchID"] = pParamModel.Branch;

                var rawDetails = _con.Query<ExpensesDetail>(strSQL, parameters).ToList();

                result = rawDetails
                .GroupBy(d => new { d.AccountCode, d.AccountName })
                .Select(g => new DashboardTilesAndChartData
                {
                    Title = g.Key.AccountName,
                    Value = g.Sum(x => x.Amount),
                    ExpensesDetail = g.ToList()
                })
                .OrderByDescending(x => x.Value)
                .ToList();

                _con.Close();

            }
            catch (Exception)
            {
                _con.Close();
                result = new List<DashboardTilesAndChartData>();
            }
            finally
            {
                if (_con.State == System.Data.ConnectionState.Open)
                    _con.Close();
            }

            return result;
        }

        public List<DashboardTilesAndChartData> GetDashboardBankPosition(pParamModel pParamModel)
        {
            var result = new List<DashboardTilesAndChartData>();
            try
            {
                string strSQL = "", pWhereClause = "";

                if (_con.State == System.Data.ConnectionState.Closed)
                    _con.Open();

                string fromDate = DateTime.TryParse(pParamModel.BetweenFromDate, out var dtFr) && pParamModel.BetweenFromDate != "1900-01-01"
              ? dtFr.ToString(ServerDateFormat)
              : string.Empty;

                string toDate = DateTime.TryParse(pParamModel.BetweenToDate, out var dtTo) && pParamModel.BetweenToDate != "1900-01-01"
                    ? dtTo.ToString(ServerDateFormat)
                    : string.Empty;

                string whereClause = "";
                if (!string.IsNullOrEmpty(fromDate) && !string.IsNullOrEmpty(toDate))
                    whereClause += " AND GL_tblVoucherHead.VoucherDate BETWEEN @FromDate AND @ToDate";

                if (pParamModel.Branch?.Any() == true)
                    whereClause += " AND GL_tblVoucherHead.BranchID IN @BranchID";

                strSQL = $@"SELECT GL_tblVoucherHead.VoucherID AS InvoiceNo, CONVERT(VARCHAR, GL_tblVoucherHead.VoucherDate, 103) AS InvoiceDate,  GL_ChartOfAccount.AccountCode, GL_ChartOfAccount.AccountName,
                            ISNULL(SUM(ROUND(GL_tblVoucherDetail.Debit - GL_tblVoucherDetail.Credit, 2)), 0)  AS Amount 
                            FROM GL_tblVoucherHead
                            INNER JOIN GL_tblVoucherDetail ON GL_tblVoucherHead.TranID = GL_tblVoucherDetail.TranID
                            INNER JOIN GL_ChartOfAccount ON GL_tblVoucherDetail.AccountID = GL_ChartOfAccount.AccountID
                            INNER JOIN GL_AccountCategory ON GL_ChartOfAccount.AccountCategoryID = GL_AccountCategory.AccountCategoryID
                            WHERE GL_ChartOfAccount.AccountNature = 'B' AND GL_tblVoucherHead.CompanyID = @CompanyID {pWhereClause} 
                            GROUP BY GL_tblVoucherHead.VoucherID, GL_tblVoucherHead.VoucherDate, GL_ChartOfAccount.AccountCode,GL_ChartOfAccount.AccountName 
                            ORDER BY Amount DESC";

                var parameters = new Dictionary<string, object>
                {
                    ["@CompanyID"] = pParamModel.pCompanyID
                };
                if (!string.IsNullOrEmpty(fromDate)) parameters["@FromDate"] = fromDate;
                if (!string.IsNullOrEmpty(toDate)) parameters["@ToDate"] = toDate;
                if (pParamModel.Branch?.Any() == true) parameters["@BranchID"] = pParamModel.Branch;

                var rawDetails = _con.Query<ExpensesDetail>(strSQL, parameters).ToList();

                result = rawDetails
                .GroupBy(d => new { d.AccountCode, d.AccountName })
                .Select(g => new DashboardTilesAndChartData
                {
                    Title = g.Key.AccountName,
                    Value = g.Sum(x => x.Amount),
                    BanksDetail = g.ToList()
                })
                .OrderByDescending(x => x.Value)
                .ToList();

                _con.Close();

            }
            catch (Exception)
            {
                _con.Close();
                result = new List<DashboardTilesAndChartData>();
            }
            finally
            {
                if (_con.State == System.Data.ConnectionState.Open)
                    _con.Close();
            }

            return result;
        }

        public List<DashboardTilesAndChartData> GetDashboardCashPosition(pParamModel pParamModel)
        {
            var result = new List<DashboardTilesAndChartData>();
            try
            {
                string strSQL = "", pWhereClause = "";

                if (_con.State == System.Data.ConnectionState.Closed)
                    _con.Open();

                string fromDate = DateTime.TryParse(pParamModel.BetweenFromDate, out var dtFr) && pParamModel.BetweenFromDate != "1900-01-01"
                            ? dtFr.ToString(ServerDateFormat)
                            : string.Empty;

                string toDate = DateTime.TryParse(pParamModel.BetweenToDate, out var dtTo) && pParamModel.BetweenToDate != "1900-01-01"
                    ? dtTo.ToString(ServerDateFormat)
                    : string.Empty;

                string whereClause = "";
                if (!string.IsNullOrEmpty(fromDate) && !string.IsNullOrEmpty(toDate))
                    whereClause += " AND GL_tblVoucherHead.VoucherDate BETWEEN @FromDate AND @ToDate";

                if (pParamModel.Branch?.Any() == true)
                    whereClause += " AND GL_tblVoucherHead.BranchID IN @BranchID";

                strSQL = $@"SELECT GL_tblVoucherHead.VoucherID AS InvoiceNo, CONVERT(VARCHAR, GL_tblVoucherHead.VoucherDate, 103) AS InvoiceDate,  GL_ChartOfAccount.AccountCode, GL_ChartOfAccount.AccountName,
                            ISNULL(SUM(ROUND(GL_tblVoucherDetail.Debit - GL_tblVoucherDetail.Credit, 2)), 0)  AS Amount 
                            FROM GL_tblVoucherHead
                            INNER JOIN GL_tblVoucherDetail ON GL_tblVoucherHead.TranID = GL_tblVoucherDetail.TranID
                            INNER JOIN GL_ChartOfAccount ON GL_tblVoucherDetail.AccountID = GL_ChartOfAccount.AccountID
                            INNER JOIN GL_AccountCategory ON GL_ChartOfAccount.AccountCategoryID = GL_AccountCategory.AccountCategoryID
                            WHERE GL_ChartOfAccount.AccountNature = 'C' AND GL_tblVoucherHead.CompanyID = @CompanyID {pWhereClause} 
                            GROUP BY GL_tblVoucherHead.VoucherID, GL_tblVoucherHead.VoucherDate, GL_ChartOfAccount.AccountCode,GL_ChartOfAccount.AccountName 
                            ORDER BY Amount DESC ";

                var parameters = new Dictionary<string, object>
                {
                    ["@CompanyID"] = pParamModel.pCompanyID
                };
                if (!string.IsNullOrEmpty(fromDate)) parameters["@FromDate"] = fromDate;
                if (!string.IsNullOrEmpty(toDate)) parameters["@ToDate"] = toDate;
                if (pParamModel.Branch?.Any() == true) parameters["@BranchID"] = pParamModel.Branch;

                var rawDetails = _con.Query<ExpensesDetail>(strSQL, parameters).ToList();

                result = rawDetails
                .GroupBy(d => new { d.AccountCode, d.AccountName })
                .Select(g => new DashboardTilesAndChartData
                {
                    Title = g.Key.AccountName,
                    Value = g.Sum(x => x.Amount),
                    CashDetail = g.ToList()
                })
                .OrderByDescending(x => x.Value)
                .ToList();

                _con.Close();

            }
            catch (Exception)
            {
                _con.Close();
                result = new List<DashboardTilesAndChartData>();
            }
            finally
            {
                if (_con.State == System.Data.ConnectionState.Open)
                    _con.Close();
            }

            return result;
        }

    }
    #endregion
}

