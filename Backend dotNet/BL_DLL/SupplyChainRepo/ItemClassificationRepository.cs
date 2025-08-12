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
    public class ItemClassificationRepository
    {
        private readonly clsGeneralFunction objgeneral;

        public ItemClassificationRepository(clsGeneralFunction general)
        {
            objgeneral = general;
        }
        #region -------------------ProductClassification Setup--------------------
        public async Task<ItemClassificationListResult> GetPrdClassifications(ItemClassificationFilter filter)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@CompanyID", filter.CompanyID);
                parameters.Add("@ClassificationCode", filter.ClassificationCode);
                parameters.Add("@ClassificationName", filter.ClassificationName);
                parameters.Add("@Active", filter.Active);
                parameters.Add("@PageNumber", filter.PageNumber);
                parameters.Add("@PageSize", filter.PageSize);
                parameters.Add("@TotalCount", dbType: DbType.Int32, direction: ParameterDirection.Output);

                var list = (await db.QueryAsync<SC_tblItemClassification>(
                    "sp_SC_GetItemClassifications", parameters, commandType: CommandType.StoredProcedure)).ToList();

                int totalCount = parameters.Get<int>("@TotalCount");

                return new ItemClassificationListResult
                {
                    Classifications = list,
                    TotalCount = totalCount
                };
            }
        }


        public async Task<SC_tblItemClassification> GetPrdClassificationByID(long id)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@ClassificationID", id);

                SC_tblItemClassification record = db.Query<SC_tblItemClassification>("sp_SC_GetItemClassificationByID", parameters, null, commandType: CommandType.StoredProcedure).FirstOrDefault();
                return record;
            }
        }
        public async Task<long> CreatePrdClassification(SC_tblItemClassification prdClassification)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                long newId = GetMaxID(TableNames.PrdClassification.TableName, TableNames.PrdClassification.PrimaryKey);
                prdClassification.ClassificationID = newId;
                prdClassification.ClassificationCode = GenerateTransactionID(Convert.ToInt64(FeatureTable.ItemClassification), prdClassification.CompanyID, DateTime.Now, newId, 0);
                var parameters = new DynamicParameters();
                parameters.Add("@ClassificationID", newId, DbType.Int64);
                parameters.Add("@ClassificationCode", prdClassification.ClassificationCode);
                parameters.Add("@ClassificationName", prdClassification.ClassificationName);
                parameters.Add("@Active", prdClassification.Active);
                parameters.Add("@CompanyID", prdClassification.CompanyID);
                await db.ExecuteAsync("sp_SC_CreateItemClassification", parameters, commandType: CommandType.StoredProcedure);
                return newId;
            }
        }
        public async Task<int> UpdatePrdClassifciation(SC_tblItemClassification prdClassification)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@ClassificationID", prdClassification.ClassificationID);
                parameters.Add("@ClassificationCode", prdClassification.ClassificationCode);
                parameters.Add("@ClassificationName", prdClassification.ClassificationName);
                parameters.Add("@Active", prdClassification.Active);
                parameters.Add("@CompanyID", prdClassification.CompanyID);

                return await db.ExecuteAsync("sp_SC_UpdateItemClassification", parameters, commandType: CommandType.StoredProcedure);
            }
        }
        public async Task<int> DeletePrdClassification(long classificationID)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@ClassificationID", classificationID);

                return await db.ExecuteAsync("sp_SC_DeleteItemClassification", parameters, commandType: CommandType.StoredProcedure);
            }
        }
        public async Task<int> DeleteMultipleItemClassifications(List<long> classificationIds)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                db.Open();
                using (var transaction = db.BeginTransaction())
                {
                    try
                    {
                        int totalRowsAffected = 0;

                        foreach (var classificationId in classificationIds)
                        {
                            string validation = objgeneral.CheckDeleteValidation("ClassificationID", classificationId, TableNameEnum.SC_tblItemClassification.ToString());

                            if (string.IsNullOrEmpty(validation))
                            {
                                var parameters = new DynamicParameters();
                                parameters.Add("@ClassificationID", classificationId);

                                int rowsAffected = await db.ExecuteAsync(
                                    "sp_SC_DeleteItemClassification",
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
