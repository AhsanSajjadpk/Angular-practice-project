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
    public class ZoneRepository
    {
        private readonly string _connectionString;
        private readonly clsGeneralFunction objgeneral;

        public ZoneRepository(clsGeneralFunction general)
        {
            objgeneral = general;
            _connectionString = GetConnectionString();
        }

        #region -------------------Zone Setup--------------------

        public async Task<ZoneListResult> GetZones(int companyId, ZoneFilter filter)
        {
            using (var db = new SqlConnection(_connectionString))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@CompanyID", companyId);
                parameters.Add("@ZoneName", filter.ZoneName);
                parameters.Add("@RegionName", filter.Region);
                parameters.Add("@BranchName", filter.BranchName);
                parameters.Add("@Active", filter.Active);
                parameters.Add("@PageNumber", filter.PageNumber);
                parameters.Add("@PageSize", filter.PageSize);
                parameters.Add("@TotalCount", dbType: DbType.Int32, direction: ParameterDirection.Output);

                var list = (await db.QueryAsync<GEN_tblZone>("sp_GEN_GetZones", parameters, commandType: CommandType.StoredProcedure)).ToList();

                return new ZoneListResult
                {
                    Zones = list,
                    TotalCount = parameters.Get<int>("@TotalCount")
                };
            }
        }


        public async Task<GEN_tblZone> GetZoneByID(int id)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@ZoneID", id);

                var record = db.Query<GEN_tblZone>("sp_GEN_GetZoneByID", parameters, commandType: CommandType.StoredProcedure).FirstOrDefault();
                return record;
            }
        }

        public async Task<int> CreateZone(GEN_tblZone zone)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                int newId = GetMaxID(TableNames.Zone.TableName, TableNames.Zone.PrimaryKey);
                zone.ZoneID = newId;

                var parameters = new DynamicParameters();
                parameters.Add("@ZoneID", zone.ZoneID);
                parameters.Add("@ZoneName", zone.ZoneName);
                parameters.Add("@Description", zone.Description);
                parameters.Add("@RegionID", zone.RegionID);
                parameters.Add("@Active", zone.Active);
                parameters.Add("@CompanyID", zone.CompanyID);
                parameters.Add("@BranchID", zone.BranchID);
                parameters.Add("@CreatedDate", zone.CreatedDate);
                parameters.Add("@CreatedUserID", zone.CreatedUserID);
                parameters.Add("@ModifiedDate", zone.ModifiedDate);
                parameters.Add("@ModifiedUserID", zone.ModifiedUserID);

                await db.ExecuteAsync("sp_GEN_CreateZone", parameters, commandType: CommandType.StoredProcedure);
                return newId;
            }
        }

        public async Task<int> UpdateZone(GEN_tblZone zone)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@ZoneID", zone.ZoneID);
                parameters.Add("@ZoneName", zone.ZoneName);
                parameters.Add("@Description", zone.Description);
                parameters.Add("@RegionID", zone.RegionID);
                parameters.Add("@Active", zone.Active);
                parameters.Add("@CompanyID", zone.CompanyID);
                parameters.Add("@BranchID", zone.BranchID);
                parameters.Add("@ModifiedDate", zone.ModifiedDate);
                parameters.Add("@ModifiedUserID", zone.ModifiedUserID);

                return await db.ExecuteAsync("sp_GEN_UpdateZone", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<int> DeleteZone(int zoneID)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@ZoneID", zoneID);

                return await db.ExecuteAsync("sp_GEN_DeleteZone", parameters, commandType: CommandType.StoredProcedure);
            }
        }
        public async Task<int> DeleteMultipleZone(List<long> zoneIds)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                db.Open();
                using (var transaction = db.BeginTransaction())
                {
                    try
                    {
                        int totalRowsAffected = 0;

                        foreach (var zoneId in zoneIds)
                        {
                            string validation = objgeneral.CheckDeleteValidation("ZoneID", zoneId, TableNameEnum.GEN_tblZone.ToString());

                            if (string.IsNullOrEmpty(validation))
                            {
                                var parameters = new DynamicParameters();
                                parameters.Add("@ZoneID", zoneId);

                                int rowsAffected = await db.ExecuteAsync(
                                    "sp_GEN_DeleteZone",
                                    parameters,
                                    transaction: transaction,
                                    commandType: CommandType.StoredProcedure
                                );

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
