using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using ERP_BLL.Classes;
using MODELS_DLL.Models;
using static ERP_BLL.Classes.clsGeneralFunction;

namespace BL_DLL.SupplyChainRepo
{
    public partial class WarehouseRepository
    {
        private readonly clsGeneralFunction objgeneral;
        private readonly string _connectionString;

        public WarehouseRepository(clsGeneralFunction general)
        {
            objgeneral = general;
            _connectionString = GetConnectionString();
        }
        #region -------------------Warehouse Setup--------------------

        public async Task<WarehouseListResult> GetWarehouses(WareHouseFilter filter)
        {
            using (var db = new SqlConnection(_connectionString))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@CompanyID", filter.CompanyID);
                parameters.Add("@WarehouseName", filter.WarehouseName);
                parameters.Add("@Active", filter.Active);
                parameters.Add("@ExpiryWHTag", filter.ExpiryWHTag);
                parameters.Add("@DamageWHTag", filter.DamageWHTag);
                parameters.Add("@PageNumber", filter.PageNumber);
                parameters.Add("@PageSize", filter.PageSize);
                parameters.Add("@TotalCount", dbType: DbType.Int32, direction: ParameterDirection.Output);

                var list = (await db.QueryAsync<SC_tblWarehouse>("sp_SC_GetWarehouses", parameters, commandType: CommandType.StoredProcedure)).ToList();

                return new WarehouseListResult
                {
                    Warehouses = list,
                    TotalCount = parameters.Get<int>("@TotalCount")
                };
            }
        }
        public async Task<SC_tblWarehouse> GetWarehouseByID(long id)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@WarehouseID", id);

                SC_tblWarehouse record = db.Query<SC_tblWarehouse>("sp_SC_GetWarehouseByID", parameters, null, commandType: CommandType.StoredProcedure).FirstOrDefault();
                return record;
            }
        }
        public async Task<long> CreateWarehouse(SC_tblWarehouse warehouse)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                long newId = GetMaxID(TableNames.Warehouse.TableName, TableNames.Warehouse.PrimaryKey);
                warehouse.WarehouseID = newId;

               
                if (warehouse.CreatedDate == DateTime.MinValue)
                {
                    warehouse.CreatedDate = DateTime.Now;
                }

                var parameters = new DynamicParameters();
                parameters.Add("@WarehouseID", newId, DbType.Int64);
                parameters.Add("@WarehouseName", warehouse.WarehouseName);
                parameters.Add("@Active", warehouse.Active);
                parameters.Add("@ExpiryWHTag", warehouse.ExpiryWHTag);
                parameters.Add("@DamageWHTag", warehouse.DamageWHTag);
                parameters.Add("@CompanyID", warehouse.CompanyID);
                parameters.Add("@BranchID", warehouse.BranchID);
                parameters.Add("@Address", warehouse.Address);
                parameters.Add("@OldCode", warehouse.OldCode);
                parameters.Add("@SubWarehouseTag", warehouse.SubWarehouseTag);
     
                parameters.Add("@CreatedUserID", warehouse.CreatedUserID);
                parameters.Add("@ModifiedUserID", warehouse.ModifiedUserID);

                await db.ExecuteAsync("sp_SC_CreateWarehouse", parameters, commandType: CommandType.StoredProcedure);
                return newId;
            }
        }

        public async Task<int> UpdateWarehouse(SC_tblWarehouse warehouse)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@WarehouseID", warehouse.WarehouseID);
                parameters.Add("@WarehouseName", warehouse.WarehouseName);
                parameters.Add("@Active", warehouse.Active);
                parameters.Add("@ExpiryWHTag", warehouse.ExpiryWHTag);
                parameters.Add("@DamageWHTag", warehouse.DamageWHTag);
                parameters.Add("@DamageWHTag", warehouse.DamageWHTag);
                parameters.Add("@CompanyID", warehouse.CompanyID);
                parameters.Add("@BranchID", warehouse.BranchID);
                parameters.Add("@Address", warehouse.Address);
                parameters.Add("@OldCode", warehouse.OldCode);
                parameters.Add("@SubWarehouseTag", warehouse.SubWarehouseTag);
                parameters.Add("@CreatedUserID", warehouse.CreatedUserID);
                parameters.Add("@ModifiedUserID", warehouse.ModifiedUserID);

                return await db.ExecuteAsync("sp_SC_UpdateWarehouse", parameters, commandType: CommandType.StoredProcedure);
            }
        }
        public async Task<int> DeleteWarehouse(long warehouseID)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@WarehouseID", warehouseID);

                return await db.ExecuteAsync("sp_SC_DeleteWarehouse", parameters, commandType: CommandType.StoredProcedure);
            }
        }
        public async Task<int> DeleteMultipleWarehouses(List<long> warehouseIds)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                db.Open();
                using (var transaction = db.BeginTransaction())
                {
                    try
                    {
                        int totalRowsAffected = 0;

                        foreach (var warehouseId in warehouseIds)
                        {
                            string validation = objgeneral.CheckDeleteValidation("WarehouseID", warehouseId, TableNameEnum.SC_tblWarehouse.ToString());

                            if (string.IsNullOrEmpty(validation))
                            {
                                var parameters = new DynamicParameters();
                                parameters.Add("@WarehouseID", warehouseId);

                                int rowsAffected = await db.ExecuteAsync(
                                    "sp_SC_DeleteWarehouse",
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
