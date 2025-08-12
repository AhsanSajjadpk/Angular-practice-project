using System.Data;
using Dapper;
using ERP_BLL.Classes;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using MODELS_DLL.Data;
using static ERP_BLL.Classes.clsGeneralFunction;
using Microsoft.AspNetCore.Http;
using BL_DLL.General;
using System.Text;
using System.Collections.Generic;
using ClosedXML.Excel;
using System.ComponentModel;
using System.Reflection;
using OfficeOpenXml;
using System.Linq;
using DocumentFormat.OpenXml.Wordprocessing;
using System;
using System.Threading.Tasks;
using BL_DLL.GeneralRepo;
using MODELS_DLL.Models;

namespace BL_DLL.Controller
{
    public class ChartOfAccountRepository
    {
        private readonly SqlConnection _con;
        private readonly ERP_BLL.Classes.clsGeneralFunction objgeneral;
        private readonly CurrencyRepository currencyRepository;

        public ChartOfAccountRepository(clsGeneralFunction general, CurrencyRepository _currencyRepository)
        {
            objgeneral = general;

            string connectionString = clsGeneralFunction.GetConnectionString();
            _con = new SqlConnection(connectionString);
            currencyRepository = _currencyRepository;
        }
        #region --------------------CRUD Methods---------------------

        public async Task<List<GL_ChartOfAccount>> GetChartOfAccountsByCategory(long accountCategoryId, int companyId)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@companyId", companyId);
                parameters.Add("@accountCategoryId", @accountCategoryId);

                List<GL_ChartOfAccount> list = db.Query<GL_ChartOfAccount>("sp_GetChartOfAccountsByCategory", parameters, null, commandType: CommandType.StoredProcedure).ToList();
                
                return list;                
            }
        }
        public async Task<COAResult> getChartOfAccounts(int companyId, ChartOfAccountFilter filter)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@CompanyId", companyId);
                parameters.Add("@AccountCode", string.IsNullOrEmpty(filter.AccountCode) ? null : filter.AccountCode);
                parameters.Add("@AccountName", string.IsNullOrEmpty(filter.AccountName) ? null : filter.AccountName);
                parameters.Add("@AccountCategoryID", filter.AccountCategoryID);
                parameters.Add("@AccountType", string.IsNullOrEmpty(filter.AccountType) ? null : filter.AccountType);
                parameters.Add("@AccountNature", string.IsNullOrEmpty(filter.AccountNature) ? null : filter.AccountNature);
                parameters.Add("@AllowNegative", filter.AllowNegative);
                parameters.Add("@Closable", filter.Closable);
                parameters.Add("@Active", filter.Active);
                parameters.Add("@PageNumber", filter.PageNumber );
                parameters.Add("@PageSize", filter.PageSize );
                parameters.Add("@TotalCount", dbType: DbType.Int32, direction: ParameterDirection.Output);

                var list = db.Query<GL_ChartOfAccount>(
                    "sp_GetChartOfAccounts",
                    parameters,
                    commandType: CommandType.StoredProcedure
                ).ToList();

                
                int totalCount = parameters.Get<int>("@TotalCount");

                return new COAResult
                {
                    coalist = list,
                    TotalCount = totalCount
                };
            }
        }
        public class COAResult
        {
            public List<GL_ChartOfAccount> coalist { get; set; }
            public int TotalCount { get; set; }
        }

        public async Task<List<GL_ChartOfAccount>> GetCOAByType(int companyId, string accountType, string accountNature)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@companyId", companyId);
                parameters.Add("@accountType", accountType);
                parameters.Add("@accountNature", accountNature);

                List<GL_ChartOfAccount> list = db.Query<GL_ChartOfAccount>("sp_GetCOAByType", parameters, null, commandType: CommandType.StoredProcedure).ToList();
                return list;
            }
        }
        public async Task<GL_ChartOfAccount> GetAccountByName(string accountName)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@AccountName", accountName);

                var account = await db.QueryFirstOrDefaultAsync<GL_ChartOfAccount>(
                    "sp_GetAccountByName",
                    parameters,
                    commandType: CommandType.StoredProcedure);

                return account;
            }
        }
        public async Task<GL_ChartOfAccount> GetAccountByCode(string accountCode)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@accountCode", accountCode);

                var account = await db.QueryFirstOrDefaultAsync<GL_ChartOfAccount>(
                    "sp_GetAccountByCode",
                    parameters,
                    commandType: CommandType.StoredProcedure);

                return account;
            }
        }

        public async Task<GL_ChartOfAccount?> GetAccountById(long accountId, long? companyId)
        {
            const string proc = "dbo.sp_GetChartAccountByID";

            await using var db = new SqlConnection(GetConnectionString());

            return await db.QuerySingleOrDefaultAsync<GL_ChartOfAccount>(
                sql: proc,
                param: new { AccountID = accountId },
                commandType: CommandType.StoredProcedure);
        }
        public async Task<int> CreateChartOfAccount(GL_ChartOfAccount account)
        {
            // 1. work out level
            int level = 1;
            long parentId = account.ParentAccountID;

            while (parentId != 0)
            {
                var parent = await GetAccountById(parentId, null);
                if (parent == null) throw new Exception("Invalid ParentAccountID");

                parentId = parent.ParentAccountID;
                level++;
            }

            // 2. generate IDs & codes
            long newId = GetMaxID(TableNames.ChartOfAccount.TableName,
                                             TableNames.ChartOfAccount.PrimaryKey);
            account.AccountID = newId;
            string accountCode = await GenerateAccountCode(account.ParentAccountID,
                                                           account.CompanyID);

            // 3. call SP
            using var db = new SqlConnection(GetConnectionString());
            var p = new DynamicParameters();

            p.Add("@AccountID", newId, DbType.Int64, ParameterDirection.InputOutput);
            p.Add("@AccountCode", accountCode);
            p.Add("@AccountName", account.AccountName);
            p.Add("@ParentAccountID", account.ParentAccountID);
            p.Add("@AccountLevel", level);
            p.Add("@AccountCategoryID", account.AccountCategoryID);
            p.Add("@Active", account.Active);
            p.Add("@AccountType", account.AccountType);
            p.Add("@AccountNature", account.AccountNature);
            p.Add("@AllowNegative", account.AllowNegative);
            p.Add("@Notes", account.Notes);
            p.Add("@Closable", account.Closable);
            p.Add("@OldCode", account.OldCode);
            p.Add("@DefaultCostCenterID", account.DefaultCostCenterID);
            p.Add("@DefaultCurrencyID", account.DefaultCurrencyID);
            p.Add("@ControlAccount", account.ControlAccount);
            p.Add("@CreatedDate", DateTime.UtcNow);
            p.Add("@CreatedUserID", account.CreatedUserID);
            p.Add("@CompanyID", account.CompanyID);
            p.Add("@Result", dbType: DbType.Int32, direction: ParameterDirection.Output);

            await db.ExecuteAsync("sp_InsertAccount", p, commandType: CommandType.StoredProcedure);

            return p.Get<int>("@Result");   // 0 = duplicate, 1 = inserted
        }



        // UPDATE
        public async Task<int> UpdateChartOfAccount(GL_ChartOfAccount account)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();

                parameters.Add("@AccountID", account.AccountID);
                parameters.Add("@AccountCode", account.AccountCode);
                parameters.Add("@AccountName", account.AccountName);
                parameters.Add("@ParentAccountID", account.ParentAccountID);
                parameters.Add("@AccountLevel", account.AccountLevel);
                parameters.Add("@AccountCategoryID", account.AccountCategoryID);
                parameters.Add("@Active", account.Active);
                parameters.Add("@AccountType", account.AccountType);
                parameters.Add("@AccountNature", account.AccountNature);
                parameters.Add("@AllowNegative", account.AllowNegative);
                parameters.Add("@Notes", account.Notes);
                parameters.Add("@Closable", account.Closable);
                parameters.Add("@OldCode", account.OldCode);
                parameters.Add("@DefaultCostCenterID", account.DefaultCostCenterID);
                parameters.Add("@DefaultCurrencyID", account.DefaultCurrencyID);
                parameters.Add("@ControlAccount", account.ControlAccount);
                parameters.Add("@ModifiedDate", account.ModifiedDate);
                parameters.Add("@ModifiedUserID", account.ModifiedUserID);
                parameters.Add("@CompanyID", account.CompanyID);

                return await db.ExecuteAsync("sp_UpdateAccount", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        // DELETE
        public async Task<int> DeleteChartOfAccount(long accountId)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@AccountID", accountId);
                parameters.Add("@Result", dbType: DbType.Int32, direction: ParameterDirection.Output);
                await db.ExecuteAsync("sp_DeleteAccount", parameters, commandType: CommandType.StoredProcedure);

                int result = parameters.Get<int>("@Result");

                return result;
            }
        }

        #endregion

        public async Task<string> GenerateAccountCode(long parentAccountId, long companyId)
        {
            const string proc = "dbo.sp_GenerateAccountCode";

            await using var db = new SqlConnection(GetConnectionString());

            var p = new DynamicParameters();
            p.Add("@ParentAccountID", parentAccountId);
            p.Add("@CompanyID", companyId);
            p.Add("@NewAccountCode", dbType: DbType.String,
                                      size: 100,
                                      direction: ParameterDirection.Output);

            await db.ExecuteAsync(proc, p,
                                  commandType: CommandType.StoredProcedure);

            return p.Get<string>("@NewAccountCode");
        }

        // Batch create ChartOfAccount records with parent-child handling

        public async Task<(bool success, string? message, List<GL_ChartOfAccount>? coa)>
     ValidateAndPrepareCOA(
         DataTable dataTable,
         int companyId,
         long userId,
         List<GL_ChartOfAccount> existingChartOfAccount)
        {
            var errors = new StringBuilder();

            // 1️⃣ Validate required columns
            string missing = CheckDataTableColumns(dataTable);
            if (missing.Contains("Missing", StringComparison.OrdinalIgnoreCase))
                return (false, missing.Trim(), null);

            // 2️⃣ Check for null cells except ParentAccount
            var nullCells = GetNullCellsExceptParentAccount(dataTable);
            if (nullCells.Any())
            {
                errors.AppendLine($"File has missing columns: {string.Join(", ", nullCells)}");
                return (false, errors.ToString().Trim(), null);
            }

            // 3️⃣ Collect distinct parent names from the upload
            var parentNames = dataTable.AsEnumerable()
                .Select(r => r["ParentAccount"]?.ToString()?.Trim())
                .Where(s => !string.IsNullOrEmpty(s))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            // 4️⃣ Build TVP and resolve parent account IDs
            var tvp = new DataTable();
            tvp.Columns.Add("Value", typeof(string));
            foreach (var name in parentNames)
                tvp.Rows.Add(name);

            const string proc = "dbo.sp_GetAccountIdsByNames";

            await using var db = new SqlConnection(GetConnectionString());
            
            Dictionary<string, (long AccountID, int AccountLevel, string AccountType)> parentLookup;
            try
            {
                parentLookup = (await db.QueryAsync(
                        sql: proc,
                        param: new
                        {
                            Names = tvp.AsTableValuedParameter("dbo.StringList"),
                            CompanyID = companyId
                        },
                        commandType: CommandType.StoredProcedure))
                    .GroupBy(x => (string)x.AccountName!, StringComparer.OrdinalIgnoreCase)
                    .ToDictionary(
                        g => g.Key,
                        g =>
                        {
                            var x = g.First();     // deterministic choice if duplicates found
                            return (
                                AccountID: (long)x.AccountID,
                                AccountLevel: (int)x.AccountLevel,
                                AccountType: (string)x.AccountType
                            );
                        });
            }
            catch (ArgumentException ex) when (ex.ParamName == "key")
            {
                return (false, "Duplicate account names detected in parent list.", null);
            }

            // 5️⃣ Sets & lists for duplicate & existing detection
            var uploadedKeys = new HashSet<(string Name, string Parent)>(new TupleCIComparer());
            var duplicateKeys = new List<(string Name, string Parent)>();
            var existingNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            var preparedCoaList = new List<GL_ChartOfAccount>();

            // 6️⃣ Row‑by‑row validation
            foreach (DataRow row in dataTable.Rows)
            {
                string? accountName = row["AccountName"]?.ToString()?.Trim();
                string? parentAccount = row["ParentAccount"]?.ToString()?.Trim();
                string? level = row["Level"]?.ToString()?.Trim();
                if (Convert.ToInt32(level) > 1)
                {
                    if (string.IsNullOrEmpty(accountName))
                        continue;

                    var key = (Name: accountName, Parent: parentAccount ?? string.Empty);
                    if (!uploadedKeys.Add(key))
                    {
                        duplicateKeys.Add(key);
                        continue;
                    }

                    long parentId = 0;
                    int nextLevel = 1;

                    //if (!string.IsNullOrEmpty(parentAccount))
                    //{
                    //    if (!parentLookup.TryGetValue(parentAccount, out var parent))
                    //    {
                    //        errors.AppendLine($"Parent '{parentAccount}' not found.");
                    //        continue;
                    //    }

                    //    parentId = parent.AccountID;
                    //    nextLevel = parent.AccountLevel + 1;

                    //    if (!string.Equals(parent.AccountType, "C", StringComparison.OrdinalIgnoreCase))
                    //        errors.AppendLine($"Parent '{parentAccount}' is not of type 'C'.");
                    //}


                    // Already in DB?
                    if (existingChartOfAccount.Any(c =>
                            c.AccountName.Equals(accountName, StringComparison.OrdinalIgnoreCase) &&
                            c.ParentAccountID == parentId))
                    {
                        existingNames.Add(accountName);
                        continue;
                    }

                    // Prepare DTO ready for insert
                    preparedCoaList.Add(new GL_ChartOfAccount
                    {
                        AccountName = accountName,
                        ParentAccountID = parentId,
                        AccountLevel = nextLevel,
                        CompanyID = companyId,
                        CreatedUserID = userId,
                        CreatedDate = DateTime.UtcNow
                        // ... set any additional fields you need
                    });
                }
            }

            // 7️⃣ Aggregate errors
            if (duplicateKeys.Any())
                errors.AppendLine("Duplicate names in upload: " +
                    string.Join(", ",
                        duplicateKeys.Select(k => $"{k.Name} / {k.Parent}")));

            if (existingNames.Any())
                errors.AppendLine("Names already exist: " +
                    string.Join(", ", existingNames));

            return errors.Length == 0
                ? (true, null, preparedCoaList)   // success
                : (false, errors.ToString().Trim(), null);
        }

        public string CheckDataTableColumns(DataTable table)
        {
            var excludedColumns = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "AccountID",
                "ParentAccountID"
            };
            // 1. Get DTO property names
            var dtoProperties = typeof(ChartOfAccountDTO)
                .GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Select(p => p.Name)
                .Where(name => !excludedColumns.Contains(name))
                .ToList();

            // 2. Get column names from DataTable
            var tableColumns = table.Columns
                .Cast<DataColumn>()
                .Select(c => c.ColumnName)
                .ToList();

            // 3. Compare
            var missingColumns = dtoProperties
                .Except(tableColumns, StringComparer.OrdinalIgnoreCase)
                .ToList();

            if (missingColumns.Any())
            {
                return "Missing columns in File: " + string.Join(", ", missingColumns);
                //Console.WriteLine("❌ Missing columns in DataTable: " + string.Join(", ", missingColumns));
            }
            else
            {
                return "File contains all required columns.";
                //Console.WriteLine("✅ DataTable contains all required columns.");
            }
        }
        public async Task<ApiResponse> UploadChartOfAccountData(DataTable dataTable, int companyId, long userId)
        {
            var resp = new ApiResponse();

            /* 0. Column validation in C# (unchanged) */
            var required = typeof(ChartOfAccountDTO).GetProperties()
                                                    .Select(p => p.Name)
                                                    .Except(new[] { "AccountId", "ParentAccountId" })
                                                    .ToList();
            var missing = required.Except(
                              dataTable.Columns.Cast<DataColumn>()
                              .Select(c => c.ColumnName),
                              StringComparer.OrdinalIgnoreCase);

            if (missing.Any())
            {
                resp.StatusCode = 400;
                resp.MessageStatus = "Error";
                resp.Message = $"Missing required columns: {string.Join(", ", missing)}";
                resp.Data = missing.ToList();
                return resp;
            }

            /* 1. Convert DataTable to TVP */
            var tvp = new DataTable();
            tvp.Columns.AddRange(new[]
            {
        new DataColumn("RowNo",            typeof(int)),
        new DataColumn("AccountName",      typeof(string)),
        new DataColumn("AccountTypeText",  typeof(string)),
        new DataColumn("ParentAccount",    typeof(string)),
        new DataColumn("AccountCategory",  typeof(string)),
        new DataColumn("AccountNatureTxt", typeof(string)),
        new DataColumn("ClosableBit",      typeof(bool)),
        new DataColumn("Level",            typeof(int)),
        new DataColumn("AllowNegativeBit", typeof(bool)),
        new DataColumn("Notes",            typeof(string)),
        new DataColumn("DefaultCostCenterID", typeof(long)),
        new DataColumn("DefaultCurrency",     typeof(string)),
        new DataColumn("ControlAccountBit",   typeof(bool)),
        new DataColumn("OldCode",             typeof(string)),
        new DataColumn("ActiveBit",           typeof(bool))
    });

            int rowNo = 1;
            foreach (DataRow r in dataTable.Rows)
            {
                tvp.Rows.Add(
                    rowNo++,
                    r["AccountName"]?.ToString()?.Trim(),
                    r["AccountType"]?.ToString()?.Trim(),
                    r["ParentAccount"]?.ToString()?.Trim(),
                    r["AccountCategory"]?.ToString()?.Trim(),
                    r["AccountNature"]?.ToString()?.Trim(),
                    r["Closable"]?.ToString()?.Trim() == "1" || r["Closable"]?.ToString()?.Trim().ToLower() == "true",
                    int.TryParse(r["Level"]?.ToString(), out var lvl) ? lvl : 1,
                    r["AllowNegative"]?.ToString()?.Trim() == "1" || r["AllowNegative"]?.ToString()?.Trim().ToLower() == "true",
                    r["Notes"]?.ToString()?.Trim(),
                    long.TryParse(r["DefaultCostCenterID"]?.ToString(), out var dcc) ? dcc : 0,
                    r["DefaultCurrency"]?.ToString()?.Trim(),
                    r["ControlAccount"]?.ToString()?.Trim() == "1" || r["ControlAccount"]?.ToString()?.Trim().ToLower() == "true",
                    r["OldCode"]?.ToString()?.Trim(),
                    r["Active"]?.ToString()?.Trim() == "1" || r["Active"]?.ToString()?.Trim().ToLower() == "true"
                );
            }

            /* 2. Call stored procedure */
            await using var db = new SqlConnection(GetConnectionString());

            var p = new DynamicParameters();
            p.Add("@CompanyID", companyId);
            p.Add("@UserID", userId);
            p.Add("@Rows", tvp.AsTableValuedParameter("dbo.ChartOfAccountUpload"));
            p.Add("@Success", dbType: DbType.Boolean, direction: ParameterDirection.Output);

            var sqlResult = await db.QueryAsync(
                "dbo.sp_ImportChartOfAccounts",
                p,
                commandType: CommandType.StoredProcedure);

            bool ok = p.Get<bool>("@Success");

            if (ok)
            {
                resp.StatusCode = 200;
                resp.MessageStatus = "Success";
                resp.Message = "Chart of Account data imported successfully.";
                resp.Data = null;
            }
            else
            {
                resp.StatusCode = 400;
                resp.MessageStatus = "Error";
                resp.Message = "Validation errors: " +
                                     string.Join(" | ", sqlResult.Select(r => (string)r.Message));
                resp.Data = sqlResult.ToList();
            }

            return resp;
        }
        public List<(int RowIndex, int ColumnIndex)> GetNullCellsExceptParentAccount(DataTable table)
        {
            var nullCells = new List<(int RowIndex, int ColumnIndex)>();

            for (int i = 0; i < table.Rows.Count; i++)
            {
                var row = table.Rows[i];

                for (int j = 0; j < table.Columns.Count; j++)
                {
                    var col = table.Columns[j];

                    if (string.Equals(col.ColumnName.Trim(), "ParentAccount", StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(col.ColumnName.Trim(), "OldCode", StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(col.ColumnName.Trim(), "Notes", StringComparison.OrdinalIgnoreCase))
                        continue; // Skip ParentAccount column

                    if (row.IsNull(col))
                        nullCells.Add((i, j));
                }
            }

            return nullCells;
        }


        public async Task<bool> ChartOfAccountWithAccountNameAndCategory(string accountName, string accountCategory)
        {
            const string proc = "dbo.sp_AccountExistsByNameAndCategory";

            await using var db = new SqlConnection(GetConnectionString());

            var p = new DynamicParameters();
            p.Add("@AccountName", accountName);
            p.Add("@AccountCategory", accountCategory);
            p.Add("@Exists", dbType: DbType.Boolean,
                                      direction: ParameterDirection.Output);

            await db.ExecuteAsync(
                proc,
                p,
                commandType: CommandType.StoredProcedure);

            return p.Get<bool>("@Exists");
        }
        public async Task<bool> ValidateAccountName(string name)
        {
            const string proc = "dbo.sp_ValidateAccountName";

            using var db = new SqlConnection(GetConnectionString());

            var parameters = new DynamicParameters();
            parameters.Add("@AccountName", name);
            parameters.Add("@Exists", dbType: DbType.Boolean, direction: ParameterDirection.Output);

            await db.ExecuteAsync(proc, parameters, commandType: CommandType.StoredProcedure);

            return parameters.Get<bool>("@Exists");
        }

        public bool IsAccountBalanced(DataTable dt, string accountNo)
        {
            var rows = dt.AsEnumerable()
                         .Where(r => r.Field<string>("AccountNo") == accountNo);

            decimal totalDebit = rows.Sum(r => r.Field<decimal>("Debit"));
            decimal totalCredit = rows.Sum(r => r.Field<decimal>("Credit"));

            return totalDebit == totalCredit;
        }

        #region Use Dapper For Reports

        public List<GL_COAReport> GetChartOfAccountsByAccountCategoryAndCOA(string pAccountCategory = "", string pFromCOA = "", string pToCOA = "")
        {
            List<GL_COAReport> dt_GL_COAReport = new List<GL_COAReport>();
            try
            {
                string strQuery = "", pWhereClause = "";

                if (!string.IsNullOrWhiteSpace(pAccountCategory) && !string.IsNullOrWhiteSpace(pFromCOA) && !string.IsNullOrWhiteSpace(pToCOA))
                {
                    if (!string.IsNullOrWhiteSpace(pAccountCategory) && !pAccountCategory.Equals("-1"))
                        pWhereClause += $" Where GL_ChartOfAccount.AccountCategoryID IN ({pAccountCategory}) ";

                    if (!string.IsNullOrWhiteSpace(pFromCOA) && !pFromCOA.Equals("-1") && !string.IsNullOrWhiteSpace(pToCOA) && !pToCOA.Equals("-1"))
                        pWhereClause += $" AND GL_ChartOfAccount.AccountID Between {pFromCOA} AND {pToCOA} ";
                }
                else if (!string.IsNullOrWhiteSpace(pAccountCategory) && !pAccountCategory.Equals("-1"))
                {
                    pWhereClause += $" Where GL_ChartOfAccount.AccountCategoryID IN ({pAccountCategory}) ";
                }
                else if (!string.IsNullOrWhiteSpace(pFromCOA) && !pFromCOA.Equals("-1") && !string.IsNullOrWhiteSpace(pToCOA) && !pToCOA.Equals("-1"))
                {
                    pWhereClause += $" Where GL_ChartOfAccount.AccountID Between {pFromCOA} AND {pToCOA} ";
                }

                if (_con.State == System.Data.ConnectionState.Closed)
                    _con.Open();

                strQuery = @$"Select GL_ChartOfAccount.AccountCode,GL_ChartOfAccount.AccountName,GL_ChartOfAccount.AccountLevel, 
                        Case When GL_ChartOfAccount.AccountType = 'D' Then 'Detail'   Else 'Control' End As AccountType, 
                        GL_AccountCategory.AccountCategoryName FROM GL_ChartOfAccount   
                        INNER JOIN GL_AccountCategory ON GL_ChartOfAccount.AccountCategoryID=GL_AccountCategory.AccountCategoryID
                        INNER JOIN CFG_tblCompany ON GL_ChartOfAccount.CompanyID=CFG_tblCompany.CompanyID
                        {pWhereClause}
                        Order By AccountCode
                ";

                dt_GL_COAReport = _con.Query<GL_COAReport>(strQuery).ToList();
                _con.Close();
            }
            catch (Exception)
            {
                _con.Close();
                dt_GL_COAReport = new List<GL_COAReport>();
            }

            return dt_GL_COAReport;
        }
        #endregion
    }
    public class TupleCIComparer : IEqualityComparer<(string name, string parent)>
    {
        private static readonly StringComparer cmp = StringComparer.OrdinalIgnoreCase;

        public bool Equals((string name, string parent) x, (string name, string parent) y) =>
            cmp.Equals(x.name, y.name) && cmp.Equals(x.parent, y.parent);

        public int GetHashCode((string name, string parent) obj) =>
            HashCode.Combine(cmp.GetHashCode(obj.name ?? ""), cmp.GetHashCode(obj.parent ?? ""));
    }

}
