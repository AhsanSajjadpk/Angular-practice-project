using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Dapper;
using DocumentFormat.OpenXml.Wordprocessing;
using ERP_BLL.Classes;
using Microsoft.Extensions.Configuration;
using MODELS_DLL.Data;
using MODELS_DLL.Models;
using static ERP_BLL.Classes.clsGeneralFunction;

namespace BL_DLL.Controller.SupplyChain
{
    public class UOMRepository
    {
        private readonly clsGeneralFunction objgeneral;

        public UOMRepository(clsGeneralFunction general)
        {
            objgeneral = general;
        }
        #region -------------------UOM Setup--------------------
        public async Task<List<SC_tblUOM>> GetUOM(UOMFilter filter, int companyId)
        {
            using (var db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@CompanyID", companyId);
                parameters.Add("@UOMName", filter.UOMName);
                parameters.Add("@UOMCode", filter.UOMCode);
                parameters.Add("@Active", filter.Active);
                parameters.Add("@PageNumber", filter.PageNumber);
                parameters.Add("@PageSize", filter.PageSize == 0 ? 10 : filter.PageSize);

                var result = await db.QueryAsync<SC_tblUOM>(
                    "sp_GetUOM",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                return result.ToList();
            }
        }


        public async Task<SC_tblUOM?> GetUOMById(long id)
        {
            using var db = new SqlConnection(GetConnectionString());
            const string proc = "dbo.sp_GetUOMByID";

            var param = new DynamicParameters();
            param.Add("@UOMID", id);

            return await db.QuerySingleOrDefaultAsync<SC_tblUOM>(
                sql: proc,
                param: param,
                commandType: CommandType.StoredProcedure);
        }
        public async Task<int> updateUOM(SC_tblUOM entity)
        {
            const string proc = "dbo.sp_UpdateUOM";

            using var db = new SqlConnection(GetConnectionString());

            var p = new DynamicParameters();
            p.Add("@UOMID", entity.UOMID);
            p.Add("@UOMName", entity.UOMName);
            p.Add("@UOMCode", entity.UOMCode);
            p.Add("@Active", entity.Active);
            p.Add("@CompanyID", entity.CompanyID);
            p.Add("@ModifiedUserID", entity.ModifiedUserID);
            p.Add("@ModifiedDate", DateTime.Now);
            p.Add("@ReturnVal", dbType: DbType.Int32,
                                     direction: ParameterDirection.ReturnValue);

            await db.ExecuteAsync(
                sql: proc,
                param: p,
                commandType: CommandType.StoredProcedure);

            /* 0 → not found, 1 → row updated */
            return p.Get<int>("@ReturnVal");
        }

        public async Task<int> createUOM(SC_tblUOM entity)
        {
            int tranid = GetMaxID(TableNames.UOM.TableName, TableNames.UOM.PrimaryKey);

            entity.UOMID = tranid;
            entity.CreatedDate = DateTime.Now;
            entity.UOMCode = GenerateTransactionID(Convert.ToInt64(FeatureTable.UOM), entity.CompanyID, DateTime.Now, tranid, 0);


            const string proc = "dbo.sp_InsertUOM";

            using var db = new SqlConnection(GetConnectionString());

            var p = new DynamicParameters();
            p.Add("@UOMID", entity.UOMID);
            p.Add("@UOMCode", entity.UOMCode);
            p.Add("@UOMName", entity.UOMName);
            p.Add("@Active", entity.Active);
            p.Add("@CompanyID", entity.CompanyID);
            p.Add("@CreatedDate", entity.CreatedDate);
            p.Add("@CreatedUserID", entity.CreatedUserID);
            p.Add("@ReturnVal", dbType: DbType.Int32,
                                     direction: ParameterDirection.ReturnValue);

            await db.ExecuteAsync(
                sql: proc,
                param: p,
                commandType: CommandType.StoredProcedure);

            return p.Get<int>("@ReturnVal");
        }


        public async Task<bool> DeleteUOM(long uomId)
        {
            const string proc = "dbo.sp_DeleteUOM";

            using var db = new SqlConnection(GetConnectionString());

            var p = new DynamicParameters();
            p.Add("@UOMID", uomId);
            p.Add("@ReturnVal", dbType: DbType.Int32,
                               direction: ParameterDirection.ReturnValue);

            await db.ExecuteAsync(
                sql: proc,
                param: p,
                commandType: CommandType.StoredProcedure);

            int rows = p.Get<int>("@ReturnVal");
            return rows > 0;
        }

        public async Task<int> DeleteMultipleUOM(List<long> Ids)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                db.Open();
                using (var transaction = db.BeginTransaction())
                {
                    try
                    {
                        int totalRowsAffected = 0;
                        foreach (var id in Ids)
                        {
                            string res = objgeneral.CheckDeleteValidation("UOMID", id, TableNameEnum.SC_tblUOM.ToString());
                            if (res == "")
                            {
                                var parameters = new DynamicParameters();
                                parameters.Add("@UOMID", id);

                                int rowsAffected = await db.ExecuteAsync(
                                    "sp_DeleteUOM",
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
