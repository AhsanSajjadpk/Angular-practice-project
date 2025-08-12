using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using BL_DLL.General;
using BL_DLL.GeneralRepo;
using Dapper;
using ERP_BLL.Classes;
using Microsoft.AspNetCore.Http;
using MODELS_DLL.Models;
using static ERP_BLL.Classes.clsGeneralFunction;

namespace BL_DLL.Controller.SupplyChain
{
    public class ItemRepository
    {
        private readonly clsGeneralFunction objgeneral;
        private readonly string _connectionString;
        private readonly TypeRepository _typeRepository;
        public ItemRepository(clsGeneralFunction general, TypeRepository typeRepository)
        {
            objgeneral = general;
            _connectionString = GetConnectionString();
            _typeRepository = typeRepository;
        }

        #region -------------------Item Setup--------------------
        public ItemListResult GetItems(ItemFilter filter, int companyId)
        {
            using var connection = new SqlConnection(_connectionString);
            connection.Open();

            var parameters = new DynamicParameters();
            parameters.Add("@CompanyId", companyId);
            parameters.Add("@ItemName", filter.ItemName);
            parameters.Add("@ItemCode", filter.ItemCode);
            parameters.Add("@TypeID", filter.TypeID == 0 ? null : filter.TypeID);
            parameters.Add("@Active", filter.Active);
            parameters.Add("@PageNumber", filter.PageNumber);
            parameters.Add("@PageSize", filter.PageSize);

            parameters.Add("@TotalCount", dbType: DbType.Int32, direction: ParameterDirection.Output);

            List<SC_tblItem> list = connection.Query<SC_tblItem>(
                "sp_GetItems",
                parameters,
                commandType: CommandType.StoredProcedure
            ).ToList();

            int totalCount = parameters.Get<int>("@TotalCount");

            return new ItemListResult
            {
                Items = list,
                TotalCount = totalCount
            };
        }


        public SC_tblItem GetItemById(long id)
        {
            using var connection = new SqlConnection(_connectionString);
            connection.Open();

            var parameters = new DynamicParameters();
            parameters.Add("@ItemId", id, DbType.Int32);

            var result = connection.Query<SC_tblItem>(
                "sp_GetItemById",
                parameters,
                commandType: CommandType.StoredProcedure
            ).FirstOrDefault();

            return result;
        }

        public long GetItemIDFromName(string ItemName)
        {
            SC_tblItem item;
            using (var connection = new SqlConnection(GetConnectionString()))
            {
                string sql = "SELECT TOP 1 * FROM SC_tblItem WHERE ItemName = @ItemName";
                item = connection.QueryFirstOrDefault<SC_tblItem>(sql, new { ItemName });
            }
            if (item != null)
            {
                return item.ItemID;
            }
            else
            {
                return 0;
            }
        }

        public int UpdateItem(SC_tblItem entity, string ipAddress)
        {
            using var connection = new SqlConnection(_connectionString);
            connection.Open();

            var parameters = new DynamicParameters();
            parameters.Add("@ItemID", entity.ItemID);
            parameters.Add("@ItemName", entity.ItemName);
            parameters.Add("@ItemCode", entity.ItemCode);
            parameters.Add("@TypeID", entity.TypeID);
            parameters.Add("@UOMID", entity.UOMID);
            parameters.Add("@Description", entity.Description);
            parameters.Add("@RegTaxID", entity.RegTaxID);
            parameters.Add("@UnRegTaxID", entity.UnRegTaxID);
            parameters.Add("@SalesAccountID", entity.SalesAccountID);
            parameters.Add("@SaleReturnAccountID", entity.SaleReturnAccountID);
            parameters.Add("@PurchaseAccountID", entity.PurchaseAccountID);
            parameters.Add("@PurchaseReturnAccountID", entity.PurchaseReturnAccountID);
            parameters.Add("@SalesDiscountAccountID", entity.SalesDiscountAccountID);
            //parameters.Add("@SalesDiscount1AccountID", entity.SalesDiscount1AccountID);
            //parameters.Add("@SalesDiscount2AccountID", entity.SalesDiscount2AccountID);
            //parameters.Add("@SalesDiscount3AccountID", entity.SalesDiscount3AccountID);
            //parameters.Add("@SalesDiscount4AccountID", entity.SalesDiscount4AccountID);
            //parameters.Add("@SalesDiscount5AccountID", entity.SalesDiscount5AccountID);
            parameters.Add("@PurchaseDiscountAccountID", entity.PurchaseDiscountAccountID);
            parameters.Add("@OldCode", entity.OldCode);
            parameters.Add("@IsSaleable", entity.IsSaleable);
            parameters.Add("@IsPurchasable", entity.IsPurchasable);
            parameters.Add("@IsService", entity.IsService);
            parameters.Add("@ItemTag", entity.ItemTag);
            parameters.Add("@Active", entity.Active);
            parameters.Add("@CompanyID", entity.CompanyID);

            parameters.Add("@ConsumptionAccountID", entity.ConsumptionAccountID);
            parameters.Add("@COGSAccountID", entity.COGSAccountID);
            parameters.Add("@TransitAccountID", entity.TransitAccountID);
            parameters.Add("@BuyUOMID", entity.BuyUOMID);
            parameters.Add("@SellUOMID", entity.SellUOMID);
            parameters.Add("@StoreUOMID", entity.StoreUOMID);
            parameters.Add("@BuytoStoreConversion", entity.BuytoStoreConversion);
            parameters.Add("@StoretoSellConversion", entity.StoretoSellConversion);
            parameters.Add("@BatchNumber", entity.BatchNumber);
            parameters.Add("@ReorderQty", entity.ReorderQty);
            parameters.Add("@ReorderLevel", entity.ReorderLevel);
            parameters.Add("@RequiredQC", entity.RequiredQC);
            parameters.Add("@FixedAssetTag", entity.FixedAssetTag);
            parameters.Add("@DefaultWarehouseID", entity.DefaultWarehouseID);
            parameters.Add("@CategoryID", entity.CategoryID);
            parameters.Add("@GroupID", entity.GroupID);
            parameters.Add("@HSCode", entity.HSCode);
            parameters.Add("@QuarantineWarehouseID", entity.QuarantineWarehouseID);
            parameters.Add("@DamageWarehouseID", entity.DamageWarehouseID);
            parameters.Add("@DecimalCount", entity.DecimalCount);
            parameters.Add("@DefaultTolerance", entity.DefaultTolerance);
            parameters.Add("@ClassificationID", entity.ClassificationID);

            parameters.Add("@ModifiedUserID", entity.ModifiedUserID);
            parameters.Add("@ModifiedDate", DateTime.Now);

            var result = connection.Execute("sp_UpdateItem", parameters, commandType: CommandType.StoredProcedure);

            try
            {
                objgeneral.InsertSystemLogs(entity, null, "", Convert.ToInt64(FeatureTable.Item),
                    Convert.ToInt64(Activity.Edit), entity.ModifiedUserID,
                    entity.ItemID, ipAddress, "Updated Item", "UL", entity.CompanyID);
            }
            catch (Exception) { }

            return result;
        }

        public int CreateItem(SC_tblItem entity, string ipAddress)
        {
            int tranId = GetMaxID(TableNames.Item.TableName, TableNames.Item.PrimaryKey);
            entity.ItemID = tranId;
            entity.CreatedDate = DateTime.Now;

            using var connection = new SqlConnection(_connectionString);
            connection.Open();

            string newItemCode = GenerateTransactionID(Convert.ToInt64(FeatureTable.Item), entity.CompanyID, DateTime.Now, entity.TypeID, 0);

            //try
            //{
            //    string typeprefix = _typeRepository.GetTypeById(entity.TypeID).Result.TypePrefix;

            //    newItemCode = typeprefix + newItemCode;
            //}
            //catch (Exception ex)
            //{

            //}

            var parameters = new DynamicParameters();
            parameters.Add("@ItemID", entity.ItemID);
            parameters.Add("@ItemName", entity.ItemName);
            parameters.Add("@ItemCode", newItemCode);
            parameters.Add("@TypeID", entity.TypeID);
            parameters.Add("@UOMID", entity.UOMID);
            parameters.Add("@Description", entity.Description);
            parameters.Add("@RegTaxID", entity.RegTaxID);
            parameters.Add("@UnRegTaxID", entity.UnRegTaxID);
            parameters.Add("@SalesAccountID", entity.SalesAccountID);
            parameters.Add("@SaleReturnAccountID", entity.SaleReturnAccountID);
            parameters.Add("@PurchaseAccountID", entity.PurchaseAccountID);
            parameters.Add("@PurchaseReturnAccountID", entity.PurchaseReturnAccountID);
            parameters.Add("@SalesDiscountAccountID", entity.SalesDiscountAccountID);
            //parameters.Add("@SalesDiscountAccountID", entity.SalesDiscountAccountID);
            //parameters.Add("@SalesDiscount1AccountID", entity.SalesDiscount1AccountID);
            //parameters.Add("@SalesDiscount2AccountID", entity.SalesDiscount2AccountID);
            //parameters.Add("@SalesDiscount3AccountID", entity.SalesDiscount3AccountID);
            //parameters.Add("@SalesDiscount4AccountID", entity.SalesDiscount4AccountID);
            //parameters.Add("@SalesDiscount5AccountID", entity.SalesDiscount5AccountID);
            parameters.Add("@PurchaseDiscountAccountID", entity.PurchaseDiscountAccountID);
            parameters.Add("@OldCode", entity.OldCode);
            parameters.Add("@IsSaleable", entity.IsSaleable);
            parameters.Add("@IsPurchasable", entity.IsPurchasable);
            parameters.Add("@IsService", entity.IsService);
            parameters.Add("@ItemTag", entity.ItemTag);
            parameters.Add("@Active", entity.Active);
            parameters.Add("@CompanyID", entity.CompanyID);

            parameters.Add("@ConsumptionAccountID", entity.ConsumptionAccountID);
            parameters.Add("@COGSAccountID", entity.COGSAccountID);
            parameters.Add("@TransitAccountID", entity.TransitAccountID);
            parameters.Add("@BuyUOMID", entity.BuyUOMID);
            parameters.Add("@SellUOMID", entity.SellUOMID);
            parameters.Add("@StoreUOMID", entity.StoreUOMID);
            parameters.Add("@BuytoStoreConversion", entity.BuytoStoreConversion);
            parameters.Add("@StoretoSellConversion", entity.StoretoSellConversion);
            parameters.Add("@BatchNumber", entity.BatchNumber);
            parameters.Add("@ReorderQty", entity.ReorderQty);
            parameters.Add("@ReorderLevel", entity.ReorderLevel);
            parameters.Add("@RequiredQC", entity.RequiredQC);
            parameters.Add("@FixedAssetTag", entity.FixedAssetTag);
            parameters.Add("@DefaultWarehouseID", entity.DefaultWarehouseID);
            parameters.Add("@CategoryID", entity.CategoryID);
            parameters.Add("@ClassificationID", entity.ClassificationID);
            parameters.Add("@GroupID", entity.GroupID);
            parameters.Add("@HSCode", entity.HSCode);
            parameters.Add("@QuarantineWarehouseID", entity.QuarantineWarehouseID);
            parameters.Add("@DamageWarehouseID", entity.DamageWarehouseID);
            parameters.Add("@DecimalCount", entity.DecimalCount);
            parameters.Add("@DefaultTolerance", entity.DefaultTolerance);

            parameters.Add("@CreatedUserID", entity.CreatedUserID);

            int result = connection.Execute("sp_CreateItem", parameters, commandType: CommandType.StoredProcedure);

            return result;
        }

        public bool DeleteItem(long itemId, string ipAddress)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                connection.Open();

                var parameters = new DynamicParameters();
                parameters.Add("@ItemID", itemId);

                int rowsAffected = connection.Execute("sp_DeleteItem", parameters, commandType: CommandType.StoredProcedure);

                if (rowsAffected > 0)
                {
                    return true;
                }
                return false;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<int> DeleteMultipleItem(List<long> itemIds)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                db.Open();
                using (var transaction = db.BeginTransaction())
                {
                    try
                    {
                        int totalRowsAffected = 0;
                        foreach (var itemId in itemIds)
                        {
                            string res = objgeneral.CheckDeleteValidation("ItemID", itemId, TableNameEnum.SC_tblItem.ToString());
                            if (res == "")
                            {
                                var parameters = new DynamicParameters();
                                parameters.Add("@ItemID", itemId); // SP should accept a single BankID

                                int rowsAffected = await db.ExecuteAsync(
                                    "sp_DeleteItem",
                                    parameters,
                                    transaction: transaction,
                                    commandType: CommandType.StoredProcedure);

                                totalRowsAffected += rowsAffected;
                            }
                            else
                            {
                                throw new Exception("Delete conflict");
                            }
                        }

                        transaction.Commit();
                        return totalRowsAffected;
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        #endregion

        public System.Data.DataTable GetItemTemplate()
        {
            using var connection = new SqlConnection(GetConnectionString());
            using var command = new SqlCommand("sp_GetItemTemplate", connection);
            using var adapter = new SqlDataAdapter(command);

            command.CommandType = CommandType.StoredProcedure;

            var dataTable = new System.Data.DataTable();
            adapter.Fill(dataTable);

            return dataTable;
        }

        public async Task<ApiResponse> UploadItemData(System.Data.DataTable dataTable, int companyId, int userid)
        {
            ApiResponse response = new ApiResponse();
            try
            {
                var validationResults = new List<string>();
                response = ValidateData(dataTable);

                if (response != null && response.StatusCode != StatusCodes.Status200OK)
                {
                    return response;
                }

                //GetSafeID

            }
            catch (Exception ex)
            {

            }
            try
            {
                response.MessageStatus = "Success";
                response.StatusCode = 200;
                response.Data = "Party successfully imported.";
                response.Message = "Party Data successfully imported.";
                return response;
            }

            catch (Exception ex)
            {
                response.MessageStatus = "Error";
                response.StatusCode = 500;
                response.Data = null;
                response.Message = ex.Message;
                return response;
            }
        }

        public ApiResponse ValidateData(System.Data.DataTable dataTable)
        {
            ApiResponse response = new ApiResponse();

            response.StatusCode = 200;
            response.MessageStatus = "Success";
            response.Message = "Success";
            response.Data = "";

            // 1. Get required columns from DTO
            var requiredColumns = typeof(ItemDTO)
             .GetProperties(BindingFlags.Public | BindingFlags.Instance)
             .Where(p => p.GetCustomAttribute<RequiredAttribute>() != null)
             .Select(p => p.Name)
             .ToList();

            var fileColumns = dataTable.Columns.Cast<DataColumn>().Select(c => c.ColumnName).ToList();

            var missingCols = requiredColumns.Except(fileColumns, StringComparer.OrdinalIgnoreCase).ToList();

            if (missingCols.Any())
            {
                response.StatusCode = 400;
                response.MessageStatus = "Error";
                response.Message = $"Missing required columns: {string.Join(", ", missingCols)}";
                response.Data = missingCols;
                return response;
            }
            // 2. Check for empty values in required columns
            var rowsWithMissingValues = new List<string>();

            for (int i = 0; i < dataTable.Rows.Count; i++)
            {
                foreach (var col in requiredColumns)
                {
                    var actualCol = fileColumns.FirstOrDefault(f => string.Equals(f, col, StringComparison.OrdinalIgnoreCase));
                    if (actualCol != null)
                    {
                        var value = dataTable.Rows[i][actualCol]?.ToString();
                        //if (actualCol == "Quantity" || actualCol == "Rate" || actualCol == "Amount")
                        //{
                        //    if (string.IsNullOrWhiteSpace(value) || (value == "0"))
                        //    {
                        //        rowsWithMissingValues.Add($"Row {i + 1}, Column '{actualCol}' can't be ZERO");
                        //    }
                        //}
                        if (string.IsNullOrWhiteSpace(value))
                        {
                            rowsWithMissingValues.Add($"Row {i + 1}, Column '{actualCol}' is empty");
                        }
                    }
                }
            }

            if (rowsWithMissingValues.Any())
            {
                response.StatusCode = 400;
                response.MessageStatus = "Error";
                response.Message = "Required fields can not contain empty or zero values.";
                response.Data = rowsWithMissingValues;
                return response;
            }

            //ID check otherwise createID  

            return response;
        }

        private long GetIdSafe(DataTable table, DataRow row, string columnName, int lineNumber, List<string> errorList)
        {
            string name = row[columnName]?.ToString()?.Trim();
            int columnNumber = table.Columns.IndexOf(columnName) + 1;

            if (string.IsNullOrEmpty(name) || name == "0")
                return 0;

            try
            {
                long id = 0;

                switch (columnName)
                {
                    case var col when col.Contains("ItemType", StringComparison.OrdinalIgnoreCase):
                        id = _typeRepository.GetItemTypeByName(name).Result.TypeID;
                        if (id == 0)
                        {
                            SC_tblItemType type = new SC_tblItemType();
                            type.TypeName = name;                             
                            _typeRepository.CreateType(type);
                        }   
                         
                        return id;

                    //case var col when col.Contains("BranchName", StringComparison.OrdinalIgnoreCase):
                    //    id = _branchRepo.GetBranchByName(name);
                    //    if (id == 0) throw new Exception("Branch not found");
                    //    return id;

                    //case var col when col.Contains("PartyName", StringComparison.OrdinalIgnoreCase):
                    //    id = _partyRepo.GetPartyIdFromName(name);
                    //    if (id == 0) throw new Exception("Party Name not found");
                    //    return id;

                    //case var col when col.Contains("PaymentTerm", StringComparison.OrdinalIgnoreCase):
                    //    id = _paymentTerm.GetPaymentTermByName(name);
                    //    if (id == 0) throw new Exception("Payment Term not found");
                    //    return id;

                    //case var col when col.Contains("PaymentMode", StringComparison.OrdinalIgnoreCase):
                    //    id = _paymentMode.GetPaymentModeByName(name);
                    //    if (id == 0) throw new Exception("Payment Mode not found");
                    //    return id;

                    //case var col when col.Contains("CurrencyName", StringComparison.OrdinalIgnoreCase):
                    //    id = _currRepo.GetCurrencyByName(name);
                    //    if (id == 0) throw new Exception("Currency not found");
                    //    return id;

                    //case var col when col.Contains("ItemName", StringComparison.OrdinalIgnoreCase):
                    //    id = _itemRepo.GetItemIDFromName(name);
                    //    if (id == 0) throw new Exception("Item not found");
                    //    return id;

                    //case var col when col.Contains("CostCenter", StringComparison.OrdinalIgnoreCase):
                    //    id = _costCenterRepo.GetCostCenterByName(name);
                    //    if (id == 0) throw new Exception("Cost Center not found");
                    //    return id;

                    //case var col when col.Contains("ProjectName", StringComparison.OrdinalIgnoreCase):
                    //    id = _projectRepository.GetProjectByName(name);
                    //    if (id == 0) throw new Exception("Project not found");
                    //    return id;

                    //case var col when col.Contains("TaxName", StringComparison.OrdinalIgnoreCase):
                    //    id = _taxRepo.getTaxByName(name, "SI");
                    //    if (id == 0) throw new Exception("Tax not found");
                    //    return id;

                    default:
                        throw new Exception("Unknown column for lookup");
                }
            }
            catch (Exception ex)
            {
                string rawValue = row[columnName]?.ToString() ?? "NULL";
                string errorMsg = $"[Row {lineNumber}, Col {columnNumber}] Column: '{columnName}', Value: '{rawValue}' → {ex.Message}";
                errorList.Add(errorMsg);
                Console.WriteLine(errorMsg);
                return 0;
            }
        }
    }
}
