using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Configuration;
using System.Data;
using System.Data.Entity;
using System.Drawing;
using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Reflection;
using System.Security.Claims;
using System.Text;
using BL_DLL.Controller.SupplyChain;
using BL_DLL.General;
using BL_DLL.GeneralRepo;
using Dapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.Configuration;
using MODELS_DLL.Data;
using MODELS_DLL.Models;
using OfficeOpenXml.Drawing.Slicer.Style;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Finance.Implementations;
using Org.BouncyCastle.Asn1.Cmp;
using static System.Runtime.InteropServices.JavaScript.JSType;
using static ClosedXML.Excel.XLPredefinedFormat;
using static ERP_BLL.Classes.clsCompressionHelper;
using DateTime = System.DateTime;

namespace ERP_BLL.Classes
{
    public class clsGeneralFunction
    {
        private static clsEncryption _clsEncryption;
        public string dateFormat = "dd/MM/yyyy";
        public static string ClientDateFormat = "dd/MM/yyyy";
        public static string ServerDateFormat = "MM/dd/yyyy";        

        public clsGeneralFunction(clsEncryption clsEncryption, IConfiguration configuration)
        {
            _clsEncryption = clsEncryption;           

            ServerDateFormat = configuration.GetSection("AppSettings:ServerDateFormat").Value ?? ServerDateFormat;
            ClientDateFormat = configuration.GetSection("AppSettings:ClientDateFormat").Value ?? ClientDateFormat;

            //generalFunction  = new clsGeneralFunction(_clsEncryption, configuration, typerepo);
        }
       

        public static class TableNames
        {
            public static readonly TableInfo User = new TableInfo("CFG_tblUser", "UserID", 29, "");
            public static readonly TableInfo Role = new TableInfo("CFG_tblRole", "RoleID", 28, "");
            public static readonly TableInfo Feature = new TableInfo("CFG_tblFeatureHead", "FeatureID", 0, "");
            public static readonly TableInfo FeatureDetail = new TableInfo("CFG_tblFeatureDetail", "FeatureDetailID", 0, "");
            public static readonly TableInfo Activity = new TableInfo("CFG_tblActivity", "ActivityID", 0, "");
            public static readonly TableInfo Purchase = new TableInfo("PUR_tblPurchaseInvoiceHead", "TranID", 46, "TransactionID");
            public static readonly TableInfo Company = new TableInfo("CFG_tblCompany", "CompanyID", 3, "");
            public static readonly TableInfo Currency = new TableInfo("GEN_tblCurrency", "CurrencyID", 7, "");
            public static readonly TableInfo CustomList = new TableInfo("CFG_tblCustomList", "CustomListID", 0, "");
            public static readonly TableInfo PaymentMode = new TableInfo("GEN_tblPaymentMode", "PaymentModeID", 9, "PaymentModeCode");
            public static readonly TableInfo PaymentTerm = new TableInfo("GEN_tblPaymentTerm", "PaymentTermID", 8, "PaymentTermCode");
            public static readonly TableInfo Bank = new TableInfo("GEN_tblBank", "BankID", 10, "BankCode");
            public static readonly TableInfo Branch = new TableInfo("CFG_tblBranch", "BranchID", 4, "BranchCode");
            public static readonly TableInfo Projects = new TableInfo("GEN_tblProject", "ProjectID", 5, "ProjectCode");
            public static readonly TableInfo CompanyConfig = new TableInfo("CFG_tblCompanyConfig", "ConfigID", 0, "");
            public static readonly TableInfo AccountCategory = new TableInfo("GL_AccountCategory", "AccountCategoryID", 14, "");
            public static readonly TableInfo CostCenter = new TableInfo("GL_CostCenter", "CostCenterID", 16, "");
            public static readonly TableInfo VoucherType = new TableInfo("GL_VoucherType", "VoucherTypeID", 17, "");
            public static readonly TableInfo VoucherHead = new TableInfo("GL_tblVoucherHead", "TranID", 20, "VoucherID");
            public static readonly TableInfo FiscalYear = new TableInfo("CFG_tblFiscalYear", "FiscalID", 0, "");
            public static readonly TableInfo ChartOfAccount = new TableInfo("GL_ChartOfAccount", "AccountID", 15, "");
            public static readonly TableInfo UserPeriodSetting = new TableInfo("CFG_tblUserPeriodSetting", "PeriodID", 0, "");
            public static readonly TableInfo UserPeriodSettingTranID = new TableInfo("CFG_tblUserPeriodSetting", "TranID", 0, "");
            //public static readonly TableInfo VoucherEntry = new TableInfo("GL_tblVoucherHead", "TranID", 20, "VoucherID");
            public static readonly TableInfo TaxHead = new TableInfo("GEN_tblTaxHead", "TaxID", 0, "TaxCode");
            public static readonly TableInfo UserMapping = new TableInfo("CFG_tblUserMapping", "TranID", 0, "");
            public static readonly TableInfo Beneficiary = new TableInfo("GL_tblBeneficiary", "BeneficiaryID", 0, "BeneficiaryCode");
            public static readonly TableInfo FeatureParam = new TableInfo("CFG_tblFeatureParam", "ParameterID", 0, "");
            public static readonly TableInfo FeatureParamMapping = new TableInfo("CFG_tblFeatureParamMapping", "PMID", 0, "");
            public static readonly TableInfo ReportParameter = new TableInfo("CFG_tblReportParameter", "ReportParamID", 0, "");
            public static readonly TableInfo UOM = new TableInfo("SC_tblUOM", "UOMID", 0, "UOMCode");
            public static readonly TableInfo PartyCategory = new TableInfo("SC_tblPartyCategory", "PartyCategoryID", 0, "PartyCategoryCode");
            public static readonly TableInfo Item = new TableInfo("SC_tblItem", "ItemID", 0, "ItemCode");
            public static readonly TableInfo tblParty = new TableInfo("SC_tblParty", "PartyID", 0, "PartyCode");
            public static readonly TableInfo SalesInvoice = new TableInfo("SAL_tblSaleInvoiceHead", "TranID", 0, "TransactionID");
            public static readonly TableInfo PasswordHistory = new TableInfo("CFG_tblPwdHistory", "TranID", 0, "");
            public static readonly TableInfo DocumentType = new TableInfo("GEN_tblDocumentType", "DocumentTypeID", 0, "DocumentTypeCode");
            public static readonly TableInfo tblDrCrHead = new TableInfo("SC_tblDrCrHead", "TranID", 0, "TransactionID");
            public static readonly TableInfo SC_tblRecPayHead = new TableInfo("SC_tblRecPayHead", "TranID", 0, "TransactionID");
            public static readonly TableInfo PwdPolicy = new TableInfo("CFG_tblPwdPolicy", "TranID", 0, "");
            public static readonly TableInfo ItemType = new TableInfo("SC_tblItemType", "TypeID", 0, "TypeCode");
            public static readonly TableInfo Closing = new TableInfo("CFG_tblCLosing", "TranID", 22, "");
            public static readonly TableInfo YearClosing = new TableInfo("CFG_tblYearCLosing", "TranID", 23, "");
            public static readonly TableInfo ChequeSeries = new TableInfo("GEN_tblChequeSeries", "TranID", 129, "TransactionID");
            public static readonly TableInfo FeatureReportParam = new TableInfo("CFG_tblFeatureReportParam", "ReportParamID", 0, "");
            public static readonly TableInfo FeatureColumn = new TableInfo("CFG_tblFeatureColumn", "FeatureColumnID", 0, "");
            public static readonly TableInfo Dashboards = new TableInfo("CFG_tblDashboards", "TranID", 0, "");
            public static readonly TableInfo Messages = new TableInfo("CFG_tblMessage", "TranID", 0, "");

            public static readonly TableInfo PrdType = new TableInfo("SC_tblPrdType", "TypeID", 0, "");
            public static readonly TableInfo PrdCategory = new TableInfo("SC_tblItemCategory", "CategoryID", 0, "");
            public static readonly TableInfo PrdClassification = new TableInfo("SC_tblItemClassification", "ClassificationID", 0, "");
            public static readonly TableInfo Warehouse = new TableInfo("SC_tblWarehouse", "WarehouseID", 0, "");
            public static readonly TableInfo PartyDeliveryLocation = new TableInfo("SC_tblPartyDeliveryLocation", "LocationID", 0, "");
            public static readonly TableInfo PartyContact = new TableInfo("SC_tblPartyContact", "PartyContactID", 0, "");
            public static readonly TableInfo PartyGroup = new TableInfo("SC_tblPartyGroup", "PartyGroupID", 0, "");
            public static readonly TableInfo Region = new TableInfo("GEN_tblRegion", "RegionID", 0, "");
            public static readonly TableInfo Zone = new TableInfo("GEN_tblZone", "ZoneID", 0, "");
            public static readonly TableInfo Territory = new TableInfo("GEN_tblTerritory", "TerritoryID", 0, "");
            public static readonly TableInfo City = new TableInfo("GEN_tblCity", "CityID", 0, "");
            public static readonly TableInfo Area = new TableInfo("GEN_tblArea", "AreaID", 0, "");
            public static readonly TableInfo Employee = new TableInfo("HR_tblEmployee", "EmployeeID", 0, "");
            public static readonly TableInfo PriceList = new TableInfo("SC_tblPricelistMaster", "TranID", 0, "");
            public static readonly TableInfo Transport = new TableInfo("SC_tblTransport", "TranID", 0, "");
            public static readonly TableInfo Country = new TableInfo("GEN_tblCountry", "CountryID", 0, "");
            public static readonly TableInfo PurchaseOrder = new TableInfo("SC_tblPurOrderhead", "TranID", 125, "TransactionID");
            public static readonly TableInfo PurchaseQuotation = new TableInfo("SC_tblPurQuotehead", "TranID", 124, "TransactionID");
            public static readonly TableInfo ItemGroup = new TableInfo("SC_tblItemGroup", "GroupID", 0, "");
            public static readonly TableInfo ItemCategory = new TableInfo("SC_tblItemCategory", "CategoryID",104, "CategoryCode");
            public static readonly TableInfo ItemClassification = new TableInfo("SC_tblItemClassification", "ClassificationID", 105, "ClassificationCode");
            public static readonly TableInfo StockType = new TableInfo("SC_tblStocktype", "StocktypeID", 108, "");
            public static readonly TableInfo Transporter = new TableInfo("SC_tblTransporter", "TranID", 121, "TransporterCode");
            public static readonly TableInfo GoodReceiptNote = new TableInfo("SC_tblPurGoodReceipthead", "TranID", 126, "TransactionID");
            public static readonly TableInfo PurchaseInvoiceReturn = new TableInfo("PUR_tblPurInvReturnHead", "TranID", 128, "TransactionID");
            public static readonly TableInfo Requisition = new TableInfo("SC_tblRequisitionHead", "TranID", 122, "TransactionID");
            public static readonly TableInfo PurchaseOrderReturn = new TableInfo("PUR_tblPurReturnHead", "TranID", 127, "TransactionID");
            public static readonly TableInfo WFTransaction = new TableInfo("CFG_WF_tblWFTransaction", "TranID", 123, "");

        }

        public List<string> HasMinimumCharacterTypes(string input, int minUpper, int minLower, int minDigits, int minSpecial, int minLength)
        {
            var errors = new List<string>();

            if (string.IsNullOrEmpty(input))
            {
                errors.Add("Input cannot be empty.");
                return errors;
            }

            if (input.Length < minLength)
            {
                errors.Add($"Input must be at least {minLength} characters long.");
            }

            int upperCount = input.Count(char.IsUpper);
            int lowerCount = input.Count(char.IsLower);
            int digitCount = input.Count(char.IsDigit);
            int specialCount = input.Count(c => !char.IsLetterOrDigit(c));

            if (upperCount < minUpper)
                errors.Add($"Must contain at least {minUpper} uppercase letter(s).");

            if (lowerCount < minLower)
                errors.Add($"Must contain at least {minLower} lowercase letter(s).");

            if (digitCount < minDigits)
                errors.Add($"Must contain at least {minDigits} digit(s).");

            if (specialCount < minSpecial)
                errors.Add($"Must contain at least {minSpecial} special character(s).");

            return errors;
        }


        public string IsPasswordReused(string newPassword, List<string> passwordHistory, int identicalPasswordCount)
        {
            if (string.IsNullOrEmpty(newPassword))
                return "Password cannot be empty.";

            if (passwordHistory == null || passwordHistory.Count == 0 || identicalPasswordCount <= 0)
                return string.Empty; // No history or invalid count, nothing to compare

            if (passwordHistory.Count > identicalPasswordCount)
                return $"Password must not match any of the last {identicalPasswordCount} passwords.";

            return string.Empty; // No error
        }

        public static TableInfo GetTableByFeatureID(long featureId)
        {
            var fields = typeof(TableNames)
                .GetFields(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);

            foreach (var field in fields)
            {
                if (field.GetValue(null) is TableInfo tableInfo && tableInfo.FeatureID == featureId)
                {
                    return tableInfo;
                }
            }

            return null; // Not found
        }
        public int SetIsDefaultFalse(long CompanyId, string name)
        {
            try
            {
                using var conn = new SqlConnection(GetConnectionString());
                conn.Open();

                var parameters = new DynamicParameters();
                parameters.Add("@CompanyID", CompanyId);
                parameters.Add("@type", name);
                int rows = conn.Execute("sp_SetIsDefaultSetting", parameters, commandType: CommandType.StoredProcedure);
                return rows;
            }
            catch (Exception ex)
            {
                return 0;
            }
        }

        public bool ValidateUserPeriod(long CompanyId, long featureId, long userid, long branchid, System.DateTime checkingdate)
        {
            try
            {
                using var conn = new SqlConnection(GetConnectionString());
                conn.Open();

                var parameters = new DynamicParameters();
                parameters.Add("@CompanyID", CompanyId);
                parameters.Add("@userid", userid);
                parameters.Add("@featureId", featureId);
                parameters.Add("@checkingdate", checkingdate);
                parameters.Add("@branchid", branchid);
                var result = conn.QueryFirstOrDefault<CFG_tblUserPeriodSetting>(
                    "sp_ValidateUserPeriod",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                // If result is null => no period exists or invalid date range
                // If UserID is 0 => no setting exists and allowed
                // If UserID > 0 => setting exists and is valid
                return result == null ? false : true;
            }
            catch (Exception ex)
            {
                // Log the error if needed
                return false;
            }
        }

        public static string GetConnectionString()
        {
            string connectionString = "";
            try
            {
                var config = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json")
                .Build();

                if (config != null)
                {
                    //connectionString = config.GetConnectionString("LocalConnection");
                    connectionString = config.GetValue<string>("ConnectionStrings:DefaultConnection") ?? ""; //config.GetConnectionString("DefaultConnection");
                    string strUser = config.GetValue<string>("Credentials:DBUID") ?? "";
                    string strPassword = config.GetValue<string>("Credentials:DBPassword") ?? "";
                    string strTrustCertificate = config.GetValue<string>("Credentials:TrustServerCertificate") ?? "False";

                    if (!string.IsNullOrWhiteSpace("strPassword"))
                        strPassword = _clsEncryption.EncryptDecryptString(strPassword, "D");

                    if (!string.IsNullOrWhiteSpace(connectionString))
                        connectionString = $"{connectionString} User ID={strUser};Password={strPassword};";

                    if (!string.IsNullOrWhiteSpace(strTrustCertificate) && strTrustCertificate.Equals("True"))
                        connectionString += $"TrustServerCertificate={strTrustCertificate};";
                }
            }
            catch (Exception)
            {
                connectionString = "";
            }
            return connectionString;
            //return dbContext.Database.GetConnectionString();
        }


        public static int GetMaxID(string TableName, string ColumnName)
        {
            using var db = new SqlConnection(GetConnectionString());
            db.Open();
            using (var command = db.CreateCommand())
            {
                command.CommandText = $"SELECT Max([{ColumnName}]) FROM {TableName}";
                //db.OpenConnection();

                var result = command.ExecuteScalar();
                int id = result != DBNull.Value ? Convert.ToInt32(result) : 0;
                return id + 1;
            }
        }
        public string CheckDeleteValidation(string columnName, long columnValue, string selfTableName, string? selfDetailTable = null)
        {
            ApiResponse response = new ApiResponse();
            string result = "";
            var matchingTables = new List<string>();
            var tableNames = new List<string>();
            using var db = new SqlConnection(GetConnectionString());
            using (var command = db.CreateCommand())
            {
                command.CommandText = @"
                        SELECT c.TABLE_NAME
                        FROM INFORMATION_SCHEMA.COLUMNS c
                        JOIN INFORMATION_SCHEMA.TABLES t 
                          ON c.TABLE_NAME = t.TABLE_NAME AND c.TABLE_SCHEMA = t.TABLE_SCHEMA
                        WHERE c.COLUMN_NAME = @columnName
                          AND t.TABLE_TYPE = 'BASE TABLE'";

                var param = command.CreateParameter();
                param.ParameterName = "@columnName";
                param.Value = columnName;
                command.Parameters.Add(param);

                if (command.Connection.State != ConnectionState.Open)
                    command.Connection.Open();

                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        tableNames.Add(reader.GetString(0));
                    }
                }

                command.Connection.Close();
            }

            foreach (var tableName in tableNames)
            {
                // Skip the self table to avoid false positive
                if ((string.Equals(tableName, selfTableName, StringComparison.OrdinalIgnoreCase)) ||
                    (!string.IsNullOrEmpty(selfDetailTable) && string.Equals(tableName, selfDetailTable, StringComparison.OrdinalIgnoreCase)))
                    continue;

                if ((string.Equals(tableName, "CFG_tblSystemLogs", StringComparison.OrdinalIgnoreCase)) ||
                    (!string.IsNullOrEmpty(selfDetailTable) && string.Equals(tableName, selfDetailTable, StringComparison.OrdinalIgnoreCase)))
                    continue;

                if ((string.Equals(tableName, "CFG_tblUserMapping", StringComparison.OrdinalIgnoreCase)) ||
                   (!string.IsNullOrEmpty(selfDetailTable) && string.Equals(tableName, selfDetailTable, StringComparison.OrdinalIgnoreCase)))
                    continue;

                try
                {
                    using (var checkCmd = db.CreateCommand())
                    {
                        checkCmd.CommandText = $"SELECT TOP 1 1 FROM [{tableName}] WHERE [{columnName}] = @value";

                        var valueParam = checkCmd.CreateParameter();
                        valueParam.ParameterName = "@value";
                        valueParam.Value = columnValue;
                        checkCmd.Parameters.Add(valueParam);

                        if (checkCmd.Connection.State != ConnectionState.Open)
                            checkCmd.Connection.Open();

                        var exists = checkCmd.ExecuteScalar() != null;

                        checkCmd.Connection.Close();

                        if (exists)
                            matchingTables.Add(tableName);
                    }
                }
                catch
                {
                    // silently skip tables with errors
                }
            }
            if (matchingTables.Count > 0)
            {
                result = selfTableName + " is used in the " + string.Join(", ", matchingTables);
            }
            return result;
        }

        public async Task<bool> CheckIsInUse(string columnName, long columnValue, string selfTableName)
        {
            const string proc = "dbo.sp_CheckIsInUse";

            await using var db = new SqlConnection(GetConnectionString());

            var p = new DynamicParameters();
            p.Add("@ColumnName", columnName);
            p.Add("@ColumnValue", columnValue);
            p.Add("@SelfTableName", selfTableName);
            p.Add("@IsInUse", dbType: DbType.Boolean,
                                    direction: ParameterDirection.Output);

            await db.ExecuteAsync(
                proc,
                p,
                commandType: CommandType.StoredProcedure);

            return p.Get<bool>("@IsInUse");
        }


        public static string GenerateTransactionID(long FeatureId, long CompanyId, System.DateTime date, long? PRefID, long? DocumentTypeId)
        {
            List<TranFormatModel> tranlist;
            var db = new SqlConnection(GetConnectionString());
            DynamicParameters p = new DynamicParameters();
            p.Add("@featureid", FeatureId);
            p.Add("@DocumentTypeId", DocumentTypeId);
            p.Add("@companyId", CompanyId);
            tranlist = db.Query<TranFormatModel>("sp_GetTranFormats", p, commandType: CommandType.StoredProcedure).ToList();

            string retvalue = "";
            foreach (TranFormatModel tran in tranlist)
            {
                if (tran.TokenName == "SetupPrefix" && tran.TokenType == "Prefix")
                {
                    if (tran.TokenValue == "VU")
                    {
                        GL_VoucherType voucher;
                        using (var connection = new SqlConnection(GetConnectionString()))
                        {
                            string sql = "SELECT TOP 1 * FROM GL_VoucherType WHERE VoucherTypeID = @PRefID";
                            voucher = connection.QueryFirstOrDefault<GL_VoucherType>(sql, new { PRefID });
                        }
                        //GL_VoucherType voucher = db.GL_VoucherTypes.Where(x => x.VoucherTypeID == PRefID).FirstOrDefault();
                        if (voucher != null)
                        {
                            var prefix = voucher.VoucherPrefix;
                            retvalue += prefix;
                        }
                    }
                    else
                    {
                        var prefix = tran.TokenValue;
                        retvalue += prefix;
                    }
                }
                if (tran.TokenName == "Symbol")
                {
                    var prefix = tranlist.FirstOrDefault(t => t.TokenName == "Symbol" && t.SortIndex == tran.SortIndex)?.TokenValue ?? "";
                    retvalue += prefix;
                }
                if (tran.TokenName == "FiscalYear")
                {
                    string fiscalyear = LoadFiscalYear(CompanyId, date);
                    var prefix = fiscalyear;
                    retvalue += prefix;
                }
                if (tran.TokenName == "FullYear")
                {
                    int fullyear = date.Year;
                    retvalue += fullyear;
                }
                if (tran.TokenName == "Year")
                {
                    int year = int.Parse(date.ToString("yy"));
                    retvalue += year;
                }
                if (tran.TokenName == "MonthName")
                {
                    string monthName = date.ToString("MMMM");
                    retvalue += monthName;
                }
                if (tran.TokenName == "Month")
                {
                    string monthNumber = date.ToString("MM");
                    retvalue += monthNumber;
                }
                if (tran.TokenName == "DayName")
                {
                    string shortDayName = date.ToString("ddd");
                    retvalue += shortDayName;
                }
                if (tran.TokenName == "Day")
                {
                    string dayTwoDigit = date.ToString("dd");
                    retvalue += dayTwoDigit;
                }

                if (tran.TokenName == "Serial")
                {
                    string head = "";
                    int val = tran.TokenValue.Length;
                    {
                        string leftstring = "";
                        string lastdigits = val.ToString();

                        var featureIds = new List<int>();
                        string columnName = "";
                        string tableName = "";
                        if (FeatureId == Convert.ToInt64(FeatureTable.VoucherHead) || FeatureId == Convert.ToInt64(FeatureTable.PaymentRecieptVoucher))
                        {
                            columnName = TableNames.VoucherHead.TransactionColumn;
                            tableName = TableNames.VoucherHead.TableName;
                        }
                        else if (FeatureId == Convert.ToInt64(FeatureTable.SalesInvoice))
                        {
                            columnName = TableNames.SalesInvoice.TransactionColumn;
                            tableName = TableNames.SalesInvoice.TableName;
                        }
                        else if (FeatureId == Convert.ToInt64(FeatureTable.PurchaseInvoice))
                        {
                            columnName = TableNames.Purchase.TransactionColumn;
                            tableName = TableNames.Purchase.TableName;
                        }
                        else if (FeatureId == Convert.ToInt64(FeatureTable.PartyDebitCreditNote) && (DocumentTypeId == 3 || DocumentTypeId == 4 || DocumentTypeId == 5))
                        {
                            columnName = TableNames.tblDrCrHead.TransactionColumn;
                            tableName = TableNames.tblDrCrHead.TableName;
                        }
                        else if (FeatureId == Convert.ToInt64(FeatureTable.PartyPayments))
                        {

                            columnName = TableNames.SC_tblRecPayHead.TransactionColumn;
                            tableName = TableNames.SC_tblRecPayHead.TableName;
                        }
                        else if (FeatureId == Convert.ToInt64(FeatureTable.PartyReceipts))
                        {
                            columnName = TableNames.SC_tblRecPayHead.TransactionColumn;
                            tableName = TableNames.SC_tblRecPayHead.TableName;
                        }
                        else if (FeatureId == Convert.ToInt64(FeatureTable.Bank))
                        {
                            columnName = TableNames.Bank.TransactionColumn;
                            tableName = TableNames.Bank.TableName;
                        }
                        else if (FeatureId == Convert.ToInt64(FeatureTable.Item))
                        {

                            columnName = TableNames.Item.TransactionColumn;
                            tableName = TableNames.Item.TableName;
                        }
                        else if (FeatureId == Convert.ToInt64(FeatureTable.ItemType))
                        {
                            columnName = TableNames.ItemType.TransactionColumn;
                            tableName = TableNames.ItemType.TableName;
                        }
                        else if (FeatureId == Convert.ToInt64(FeatureTable.Branch))
                        {
                            columnName = TableNames.Branch.TransactionColumn;
                            tableName = TableNames.Branch.TableName;
                        }
                        else if (FeatureId == Convert.ToInt64(FeatureTable.Projects))
                        {
                            columnName = TableNames.Projects.TransactionColumn;
                            tableName = TableNames.Projects.TableName;
                        }
                        else if (FeatureId == Convert.ToInt64(FeatureTable.PaymentMode))
                        {
                            columnName = TableNames.PaymentMode.TransactionColumn;
                            tableName = TableNames.PaymentMode.TableName;
                        }
                        else if (FeatureId == Convert.ToInt64(FeatureTable.PaymentTerm))
                        {
                            columnName = TableNames.PaymentTerm.TransactionColumn;
                            tableName = TableNames.PaymentTerm.TableName;
                        }
                        else if (FeatureId == Convert.ToInt64(FeatureTable.Tax))
                        {
                            columnName = TableNames.TaxHead.TransactionColumn;
                            tableName = TableNames.TaxHead.TableName;
                        }
                        else if (FeatureId == Convert.ToInt64(FeatureTable.DocumentType))
                        {
                            columnName = TableNames.DocumentType.TransactionColumn;
                            tableName = TableNames.DocumentType.TableName;
                        }
                        else if (FeatureId == Convert.ToInt64(FeatureTable.Beneficiary))
                        {
                            columnName = TableNames.Beneficiary.TransactionColumn;
                            tableName = TableNames.Beneficiary.TableName;
                        }
                        else if (FeatureId == Convert.ToInt64(FeatureTable.UOM))
                        {
                            columnName = TableNames.UOM.TransactionColumn;
                            tableName = TableNames.UOM.TableName;
                        }
                        else if (FeatureId == Convert.ToInt64(FeatureTable.PartyCategory))
                        {
                            columnName = TableNames.PartyCategory.TransactionColumn;
                            tableName = TableNames.PartyCategory.TableName;
                        }
                        else if (FeatureId == Convert.ToInt64(FeatureTable.Party))
                        {
                            columnName = TableNames.tblParty.TransactionColumn;
                            tableName = TableNames.tblParty.TableName;
                        }
                        else if (FeatureId == Convert.ToInt64(FeatureTable.ChequeSeries))
                        {
                            columnName = TableNames.ChequeSeries.TransactionColumn;
                            tableName = TableNames.ChequeSeries.TableName;
                        }
                        else if (FeatureId == Convert.ToInt64(FeatureTable.PurchaseOrder))
                        {
                            columnName = TableNames.PurchaseOrder.TransactionColumn;
                            tableName = TableNames.PurchaseOrder.TableName;
                        }
                        else if (FeatureId == Convert.ToInt64(FeatureTable.PurchaseQuotation))
                        {
                            columnName = TableNames.PurchaseQuotation.TransactionColumn;
                            tableName = TableNames.PurchaseQuotation.TableName;
                        }
                        else if (FeatureId == Convert.ToInt64(FeatureTable.ItemCategory))
                        {
                            columnName = TableNames.ItemCategory.TransactionColumn;
                            tableName = TableNames.ItemCategory.TableName;
                        }
                        else if (FeatureId == Convert.ToInt64(FeatureTable.ItemClassification))
                        {
                            columnName = TableNames.ItemClassification.TransactionColumn;
                            tableName = TableNames.ItemClassification.TableName;
                        }
                        else if (FeatureId == Convert.ToInt64(FeatureTable.PurchaseGoodReceipt))
                        {
                            columnName = TableNames.GoodReceiptNote.TransactionColumn;
                            tableName = TableNames.GoodReceiptNote.TableName;
                        }
                        else if (FeatureId == Convert.ToInt64(FeatureTable.Transporter))
                        {
                            
                            columnName = TableNames.Transporter.TransactionColumn;
                            tableName = TableNames.Transporter.TableName;
                        }
                        else if (FeatureId == Convert.ToInt64(FeatureTable.Requisition))
                        {
                            columnName = TableNames.Requisition.TransactionColumn;
                            tableName = TableNames.Requisition.TableName;
                        }
                        else if (FeatureId == Convert.ToInt64(FeatureTable.PurchaseInvoiceReturn))
                        {
                            columnName = TableNames.PurchaseInvoiceReturn.TransactionColumn;
                            tableName = TableNames.PurchaseInvoiceReturn.TableName;
                        }
                        else if (FeatureId == Convert.ToInt64(FeatureTable.PurchaseOrderReturn))
                        {
                            columnName = TableNames.PurchaseOrderReturn.TransactionColumn;
                            tableName = TableNames.PurchaseOrderReturn.TableName;
                        }
                        else //for master tables
                        {
                            // Increment and format with leading zeros
                            int newNumber = Convert.ToInt32(PRefID);
                            retvalue = newNumber.ToString().PadLeft(val, '0');
                            return retvalue;
                        }

                        DynamicParameters parameters = new DynamicParameters();
                        parameters.Add("@featureid", FeatureId);
                        parameters.Add("@transactionColumn", columnName);
                        parameters.Add("@transactionLikeValue", retvalue);
                        parameters.Add("@tableName", tableName);
                        parameters.Add("@companyId", CompanyId);
                        head = db.QueryFirstOrDefault<string>("sp_GetLastTransactionID", parameters, commandType: CommandType.StoredProcedure);

                        if (head == null)
                        {
                            if (FeatureId == (long)FeatureTable.Item)
                            {
                                string typePrefix = GetTypeById(Convert.ToInt64(PRefID));
                                lastdigits = "1";
                                retvalue += typePrefix + lastdigits.PadLeft(val, '0');
                            }
                            else
                            {
                                lastdigits = "1";
                                retvalue += lastdigits.PadLeft(val, '0');
                            }
                        }
                        else
                        {
                            if (FeatureId == (long)FeatureTable.Item)
                            {
                                var typePrefix = GetTypeById(Convert.ToInt64(PRefID));
                                //string typePrefix = type?.TypeCode ?? throw new Exception("Type not found");

                                // Get the last code for that type (e.g., "ITM0005")
                                string lastCode = GetLastCodeByTypeId(Convert.ToInt64(PRefID)); // You implement this
                                //string lastCode = head;
                                string lastDigits = "0";

                                if (!string.IsNullOrEmpty(lastCode) && lastCode.StartsWith(typePrefix))
                                {
                                    // Extract numeric part after the prefix
                                    string numberPart = lastCode.Substring(typePrefix.Length);
                                    if (long.TryParse(numberPart, out long number))
                                    {
                                        number++;
                                        lastDigits = number.ToString().PadLeft(val, '0');
                                    }
                                }
                                else
                                {
                                    // Start from 1
                                    lastDigits = "1".PadLeft(val, '0');
                                }

                                retvalue = typePrefix + lastDigits;
                            }
                            else
                            {
                                leftstring = head.Substring(0, head.Length - val);
                                if (leftstring == retvalue)
                                {
                                    lastdigits = head.Length >= val ? head.Substring(head.Length - val) : head.PadLeft(val, '0');
                                    lastdigits = (Convert.ToInt64(lastdigits) + 1).ToString().PadLeft(val, '0');
                                    retvalue += lastdigits;
                                }
                                else
                                {
                                    retvalue += lastdigits.PadLeft(val, '0'); ;
                                }
                            }
                        }
                    }
                }
            }

            return retvalue;
        }
        public static string GetLastCodeByTypeId(long id)
        {
            using (var db = new SqlConnection(GetConnectionString()))
            {
                var query = "SELECT ItemCode FROM SC_tblItem WHERE TypeID = @TypeID order by ItemID desc";

                var result = db.QueryFirstOrDefaultAsync<string>(
                    query,
                    new { TypeID = id }
                );

                return result.Result; // Or use .GetAwaiter().GetResult() to avoid exception nesting
            }
        }
        public static string GetTypeById(long id)
        {
            using (var db = new SqlConnection(GetConnectionString()))
            {
                var result = db.QueryFirstOrDefaultAsync<SC_tblItemType>(
                    "sp_GetItemTypeById",
                    new { TypeID = id },
                    commandType: CommandType.StoredProcedure
                );

                return result.Result.TypePrefix;
            }
        }

        public static string LoadFiscalYear(long companyId, System.DateTime dtDate, string getType = "")
        {
            try
            {
                string result = "";
                using var db = new SqlConnection(GetConnectionString());
                var parameters = new DynamicParameters();
                parameters.Add("@Date", dtDate);
                parameters.Add("@CompanyID", companyId);

                CFG_tblFiscalYear fiscalYear = db.Query<CFG_tblFiscalYear>("sp_GetFiscalyear", parameters, commandType: CommandType.StoredProcedure).FirstOrDefault();


                if (fiscalYear != null)
                {
                    System.DateTime pFiscalStartDate = fiscalYear.StartDate;
                    System.DateTime pFiscalEndDate = fiscalYear.EndDate;

                    if (getType.Equals("FYS"))
                    {
                        result = $" {pFiscalStartDate.ToString(ServerDateFormat)} AND {pFiscalEndDate.ToString(ServerDateFormat)} ";
                    }
                    else if (getType.Equals("FSD"))
                    {
                        result = $" {pFiscalStartDate.ToString(ServerDateFormat)}";

                    }
                    else if (getType.Equals("FED"))
                    {
                        result = $" {pFiscalEndDate.ToString(ServerDateFormat)}";
                    }
                    else
                    {
                        if (fiscalYear != null)
                        {
                            string fiscalStartYear = pFiscalStartDate.ToString("yy");
                            string fiscalEndYear = pFiscalEndDate.ToString("yy");
                            result = fiscalStartYear + fiscalEndYear;
                        }
                        else
                        {
                            string fiscalStartDate = System.DateTime.Now.AddYears(-1).ToString("yy");
                            string fiscalEndDate = System.DateTime.Now.ToString("yy");
                            result = fiscalStartDate + fiscalEndDate;
                        }
                    }

                }

                return result;
                //if (setup != null)
                //{
                //    // throw new Exception("Fiscal year setup not found for the given CompanyID.");

                //    string fiscalStartDate = setup.StartDate.ToString("yy");
                //    string fiscalEndDate = setup.EndDate.ToString("yy");
                //    return fiscalStartDate + fiscalEndDate;
                //}
                //else
                //{
                //    string fiscalStartDate = DateTime.Now.AddYears(-1).ToString("yy");
                //    string fiscalEndDate = DateTime.Now.ToString("yy");
                //    return fiscalStartDate + fiscalEndDate;
                //}

            }
            catch (Exception ex)
            {

                string fiscalStartDate = System.DateTime.Now.AddYears(-1).ToString("yy");
                string fiscalEndDate = System.DateTime.Now.ToString("yy");
                return fiscalStartDate + fiscalEndDate;
            }
        }

        public bool CheckFeatureHasActivity(long featureId, long activityId, int roleId)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@FeatureID", featureId);
            parameters.Add("@RoleID", roleId);
            parameters.Add("@ActivityID", activityId);

            bool checkResult = false;
            var connection = new SqlConnection(GetConnectionString());

            if (connection.State == ConnectionState.Closed)
                connection.Open();

            var result = connection.QueryFirstOrDefault<int>(
                     "sp_CheckUserPermission",
                     parameters,
                     commandType: CommandType.StoredProcedure
                 );

            connection.Close();

            if (result == 1)
                checkResult = true;

            return checkResult;

            //var result = await dbContext.CFG_tblRoleRights
            //                 .FirstOrDefaultAsync(c => c.FeatureID == featureId
            //                 && c.RoleID == RoleId
            //                 && c.ActivityID == Convert.ToInt32(Activity.View) && c.Allowed == true);
            //if (result == null)
            //{
            //    return false;
            //}
            //else
            //{
            //    result = await dbContext.CFG_tblRoleRights
            //                     .FirstOrDefaultAsync(c => c.FeatureID == featureId
            //                     && c.RoleID == RoleId
            //                     && c.ActivityID == ActivityId && c.Allowed == true);
            //}


            //if (result != null)
            //{
            //    return true;
            //}
            //else
            //{
            //    return false;
            //}
        }

        public JWTReturnResponse GetJWTResponse(HttpContext http)
        {
            JWTReturnResponse res = new JWTReturnResponse();
            int companyId = 0, userid = 0, roleid = 0;
            var authHeader = http.Request.Headers.Authorization.FirstOrDefault();

            if (authHeader != null && authHeader.StartsWith("Bearer "))
            {
                string token = authHeader.Substring("Bearer ".Length).Trim();
                var handler = new JwtSecurityTokenHandler();
                var jwtToken = handler.ReadJwtToken(token);

                var username = jwtToken.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Name)?.Value;

                var companyIdClaim = jwtToken.Claims.FirstOrDefault(c => c.Type == "CompanyID")?.Value;
                if (companyIdClaim != null)
                {
                    companyId = int.Parse(companyIdClaim);
                }
                var userIdClaim = jwtToken.Claims.FirstOrDefault(c => c.Type == "UserID")?.Value;

                if (userIdClaim != null)
                {
                    userid = int.Parse(userIdClaim);
                }
                var roleIdClaim = jwtToken.Claims.FirstOrDefault(c => c.Type == "RoleID")?.Value;

                if (roleIdClaim != null)
                {
                    roleid = int.Parse(roleIdClaim);
                }

                res.userid = userid;
                res.companyid = companyId;
                res.roleid = roleid;
                return res;
            }
            return res;
        }


        public void InsertSystemLogs(object? HeaderEntity, List<object>? DetailEntity, object? exception,
            long FeatureId, long ActionId, long UserId, long RefrenceId,
            string AccessFrom, string info, string LogType, long CompanyId)
        {
            try
            {
                string columnHeader = "";

                if (HeaderEntity != null && HeaderEntity.ToString() != "")
                {
                    columnHeader = GetEntityPropertyValues(HeaderEntity);
                    columnHeader = CompressString(columnHeader);

                    if (!string.IsNullOrEmpty(exception?.ToString()))
                    {
                        columnHeader = CompressString(exception.ToString());
                    }
                }
                else
                {
                    columnHeader = CompressString(exception?.ToString() ?? "");
                }

                string detailHeader = "";
                if (DetailEntity != null && DetailEntity is IEnumerable<object> entityList && entityList.Any())
                {
                    string combinedJson = GetEntityListPropertyValues(DetailEntity);
                    detailHeader = CompressString(combinedJson);
                }

                var log = new CFG_tblSystemLog
                {
                    AccessFrom = AccessFrom,
                    HeaderInfo = columnHeader,
                    DetailInfo = detailHeader,
                    LogType = LogType,
                    Info = info,
                    CompanyID = CompanyId,
                    FeatureID = FeatureId,
                    AccessDate = DateOnly.FromDateTime(System.DateTime.Now),
                    AccessTime = System.DateTime.UtcNow.ToString("HH:mm:ss"),
                    UserID = UserId,
                    ActivityID = ActionId,
                    ReferenceID = RefrenceId
                };

                using (var db = new SqlConnection(GetConnectionString()))
                {
                    var parameters = new DynamicParameters();
                    parameters.Add("@ReferenceID", log.ReferenceID);
                    parameters.Add("@FeatureID", log.FeatureID);
                    parameters.Add("@UserID", log.UserID);
                    parameters.Add("@AccessFrom", log.AccessFrom);
                    parameters.Add("@AccessDate", DateTime.Now);
                    parameters.Add("@AccessTime", DateTime.UtcNow.ToString("HH:mm:ss"));
                    parameters.Add("@Info", log.Info);
                    parameters.Add("@HeaderInfo", log.HeaderInfo);
                    parameters.Add("@DetailInfo", log.DetailInfo);
                    parameters.Add("@ActivityID", log.ActivityID);
                    parameters.Add("@LogType", log.LogType);
                    parameters.Add("@CompanyID", log.CompanyID);

                    db.ExecuteAsync("sp_CreateSystemLog", parameters, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex) { }
        }
        public string GetEntityListPropertyValues(IEnumerable<object> entities)
        {
            var sb = new StringBuilder();
            var excludedProps = new List<string>
            {
                "CreatedDate", "CreatedUserID", "CompanyID",
                "ModifiedDate", "ModifiedUserID", "Password",
                "CustomeListID", "TranID", "TaxDetailID","TaxID","DocumentTypeID","TransactionID","PartyID",
                "PaymentTermID","PaymentModeID","CurrencyID","ExchangeRate","RefNo","RefDate","TotalDiscount1",
                "TotalDiscount2","TotalDiscount3","TotalDiscount4","TotalDiscount5","TotalTax3" ,"TotalTax4",
                "TotalTax5","TotalCharges1","TotalCharges2","TotalCharges3","TotalCharges4","TotalCharges5","BranchID","PostedTag",
                "TranDtlID","CostCenterID","ProjectID","VoucherTranID","ItemID", "ChargesRate1","Charges1","ChargesRate2","Charges2",
                "ChargesRate3","Charges3","ChargesRate4","Charges4", "ChargesRate5","Charges5",
                "DiscountRate1","Discount1","DiscountRate2","Discount2","DiscountRate3","Discount3","DiscountRate4",
                "Discount4","DiscountRate5","Discount5","TaxRate3","Tax3","TaxRate4","Tax4","TaxRate5","Tax5","TotalBaseAmount"
                ,"DivisionID","FeatureID","Nature","InstrumentNumber","BankStatus","nstrumentDate","TotalTaxAmount3","TotalTaxAmount4",
                "TotalTaxAmount5","ReferenceDate","ReferenceNo","UserID","CustomerID","RoleID","EmployeeID","SupplierID","CreationDate",
                "PartyCategoryID","RegAdvTaxRate","UnRegAdvTaxRate","ReceivableAccountID","AdvReceivableAccountID","PayableAccountID",
                "AdvPayableAccountID","RegAdvTaxAccountID","UnRegAdvTaxAccountID","DeliveryDate",
                "OtherDeduction2","OtherDeductionAccountID2","OtherDeduction3","OtherDeductionAccountID3",
                "TaxableAmount3",  "TaxAmount3",  "TaxableAmount4",  "TaxAmount4",  "TaxableAmount5",  "TaxAmount5"
            };

            int index = 1;

            foreach (var entity in entities)
            {
                if (entity == null) continue;

                sb.Append($"[{index}] ");

                var props = entity.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);
                var rowSb = new StringBuilder();

                foreach (var prop in props)
                {
                    if (excludedProps.Contains(prop.Name))
                        continue;

                    var value = prop.GetValue(entity) ?? "null";

                    // Optional: get display name
                    var displayAttr = prop.GetCustomAttribute<DisplayAttribute>();
                    var displayName = displayAttr?.Name ?? prop.Name;

                    rowSb.Append($"{displayName} = {value}, ");
                }

                if (rowSb.Length > 2)
                    rowSb.Length -= 2; // Remove trailing comma + space

                sb.AppendLine(rowSb.ToString());
                index++;
            }

            return sb.ToString();
        }


        public string GetEntityPropertyValues(object entity)
        {
            if (entity == null) return "";

            var excludedProps = new List<string>
            {
                "CreatedDate", "CreatedUserID", "CompanyID",
                "ModifiedDate", "ModifiedUserID", "Password", "CustomeListID", "TranID","TaxDetailID","TaxID","BranchID",
                "BankID", "DocumentTypeID","TransactionID","PartyID",
                "PaymentTermID","PaymentModeID","CurrencyID","ExchangeRate","RefNo","RefDate","TotalDiscount1",
                "TotalDiscount2","TotalDiscount3","TotalDiscount4","TotalDiscount5","TotalTax3" ,"TotalTax4",
                "TotalTax5","TotalCharges1","TotalCharges2","TotalCharges3","TotalCharges4","TotalCharges5","BranchID","PostedTag",
                "TranDtlID","CostCenterID","ProjectID","VoucherTranID","ItemID",
                "ChargesRate1","Charges1","ChargesRate2","Charges2","ChargesRate3","Charges3","ChargesRate4","Charges4",
                "ChargesRate5","Charges5" ,"DiscountRate1","Discount1","DiscountRate2","Discount2","DiscountRate3","Discount3","DiscountRate4",
                "Discount4","DiscountRate5","Discount5","TaxRate3","Tax3","TaxRate4","Tax4","TaxRate5","Tax5","TotalBaseAmount"
                ,"DivisionID","FeatureID","Nature","InstrumentNumber","BankStatus","InstrumentDate","TotalTaxAmount3","TotalTaxAmount4",
                "TotalTaxAmount5","ReferenceDate","ReferenceNo","UserID","CustomerID","RoleID","EmployeeID","SupplierID","CreationDate",
                "PartyCategoryID","RegAdvTaxRate","UnRegAdvTaxRate","ReceivableAccountID","AdvReceivableAccountID","PayableAccountID",
                "AdvPayableAccountID","RegAdvTaxAccountID","UnRegAdvTaxAccountID","DeliveryDate",
                "OtherDeduction2","OtherDeductionAccountID2","OtherDeduction3","OtherDeductionAccountID3",
                "TaxableAmount3",  "TaxAmount3",  "TaxableAmount4",  "TaxAmount4",  "TaxableAmount5",  "TaxAmount5"
            };

            var sb = new StringBuilder();
            var props = entity.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);

            foreach (var prop in props)
            {
                if (excludedProps.Contains(prop.Name))
                    continue;

                var value = prop.GetValue(entity);

                // Skip complex types
                if (value != null && !(value is string) &&
                    (value is System.Collections.IEnumerable ||
                     (!prop.PropertyType.IsPrimitive &&
                      !prop.PropertyType.IsValueType &&
                      prop.PropertyType != typeof(System.DateTime))))
                {
                    continue;
                }

                // 🏷️ Get Display Name or fallback to property name
                var displayAttr = prop.GetCustomAttribute<DisplayAttribute>();
                var displayName = displayAttr?.Name ?? prop.Name;

                sb.Append($"{displayName} = {value}, ");
            }

            if (sb.Length > 2)
                sb.Length -= 2; // Remove trailing comma and space

            return sb.ToString();
        }

        public static T GetDefaultOneValue<T>(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return default;

            try
            {
                var targetType = typeof(T);

                if (Nullable.GetUnderlyingType(targetType) != null)
                    targetType = Nullable.GetUnderlyingType(targetType);

                return (T)Convert.ChangeType(value, targetType);
            }
            catch
            {
                return default;
            }
        }

        public static T GetDefaultOneValue<T>(object value)
        {
            if (value == null || (value is string str && string.IsNullOrWhiteSpace(str)))
                return default(T);

            try
            {
                var targetType = typeof(T);
                var underlyingType = Nullable.GetUnderlyingType(targetType) ?? targetType;

                return (T)Convert.ChangeType(value, underlyingType);
            }
            catch
            {
                return default(T);
            }
        }

        public static object GetDefaultOneValue(Type targetType, string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return targetType.IsValueType ? Activator.CreateInstance(targetType) : null;

            try
            {
                // Handle Nullable types
                if (Nullable.GetUnderlyingType(targetType) != null)
                    targetType = Nullable.GetUnderlyingType(targetType);

                return Convert.ChangeType(value, targetType);
            }
            catch
            {
                return targetType.IsValueType ? Activator.CreateInstance(targetType) : null;
            }
        }

        public static byte[] SerializeDataSet(DataSet ds)
        {
            using (var ms = new MemoryStream())
            {
                ds.WriteXml(ms, XmlWriteMode.WriteSchema);
                return ms.ToArray();
            }
        }

        public static DataSet DeserializeDataSet(byte[] bytes)
        {
            var ds = new DataSet();
            using (var ms = new MemoryStream(bytes))
            {
                ds.ReadXml(ms);
            }
            return ds;
        }

        public static string ParseDate(Dictionary<string, string> values, string key)
        {
            if (values.TryGetValue(key, out var raw) && System.DateTime.TryParse(raw, out var date))
                return date.ToString("dd/MM/yyyy");

            return "";
        }

        public static object GetOneValue(string tableName, string columnName, string whereClause)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(GetConnectionString()))
                    throw new InvalidOperationException("Connection string not initialized.");

                if (string.IsNullOrWhiteSpace(tableName))
                    throw new ArgumentException("Table name cannot be null or empty.");

                if (string.IsNullOrWhiteSpace(columnName))
                    throw new ArgumentException("Column name cannot be null or empty.");

                //if (string.IsNullOrWhiteSpace(whereClause))
                //    throw new ArgumentException("Where clause cannot be null or empty.");

                string sql = "";
                if (!string.IsNullOrWhiteSpace(whereClause))
                {
                    if (!whereClause.TrimStart().StartsWith("where", StringComparison.OrdinalIgnoreCase))
                        sql = $"SELECT TOP 1 {columnName} FROM {tableName} WHERE {whereClause}";
                    else
                        sql = $"SELECT TOP 1 {columnName} FROM {tableName} {whereClause}";
                }
                else
                {
                    sql = $"SELECT TOP 1 {columnName} FROM {tableName}";
                }

                using (IDbConnection db = new SqlConnection(GetConnectionString()))
                {
                    return db.ExecuteScalar(sql);
                }
            }
            catch (Exception ex)
            {
                // Log exception (replace this with your logging strategy)
                Console.WriteLine($"[GetOneValue Error] {ex.Message}");
                return null;
            }
        }

        public static DataTable ToDataTable<T>(List<T> items)
        {
            DataTable dataTable = new DataTable(typeof(T).Name);

            // Get all the properties
            var properties = typeof(T).GetProperties(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);

            foreach (var prop in properties)
            {
                Type propType = Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType;
                dataTable.Columns.Add(prop.Name, propType);
            }

            if (items == null || items.Count == 0)
                return dataTable; // will have columns, no rows

            foreach (var item in items)
            {
                var values = new object[properties.Length];
                for (int i = 0; i < properties.Length; i++)
                    values[i] = properties[i].GetValue(item, null) ?? DBNull.Value;

                dataTable.Rows.Add(values);
            }

            //DataTable dataTable = new DataTable(typeof(T).Name);

            //if (items == null || items.Count == 0)
            //    return dataTable;

            //// Get all the properties
            //var properties = typeof(T).GetProperties(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);

            //foreach (var prop in properties)
            //{
            //    Type propType = Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType;
            //    dataTable.Columns.Add(prop.Name, propType);
            //}

            //foreach (var item in items)
            //{
            //    var values = new object[properties.Length];
            //    for (int i = 0; i < properties.Length; i++)
            //        values[i] = properties[i].GetValue(item, null) ?? DBNull.Value;

            //    dataTable.Rows.Add(values);
            //}

            return dataTable;
        }

        public static byte[] ConvertStringToByte(string input)
        {
            if (string.IsNullOrEmpty(input))
                return Array.Empty<byte>();

            return System.Text.Encoding.UTF8.GetBytes(input);
        }

        public static DataTable LoadDataTable(string str, string strQuery)
        {
            DataTable dataTable = new DataTable();

            try
            {
                using (var connection = new SqlConnection(GetConnectionString()))
                {
                    connection.Open();

                    using (var reader = connection.ExecuteReader(strQuery))
                    {
                        dataTable.Load(reader);
                    }
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine("SQL Error: " + ex.Message);
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
                throw;
            }

            return dataTable;
        }

        public static DataTable LoadDataTableWithParams(string sqlQuery, Dictionary<string, object> parameters)
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(GetConnectionString()))
            {
                using (SqlCommand cmd = new SqlCommand(sqlQuery, conn))
                {
                    // Add parameters safely
                    foreach (var param in parameters)
                    {
                        cmd.Parameters.AddWithValue(param.Key, param.Value ?? DBNull.Value);
                    }

                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        try
                        {
                            conn.Open();
                            adapter.Fill(dt);
                        }
                        catch (Exception ex)
                        {
                            // Optional: log error
                            throw new Exception("Error executing SQL: " + ex.Message, ex);
                        }
                    }
                }
            }

            return dt;
        }

        public static object LoadSingleWithParams(string sqlQuery, Dictionary<string, object> parameters)
        {
            object result = null;

            using (SqlConnection conn = new SqlConnection(GetConnectionString()))
            {
                using (SqlCommand cmd = new SqlCommand(sqlQuery, conn))
                {
                    // Add parameters safely
                    foreach (var param in parameters)
                    {
                        cmd.Parameters.AddWithValue(param.Key, param.Value ?? DBNull.Value);
                    }

                    try
                    {
                        conn.Open();
                        result = cmd.ExecuteScalar(); // Get the first column of the first row
                    }
                    catch (Exception ex)
                    {
                        // Optional: log error
                        throw new Exception("Error executing SQL: " + ex.Message, ex);
                    }
                }
            }

            return result;
        }

        public static int GetLevelLength(int pFeatureID, int pLevelNo, int pCompanyID)
        {
            try
            {
                var connectionString = GetConnectionString();
                if (string.IsNullOrWhiteSpace(connectionString))
                    throw new InvalidOperationException("Connection string is not initialized.");

                int intLevelWidth = 0;
                string sql = @"SELECT LevelLength FROM CFG_tblLevelLength WHERE CompanyID = @CompanyID AND FeatureID = @FeatureID 
                            AND LevelNo <= @LevelNo";

                DataTable dt = LoadDataTableWithParams(sql, new Dictionary<string, object>
                {
                    ["@CompanyID"] = pCompanyID,
                    ["@FeatureID"] = pFeatureID,
                    ["@LevelNo"] = pLevelNo
                });

                foreach (DataRow row in dt.Rows)
                {
                    intLevelWidth += GetDefaultOneValue<int>(row["LevelLength"]);
                }

                //using (IDbConnection db = new SqlConnection(connectionString))
                //{
                //    var result = db.ExecuteScalar(sql, new
                //    {
                //        CompanyID = pCompanyID,
                //        FeatureID = pFeatureID,
                //        LevelNo = pLevelNo
                //    });

                //    return result != null ? Convert.ToInt32(result) : 0;
                //}

                return intLevelWidth;
            }
            catch (SqlException sqlEx)
            {
                Console.WriteLine($"[SQL Error in GetLevelLength] {sqlEx.Message}");
            }
            catch (InvalidOperationException invEx)
            {
                Console.WriteLine($"[Invalid Operation] {invEx.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Unexpected Error in GetLevelLength] {ex.Message}");
            }

            return 0;
        }


        public string CalculateTax(long TaxID, double pQty, double pRate, double taxableAmount,
           double Tax1, double Tax2, double Tax3, double Tax4, double Tax5,
           double pDis1, double pDis2, double pDis3, double pDis4, double pDis5, int CompanyId)
        {
            string strSQL;
            DataTable dt = new DataTable();
            string strTaxInfo = "";
            double dblQty, dblRate, dblRP;
            double dblAppliedValue;
            double dblTaxRate = 0, dblTaxRate1 = 0, dblTaxRate2 = 0, dblTaxRate3 = 0, dblTaxRate4 = 0, dblTaxRate5 = 0;
            double dblTaxAmount = 0, dblTaxAmount1 = 0, dblTaxAmount2 = 0, dblTaxAmount3 = 0, dblTaxAmount4 = 0, dblTaxAmount5 = 0;
            double dblDis1, dblDis2, dblDis3, dblDis4, dblDis5;

            if (TaxID > 0)
            {
                dblQty = Convert.ToDouble(pQty);
                dblRate = Convert.ToDouble(pRate);
                dblDis1 = Convert.ToDouble(pDis1);
                dblDis2 = Convert.ToDouble(pDis2);
                dblDis3 = Convert.ToDouble(pDis3);
                dblDis4 = Convert.ToDouble(pDis4);
                dblDis5 = Convert.ToDouble(pDis5);

                List<GEN_tblTaxDetail> taxdetail;

                using (var db = new SqlConnection(GetConnectionString()))
                {
                    string query = @"SELECT * FROM GEN_tblTaxDetail WHERE TaxID = @TaxID ";

                    var parameters = new
                    {
                        TaxID = Convert.ToInt32(TaxID)
                    };

                    taxdetail = db.Query<GEN_tblTaxDetail>(query, parameters).ToList();
                }
                //var taxdetail = dbContext.GEN_tblTaxDetails.Where(t => t.TaxID == Convert.ToInt32(TaxID)).ToList();
                string result = "";
                foreach (var item in taxdetail)
                {
                    switch (item.CalculationType)
                    {
                        case "GA":
                            dblAppliedValue = dblQty * dblRate;
                            break;
                        case "DA":
                            dblAppliedValue = (dblQty * dblRate) - (dblDis1 + dblDis2 + dblDis3 + dblDis4 + dblDis5);
                            break;
                        default:
                            dblAppliedValue = taxableAmount;
                            break;
                    }
                    dblTaxRate = Convert.ToDouble(item.TaxRate);
                    dblTaxAmount = (dblAppliedValue * dblTaxRate) / 100;

                    string applyOn = item.ApplyOn;
                    if (applyOn == "T1")
                    {
                        dblTaxRate1 = dblTaxRate;
                        dblTaxAmount1 = dblTaxAmount;
                    }
                    else if (applyOn == "T2")
                    {
                        dblTaxRate2 = dblTaxRate;
                        dblTaxAmount2 = dblTaxAmount;
                    }
                    else if (applyOn == "T3")
                    {
                        dblTaxRate3 = dblTaxRate;
                        dblTaxAmount3 = dblTaxAmount;
                    }
                    else if (applyOn == "T4")
                    {
                        dblTaxRate4 = dblTaxRate;
                        dblTaxAmount4 = dblTaxAmount;
                    }
                    else if (applyOn == "T5")
                    {
                        dblTaxRate5 = dblTaxRate;
                        dblTaxAmount5 = dblTaxAmount;
                    }


                }

                // Advance Tax Calculation
                //dblAppliedValue = (dblQty * dblRate) - (dblDis1 + dblDis2 + dblDis3) + dblTaxAmount1 + dblTaxAmount2;

                if (!string.IsNullOrEmpty(strTaxInfo))
                {
                    strTaxInfo = strTaxInfo.Substring(0, strTaxInfo.Length - 1); // remove trailing |
                }

                return $"{dblTaxAmount1},{dblTaxAmount2},{dblTaxAmount3},{dblTaxAmount4},{dblTaxAmount5},{dblTaxRate1},{dblTaxRate2},{dblTaxRate3},{dblTaxRate4},{dblTaxRate5}";

            }
            else
            {
                return "0,0,0,0,0,0,0,0,0";
            }
        }

        public static object RemoveColumnFromData<T>(long pCompanyID = 0, string pFromForm = "", bool isFromReports = false, bool pIsDatatable = false, DataTable dt = null, List<T> pList = null) where T : class, new()
        {
            try
            {
                if (!pIsDatatable && (pList == null || !pList.Any()))
                    return null;

                //return new List<T>();

                if (!pIsDatatable)
                    dt = ToDataTable<T>(pList);

                if (dt == null || dt.Columns.Count == 0)
                    return null;

                var parameters = new Dictionary<string, object> { { "@CompanyID", pCompanyID } };
                var dtCompanyConfig = LoadDataTableWithParams("SELECT * FROM CFG_tblCompanyConfig WHERE CompanyID=@CompanyID AND (ConfigName LIKE '%Required%' OR ConfigName LIKE '%Caption%') AND ConfigName NOT LIKE '%Logo%' ", parameters);

                if (dtCompanyConfig.Rows.Count == 0)
                    return null;

                var configDict = dtCompanyConfig.AsEnumerable()
                    .ToDictionary(r => r["ConfigName"].ToString(), r => r["ConfigValue"].ToString());

                //var prefixSet = configDict.Keys
                //    .Select(k => GetPrefix(k, pFromForm))
                //    .Where(p => !string.IsNullOrEmpty(p))
                //    .Distinct();


                if (pFromForm.Equals("Sale") || pFromForm.Equals("Payment") || pFromForm.Equals("Purchase"))
                {
                    //Tax
                    if (configDict.TryGetValue("Tax 1 Required", out string reqVal) && bool.TryParse(reqVal, out bool isRequired) && !isRequired)
                    {
                        if (dt.Columns.Contains("Tax1"))
                            dt.Columns.Remove("Tax1");

                        if (dt.Columns.Contains("TaxRate1"))
                            dt.Columns.Remove("TaxRate1");

                        if (isFromReports)
                        {
                            // Remove the item from the list where property FeatureColumnName matches columnName
                            pList = pList?.Where(item =>
                            {
                                var prop = typeof(T).GetProperty("FeatureColumnName");
                                if (prop == null) return true;
                                var val = prop.GetValue(item)?.ToString();
                                return !string.Equals(val, "Tax1", StringComparison.OrdinalIgnoreCase);
                            }).ToList();
                        }

                    }
                    else if (configDict.TryGetValue("Tax 1 Caption", out string captionVal) && !string.IsNullOrWhiteSpace(captionVal))
                    {
                        if (dt.Columns.Contains("Tax1"))
                            dt.Columns["Tax1"].ColumnName = captionVal;

                        if (dt.Columns.Contains("TaxRate1"))
                            dt.Columns["TaxRate1"].ColumnName = captionVal + " Rate";


                        if (isFromReports)
                        {
                            var titleProp = typeof(T).GetProperty("FeatureColumnTitle");
                            var nameProp = typeof(T).GetProperty("FeatureColumnName");

                            foreach (var item in pList ?? Enumerable.Empty<T>())
                            {
                                var val = nameProp?.GetValue(item)?.ToString();
                                if (string.Equals(val, "Tax1", StringComparison.OrdinalIgnoreCase))
                                {
                                    titleProp?.SetValue(item, captionVal);
                                }
                            }
                        }

                    }

                    if (configDict.TryGetValue("Tax 2 Required", out string reqVal2) && bool.TryParse(reqVal2, out bool isRequired2) && !isRequired2)
                    {
                        if (dt.Columns.Contains("Tax2"))
                            dt.Columns.Remove("Tax2");

                        if (dt.Columns.Contains("TaxRate2"))
                            dt.Columns.Remove("TaxRate2");

                        if (isFromReports)
                        {
                            // Remove the item from the list where property FeatureColumnName matches columnName
                            pList = pList?.Where(item =>
                            {
                                var prop = typeof(T).GetProperty("FeatureColumnName");
                                if (prop == null) return true;
                                var val = prop.GetValue(item)?.ToString();
                                return !string.Equals(val, "Tax2", StringComparison.OrdinalIgnoreCase);
                            }).ToList();
                        }


                    }
                    else if (configDict.TryGetValue("Tax 2 Caption", out string captionVal2) && !string.IsNullOrWhiteSpace(captionVal2))
                    {
                        if (dt.Columns.Contains("Tax2"))
                            dt.Columns["Tax2"].ColumnName = captionVal2;

                        if (dt.Columns.Contains("TaxRate2"))
                            dt.Columns["TaxRate2"].ColumnName = captionVal2 + " Rate";

                        if (isFromReports)
                        {
                            var titleProp = typeof(T).GetProperty("FeatureColumnTitle");
                            var nameProp = typeof(T).GetProperty("FeatureColumnName");

                            foreach (var item in pList ?? Enumerable.Empty<T>())
                            {
                                var val = nameProp?.GetValue(item)?.ToString();
                                if (string.Equals(val, "Tax2", StringComparison.OrdinalIgnoreCase))
                                {
                                    titleProp?.SetValue(item, captionVal2);
                                }
                            }
                        }
                    }

                    if (configDict.TryGetValue("Tax 3 Required", out string reqVal3) && bool.TryParse(reqVal3, out bool isRequired3) && !isRequired3)
                    {
                        if (dt.Columns.Contains("Tax3"))
                            dt.Columns.Remove("Tax3");

                        if (dt.Columns.Contains("TaxRate3"))
                            dt.Columns.Remove("TaxRate3");

                        if (isFromReports)
                        {
                            // Remove the item from the list where property FeatureColumnName matches columnName
                            pList = pList?.Where(item =>
                            {
                                var prop = typeof(T).GetProperty("FeatureColumnName");
                                if (prop == null) return true;
                                var val = prop.GetValue(item)?.ToString();
                                return !string.Equals(val, "Tax3", StringComparison.OrdinalIgnoreCase);
                            }).ToList();
                        }

                    }
                    else if (configDict.TryGetValue("Tax 3 Caption", out string captionVal3) && !string.IsNullOrWhiteSpace(captionVal3))
                    {
                        if (dt.Columns.Contains("Tax3"))
                            dt.Columns["Tax3"].ColumnName = captionVal3;

                        if (dt.Columns.Contains("TaxRate3"))
                            dt.Columns["TaxRate3"].ColumnName = captionVal3 + " Rate";

                        if (isFromReports)
                        {
                            var titleProp = typeof(T).GetProperty("FeatureColumnTitle");
                            var nameProp = typeof(T).GetProperty("FeatureColumnName");

                            foreach (var item in pList ?? Enumerable.Empty<T>())
                            {
                                var val = nameProp?.GetValue(item)?.ToString();
                                if (string.Equals(val, "Tax3", StringComparison.OrdinalIgnoreCase))
                                {
                                    titleProp?.SetValue(item, captionVal3);
                                }
                            }
                        }
                    }

                    if (configDict.TryGetValue("Tax 4 Required", out string reqVal4) && bool.TryParse(reqVal4, out bool isRequired4) && !isRequired4)
                    {
                        if (dt.Columns.Contains("Tax4"))
                            dt.Columns.Remove("Tax4");

                        if (dt.Columns.Contains("TaxRate4"))
                            dt.Columns.Remove("TaxRate4");

                        if (isFromReports)
                        {
                            // Remove the item from the list where property FeatureColumnName matches columnName
                            pList = pList?.Where(item =>
                            {
                                var prop = typeof(T).GetProperty("FeatureColumnName");
                                if (prop == null) return true;
                                var val = prop.GetValue(item)?.ToString();
                                return !string.Equals(val, "Tax4", StringComparison.OrdinalIgnoreCase);
                            }).ToList();
                        }


                    }
                    else if (configDict.TryGetValue("Tax 4 Caption", out string captionVal4) && !string.IsNullOrWhiteSpace(captionVal4))
                    {
                        if (dt.Columns.Contains("Tax4"))
                            dt.Columns["Tax4"].ColumnName = captionVal4;

                        if (dt.Columns.Contains("TaxRate4"))
                            dt.Columns["TaxRate4"].ColumnName = captionVal4 + " Rate";

                        if (isFromReports)
                        {
                            var titleProp = typeof(T).GetProperty("FeatureColumnTitle");
                            var nameProp = typeof(T).GetProperty("FeatureColumnName");

                            foreach (var item in pList ?? Enumerable.Empty<T>())
                            {
                                var val = nameProp?.GetValue(item)?.ToString();
                                if (string.Equals(val, "Tax4", StringComparison.OrdinalIgnoreCase))
                                {
                                    titleProp?.SetValue(item, captionVal4);
                                }
                            }
                        }
                    }

                    if (configDict.TryGetValue("Tax 5 Required", out string reqVal5) && bool.TryParse(reqVal5, out bool isRequired5) && !isRequired5)
                    {
                        if (dt.Columns.Contains("Tax5"))
                            dt.Columns.Remove("Tax5");

                        if (dt.Columns.Contains("TaxRate5"))
                            dt.Columns.Remove("TaxRate5");

                        if (isFromReports)
                        {
                            // Remove the item from the list where property FeatureColumnName matches columnName
                            pList = pList?.Where(item =>
                            {
                                var prop = typeof(T).GetProperty("FeatureColumnName");
                                if (prop == null) return true;
                                var val = prop.GetValue(item)?.ToString();
                                return !string.Equals(val, "Tax5", StringComparison.OrdinalIgnoreCase);
                            }).ToList();
                        }


                    }
                    else if (configDict.TryGetValue("Tax 5 Caption", out string captionVal5) && !string.IsNullOrWhiteSpace(captionVal5))
                    {
                        if (dt.Columns.Contains("Tax5"))
                            dt.Columns["Tax5"].ColumnName = captionVal5;

                        if (dt.Columns.Contains("TaxRate5"))
                            dt.Columns["TaxRate5"].ColumnName = captionVal5 + " Rate";

                        if (isFromReports)
                        {
                            var titleProp = typeof(T).GetProperty("FeatureColumnTitle");
                            var nameProp = typeof(T).GetProperty("FeatureColumnName");

                            foreach (var item in pList ?? Enumerable.Empty<T>())
                            {
                                var val = nameProp?.GetValue(item)?.ToString();
                                if (string.Equals(val, "Tax5", StringComparison.OrdinalIgnoreCase))
                                {
                                    titleProp?.SetValue(item, captionVal5);
                                }
                            }
                        }
                    }
                }
                else if (pFromForm.Equals("Receivable") || pFromForm.Equals("Payable"))
                {
                    //Rec / Pay Tax
                    if (configDict.TryGetValue("Rec / Pay Tax 1 Required", out string reqVal) && bool.TryParse(reqVal, out bool isRequired) && !isRequired)
                    {
                        if (dt.Columns.Contains("Tax1"))
                        {
                            dt.Columns.Remove("Tax1");
                            // dt.Columns.Remove("TaxRate1");
                        }

                        if (isFromReports)
                        {
                            // Remove the item from the list where property FeatureColumnName matches columnName
                            pList = pList?.Where(item =>
                            {
                                var prop = typeof(T).GetProperty("FeatureColumnName");
                                if (prop == null) return true;
                                var val = prop.GetValue(item)?.ToString();
                                return !string.Equals(val, "Tax1", StringComparison.OrdinalIgnoreCase);
                            }).ToList();
                        }


                    }
                    else if (configDict.TryGetValue("Rec / Pay Tax 1 Caption", out string captionVal) && !string.IsNullOrWhiteSpace(captionVal))
                    {
                        if (dt.Columns.Contains("Tax1"))
                        {
                            dt.Columns["Tax1"].ColumnName = captionVal;
                            //dt.Columns["TaxRate1"].ColumnName = captionVal + "Rate1";
                        }

                        if (isFromReports)
                        {
                            var titleProp = typeof(T).GetProperty("FeatureColumnTitle");
                            var nameProp = typeof(T).GetProperty("FeatureColumnName");

                            foreach (var item in pList ?? Enumerable.Empty<T>())
                            {
                                var val = nameProp?.GetValue(item)?.ToString();
                                if (string.Equals(val, "Tax1", StringComparison.OrdinalIgnoreCase))
                                {
                                    titleProp?.SetValue(item, captionVal);
                                }
                            }
                        }
                    }

                    if (configDict.TryGetValue("Rec / Pay Tax 2 Required", out string reqVal2) && bool.TryParse(reqVal2, out bool isRequired2) && !isRequired2)
                    {
                        if (dt.Columns.Contains("Tax2"))
                            dt.Columns.Remove("Tax2");

                        if (isFromReports)
                        {
                            // Remove the item from the list where property FeatureColumnName matches columnName
                            pList = pList?.Where(item =>
                            {
                                var prop = typeof(T).GetProperty("FeatureColumnName");
                                if (prop == null) return true;
                                var val = prop.GetValue(item)?.ToString();
                                return !string.Equals(val, "Tax2", StringComparison.OrdinalIgnoreCase);
                            }).ToList();
                        }


                    }
                    else if (configDict.TryGetValue("Rec / Pay Tax 2 Caption", out string captionVal2) && !string.IsNullOrWhiteSpace(captionVal2))
                    {
                        if (dt.Columns.Contains("Tax2"))
                            dt.Columns["Tax2"].ColumnName = captionVal2;

                        if (isFromReports)
                        {
                            var titleProp = typeof(T).GetProperty("FeatureColumnTitle");
                            var nameProp = typeof(T).GetProperty("FeatureColumnName");

                            foreach (var item in pList ?? Enumerable.Empty<T>())
                            {
                                var val = nameProp?.GetValue(item)?.ToString();
                                if (string.Equals(val, "Tax2", StringComparison.OrdinalIgnoreCase))
                                {
                                    titleProp?.SetValue(item, captionVal2);
                                }
                            }
                        }
                    }

                    if (configDict.TryGetValue("Rec / Pay Tax 3 Required", out string reqVal3) && bool.TryParse(reqVal3, out bool isRequired3) && !isRequired3)
                    {
                        if (dt.Columns.Contains("Tax3"))
                            dt.Columns.Remove("Tax3");

                        if (isFromReports)
                        {
                            // Remove the item from the list where property FeatureColumnName matches columnName
                            pList = pList?.Where(item =>
                            {
                                var prop = typeof(T).GetProperty("FeatureColumnName");
                                if (prop == null) return true;
                                var val = prop.GetValue(item)?.ToString();
                                return !string.Equals(val, "Tax3", StringComparison.OrdinalIgnoreCase);
                            }).ToList();
                        }


                    }
                    else if (configDict.TryGetValue("Rec / Pay Tax 3 Caption", out string captionVal3) && !string.IsNullOrWhiteSpace(captionVal3))
                    {
                        if (dt.Columns.Contains("Tax3"))
                            dt.Columns["Tax3"].ColumnName = captionVal3;

                        if (isFromReports)
                        {
                            var titleProp = typeof(T).GetProperty("FeatureColumnTitle");
                            var nameProp = typeof(T).GetProperty("FeatureColumnName");

                            foreach (var item in pList ?? Enumerable.Empty<T>())
                            {
                                var val = nameProp?.GetValue(item)?.ToString();
                                if (string.Equals(val, "Tax3", StringComparison.OrdinalIgnoreCase))
                                {
                                    titleProp?.SetValue(item, captionVal3);
                                }
                            }
                        }
                    }

                    if (configDict.TryGetValue("Rec / Pay Tax 4 Required", out string reqVal4) && bool.TryParse(reqVal4, out bool isRequired4) && !isRequired4)
                    {
                        if (dt.Columns.Contains("Tax4"))
                            dt.Columns.Remove("Tax4");

                        if (isFromReports)
                        {
                            // Remove the item from the list where property FeatureColumnName matches columnName
                            pList = pList?.Where(item =>
                            {
                                var prop = typeof(T).GetProperty("FeatureColumnName");
                                if (prop == null) return true;
                                var val = prop.GetValue(item)?.ToString();
                                return !string.Equals(val, "Tax4", StringComparison.OrdinalIgnoreCase);
                            }).ToList();
                        }


                    }
                    else if (configDict.TryGetValue("Rec / Pay Tax 4 Caption", out string captionVal4) && !string.IsNullOrWhiteSpace(captionVal4))
                    {
                        if (dt.Columns.Contains("Tax4"))
                            dt.Columns["Tax4"].ColumnName = captionVal4;

                        if (isFromReports)
                        {
                            var titleProp = typeof(T).GetProperty("FeatureColumnTitle");
                            var nameProp = typeof(T).GetProperty("FeatureColumnName");

                            foreach (var item in pList ?? Enumerable.Empty<T>())
                            {
                                var val = nameProp?.GetValue(item)?.ToString();
                                if (string.Equals(val, "Tax4", StringComparison.OrdinalIgnoreCase))
                                {
                                    titleProp?.SetValue(item, captionVal4);
                                }
                            }
                        }
                    }

                    if (configDict.TryGetValue("Rec / Pay Tax 5 Required", out string reqVal5) && bool.TryParse(reqVal5, out bool isRequired5) && !isRequired5)
                    {
                        if (dt.Columns.Contains("Tax5"))
                            dt.Columns.Remove("Tax5");

                        if (isFromReports)
                        {
                            // Remove the item from the list where property FeatureColumnName matches columnName
                            pList = pList?.Where(item =>
                            {
                                var prop = typeof(T).GetProperty("FeatureColumnName");
                                if (prop == null) return true;
                                var val = prop.GetValue(item)?.ToString();
                                return !string.Equals(val, "Tax5", StringComparison.OrdinalIgnoreCase);
                            }).ToList();
                        }


                    }
                    else if (configDict.TryGetValue("Rec / Pay Tax 5 Caption", out string captionVal5) && !string.IsNullOrWhiteSpace(captionVal5))
                    {
                        if (dt.Columns.Contains("Tax5"))
                            dt.Columns["Tax5"].ColumnName = captionVal5;

                        if (isFromReports)
                        {
                            var titleProp = typeof(T).GetProperty("FeatureColumnTitle");
                            var nameProp = typeof(T).GetProperty("FeatureColumnName");

                            foreach (var item in pList ?? Enumerable.Empty<T>())
                            {
                                var val = nameProp?.GetValue(item)?.ToString();
                                if (string.Equals(val, "Tax5", StringComparison.OrdinalIgnoreCase))
                                {
                                    titleProp?.SetValue(item, captionVal5);
                                }
                            }
                        }
                    }
                }

                //Discount
                if (configDict.TryGetValue("Discount 1 Required", out string reqValDiscount) && bool.TryParse(reqValDiscount, out bool isRequiredDiscount) && !isRequiredDiscount)
                {
                    if (dt.Columns.Contains("Discount1"))
                        dt.Columns.Remove("Discount1");

                    if (dt.Columns.Contains("DiscountRate1"))
                        dt.Columns.Remove("DiscountRate1");

                    if (isFromReports)
                    {
                        // Remove the item from the list where property FeatureColumnName matches columnName
                        pList = pList?.Where(item =>
                        {
                            var prop = typeof(T).GetProperty("FeatureColumnName");
                            if (prop == null) return true;
                            var val = prop.GetValue(item)?.ToString();
                            return !string.Equals(val, "Discount1", StringComparison.OrdinalIgnoreCase);
                        }).ToList();
                    }


                }
                else if (configDict.TryGetValue("Discount 1 Caption", out string captionValDiscount) && !string.IsNullOrWhiteSpace(captionValDiscount))
                {
                    if (dt.Columns.Contains("Discount1"))
                        dt.Columns["Discount1"].ColumnName = captionValDiscount;

                    if (dt.Columns.Contains("DiscountRate1"))
                        dt.Columns["DiscountRate1"].ColumnName = captionValDiscount + " Rate";

                    if (isFromReports)
                    {
                        var titleProp = typeof(T).GetProperty("FeatureColumnTitle");
                        var nameProp = typeof(T).GetProperty("FeatureColumnName");

                        foreach (var item in pList ?? Enumerable.Empty<T>())
                        {
                            var val = nameProp?.GetValue(item)?.ToString();
                            if (string.Equals(val, "Discount1", StringComparison.OrdinalIgnoreCase))
                            {
                                titleProp?.SetValue(item, captionValDiscount);
                            }
                        }
                    }
                }

                if (configDict.TryGetValue("Discount 2 Required", out string reqValDiscount2) && bool.TryParse(reqValDiscount2, out bool isRequiredDiscount2) && !isRequiredDiscount2)
                {
                    if (dt.Columns.Contains("Discount2"))
                        dt.Columns.Remove("Discount2");

                    if (dt.Columns.Contains("DiscountRate2"))
                        dt.Columns.Remove("DiscountRate2");

                    if (isFromReports)
                    {
                        // Remove the item from the list where property FeatureColumnName matches columnName
                        pList = pList?.Where(item =>
                        {
                            var prop = typeof(T).GetProperty("FeatureColumnName");
                            if (prop == null) return true;
                            var val = prop.GetValue(item)?.ToString();
                            return !string.Equals(val, "Discount2", StringComparison.OrdinalIgnoreCase);
                        }).ToList();
                    }


                }
                else if (configDict.TryGetValue("Discount 2 Caption", out string captionValDiscount2) && !string.IsNullOrWhiteSpace(captionValDiscount2))
                {
                    if (dt.Columns.Contains("Discount2"))
                        dt.Columns["Discount2"].ColumnName = captionValDiscount2;

                    if (dt.Columns.Contains("DiscountRate2"))
                        dt.Columns["DiscountRate2"].ColumnName = captionValDiscount2;

                    if (isFromReports)
                    {
                        var titleProp = typeof(T).GetProperty("FeatureColumnTitle");
                        var nameProp = typeof(T).GetProperty("FeatureColumnName");

                        foreach (var item in pList ?? Enumerable.Empty<T>())
                        {
                            var val = nameProp?.GetValue(item)?.ToString();
                            if (string.Equals(val, "Discount2", StringComparison.OrdinalIgnoreCase))
                            {
                                titleProp?.SetValue(item, captionValDiscount2);
                            }
                        }
                    }
                }

                if (configDict.TryGetValue("Discount 3 Required", out string reqValDiscount3) && bool.TryParse(reqValDiscount3, out bool isRequiredDiscount3) && !isRequiredDiscount3)
                {
                    if (dt.Columns.Contains("Discount3"))
                        dt.Columns.Remove("Discount3");

                    if (dt.Columns.Contains("DiscountRate3"))
                        dt.Columns.Remove("DiscountRate3");

                    if (isFromReports)
                    {
                        // Remove the item from the list where property FeatureColumnName matches columnName
                        pList = pList?.Where(item =>
                        {
                            var prop = typeof(T).GetProperty("FeatureColumnName");
                            if (prop == null) return true;
                            var val = prop.GetValue(item)?.ToString();
                            return !string.Equals(val, "Discount3", StringComparison.OrdinalIgnoreCase);
                        }).ToList();
                    }


                }
                else if (configDict.TryGetValue("Discount 3 Caption", out string captionValDiscount3) && !string.IsNullOrWhiteSpace(captionValDiscount3))
                {
                    if (dt.Columns.Contains("Discount3"))
                        dt.Columns["Discount3"].ColumnName = captionValDiscount3;

                    if (dt.Columns.Contains("DiscountRate3"))
                        dt.Columns["DiscountRate3"].ColumnName = captionValDiscount3 + " Rate";

                    if (isFromReports)
                    {
                        var titleProp = typeof(T).GetProperty("FeatureColumnTitle");
                        var nameProp = typeof(T).GetProperty("FeatureColumnName");

                        foreach (var item in pList ?? Enumerable.Empty<T>())
                        {
                            var val = nameProp?.GetValue(item)?.ToString();
                            if (string.Equals(val, "Discount3", StringComparison.OrdinalIgnoreCase))
                            {
                                titleProp?.SetValue(item, captionValDiscount3);
                            }
                        }
                    }
                }

                if (configDict.TryGetValue("Discount 4 Required", out string reqValDiscount4) && bool.TryParse(reqValDiscount4, out bool isRequiredDiscount4) && !isRequiredDiscount4)
                {
                    if (dt.Columns.Contains("Discount4"))
                        dt.Columns.Remove("Discount4");

                    if (dt.Columns.Contains("DiscountRate4"))
                        dt.Columns.Remove("DiscountRate4");

                    if (isFromReports)
                    {
                        // Remove the item from the list where property FeatureColumnName matches columnName
                        pList = pList?.Where(item =>
                        {
                            var prop = typeof(T).GetProperty("FeatureColumnName");
                            if (prop == null) return true;
                            var val = prop.GetValue(item)?.ToString();
                            return !string.Equals(val, "Discount4", StringComparison.OrdinalIgnoreCase);
                        }).ToList();
                    }


                }
                else if (configDict.TryGetValue("Discount 4 Caption", out string captionValDiscount4) && !string.IsNullOrWhiteSpace(captionValDiscount4))
                {
                    if (dt.Columns.Contains("Discount4"))
                        dt.Columns["Discount4"].ColumnName = captionValDiscount4;

                    if (dt.Columns.Contains("DiscountRate4"))
                        dt.Columns["DiscountRate4"].ColumnName = captionValDiscount4 + " Rate";

                    if (isFromReports)
                    {
                        var titleProp = typeof(T).GetProperty("FeatureColumnTitle");
                        var nameProp = typeof(T).GetProperty("FeatureColumnName");

                        foreach (var item in pList ?? Enumerable.Empty<T>())
                        {
                            var val = nameProp?.GetValue(item)?.ToString();
                            if (string.Equals(val, "Discount4", StringComparison.OrdinalIgnoreCase))
                            {
                                titleProp?.SetValue(item, captionValDiscount4);
                            }
                        }
                    }
                }

                if (configDict.TryGetValue("Discount 5 Required", out string reqValDiscount5) && bool.TryParse(reqValDiscount5, out bool isRequiredDiscount5) && !isRequiredDiscount5)
                {
                    if (dt.Columns.Contains("Discount5"))
                        dt.Columns.Remove("Discount5");

                    if (dt.Columns.Contains("DiscountRate5"))
                        dt.Columns.Remove("DiscountRate5");

                    if (isFromReports)
                    {
                        // Remove the item from the list where property FeatureColumnName matches columnName
                        pList = pList?.Where(item =>
                        {
                            var prop = typeof(T).GetProperty("FeatureColumnName");
                            if (prop == null) return true;
                            var val = prop.GetValue(item)?.ToString();
                            return !string.Equals(val, "Discount5", StringComparison.OrdinalIgnoreCase);
                        }).ToList();
                    }


                }
                else if (configDict.TryGetValue("Discount 5 Caption", out string captionValDiscount5) && !string.IsNullOrWhiteSpace(captionValDiscount5))
                {
                    if (dt.Columns.Contains("Discount5"))
                        dt.Columns["Discount5"].ColumnName = captionValDiscount5;

                    if (dt.Columns.Contains("DiscountRate5"))
                        dt.Columns["DiscountRate5"].ColumnName = captionValDiscount5;

                    if (isFromReports)
                    {
                        var titleProp = typeof(T).GetProperty("FeatureColumnTitle");
                        var nameProp = typeof(T).GetProperty("FeatureColumnName");

                        foreach (var item in pList ?? Enumerable.Empty<T>())
                        {
                            var val = nameProp?.GetValue(item)?.ToString();
                            if (string.Equals(val, "Discount5", StringComparison.OrdinalIgnoreCase))
                            {
                                titleProp?.SetValue(item, captionValDiscount5);
                            }
                        }
                    }
                }

                //Charges
                if (configDict.TryGetValue("Charges 1 Required", out string reqValCharges) && bool.TryParse(reqValCharges, out bool isRequiredCharges) && !isRequiredCharges)
                {
                    if (dt.Columns.Contains("Charges1"))
                        dt.Columns.Remove("Charges1");

                    if (dt.Columns.Contains("ChargesRate1"))
                        dt.Columns.Remove("ChargesRate1");

                    if (isFromReports)
                    {
                        // Remove the item from the list where property FeatureColumnName matches columnName
                        pList = pList?.Where(item =>
                        {
                            var prop = typeof(T).GetProperty("FeatureColumnName");
                            if (prop == null) return true;
                            var val = prop.GetValue(item)?.ToString();
                            return !string.Equals(val, "Charges1", StringComparison.OrdinalIgnoreCase);
                        }).ToList();
                    }


                }
                else if (configDict.TryGetValue("Charges 1 Caption", out string captionValCharges) && !string.IsNullOrWhiteSpace(captionValCharges))
                {
                    if (dt.Columns.Contains("Charges1"))
                        dt.Columns["Charges1"].ColumnName = captionValCharges;

                    if (dt.Columns.Contains("ChargesRate1"))
                        dt.Columns["ChargesRate1"].ColumnName = captionValCharges + " Rate";

                    if (isFromReports)
                    {
                        var titleProp = typeof(T).GetProperty("FeatureColumnTitle");
                        var nameProp = typeof(T).GetProperty("FeatureColumnName");

                        foreach (var item in pList ?? Enumerable.Empty<T>())
                        {
                            var val = nameProp?.GetValue(item)?.ToString();
                            if (string.Equals(val, "Charges1", StringComparison.OrdinalIgnoreCase))
                            {
                                titleProp?.SetValue(item, captionValCharges);
                            }
                        }
                    }
                }

                if (configDict.TryGetValue("Charges 2 Required", out string reqValCharges2) && bool.TryParse(reqValCharges2, out bool isRequiredCharges2) && !isRequiredCharges2)
                {
                    if (dt.Columns.Contains("Charges2"))
                        dt.Columns.Remove("Charges2");

                    if (dt.Columns.Contains("ChargesRate2"))
                        dt.Columns.Remove("ChargesRate2");

                    if (isFromReports)
                    {
                        // Remove the item from the list where property FeatureColumnName matches columnName
                        pList = pList?.Where(item =>
                        {
                            var prop = typeof(T).GetProperty("FeatureColumnName");
                            if (prop == null) return true;
                            var val = prop.GetValue(item)?.ToString();
                            return !string.Equals(val, "Charges2", StringComparison.OrdinalIgnoreCase);
                        }).ToList();
                    }


                }
                else if (configDict.TryGetValue("Charges 2 Caption", out string captionValCharges2) && !string.IsNullOrWhiteSpace(captionValCharges2))
                {
                    if (dt.Columns.Contains("Charges2"))
                        dt.Columns["Charges2"].ColumnName = captionValCharges2;

                    if (dt.Columns.Contains("ChargesRate2"))
                        dt.Columns["ChargesRate2"].ColumnName = captionValCharges2 + " Rate";

                    if (isFromReports)
                    {
                        var titleProp = typeof(T).GetProperty("FeatureColumnTitle");
                        var nameProp = typeof(T).GetProperty("FeatureColumnName");

                        foreach (var item in pList ?? Enumerable.Empty<T>())
                        {
                            var val = nameProp?.GetValue(item)?.ToString();
                            if (string.Equals(val, "Charges2", StringComparison.OrdinalIgnoreCase))
                            {
                                titleProp?.SetValue(item, captionValCharges2);
                            }
                        }
                    }
                }

                if (configDict.TryGetValue("Charges 3 Required", out string reqValCharges3) && bool.TryParse(reqValCharges3, out bool isRequiredCharges3) && !isRequiredCharges3)
                {
                    if (dt.Columns.Contains("Charges3"))
                        dt.Columns.Remove("Charges3");

                    if (dt.Columns.Contains("ChargesRate3"))
                        dt.Columns.Remove("ChargesRate3");

                    if (isFromReports)
                    {
                        // Remove the item from the list where property FeatureColumnName matches columnName
                        pList = pList?.Where(item =>
                        {
                            var prop = typeof(T).GetProperty("FeatureColumnName");
                            if (prop == null) return true;
                            var val = prop.GetValue(item)?.ToString();
                            return !string.Equals(val, "Charges3", StringComparison.OrdinalIgnoreCase);
                        }).ToList();
                    }


                }
                else if (configDict.TryGetValue("Charges 3 Caption", out string captionValCharges3) && !string.IsNullOrWhiteSpace(captionValCharges3))
                {
                    if (dt.Columns.Contains("Charges3"))
                        dt.Columns["Charges3"].ColumnName = captionValCharges3;

                    if (dt.Columns.Contains("ChargesRate3"))
                        dt.Columns["ChargesRate3"].ColumnName = captionValCharges3 + " Rate";

                    if (isFromReports)
                    {
                        var titleProp = typeof(T).GetProperty("FeatureColumnTitle");
                        var nameProp = typeof(T).GetProperty("FeatureColumnName");

                        foreach (var item in pList ?? Enumerable.Empty<T>())
                        {
                            var val = nameProp?.GetValue(item)?.ToString();
                            if (string.Equals(val, "Charges3", StringComparison.OrdinalIgnoreCase))
                            {
                                titleProp?.SetValue(item, captionValCharges3);
                            }
                        }
                    }
                }

                if (configDict.TryGetValue("Charges 4 Required", out string reqValCharges4) && bool.TryParse(reqValCharges4, out bool isRequiredCharges4) && !isRequiredCharges4)
                {
                    if (dt.Columns.Contains("Charges4"))
                        dt.Columns.Remove("Charges4");

                    if (dt.Columns.Contains("ChargesRate4"))
                        dt.Columns.Remove("ChargesRate4");

                    if (isFromReports)
                    {
                        // Remove the item from the list where property FeatureColumnName matches columnName
                        pList = pList?.Where(item =>
                        {
                            var prop = typeof(T).GetProperty("FeatureColumnName");
                            if (prop == null) return true;
                            var val = prop.GetValue(item)?.ToString();
                            return !string.Equals(val, "Charges4", StringComparison.OrdinalIgnoreCase);
                        }).ToList();
                    }


                }
                else if (configDict.TryGetValue("Charges 4 Caption", out string captionValCharges4) && !string.IsNullOrWhiteSpace(captionValCharges4))
                {
                    if (dt.Columns.Contains("Charges4"))
                        dt.Columns["Charges4"].ColumnName = captionValCharges4;

                    if (dt.Columns.Contains("ChargesRate4"))
                        dt.Columns["ChargesRate4"].ColumnName = captionValCharges4 + " Rate";

                    if (isFromReports)
                    {
                        var titleProp = typeof(T).GetProperty("FeatureColumnTitle");
                        var nameProp = typeof(T).GetProperty("FeatureColumnName");

                        foreach (var item in pList ?? Enumerable.Empty<T>())
                        {
                            var val = nameProp?.GetValue(item)?.ToString();
                            if (string.Equals(val, "Charges4", StringComparison.OrdinalIgnoreCase))
                            {
                                titleProp?.SetValue(item, captionValCharges4);
                            }
                        }
                    }
                }

                if (configDict.TryGetValue("Charges 5 Required", out string reqValCharges5) && bool.TryParse(reqValCharges5, out bool isRequiredCharges5) && !isRequiredCharges5)
                {
                    if (dt.Columns.Contains("Charges5"))
                        dt.Columns.Remove("Charges5");

                    if (dt.Columns.Contains("ChargesRate5"))
                        dt.Columns.Remove("ChargesRate5");

                    if (isFromReports)
                    {
                        // Remove the item from the list where property FeatureColumnName matches columnName
                        pList = pList?.Where(item =>
                        {
                            var prop = typeof(T).GetProperty("FeatureColumnName");
                            if (prop == null) return true;
                            var val = prop.GetValue(item)?.ToString();
                            return !string.Equals(val, "Charges5", StringComparison.OrdinalIgnoreCase);
                        }).ToList();
                    }


                }
                else if (configDict.TryGetValue("Charges 5 Caption", out string captionValCharges5) && !string.IsNullOrWhiteSpace(captionValCharges5))
                {
                    if (dt.Columns.Contains("Charges5"))
                        dt.Columns["Charges5"].ColumnName = captionValCharges5;

                    if (dt.Columns.Contains("ChargesRate5"))
                        dt.Columns["ChargesRate5"].ColumnName = captionValCharges5 + " Rate";

                    if (isFromReports)
                    {
                        var titleProp = typeof(T).GetProperty("FeatureColumnTitle");
                        var nameProp = typeof(T).GetProperty("FeatureColumnName");

                        foreach (var item in pList ?? Enumerable.Empty<T>())
                        {
                            var val = nameProp?.GetValue(item)?.ToString();
                            if (string.Equals(val, "Charges5", StringComparison.OrdinalIgnoreCase))
                            {
                                titleProp?.SetValue(item, captionValCharges5);
                            }
                        }
                    }
                }

                //Other Deduction
                if (configDict.TryGetValue("Other Deduction 1 Required", out string reqValOtherDeduction) && bool.TryParse(reqValOtherDeduction, out bool isRequiredOtherDeduction) && !isRequiredOtherDeduction)
                {
                    if (dt.Columns.Contains("OtherDeduction1"))
                        dt.Columns.Remove("OtherDeduction1");


                    if (isFromReports)
                    {
                        // Remove the item from the list where property FeatureColumnName matches columnName
                        pList = pList?.Where(item =>
                        {
                            var prop = typeof(T).GetProperty("FeatureColumnName");
                            if (prop == null) return true;
                            var val = prop.GetValue(item)?.ToString();
                            return !string.Equals(val, "OtherDeduction1", StringComparison.OrdinalIgnoreCase);
                        }).ToList();
                    }


                }
                else if (configDict.TryGetValue("Other Deduction 1 Caption", out string captionValOtherDeduction) && !string.IsNullOrWhiteSpace(captionValOtherDeduction))
                {
                    if (dt.Columns.Contains("OtherDeduction1"))
                        dt.Columns["OtherDeduction1"].ColumnName = captionValOtherDeduction;

                    if (isFromReports)
                    {
                        var titleProp = typeof(T).GetProperty("FeatureColumnTitle");
                        var nameProp = typeof(T).GetProperty("FeatureColumnName");

                        foreach (var item in pList ?? Enumerable.Empty<T>())
                        {
                            var val = nameProp?.GetValue(item)?.ToString();
                            if (string.Equals(val, "OtherDeduction1", StringComparison.OrdinalIgnoreCase))
                            {
                                titleProp?.SetValue(item, captionValOtherDeduction);
                            }
                        }
                    }
                }

                if (configDict.TryGetValue("Other Deduction 2 Required", out string reqValOtherDeduction2) && bool.TryParse(reqValOtherDeduction2, out bool isRequiredOtherDeduction2) && !isRequiredOtherDeduction2)
                {
                    if (dt.Columns.Contains("OtherDeduction2"))
                        dt.Columns.Remove("OtherDeduction2");

                    if (isFromReports)
                    {
                        // Remove the item from the list where property FeatureColumnName matches columnName
                        pList = pList?.Where(item =>
                        {
                            var prop = typeof(T).GetProperty("FeatureColumnName");
                            if (prop == null) return true;
                            var val = prop.GetValue(item)?.ToString();
                            return !string.Equals(val, "OtherDeduction2", StringComparison.OrdinalIgnoreCase);
                        }).ToList();
                    }


                }
                else if (configDict.TryGetValue("Other Deduction 2 Caption", out string captionValOtherDeduction2) && !string.IsNullOrWhiteSpace(captionValOtherDeduction2))
                {
                    if (dt.Columns.Contains("OtherDeduction2"))
                        dt.Columns["OtherDeduction2"].ColumnName = captionValOtherDeduction2;

                    if (isFromReports)
                    {
                        var titleProp = typeof(T).GetProperty("FeatureColumnTitle");
                        var nameProp = typeof(T).GetProperty("FeatureColumnName");

                        foreach (var item in pList ?? Enumerable.Empty<T>())
                        {
                            var val = nameProp?.GetValue(item)?.ToString();
                            if (string.Equals(val, "OtherDeduction2", StringComparison.OrdinalIgnoreCase))
                            {
                                titleProp?.SetValue(item, captionValOtherDeduction2);
                            }
                        }
                    }
                }

                if (configDict.TryGetValue("Other Deduction 3 Required", out string reqValOtherDeduction3) && bool.TryParse(reqValOtherDeduction3, out bool isRequiredOtherDeduction3) && !isRequiredOtherDeduction3)
                {
                    if (dt.Columns.Contains("OtherDeduction3"))
                        dt.Columns.Remove("OtherDeduction3");

                    if (isFromReports)
                    {
                        // Remove the item from the list where property FeatureColumnName matches columnName
                        pList = pList?.Where(item =>
                        {
                            var prop = typeof(T).GetProperty("FeatureColumnName");
                            if (prop == null) return true;
                            var val = prop.GetValue(item)?.ToString();
                            return !string.Equals(val, "OtherDeduction3", StringComparison.OrdinalIgnoreCase);
                        }).ToList();
                    }


                }
                else if (configDict.TryGetValue("Other Deduction 3 Caption", out string captionValOtherDeduction3) && !string.IsNullOrWhiteSpace(captionValOtherDeduction3))
                {
                    if (dt.Columns.Contains("OtherDeduction3"))
                        dt.Columns["OtherDeduction3"].ColumnName = captionValOtherDeduction3;

                    if (isFromReports)
                    {
                        var titleProp = typeof(T).GetProperty("FeatureColumnTitle");
                        var nameProp = typeof(T).GetProperty("FeatureColumnName");

                        foreach (var item in pList ?? Enumerable.Empty<T>())
                        {
                            var val = nameProp?.GetValue(item)?.ToString();
                            if (string.Equals(val, "OtherDeduction3", StringComparison.OrdinalIgnoreCase))
                            {
                                titleProp?.SetValue(item, captionValOtherDeduction3);
                            }
                        }
                    }
                }

                if (configDict.TryGetValue("Other Deduction 4 Required", out string reqValOtherDeduction4) && bool.TryParse(reqValOtherDeduction4, out bool isRequiredOtherDeduction4) && !isRequiredOtherDeduction4)
                {
                    if (dt.Columns.Contains("OtherDeduction4"))
                        dt.Columns.Remove("OtherDeduction4");

                    if (isFromReports)
                    {
                        // Remove the item from the list where property FeatureColumnName matches columnName
                        pList = pList?.Where(item =>
                        {
                            var prop = typeof(T).GetProperty("FeatureColumnName");
                            if (prop == null) return true;
                            var val = prop.GetValue(item)?.ToString();
                            return !string.Equals(val, "OtherDeduction4", StringComparison.OrdinalIgnoreCase);
                        }).ToList();
                    }


                }
                else if (configDict.TryGetValue("Other Deduction 4 Caption", out string captionValOtherDeduction4) && !string.IsNullOrWhiteSpace(captionValOtherDeduction4))
                {
                    if (dt.Columns.Contains("OtherDeduction4"))
                        dt.Columns["OtherDeduction4"].ColumnName = captionValOtherDeduction4;

                    if (isFromReports)
                    {
                        var titleProp = typeof(T).GetProperty("FeatureColumnTitle");
                        var nameProp = typeof(T).GetProperty("FeatureColumnName");

                        foreach (var item in pList ?? Enumerable.Empty<T>())
                        {
                            var val = nameProp?.GetValue(item)?.ToString();
                            if (string.Equals(val, "OtherDeduction4", StringComparison.OrdinalIgnoreCase))
                            {
                                titleProp?.SetValue(item, captionValOtherDeduction4);
                            }
                        }
                    }
                }

                if (configDict.TryGetValue("Other Deduction 5 Required", out string reqValOtherDeduction5) && bool.TryParse(reqValOtherDeduction5, out bool isRequiredOtherDeduction5) && !isRequiredOtherDeduction5)
                {
                    if (dt.Columns.Contains("OtherDeduction5"))
                        dt.Columns.Remove("OtherDeduction5");

                    if (isFromReports)
                    {
                        // Remove the item from the list where property FeatureColumnName matches columnName
                        pList = pList?.Where(item =>
                        {
                            var prop = typeof(T).GetProperty("FeatureColumnName");
                            if (prop == null) return true;
                            var val = prop.GetValue(item)?.ToString();
                            return !string.Equals(val, "OtherDeduction5", StringComparison.OrdinalIgnoreCase);
                        }).ToList();
                    }


                }
                else if (configDict.TryGetValue("Other Deduction 5 Caption", out string captionValOtherDeduction5) && !string.IsNullOrWhiteSpace(captionValOtherDeduction5))
                {
                    if (dt.Columns.Contains("OtherDeduction5"))
                        dt.Columns["OtherDeduction5"].ColumnName = captionValOtherDeduction5;

                    if (isFromReports)
                    {
                        var titleProp = typeof(T).GetProperty("FeatureColumnTitle");
                        var nameProp = typeof(T).GetProperty("FeatureColumnName");

                        foreach (var item in pList ?? Enumerable.Empty<T>())
                        {
                            var val = nameProp?.GetValue(item)?.ToString();
                            if (string.Equals(val, "OtherDeduction5", StringComparison.OrdinalIgnoreCase))
                            {
                                titleProp?.SetValue(item, captionValOtherDeduction5);
                            }
                        }
                    }
                }

                //Project
                if (configDict.TryGetValue("Project Required", out string reqValProject) && bool.TryParse(reqValProject, out bool isRequiredProject) && !isRequiredProject)
                {
                    if (dt.Columns.Contains("ProjectName"))
                        dt.Columns.Remove("ProjectName");

                    if (isFromReports)
                    {
                        // Remove the item from the list where property FeatureColumnName matches columnName
                        pList = pList?.Where(item =>
                        {
                            var prop = typeof(T).GetProperty("FeatureColumnName");
                            if (prop == null) return true;
                            var val = prop.GetValue(item)?.ToString();
                            return !string.Equals(val, "ProjectName", StringComparison.OrdinalIgnoreCase);
                        }).ToList();
                    }


                }

                //CostCenter
                if (configDict.TryGetValue("Cost Center Required", out string reqValCostCenter) && bool.TryParse(reqValCostCenter, out bool isRequiredCostCenter) && !isRequiredCostCenter)
                {
                    if (dt.Columns.Contains("CostCenterName"))
                        dt.Columns.Remove("CostCenterName");

                    if (isFromReports)
                    {
                        // Remove the item from the list where property FeatureColumnName matches columnName
                        pList = pList?.Where(item =>
                        {
                            var prop = typeof(T).GetProperty("FeatureColumnName");
                            if (prop == null) return true;
                            var val = prop.GetValue(item)?.ToString();
                            return !string.Equals(val, "CostCenterName", StringComparison.OrdinalIgnoreCase);
                        }).ToList();
                    }


                }

                //return isFromReports ? pList ?? new List<T>() : clsGeneralFunction.DataTableToList<T>(dt);
                return isFromReports ? pList ?? null : GetDataTableAsObject(dt);
            }
            catch (Exception ex)
            {
                // Optionally log: LogError(ex);
                //return new List<T>();
                return null;
            }
        }

        private static string GetPrefix(string configName, string form)
        {
            if (string.IsNullOrEmpty(configName)) return null;

            string prefix = configName;

            if (form is "Receivable" or "Payable" && configName.StartsWith("Rec / Pay Tax"))
                prefix = "Rec / Pay Tax";
            else if (configName.StartsWith("Tax"))
                prefix = "Tax";
            else if (configName.StartsWith("Discount"))
                prefix = "Discount";
            else if (configName.StartsWith("Charges"))
                prefix = "Charges";
            else if (configName.StartsWith("Other Deduction"))
                prefix = "Other Deduction";
            else if (configName.StartsWith("Project"))
                prefix = "Project";
            else if (configName.StartsWith("Cost Center"))
                prefix = "Cost Center";

            return prefix?.Trim();
        }

        private static string NormalizeColumnName(string prefix, int index)
        {
            return prefix.Replace("Rec / Pay ", "").Replace(" ", "") + index;
        }

        public static object GetDataTableAsObject(DataTable dt)
        {
            if (dt == null || dt.Rows.Count == 0)
                return null;

            var result = new List<Dictionary<string, object>>();

            foreach (DataRow row in dt.Rows)
            {
                var rowDict = new Dictionary<string, object>();
                foreach (DataColumn col in dt.Columns)
                {
                    rowDict[col.ColumnName] = row[col];
                }
                result.Add(rowDict);
            }

            return result; // returned as object
        }

        public static void ConvertDataTableToHashtable(DataTable dtReport, string strTempTableName, SqlConnection cn)
        {
            if (dtReport == null || dtReport.Rows.Count == 0)
                throw new ArgumentException("dtReport is null or contains no rows.");

            if (string.IsNullOrEmpty(strTempTableName))
                throw new ArgumentException("Temp table name is required.");

            if (!strTempTableName.StartsWith("#"))
                strTempTableName = "#" + strTempTableName; // ensure it's a temp table

            if (cn.State != ConnectionState.Open)
                cn.Open();

            using (SqlCommand cmd = cn.CreateCommand())
            {
                // Drop the temp table if it exists
                cmd.CommandText = $@"
     IF OBJECT_ID('tempdb..{strTempTableName}') IS NOT NULL
         DROP TABLE {strTempTableName};";
                cmd.ExecuteNonQuery();

                // Create the temp table from DataTable schema
                string createTableSql = $"CREATE TABLE {strTempTableName} (";
                foreach (DataColumn col in dtReport.Columns)
                {
                    createTableSql += $"[{col.ColumnName}] {GetSqlDataType(col.DataType)},";
                }
                createTableSql = createTableSql.TrimEnd(',') + ")";
                cmd.CommandText = createTableSql;
                cmd.ExecuteNonQuery();
            }

            // Bulk insert the data into the temp table
            using (SqlBulkCopy bulkCopy = new SqlBulkCopy(cn))
            {
                bulkCopy.DestinationTableName = strTempTableName;
                bulkCopy.WriteToServer(dtReport);
            }
        }
        private static string GetSqlDataType(Type type)
        {
            switch (type.Name)
            {
                case "Int32": return "INT";
                case "Int64": return "BIGINT";
                case "String": return "NVARCHAR(MAX)";
                case "DateTime": return "DATETIME";
                case "Boolean": return "BIT";
                case "Decimal": return "DECIMAL(18,2)";
                case "Double": return "FLOAT";
                case "Byte[]": return "VARBINARY(MAX)";
                default: return "NVARCHAR(MAX)";
            }
        }
        public static DataTable GetDataFromHashTable(string strSQL, string strTempTableName, SqlCommand cmd)
        {
            if (string.IsNullOrEmpty(strSQL))
                throw new ArgumentException("SQL query is required.");

            if (string.IsNullOrEmpty(strTempTableName))
                throw new ArgumentException("Temp table name is required.");

            if (cmd == null || cmd.Connection == null)
                throw new ArgumentException("SqlCommand with an open SqlConnection is required.");

            DataTable dt = new DataTable();

            try
            {
                // Make sure connection is open
                if (cmd.Connection.State != ConnectionState.Open)
                    cmd.Connection.Open();

                // Replace placeholder (if needed)
                strSQL = strSQL.Replace("@TempTableName", strTempTableName);

                // Reassign SQL command text
                cmd.CommandText = strSQL;
                cmd.CommandType = CommandType.Text;
                //cmd.Parameters.Clear();

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }
            finally
            {
                // Optionally close the connection if needed
                cmd.Connection.Close();
            }

            return dt;
        }

        public static List<T> DataTableToList<T>(DataTable dt) where T : new()
        {
            var properties = typeof(T).GetProperties();
            var result = new List<T>();

            foreach (DataRow row in dt.Rows)
            {
                T obj = new T();

                foreach (var prop in properties)
                {
                    if (dt.Columns.Contains(prop.Name) && row[prop.Name] != DBNull.Value)
                    {
                        try
                        {
                            prop.SetValue(obj, Convert.ChangeType(row[prop.Name], prop.PropertyType));
                        }
                        catch
                        {
                            // Optional: Handle conversion errors or ignore
                        }
                    }
                }

                result.Add(obj);
            }

            return result;
        }

        public static DateTime? ParseBrowserDateString(string rawDate)
        {
            if (string.IsNullOrWhiteSpace(rawDate))
                return null;

            try
            {
                int zoneIndex = rawDate.IndexOf(" (");
                if (zoneIndex > 0)
                    rawDate = rawDate.Substring(0, zoneIndex).Trim();

                rawDate = rawDate.Replace("GMT", "").Trim();

                var culture = CultureInfo.InvariantCulture;

                string[] knownFormats = new[] {
                "ddd MMM dd yyyy HH:mm:ss zzz",
                "yyyy-MM-ddTHH:mm:ss.fffZ",
                "yyyy-MM-ddTHH:mm:ssZ",
                "yyyy-MM-dd",
                "dd/MM/yyyy", "MM/dd/yyyy",
                "dd-MM-yyyy", "MM-dd-yyyy",
                "dd MMM yyyy", "dd MMMM yyyy",
                "M/d/yyyy h:mm:ss tt",          // <-- for 7/31/2025 12:00:00 AM
                "MM/dd/yyyy h:mm:ss tt",        // <-- more specific
                "M/d/yyyy hh:mm:ss tt",         // <-- 2-digit hour variant
                "MM/dd/yyyy hh:mm:ss tt"
                };

                if (DateTime.TryParseExact(rawDate, knownFormats, culture, DateTimeStyles.None, out var parsedByFallback))
                    return parsedByFallback;
            }
            catch { }

            return null;
        }

        public static string ConvertToFormattedDate(string rawDate, string outputFormat = "yyyy-MM-dd")
        {
            var parsed = ParseBrowserDateString(rawDate);
            return parsed?.ToString(outputFormat) ?? "";
        }


        public bool IsValidDate(string dateString, string acceptedFormats = null)
        {
            // Check if input is null or empty
            if (string.IsNullOrEmpty(dateString))
            {
                return false;
            }

            // Default date formats if none provided
            if (acceptedFormats == null || acceptedFormats.Length == 0)
            {
                acceptedFormats = dateFormat;//get formats from database in companyConfigs
            }

            System.DateTime dt;
            //string datePart = DateTime.Parse(dateString).ToString("dd/MM/yyyy");
            if (System.DateTime.TryParseExact(dateString, acceptedFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out dt))
            {
                return true;
            }

            return false;
        }

        public static System.DateTime ConvertDateFormat(string inputDate, string fromFormat)
        {
            CultureInfo culture = CultureInfo.InvariantCulture;

            if (string.IsNullOrWhiteSpace(inputDate))
                throw new ArgumentException("Input date cannot be null or empty.");

            if (string.IsNullOrWhiteSpace(fromFormat))
                throw new ArgumentException("fromFormat must be provided.");


            // Try parsing using the current culture's expected format

            string shortDatePattern = culture.DateTimeFormat.ShortDatePattern;


            System.DateTime parsedDate;
            if (System.DateTime.TryParseExact(inputDate, "dd/MM/yyyy", culture, DateTimeStyles.None, out parsedDate))
            {
                // Return just the date component (time set to 00:00:00)
                return parsedDate.Date;
            }
            else
            {
                throw new FormatException($"Input date '{inputDate}' is not in the expected format '{fromFormat}'.");
            }
        }


        public string GetServerDateFormat()
        {
            // Gets the current server culture's short date format (e.g., "MM/dd/yyyy" or "dd/MM/yyyy")
            return CultureInfo.CurrentCulture.DateTimeFormat.ShortDatePattern;
        }

        public static string BuildSqlCondition(string fieldName, string criteria, string value)
        {
            if (!string.IsNullOrWhiteSpace(fieldName) &&
                !string.IsNullOrWhiteSpace(criteria) &&
                !string.IsNullOrWhiteSpace(value))
            {
                string condition;

                switch (criteria.ToLower())
                {
                    case "contains":
                        condition = $"IF ({fieldName} LIKE '%{value}%') THEN TRUE ELSE FALSE END";
                        break;

                    case "dncontains":
                    case "notcontains":
                        condition = $"IF ({fieldName} NOT LIKE '%{value}%') THEN TRUE ELSE FALSE END";
                        break;

                    default:
                        // Add quotes if it's not a numeric value
                        bool isNumeric = double.TryParse(value, out _);
                        string formattedValue = isNumeric ? value : $"'{value}'";
                        condition = $"IF ({fieldName} {criteria} {formattedValue}) THEN TRUE ELSE FALSE END";
                        break;
                }

                return condition;
            }

            return string.Empty;
        }
        public enum TableNameEnum
        {
            [Description("Password Policy")] CFG_tblPwdPolicy,
            [Description("System Diagrams")] sysdiagrams,
            [Description("Purchase Invoice Head")] PUR_tblPurchaseInvoiceHead,
            [Description("Account Category")] GL_AccountCategory,
            [Description("Role Rights")] CFG_tblRoleRights,
            [Description("User Mapping")] CFG_tblUserMapping,
            [Description("Company")] CFG_tblCompany,
            [Description("Division")] CFG_tblDivision,
            [Description("Party Adjustment")] SC_tblPartyAdjustment,
            [Description("Activity")] CFG_tblActivity,
            [Description("Forgot Password")] CFG_tblForgetPassword,
            [Description("Receipt/Payment Head")] SC_tblRecPayHead,
            [Description("Company Features")] CFG_tblCompanyFeatures,
            [Description("Company Config")] CFG_tblCompanyConfig,
            [Description("Sale Invoice Head")] SAL_tblSaleInvoiceHead,
            [Description("Feature Detail")] CFG_tblFeatureDetail,
            [Description("Transaction Format")] CFG_tblTranFormat,
            [Description("Role")] CFG_tblRole,
            [Description("Sale Invoice Detail")] SAL_tblSaleInvoiceDetail,
            [Description("User Period Setting")] CFG_tblUserPeriodSetting,
            [Description("Category")] SC_tblPartyCategory,
            [Description("Payment Mode")] GEN_tblPaymentMode,
            [Description("Debit/Credit Head")] SC_tblDrCrHead,
            [Description("Currency")] GEN_tblCurrency,
            [Description("EF Migrations History")] __EFMigrationsHistory,
            [Description("Beneficiary")] GL_tblBeneficiary,
            [Description("Debit/Credit Detail")] SC_tblDrCrDetail,
            [Description("Feature Parameter")] CFG_tblFeatureParam,
            [Description("Branch")] CFG_tblBranch,
            [Description("Feature Param Mapping")] CFG_tblFeatureParamMapping,
            [Description("Item")] SC_tblItem,
            [Description("User Group")] CFG_tblUserGrp,
            [Description("Bank")] GEN_tblBank,
            [Description("Feature Report Parameter")] CFG_tblFeatureReportParam,
            [Description("Tax Head")] GEN_tblTaxHead,
            [Description("Country")] GEN_tblCountry,
            [Description("Fiscal Year")] CFG_tblFiscalYear,
            [Description("Feature Head")] CFG_tblFeatureHead,
            [Description("Receipt/Payment Detail")] SC_tblRecPayDetail,
            [Description("Tax Detail")] GEN_tblTaxDetail,
            [Description("User Favourites")] CFG_tblUserFavourites,
            [Description("Voucher Detail")] GL_tblVoucherDetail,
            [Description("Payment Term")] GEN_tblPaymentTerm,
            [Description("Voucher Head")] GL_tblVoucherHead,
            [Description("Purchase Invoice Detail")] PUR_tblPurchaseInvoiceDetail,
            [Description("Chart Of Account")] GL_ChartOfAccount,
            [Description("Project")] GEN_tblProject,
            [Description("Custom List")] CFG_tblCustomList,
            [Description("Party")] SC_tblParty,
            [Description("Cost Center")] GL_CostCenter,
            [Description("Unit of Measure")] SC_tblUOM,
            [Description("Level Length")] CFG_tblLevelLength,
            [Description("User")] CFG_tblUser,
            [Description("System Logs")] CFG_tblSystemLogs,
            [Description("Voucher Type")] GL_VoucherType,
            [Description("Item Type")] SC_tblItemType,
            [Description("Document Type")] GEN_tblDocumentType,
            [Description("PrdType")] SC_tblPrdType,
            [Description("PrdCategory")] SC_tblItemCategory,
            [Description("PrdClassification")] SC_tblItemClassification,
            [Description("Warehouse")] SC_tblWarehouse,
            [Description("PartyDeliveryLocation")] SC_tblPartyDeliveryLocation,
            [Description("PartyContact")] SC_tblPartyContact,
            [Description("PartyGroup")] SC_tblPartyGroup,
            [Description("Region")] GEN_tblRegion,
            [Description("Zone")] GEN_tblZone,
            [Description("Territory")] GEN_tblTerritory,
            [Description("City")] GEN_tblCity,
            [Description("Area")] GEN_tblArea,
            [Description("Employee")] HR_tblEmployee,
            [Description("Transporter")] SC_tblTransporter,
            [Description("Purchase Quotation")] SC_tblPurQuotehead,
            [Description("Group Item")] SC_tblItemGroup,
            [Description("Stock Type")] SC_tblStockType,
            [Description("Purchase Order")] SC_tblPurOrderhead,
            [Description("Purchase Invoice Return")] PUR_tblPurInvReturnHead,

        }
        public class TranFormatModel
        {
            public int FeatureID { get; set; }
            public int CompanyID { get; set; }
            public int DocumentTypeId { get; set; }
            public string TokenName { get; set; }
            public string TokenValue { get; set; }
            public string TokenType { get; set; }
            public int SortIndex { get; set; }
            public int VoucherTypeID { get; set; }

        }

        public enum Activity
        {
            Create = 1,
            Delete = 3,
            Edit = 4,
            View = 5,
            Print = 6,
            Export = 7,
            Import = 8,
            Email = 9,
            Copy = 10
        }
        public enum FeatureTable
        {
            Company = 3,
            Branch = 4,
            Projects = 5,
            Currency = 7,
            PaymentTerm = 8,
            PaymentMode = 9,
            Bank = 10,
            AccountCategory = 14,
            ChartOfAccount = 15,
            CostCenter = 16,
            VoucherType = 17,
            VoucherHead = 20,
            VoucherDetail = 21,
            Role = 28,
            User = 29,
            PurchaseInvoice = 46,
            UserMapping = 0,
            Beneficiary = 48,
            Tax = 6,
            UOM = 34,
            ItemType = 33,
            PartyCategory = 37,
            Item = 35,
            Party = 38,
            SalesInvoice = 44,
            DocumentType = 60,
            PartyReceipts = 39,
            PartyPayments = 40,
            PartyDebitCreditNote = 41,
            PaymentRecieptVoucher = 19,
            PasswordPolicy = 96,
            PartyKnockoff = 98,
            MonthClosing = 22,
            YearClosing = 23,
            Activity = 0,
            Feature = 0,
            CustomList = 0,
            TranFormat = 0,
            FiscalYear = 81,
            ChequeSeries = 129,
            ItemGroup=132,
            ProductCategory = 104,
            ProductType = 93,
            ItemClassification = 105,
            Warehouse = 107,
            PartyDeliveryLocation = 111,
            PartyContact = 110,
            PartyGroup = 109,
            Region = 113,
            Zone = 114,
            Territory = 115,
            City = 116,
            Area = 117,
            Country = 118,
            Employee = 120,
            PriceList = 119,
            Transporter = 121,
            PurchaseOrder = 125,
            PurchaseQuotation = 124,
            ItemCategory = 104,
            StockType = 108,
            PurchaseGoodReceipt = 126,
            Requisition = 122,
            PurchaseInvoiceReturn = 128,
            PurchaseOrderReturn = 127,

            FeatureParam = -999,
            FeatureReportParam = -998,
            FeatureParamMapping = -997,
            FeatureColumn = -996,
            ReportDesinger = -995,   
            
        }

        public class JWTReturnResponse
        {
            public int companyid { get; set; }
            public int userid { get; set; }
            public int roleid { get; set; }
        }
        public static class FeatureTableMapping
        {
            public static readonly Dictionary<FeatureTable, string> TableNames = new()
            {
                { FeatureTable.Company, "CFG_tblCompany" },
                { FeatureTable.Branch, "CFG_tblBranch" },
                { FeatureTable.Projects, "GEN_tblProject" },
                { FeatureTable.Currency, "GEN_tblCurrency" },
                { FeatureTable.PaymentTerm, "GEN_tblPaymentTerm" },
                { FeatureTable.PaymentMode, "GEN_tblPaymentMode" },
                { FeatureTable.Bank, "GEN_tblBank" },
                { FeatureTable.AccountCategory, "GL_AccountCategory" },
                { FeatureTable.ChartOfAccount, "GL_ChartOfAccount" },
                { FeatureTable.CostCenter, "GL_CostCenter" },
                { FeatureTable.VoucherType, "GL_VoucherType" },
                { FeatureTable.VoucherHead, "GL_tblVoucherHead" },
                { FeatureTable.Role, "CFG_tblRole" },
                { FeatureTable.User, "CFG_tblUser" },
                { FeatureTable.PurchaseInvoice, "PUR_tblPurchaseInvoiceHead" }
            };
        }
        public class TableInfo
        {
            public string TableName { get; set; }
            public string PrimaryKey { get; set; }

            public int FeatureID { get; set; }
            public string TransactionColumn { get; set; }
            public TableInfo(string tableName, string primaryKey, int featureID, string transactionColumn)
            {
                TableName = tableName;
                PrimaryKey = primaryKey;
                FeatureID = featureID;
                TransactionColumn = transactionColumn;
            }
        }

        public static class LogActionType
        {
            public const string UserLog = "UL";
            public const string Exception = "EX";
            public const string AdminLog = "AL";
        }
    }
}