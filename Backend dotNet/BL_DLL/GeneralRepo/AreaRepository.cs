using System;
using System.Collections.Generic;
using System.Linq;
using System.Data.SqlClient;
using System.Threading.Tasks;
using static ERP_BLL.Classes.clsGeneralFunction;
using ERP_BLL.Classes;
using Dapper;
using System.Data;
using MODELS_DLL.Models;

namespace BL_DLL.GeneralRepo
{
    public class AreaRepository
    {
        private readonly clsGeneralFunction objgeneral;
        private readonly string _connectionString;
        public AreaRepository(clsGeneralFunction general)
        {
            objgeneral = general;
            _connectionString = GetConnectionString(); ;
        }

        #region -------------------Area Setup--------------------

        public async Task<AreaListResult> GetAreas(int companyId, AreaFilter filter)
        {
            using (var db = new SqlConnection(_connectionString))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@CompanyID", companyId);
                parameters.Add("@AreaName", filter.AreaName);
                parameters.Add("@BranchName", filter.BranchName);
                parameters.Add("@Active", filter.Active);
                parameters.Add("@PageNumber", filter.PageNumber);
                parameters.Add("@PageSize", filter.PageSize);
                parameters.Add("@TotalCount", dbType: DbType.Int32, direction: ParameterDirection.Output);

                var list = (await db.QueryAsync<GEN_tblArea>(
                    "sp_GEN_GetAreas", parameters, commandType: CommandType.StoredProcedure)).ToList();

                return new AreaListResult
                {
                    Areas = list,
                    TotalCount = parameters.Get<int>("@TotalCount")
                };
            }
        }


        public async Task<GEN_tblArea> GetAreaByID(int id)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@AreaID", id);

                var record = db.Query<GEN_tblArea>("sp_GEN_GetAreaByID", parameters, commandType: CommandType.StoredProcedure).FirstOrDefault();
                return record;
            }
        }

        public async Task<int> CreateArea(GEN_tblArea area)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                int newId = GetMaxID(TableNames.Area.TableName, TableNames.Area.PrimaryKey);
                area.AreaID = newId;

                var parameters = new DynamicParameters();
                parameters.Add("@AreaID", area.AreaID);
                parameters.Add("@AreaName", area.AreaName);
                parameters.Add("@Description", area.Description);
                parameters.Add("@CityID", area.CityID);
                parameters.Add("@Active", area.Active);
                parameters.Add("@CompanyID", area.CompanyID);
                parameters.Add("@BranchID", area.BranchID);
                parameters.Add("@CreatedDate", area.CreatedDate);
                parameters.Add("@CreatedUserID", area.CreatedUserID);
                parameters.Add("@ModifiedDate", area.ModifiedDate);
                parameters.Add("@ModifiedUserID", area.ModifiedUserID);

                await db.ExecuteAsync("sp_GEN_CreateArea", parameters, commandType: CommandType.StoredProcedure);
                return newId;
            }
        }

        public async Task<int> UpdateArea(GEN_tblArea area)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@AreaID", area.AreaID);
                parameters.Add("@AreaName", area.AreaName);
                parameters.Add("@Description", area.Description);
                parameters.Add("@CityID", area.CityID);
                parameters.Add("@Active", area.Active);
                parameters.Add("@CompanyID", area.CompanyID);
                parameters.Add("@BranchID", area.BranchID);
                parameters.Add("@ModifiedDate", area.ModifiedDate);
                parameters.Add("@ModifiedUserID", area.ModifiedUserID);

                return await db.ExecuteAsync("sp_GEN_UpdateArea", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<int> DeleteArea(int areaID)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@AreaID", areaID);

                return await db.ExecuteAsync("sp_GEN_DeleteArea", parameters, commandType: CommandType.StoredProcedure);
            }
        }
        public async Task<int> DeleteMultipleAreas(List<int> areaIds)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                db.Open();
                using (var transaction = db.BeginTransaction())
                {
                    try
                    {
                        int totalRowsAffected = 0;

                        foreach (var areaId in areaIds)
                        {
                            string validation = objgeneral.CheckDeleteValidation("AreaID", areaId, TableNameEnum.GEN_tblArea.ToString());

                            if (string.IsNullOrEmpty(validation))
                            {
                                var parameters = new DynamicParameters();
                                parameters.Add("@AreaID", areaId);

                                int rowsAffected = await db.ExecuteAsync(
                                    "sp_GEN_DeleteArea",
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
