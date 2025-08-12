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
    public class StocktypeRepository
    {
        private readonly string _connectionString;
        private readonly clsGeneralFunction objgeneral;

        public StocktypeRepository(clsGeneralFunction general)
        {
            objgeneral = general;
            _connectionString = GetConnectionString();
        }

        #region ----------- Stocktype Setup ------------

        public async Task<StockTypeListResult> GetStocktypes(SC_tblStockTypeFilter filter)
        {
            using var connection = new SqlConnection(_connectionString);
            connection.Open();
            var parameters = new DynamicParameters();
            parameters.Add("@StocktypeName", filter.StocktypeName);
            parameters.Add("@Active", filter.Active);
            parameters.Add("@PageNumber", filter.PageNumber <= 0 ? 1 : filter.PageNumber);
            parameters.Add("@PageSize", filter.PageSize <= 0 ? 10 : filter.PageSize);
            parameters.Add("@TotalCount", dbType: DbType.Int32, direction: ParameterDirection.Output);

            var list = (await connection.QueryAsync<SC_tblStockType>(
                "sp_SC_GetStocktypes",
                parameters,
                commandType: CommandType.StoredProcedure
            )).ToList();

            int totalCount = parameters.Get<int>("@TotalCount");

            return new StockTypeListResult
            {
                Stocktypes = list,
                TotalCount = totalCount
            };
        }

        public async Task<SC_tblStockType> GetStocktypeById(long id)
        {
            using IDbConnection db = new SqlConnection(_connectionString);
            var parameters = new DynamicParameters();
            parameters.Add("@StocktypeID", id);

            return db.QueryFirstOrDefault<SC_tblStockType>(
                "sp_SC_GetStocktypeByID",
                parameters,
                commandType: CommandType.StoredProcedure);
        }

        public async Task<long> CreateStocktype(SC_tblStockType stocktype)
        {
            using IDbConnection db = new SqlConnection(_connectionString);
            int newId = GetMaxID("SC_tblStocktype", "StocktypeID");
            stocktype.StocktypeID = newId;

            var parameters = new DynamicParameters();
            parameters.Add("@StocktypeID", stocktype.StocktypeID);
            parameters.Add("@StocktypeName", stocktype.StocktypeName);
            parameters.Add("@Active", stocktype.Active);
            parameters.Add("@CompanyID", stocktype.CompanyID);
            parameters.Add("@CreatedUserID", stocktype.CreatedUserID);
            parameters.Add("@ModifiedUserID", stocktype.ModifiedUserID);

            await db.ExecuteAsync("sp_SC_CreateStocktype", parameters, commandType: CommandType.StoredProcedure);
            return newId;
        }

        public async Task<int> UpdateStocktype(SC_tblStockType stocktype)
        {
            using IDbConnection db = new SqlConnection(_connectionString);
            var parameters = new DynamicParameters();
            parameters.Add("@StocktypeID", stocktype.StocktypeID);
            parameters.Add("@StocktypeName", stocktype.StocktypeName);
            parameters.Add("@Active", stocktype.Active);
            parameters.Add("@CompanyID", stocktype.CompanyID);
            parameters.Add("@ModifiedDate", stocktype.ModifiedDate);
            parameters.Add("@ModifiedUserID", stocktype.ModifiedUserID);

            return await db.ExecuteAsync("sp_SC_UpdateStocktype", parameters, commandType: CommandType.StoredProcedure);
        }

        public async Task<int> DeleteStocktype(long stocktypeID)
        {
            using IDbConnection db = new SqlConnection(_connectionString);
            var parameters = new DynamicParameters();
            parameters.Add("@StocktypeID", stocktypeID);

            return await db.ExecuteAsync("sp_SC_DeleteStocktype", parameters, commandType: CommandType.StoredProcedure);
        }

        public async Task<int> DeleteMultipleStocktype(List<long> stocktypeIds)
        {
            using IDbConnection db = new SqlConnection(_connectionString);
            db.Open();
            using var transaction = db.BeginTransaction();
            try
            {
                int totalRowsAffected = 0;
                foreach (var id in stocktypeIds)
                {
                    string validation = objgeneral.CheckDeleteValidation("StocktypeID", id, TableNameEnum.SC_tblStockType.ToString());

                    if (string.IsNullOrEmpty(validation))
                    {
                        var parameters = new DynamicParameters();
                        parameters.Add("@StocktypeID", id);

                        int rowsAffected = await db.ExecuteAsync(
                            "sp_SC_DeleteStocktype",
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

        #endregion
    }
}
