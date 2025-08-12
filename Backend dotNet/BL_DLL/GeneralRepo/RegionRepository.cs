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
    public class RegionRepository
    {
        private readonly string _connectionString;
        private readonly clsGeneralFunction objgeneral;

        public RegionRepository(clsGeneralFunction general)
        {
            objgeneral = general;
            _connectionString = GetConnectionString();
        }

        #region -------------------Region Setup--------------------

        public async Task<RegionListResult> GetRegions(int companyId, RegionFilter filter)
        {
            using var connection = new SqlConnection(_connectionString);
            connection.Open();
            var parameters = new DynamicParameters();
                parameters.Add("@CompanyID", companyId);
                parameters.Add("@Active", filter.Active);
                parameters.Add("@PageNumber", filter.PageNumber);
                parameters.Add("@PageSize", filter.PageSize);
               parameters.Add("@TotalCount", dbType: DbType.Int32, direction: ParameterDirection.Output); 
            var list = (await connection.QueryAsync<GEN_tblRegion>(
                 "sp_GEN_GetRegions",
                 parameters,
                 commandType: CommandType.StoredProcedure
             )).ToList();

                int totalCount = parameters.Get<int>("@TotalCount");

                return new RegionListResult
                {
                    Region = list,
                    TotalCount = totalCount
                }; }

        public async Task<GEN_tblRegion> GetRegionByID(int id)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@RegionID", id);

                var record = db.Query<GEN_tblRegion>("sp_GEN_GetRegionByID", parameters, commandType: CommandType.StoredProcedure).FirstOrDefault();
                return record;
            }
        }

        public async Task<int> CreateRegion(GEN_tblRegion region)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                int newId = GetMaxID(TableNames.Region.TableName, TableNames.Region.PrimaryKey);
                region.RegionID = newId;

                var parameters = new DynamicParameters();
                parameters.Add("@RegionID", region.RegionID);
                parameters.Add("@RegionName", region.RegionName);
                parameters.Add("@Description", region.Description);
                parameters.Add("@Active", region.Active);
                parameters.Add("@CountryID", region.CountryID);
                parameters.Add("@CityID", region.CityID);
                parameters.Add("@CompanyID", region.CompanyID);
                parameters.Add("@BranchID", region.BranchID);
                parameters.Add("@CreatedDate", region.CreatedDate);
                parameters.Add("@CreatedUserID", region.CreatedUserID);
                parameters.Add("@ModifiedDate", region.ModifiedDate);
                parameters.Add("@ModifiedUserID", region.ModifiedUserID);

                await db.ExecuteAsync("sp_GEN_CreateRegion", parameters, commandType: CommandType.StoredProcedure);
                return newId;
            }
        }

        public async Task<int> UpdateRegion(GEN_tblRegion region)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@RegionID", region.RegionID);
                parameters.Add("@RegionName", region.RegionName);
                parameters.Add("@Description", region.Description);
                parameters.Add("@Active", region.Active);
                parameters.Add("@CountryID", region.CountryID);
                parameters.Add("@CityID", region.CityID);
                parameters.Add("@CompanyID", region.CompanyID);
                parameters.Add("@BranchID", region.BranchID);
                parameters.Add("@ModifiedDate", region.ModifiedDate);
                parameters.Add("@ModifiedUserID", region.ModifiedUserID);

                return await db.ExecuteAsync("sp_GEN_UpdateRegion", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<int> DeleteRegion(int regionID)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@RegionID", regionID);

                return await db.ExecuteAsync("sp_GEN_DeleteRegion", parameters, commandType: CommandType.StoredProcedure);
            }
        }
        public async Task<int> DeleteMultipleRegion(List<long> regionIds)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                db.Open();
                using (var transaction = db.BeginTransaction())
                {
                    try
                    {
                        int totalRowsAffected = 0;

                        foreach (var regionId in regionIds)
                        {
                            string validation = objgeneral.CheckDeleteValidation("RegionID", regionId, TableNameEnum.GEN_tblRegion.ToString());

                            if (string.IsNullOrEmpty(validation))
                            {
                                var parameters = new DynamicParameters();
                                parameters.Add("@RegionID", regionId);

                                int rowsAffected = await db.ExecuteAsync(
                                    "sp_GEN_DeleteRegion", parameters,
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
