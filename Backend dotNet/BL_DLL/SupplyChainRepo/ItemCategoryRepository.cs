using System;
using System.Collections.Generic;
using System.Linq;
using System.Data.SqlClient;
using System.Text;
using System.Threading.Tasks;
using static ERP_BLL.Classes.clsGeneralFunction;
using ERP_BLL.Classes;
using Dapper;
using MODELS_DLL.Models;
using System.Data;

namespace BL_DLL.SupplyChainRepo
{
    public class ItemCategoryRepository
    {
        private readonly clsGeneralFunction objgeneral;

        public ItemCategoryRepository(clsGeneralFunction general)
        {
            objgeneral = general;
        }
        #region -------------------ProductCategory Setup--------------------
        public async Task<ItemCategoryListResult> GetPrdCategories(ItemCategoryFilter filter)
        {
            using (var db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@CompanyID", filter.CompanyID);
                parameters.Add("@CategoryCode", filter.CategoryCode);
                parameters.Add("@CategoryName", filter.CategoryName);
                parameters.Add("@Active", filter.Active);
                parameters.Add("@PageNumber", filter.PageNumber);
                parameters.Add("@PageSize", filter.PageSize);
                parameters.Add("@TotalCount", dbType: DbType.Int32, direction: ParameterDirection.Output);

                var list = (await db.QueryAsync<SC_tblItemCategory>(
                    "sp_SC_GetItemCategories",
                    parameters,
                    commandType: CommandType.StoredProcedure)).ToList();

                return new ItemCategoryListResult
                {
                    Categories = list,
                    TotalCount = parameters.Get<int>("@TotalCount")
                };
            }
        }

        public async Task<SC_tblItemCategory> GetPrdCategoryByID(long id)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@CategoryID", id);

                SC_tblItemCategory record = db.Query<SC_tblItemCategory>("sp_SC_GetItemCategoryByID", parameters, null, commandType: CommandType.StoredProcedure).FirstOrDefault();
                return record;
            }
        }
        public async Task<long> CreatePrdCategory(SC_tblItemCategory prdCategory)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                long newId = GetMaxID(TableNames.PrdCategory.TableName, TableNames.PrdCategory.PrimaryKey);
                prdCategory.CategoryID = newId;
                prdCategory.CategoryCode = GenerateTransactionID(Convert.ToInt64(FeatureTable.ProductCategory), prdCategory.CompanyID, DateTime.Now, newId, 0);
                var parameters = new DynamicParameters();
                parameters.Add("@CategoryID", newId, DbType.Int64);
                parameters.Add("@CategoryCode", prdCategory.CategoryCode);
                parameters.Add("@CategoryName", prdCategory.CategoryName);
                parameters.Add("@Active", prdCategory.Active);
                parameters.Add("@CompanyID", prdCategory.CompanyID);
                await db.ExecuteAsync("sp_SC_CreateItemCategory", parameters, commandType: CommandType.StoredProcedure);
                return newId;
            }
        }
        public async Task<int> UpdatePrdCategory(SC_tblItemCategory prdCategory)
        {
                using (IDbConnection db = new SqlConnection(GetConnectionString()))
                {
                    var parameters = new DynamicParameters();
                    parameters.Add("@CategoryID", prdCategory.CategoryID);
                    parameters.Add("@CategoryCode", prdCategory.CategoryCode);
                    parameters.Add("@CategoryName", prdCategory.CategoryName);
                    parameters.Add("@Active", prdCategory.Active);
                    parameters.Add("@CompanyID", prdCategory.CompanyID);

                    return await db.ExecuteAsync("sp_SC_UpdateItemCategory", parameters, commandType: CommandType.StoredProcedure);
                }
            }
        
        public async Task<int> DeletePrdCategory(long categoryID)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@CategoryID", categoryID);

                return await db.ExecuteAsync("sp_SC_DeleteItemCategory", parameters, commandType: CommandType.StoredProcedure);
            }
        }
        public async Task<int> DeleteMultiplePrdCategories(List<long> categoryIds)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                db.Open();
                using (var transaction = db.BeginTransaction())
                {
                    try
                    {
                        int totalRowsAffected = 0;

                        foreach (var categoryId in categoryIds)
                        {
                            string validation = objgeneral.CheckDeleteValidation("CategoryID", categoryId, TableNameEnum.SC_tblItemCategory.ToString());

                            if (string.IsNullOrEmpty(validation))
                            {
                                var parameters = new DynamicParameters();
                                parameters.Add("@CategoryID", categoryId);

                                int rowsAffected = await db.ExecuteAsync(
                                    "sp_SC_DeleteItemCategory",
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
    }
}
