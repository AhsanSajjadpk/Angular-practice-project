using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using DocumentFormat.OpenXml.Office2010.ExcelAc;
using DocumentFormat.OpenXml.Wordprocessing;
using ERP_BLL.Classes;
using Microsoft.Extensions.Configuration;
using MODELS_DLL.Data;
using MODELS_DLL.Models;
using static BL_DLL.Controller.SupplyChain.ItemRepository;
using static ERP_BLL.Classes.clsGeneralFunction;

namespace BL_DLL.Controller.SupplyChain
{
    public class TypeRepository
    {
        private readonly clsGeneralFunction objgeneral;

        public TypeRepository(clsGeneralFunction general)
        {
            objgeneral = general;
            
    }

        #region -------------------Type Setup--------------------
       
        public async Task<ITemTypeResult> GetTypes(int companyId, int roleId, ItemTypeFilter filter)
        {
            using (var db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@CompanyID", companyId);
                parameters.Add("@TypeName", string.IsNullOrEmpty(filter.TypeName) ? null : filter.TypeName);
                parameters.Add("@TypeCode", string.IsNullOrEmpty(filter.TypeCode) ? null : filter.TypeCode);
                parameters.Add("@TypePrefix", string.IsNullOrEmpty(filter.TypePrefix) ? null : filter.TypePrefix);
                parameters.Add("@Active", filter.Active);
                parameters.Add("@PageNumber", filter.PageNumber);
                parameters.Add("@PageSize", filter.PageSize);
                parameters.Add("@TotalCount", dbType: DbType.Int32, direction: ParameterDirection.Output);

                var result = await db.QueryAsync<SC_tblItemType>(
                    "sp_GetItemTypesByCompanyAndStatus",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                int totalCount = parameters.Get<int>("@TotalCount");

                return new ITemTypeResult
                {
                    ItemTypeList = result.ToList(),
                    TotalCount = totalCount
                };
            }
        }
      


        public async Task<SC_tblItemType> GetTypeById(long id)
        {
            using (var db = new SqlConnection(GetConnectionString()))
            {
                var result = await db.QueryFirstOrDefaultAsync<SC_tblItemType>(
                    "sp_GetItemTypeById",
                    new { TypeID = id },
                    commandType: CommandType.StoredProcedure
                );

                return result;
            }
        }

        public async Task<SC_tblItemType> GetItemTypeByName(string ItemType)
        {
            using (var db = new SqlConnection(GetConnectionString()))
            {
                var result = await db.QueryFirstOrDefaultAsync<SC_tblItemType>(
                    "sp_GetItemTypeByName",
                    new { ItemType = ItemType },
                    commandType: CommandType.StoredProcedure
                );

                return result;
            }
        }

        public async Task<int> UpdateType(SC_tblItemType entity)
        {
            using (var db = new SqlConnection(GetConnectionString()))
            {
                // Check if the record exists first (optional but matches your EF behavior)
                var existing = await db.QueryFirstOrDefaultAsync<SC_tblItemType>(
                    "sp_GetItemTypeById", // Assume you already created this SP
                    new { TypeID = entity.TypeID },
                    commandType: CommandType.StoredProcedure
                );

                if (existing == null)
                    return 0;

                var parameters = new DynamicParameters();
                parameters.Add("@TypeID", entity.TypeID);
                parameters.Add("@TypeCode", entity.TypeCode);
                parameters.Add("@TypePrefix", entity.TypePrefix);
                parameters.Add("@TypeName", entity.TypeName);
                parameters.Add("@Active", entity.Active);
                parameters.Add("@CompanyID", entity.CompanyID);

                var result = await db.ExecuteScalarAsync<int>(
                    "sp_UpdateItemType",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );
                return result;
            }
        }

        public async Task<int> CreateType(SC_tblItemType entity)
        {
            int newId = GetMaxID("SC_tblItemType", "TypeID");
            entity.TypeID = newId;
            entity.TypeCode = GenerateTransactionID(Convert.ToInt64(FeatureTable.ItemType), entity.CompanyID, DateTime.Now, newId, null);

            using (var db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@TypeID", entity.TypeID);
                parameters.Add("@TypeCode", entity.TypeCode);
                parameters.Add("@TypePrefix", entity.TypePrefix);
                parameters.Add("@TypeName", entity.TypeName);
                parameters.Add("@Active", entity.Active);
                parameters.Add("@CompanyID", entity.CompanyID);

                int result = await db.ExecuteScalarAsync<int>(
                    "sp_CreateItemType",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                return result;
            }
        }

        public async Task<bool> DeleteType(long typeId)
        {
            using (var db = new SqlConnection(GetConnectionString()))
            {
                db.Open();
                try
                {
                    // Get the item first (for logging purposes)
                    var entity = await db.QueryFirstOrDefaultAsync<SC_tblItemType>(
                        "sp_GetItemTypeById", // Reuse the previously created SP
                        new { TypeID = typeId },
                        commandType: CommandType.StoredProcedure
                    );

                    if (entity == null)
                        return false;

                    // Proceed to delete
                    var result = await db.ExecuteScalarAsync<int>(
                        "sp_DeleteItemTypeById",
                        new { TypeID = typeId },
                        commandType: CommandType.StoredProcedure
                    );

                    if (result == 1)
                    {
                        return true;
                    }

                    return false;
                }
                catch
                {
                    return false;
                }
            }
        }
        public async Task<int> DeleteMultipleType(List<long> Ids)
        {
            using var db = new SqlConnection(GetConnectionString());
            await db.OpenAsync();

            using var transaction = db.BeginTransaction();
            try
            {
                int totalRowsAffected = 0;

                foreach (var id in Ids)
                {
                    string res = objgeneral.CheckDeleteValidation("TypeID", id, TableNameEnum.SC_tblItemType.ToString());
                    if (string.IsNullOrEmpty(res))
                    {
                        // Pass both connection and transaction explicitly
                        var command = new CommandDefinition(
                            "sp_GetItemTypeById",
                            new { TypeID = id },
                            transaction: transaction,
                            commandType: CommandType.StoredProcedure);

                        var entity = await db.QueryFirstOrDefaultAsync<SC_tblItemType>(command);

                        if (entity != null)
                        {
                            var parameters = new DynamicParameters();
                            parameters.Add("@TypeID", id);

                            int rowsAffected = await db.ExecuteAsync(
                                "sp_DeleteItemTypeById",
                                parameters,
                                transaction: transaction,
                                commandType: CommandType.StoredProcedure);

                            totalRowsAffected += rowsAffected;
                        }
                    }
                    else
                    {
                        // If any one fails, rollback entire transaction
                        throw new Exception($"Delete validation failed for : {res}");
                    }
                }

                transaction.Commit();
                return totalRowsAffected;
            }
            catch (Exception)
            {
                transaction.Rollback();
                throw;
            }
        }

        #endregion
    }

}
