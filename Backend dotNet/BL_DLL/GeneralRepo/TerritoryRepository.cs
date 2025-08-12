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
    public class TerritoryRepository
    {
        private readonly clsGeneralFunction objgeneral;
        private readonly string _connectionString;
        public TerritoryRepository(clsGeneralFunction general)
        {
            objgeneral = general;
            _connectionString = GetConnectionString();
        }

        #region -------------------Territory Setup--------------------

        public TerritoryListResult GetTerritories(int companyId, TerritoryFilter filter)
        {
            using var connection = new SqlConnection(_connectionString);
            connection.Open();

            var parameters = new DynamicParameters();
            parameters.Add("@CompanyID", companyId);
            parameters.Add("@TerritoryName", filter.TerritoryName);
            parameters.Add("@Zone", filter.Zone);
            parameters.Add("@BranchName", filter.BranchName);
            parameters.Add("@Active", filter.Active);
            parameters.Add("@PageNumber", filter.PageNumber);
            parameters.Add("@PageSize", filter.PageSize);
            parameters.Add("@TotalCount", dbType: DbType.Int32, direction: ParameterDirection.Output);

            var list = connection.Query<GEN_tblTerritory>(
                "sp_GEN_GetTerritories",
                parameters,
                commandType: CommandType.StoredProcedure
            ).ToList();

            int totalCount = parameters.Get<int>("@TotalCount");

            return new TerritoryListResult
            {
                Territories = list,
                TotalCount = totalCount
            };
        }

        public async Task<GEN_tblTerritory> GetTerritoryByID(int id)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@TerritoryID", id);

                var record = db.Query<GEN_tblTerritory>("sp_GEN_GetTerritoryByID", parameters, commandType: CommandType.StoredProcedure).FirstOrDefault();
                return record;
            }
        }

        public async Task<int> CreateTerritory(GEN_tblTerritory territory)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                int newId = GetMaxID(TableNames.Territory.TableName, TableNames.Territory.PrimaryKey);
                territory.TerritoryID = newId;

                var parameters = new DynamicParameters();
                parameters.Add("@TerritoryID", territory.TerritoryID);
                parameters.Add("@TerritoryName", territory.TerritoryName);
                parameters.Add("@Description", territory.Description);
                parameters.Add("@ZoneID", territory.ZoneID);
                parameters.Add("@Active", territory.Active);
                parameters.Add("@CompanyID", territory.CompanyID);
                parameters.Add("@BranchID", territory.BranchID);
                parameters.Add("@CreatedDate", territory.CreatedDate);
                parameters.Add("@CreatedUserID", territory.CreatedUserID);
                parameters.Add("@ModifiedDate", territory.ModifiedDate);
                parameters.Add("@ModifiedUserID", territory.ModifiedUserID);

                await db.ExecuteAsync("sp_GEN_CreateTerritory", parameters, commandType: CommandType.StoredProcedure);
                return newId;
            }
        }

        public async Task<int> UpdateTerritory(GEN_tblTerritory territory)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@TerritoryID", territory.TerritoryID);
                parameters.Add("@TerritoryName", territory.TerritoryName);
                parameters.Add("@Description", territory.Description);
                parameters.Add("@ZoneID", territory.ZoneID);
                parameters.Add("@Active", territory.Active);
                parameters.Add("@CompanyID", territory.CompanyID);
                parameters.Add("@BranchID", territory.BranchID);
                parameters.Add("@ModifiedDate", territory.ModifiedDate);
                parameters.Add("@ModifiedUserID", territory.ModifiedUserID);

                return await db.ExecuteAsync("sp_GEN_UpdateTerritory", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<int> DeleteTerritory(int territoryID)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@TerritoryID", territoryID);

                return await db.ExecuteAsync("sp_GEN_DeleteTerritory", parameters, commandType: CommandType.StoredProcedure);
            }
        }
        public async Task<int> DeleteMultipleTerritories(List<long> territoryIds)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                db.Open();
                using (var transaction = db.BeginTransaction())
                {
                    try
                    {
                        int totalRowsAffected = 0;

                        foreach (var territoryId in territoryIds)
                        {
                            string validation = objgeneral.CheckDeleteValidation("TerritoryID", territoryId, TableNameEnum.GEN_tblTerritory.ToString());

                            if (string.IsNullOrEmpty(validation))
                            {
                                var parameters = new DynamicParameters();
                                parameters.Add("@TerritoryID", territoryId);

                                int rowsAffected = await db.ExecuteAsync(
                                    "sp_GEN_DeleteTerritory",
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
