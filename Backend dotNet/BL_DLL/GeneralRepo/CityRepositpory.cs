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
using DocumentFormat.OpenXml.Wordprocessing;

namespace BL_DLL.GeneralRepo
{
    public class CityRepository
    {
        private readonly string _connectionString;
        private readonly clsGeneralFunction objgeneral;

        public CityRepository(clsGeneralFunction general)
        {
            objgeneral = general;
            _connectionString = GetConnectionString();
        }

        #region -------------------City Setup--------------------

        public async Task<CityListResult> GetCities(int companyId, CityFilter filter)
        {
            using (var db = new SqlConnection(_connectionString))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@CompanyID", companyId);
                parameters.Add("@CityName", filter.CityName);
                parameters.Add("@Territory", filter.Territory);
                parameters.Add("@BranchName", filter.BranchName);
                parameters.Add("@Active", filter.Active);
                parameters.Add("@PageNumber", filter.PageNumber);
                parameters.Add("@PageSize", filter.PageSize);
                parameters.Add("@TotalCount", dbType: DbType.Int32, direction: ParameterDirection.Output);

                var list = (await db.QueryAsync<GEN_tblCity>("sp_GEN_GetCities", parameters, commandType: CommandType.StoredProcedure)).ToList();

                return new CityListResult
                {
                    Cities = list,
                    TotalCount = parameters.Get<int>("@TotalCount")
                };
            }
        }

        public async Task<GEN_tblCity> GetCityByID(int id)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@CityID", id);

                var record = db.Query<GEN_tblCity>("sp_GEN_GetCityByID", parameters, commandType: CommandType.StoredProcedure).FirstOrDefault();
                return record;
            }
        }

        public async Task<int> CreateCity(GEN_tblCity city)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                int newId = GetMaxID(TableNames.City.TableName, TableNames.City.PrimaryKey);
                city.CityID = newId;

                var parameters = new DynamicParameters();
                parameters.Add("@CityID", city.CityID);
                parameters.Add("@CityName", city.CityName);
                parameters.Add("@Description", city.Description);
                parameters.Add("@TerritoryID", city.TerritoryID);
                parameters.Add("@Active", city.Active);
                parameters.Add("@CompanyID", city.CompanyID);
                parameters.Add("@BranchID", city.BranchID);
                parameters.Add("@CreatedDate", city.CreatedDate);
                parameters.Add("@CreatedUserID", city.CreatedUserID);
                parameters.Add("@ModifiedDate", city.ModifiedDate);
                parameters.Add("@ModifiedUserID", city.ModifiedUserID);

                await db.ExecuteAsync("sp_GEN_CreateCity", parameters, commandType: CommandType.StoredProcedure);
                return newId;
            }
        }

        public async Task<int> UpdateCity(GEN_tblCity city)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@CityID", city.CityID);
                parameters.Add("@CityName", city.CityName);
                parameters.Add("@Description", city.Description);
                parameters.Add("@TerritoryID", city.TerritoryID);
                parameters.Add("@Active", city.Active);
                parameters.Add("@CompanyID", city.CompanyID);
                parameters.Add("@BranchID", city.BranchID);
                parameters.Add("@ModifiedDate", city.ModifiedDate);
                parameters.Add("@ModifiedUserID", city.ModifiedUserID);

                return await db.ExecuteAsync("sp_GEN_UpdateCity", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<int> DeleteCity(int cityID)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@CityID", cityID);

                return await db.ExecuteAsync("sp_GEN_DeleteCity", parameters, commandType: CommandType.StoredProcedure);
            }
        }
        public async Task<int> DeleteMultipleCities(List<int> cityIds)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                db.Open();
                using (var transaction = db.BeginTransaction())
                {
                    try
                    {
                        int totalRowsAffected = 0;

                        foreach (var cityId in cityIds)
                        {
                            string validation = objgeneral.CheckDeleteValidation("CityID", cityId, TableNameEnum.GEN_tblCity.ToString());

                            if (string.IsNullOrEmpty(validation))
                            {
                                var parameters = new DynamicParameters();
                                parameters.Add("@CityID", cityId);

                                int rowsAffected = await db.ExecuteAsync(
                                    "sp_GEN_DeleteCity",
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
