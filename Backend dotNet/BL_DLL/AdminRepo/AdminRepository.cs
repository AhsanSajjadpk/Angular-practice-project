using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MODELS_DLL.Models;
using Microsoft.Extensions.Configuration;
using ERP_BLL.Classes;
using Microsoft.EntityFrameworkCore;
using static ERP_BLL.Classes.clsGeneralFunction;
using static ERP_BLL.Classes.clsCompressionHelper;
using MODELS_DLL.Data;
using System.Data;
using System.Threading;
using System.Data.SqlClient;
using Dapper;
using BL_DLL.General;
using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace BL_DLL.AdminRepository
{
    public class AdminRepository
    {
        private readonly IConfiguration _configuration;
        private clsGeneralFunction _objgeneral;
        private clsEncryption _clsEncryption;

        public AdminRepository(IConfiguration configuration, clsGeneralFunction objgeneral, clsEncryption clsEncryption)
        {
            _configuration = configuration;
            _objgeneral = objgeneral;
            _clsEncryption = clsEncryption;
        }

        public bool LoginAdmin(CFG_Admin obj)
        {
            bool result = false;
            try
            {
                string adminUser = _configuration["Credentials:UserName"] ?? "";
                string adminPassword = _configuration["Credentials:Password"] ?? "";

                adminPassword = !string.IsNullOrWhiteSpace(adminPassword) ? _clsEncryption.EncryptDecryptString(adminPassword, "D") : "";

                if (!string.IsNullOrWhiteSpace(adminUser) && !string.IsNullOrWhiteSpace(adminPassword) && obj.UserName.Equals(adminUser) && obj.Password.Equals(adminPassword))
                    result = true;
            }
            catch (Exception)
            {
                result = false;
            }

            return result;
        }
        public void InsertAdminLogs(object? HeaderEntity, List<object>? DetailEntity, object? exception,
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

                    db.ExecuteAsync("sp_CreateAdminLog", parameters, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex) { }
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
        #region ------------------Custom List-------------------
        public async Task<List<CFG_tblCustomList>> getCustomList()
        {
            const string proc = "dbo.sp_GetCustomLists";

            await using var db = new SqlConnection(GetConnectionString());

            var result = await db.QueryAsync<CFG_tblCustomList>(
                sql: proc,
            commandType: CommandType.StoredProcedure);

            return result.AsList();
        }

        public async Task<CFG_tblCustomList?> GetCustomListById(long id)
        {
            const string proc = "dbo.sp_GetCustomListByID";

            await using var db = new SqlConnection(GetConnectionString());

            return await db.QuerySingleOrDefaultAsync<CFG_tblCustomList>(
                sql: proc,
                param: new { CustomListID = id },
                commandType: CommandType.StoredProcedure);
        }

        public async Task<int> updateCustomList(CFG_tblCustomList entity)
        {

            const string proc = "dbo.sp_UpdateCustomList";

            await using var db = new SqlConnection(GetConnectionString());

            var p = new DynamicParameters();
            p.Add("@CustomListID", entity.CustomListID);
            p.Add("@CustomListName", entity.CustomListName);
            p.Add("@CustomListValue", entity.CustomListValue);
            p.Add("@FillType", entity.FillType);
            p.Add("@SortIndex", entity.SortIndex);
            p.Add("@ReturnVal", dbType: DbType.Int32,
                                     direction: ParameterDirection.ReturnValue);


            await db.ExecuteAsync(
                sql: proc,
                param: p,
                commandType: CommandType.StoredProcedure);

            return p.Get<int>("@ReturnVal");

        }

        public async Task<int> createCustomList(CFG_tblCustomList entity)
        {
            int tranid = GetMaxID(TableNames.CustomList.TableName, TableNames.CustomList.PrimaryKey);
            entity.CustomListID = tranid;
            const string proc = "dbo.sp_InsertCustomList";

            await using var db = new SqlConnection(GetConnectionString());

            var p = new DynamicParameters();
            p.Add("@CustomListID", entity.CustomListID);     // already set by GetMaxID
            p.Add("@CustomListName", entity.CustomListName);
            p.Add("@CustomListValue", entity.CustomListValue);
            p.Add("@FillType", entity.FillType);
            p.Add("@SortIndex", entity.SortIndex);
            p.Add("@ReturnVal", dbType: DbType.Int32,
                                      direction: ParameterDirection.ReturnValue);

            await db.ExecuteAsync(
                sql: proc,
                param: p,
                commandType: CommandType.StoredProcedure);

            return p.Get<int>("@ReturnVal");
        }

        public async Task<bool> DeleteCustomList(long customListId)
        {

            const string proc = "dbo.sp_DeleteCustomList";

            await using var db = new SqlConnection(GetConnectionString());

            var p = new DynamicParameters();
            p.Add("@CustomListID", customListId);
            p.Add("@ReturnVal", dbType: DbType.Int32,
                                   direction: ParameterDirection.ReturnValue);

            await db.ExecuteAsync(
                sql: proc,
                param: p,
                commandType: CommandType.StoredProcedure);

            return p.Get<int>("@ReturnVal") == 1;
        }
        #endregion

        #region ------------------Tran ID-------------------
        public async Task<List<CFG_tblTranFormat>> getTranFormat()
        {
            const string proc = "dbo.sp_GetTranFormats";

            await using var db = new SqlConnection(GetConnectionString());

            var rows = await db.QueryAsync<CFG_tblTranFormat>(
                sql: proc,
                commandType: CommandType.StoredProcedure);

            return rows.AsList();
        }

        public async Task<CFG_tblTranFormat?> GetTranFormatById(long id)
        {

            const string proc = "dbo.sp_GetTranFormatByID";

            await using var db = new SqlConnection(GetConnectionString());

            return await db.QuerySingleOrDefaultAsync<CFG_tblTranFormat>(
                sql: proc,
                param: new { TranID = id },
                commandType: CommandType.StoredProcedure);

        }

        public async Task<List<CFG_tblTranFormat>> getTranFormatByFeature(long featureId, long companyId)
        {
            const string proc = "dbo.sp_GetTranFormatsByFeature";

            await using var db = new SqlConnection(GetConnectionString());

            var rows = await db.QueryAsync<CFG_tblTranFormat>(
                sql: proc,
                param: new { FeatureID = featureId, CompanyID = companyId },
                commandType: CommandType.StoredProcedure);

            return rows.AsList();
        }

        public async Task<int> updateTranFormat(List<CFG_tblTranFormat> entities)
        {

            if (entities == null || entities.Count == 0)
                return 0;

            long featureId = entities[0].FeatureID;
            long companyId = entities[0].CompanyID;

            var tvp = new DataTable();
            tvp.Columns.Add("TranID", typeof(long));
            tvp.Columns.Add("FeatureID", typeof(long));
            tvp.Columns.Add("DocumentTypeId", typeof(long));
            tvp.Columns.Add("TokenName", typeof(string));
            tvp.Columns.Add("TokenValue", typeof(string));
            tvp.Columns.Add("TokenType", typeof(string));
            tvp.Columns.Add("SortIndex", typeof(int));
            tvp.Columns.Add("CompanyID", typeof(long));

            foreach (var item in entities)
            {
                tvp.Rows.Add(
                    DBNull.Value, // TranID (assumed identity)
                    item.FeatureID,
                    item.DocumentTypeId ?? (object)DBNull.Value,
                    item.TokenName,
                    item.TokenValue,
                    item.TokenType,
                    item.SortIndex,
                    item.CompanyID);
            }

            const string proc = "dbo.sp_UpdateTranFormats";
            await using var db = new SqlConnection(GetConnectionString());

            var parameters = new DynamicParameters();
            parameters.Add("@FeatureID", featureId);
            parameters.Add("@CompanyID", companyId);
            parameters.Add("@TranFormats", tvp.AsTableValuedParameter("dbo.TranFormatList"));

            parameters.Add("@ReturnVal", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);

            await db.ExecuteAsync(proc, parameters, commandType: CommandType.StoredProcedure);

            return parameters.Get<int>("@ReturnVal");
        }

        public async Task<int> createTranFormat(List<CFG_tblTranFormat> entities)
        {
            if (entities == null || entities.Count == 0)
                return 0;

            /* ── build TVP ───────────────────────────────────────────── */
            var tvp = new DataTable();
            tvp.Columns.Add("TranID", typeof(long));   // NULL if identity
            tvp.Columns.Add("FeatureID", typeof(long));
            tvp.Columns.Add("DocumentTypeId", typeof(long));
            tvp.Columns.Add("TokenName", typeof(string));
            tvp.Columns.Add("TokenValue", typeof(string));
            tvp.Columns.Add("TokenType", typeof(string));
            tvp.Columns.Add("SortIndex", typeof(int));
            tvp.Columns.Add("CompanyID", typeof(long));

            foreach (var t in entities)
                tvp.Rows.Add(
                    DBNull.Value,                        // TranID (identity)
                    t.FeatureID,
                    t.DocumentTypeId ?? (object)DBNull.Value,
                    t.TokenName,
                    t.TokenValue,
                    t.TokenType,
                    t.SortIndex,
                    t.CompanyID);

            const string proc = "dbo.sp_InsertTranFormats";

            await using var db = new SqlConnection(GetConnectionString());

            var p = new DynamicParameters();
            p.Add("@TranFormats", tvp.AsTableValuedParameter("dbo.TranFormatList"));
            p.Add("@ReturnVal", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);

            await db.ExecuteAsync(
                sql: proc,
                param: p,
                commandType: CommandType.StoredProcedure);

            return p.Get<int>("@ReturnVal");
        }

        public async Task<bool> DeleteTranFormat(long featureId, long companyId)
        {
            const string proc = "dbo.sp_DeleteTranFormats";

            await using var db = new SqlConnection(GetConnectionString());

            var p = new DynamicParameters();
            p.Add("@FeatureID", featureId);
            p.Add("@CompanyID", companyId);
            p.Add("@ReturnVal", dbType: DbType.Int32,
                               direction: ParameterDirection.ReturnValue);


            await db.ExecuteAsync(
                sql: proc,
                param: p,
                commandType: CommandType.StoredProcedure);

            /* true ⇒ at least one row deleted */
            return p.Get<int>("@ReturnVal") > 0;
        }
        #endregion

        #region --------Chart detail -------
        public async Task<List<CFG_tblChartDetail>> getChartDetail()
        {
            const string proc = "dbo.sp_GetChartDetail";

            await using var db = new SqlConnection(GetConnectionString());

            var rows = await db.QueryAsync<CFG_tblChartDetail>(
                sql: proc,
                commandType: CommandType.StoredProcedure);

            return rows.AsList();
        }

        public async Task<CFG_tblChartDetail?> getChartDetailById(long featureId)
        {

            const string proc = "dbo.sp_GetChartDetailByFeatureID";

            await using var db = new SqlConnection(GetConnectionString());

            return await db.QuerySingleOrDefaultAsync<CFG_tblChartDetail>(
                sql: proc,
                param: new { FeatureID = featureId },
                commandType: CommandType.StoredProcedure);

        }

        public async Task<int> UpdateChartDetailAsync(CFG_tblChartDetail chart)
        {
            const string proc = "dbo.sp_UpdateChartDetail";

            await using var db = new SqlConnection(GetConnectionString());

            var p = new DynamicParameters();
            p.Add("@FeatureID", chart.FeatureID);
            p.Add("@ChartType", chart.ChartType);
            p.Add("@Title", chart.Title);
            p.Add("@SubTitle", chart.SubTitle);
            p.Add("@IndexAxis", chart.IndexAxis);
            p.Add("@Legends", chart.Legends);
            p.Add("@Responsive", chart.Responsive);
            p.Add("@AnimationDuration", chart.AnimationDuration);
            p.Add("@MaintainAspectRatio", chart.MaintainAspectRatio);
            p.Add("@xAxisCaption", chart.XAxisCaption);
            p.Add("@yAxisCaption", chart.YAxisCaption);
            p.Add("@xAxisGridlines", chart.XAxisGridlines);
            p.Add("@yAxisGridlines", chart.YAxisGridlines);
            p.Add("@Width", chart.Width);
            p.Add("@Height", chart.Height);
            p.Add("@PaddingLeft", chart.PaddingLeft);
            p.Add("@PaddingRight", chart.PaddingRight);
            p.Add("@PaddingTop", chart.PaddingTop);
            p.Add("@PaddingBottom", chart.PaddingBottom);
            p.Add("@ColorScheme", chart.ColorScheme);

            return await db.ExecuteAsync(proc, p, commandType: CommandType.StoredProcedure);
        }
        public async Task<int> InsertChartDetailAsync(CFG_tblChartDetail chart)
        {
            const string proc = "dbo.sp_InsertChartDetail";

            await using var db = new SqlConnection(GetConnectionString());

            var p = new DynamicParameters();
            p.Add("@FeatureID", chart.FeatureID);
            p.Add("@ChartType", chart.ChartType);
            p.Add("@Title", chart.Title);
            p.Add("@SubTitle", chart.SubTitle);
            p.Add("@IndexAxis", chart.IndexAxis);
            p.Add("@Legends", chart.Legends);
            p.Add("@Responsive", chart.Responsive);
            p.Add("@AnimationDuration", chart.AnimationDuration);
            p.Add("@MaintainAspectRatio", chart.MaintainAspectRatio);
            p.Add("@xAxisCaption", chart.XAxisCaption);
            p.Add("@yAxisCaption", chart.YAxisCaption);
            p.Add("@xAxisGridlines", chart.XAxisGridlines);
            p.Add("@yAxisGridlines", chart.YAxisGridlines);
            p.Add("@Width", chart.Width);
            p.Add("@Height", chart.Height);
            p.Add("@PaddingLeft", chart.PaddingLeft);
            p.Add("@PaddingRight", chart.PaddingRight);
            p.Add("@PaddingTop", chart.PaddingTop);
            p.Add("@PaddingBottom", chart.PaddingBottom);
            p.Add("@ColorScheme", chart.ColorScheme);

            return await db.ExecuteAsync(proc, p, commandType: CommandType.StoredProcedure);
        }
        public async Task<bool> DeleteChartDetailAsync(long featureId)
        {
            var p = new DynamicParameters();
            try
            {
                const string proc = "dbo.sp_DeleteChartDetail";

                await using var db = new SqlConnection(GetConnectionString());

                
                p.Add("@FeatureID", featureId);
                p.Add("@ReturnVal", dbType: DbType.Int32, direction: ParameterDirection.Output);

                await db.ExecuteAsync(proc, p, commandType: CommandType.StoredProcedure);
            }
            catch(Exception ex)
            {

            }
            return p.Get<int>("@ReturnVal") > 0;
        }

        #endregion
    }
}
