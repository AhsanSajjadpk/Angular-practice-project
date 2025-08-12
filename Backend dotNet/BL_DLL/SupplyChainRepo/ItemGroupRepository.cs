using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using Dapper;
using MODELS_DLL.Models;
using static ERP_BLL.Classes.clsGeneralFunction;
using ERP_BLL.Classes;

namespace BL_DLL.GeneralRepo
{
    public class ItemGroupRepository
    {
        private readonly string _connectionString;
        private readonly clsGeneralFunction objgeneral;

        public ItemGroupRepository(clsGeneralFunction general)
        {
            objgeneral = general;
            _connectionString = GetConnectionString();
        }

        #region ----------- Item Group ------------

        public async Task<ItemGroupListResult> GetItemGroups(SC_tblItemGroupFilter filter)
        {
            using var db = new SqlConnection(_connectionString);
            db.Open();

            var parameters = new DynamicParameters();
            parameters.Add("@GroupCode", filter.GroupCode);
            parameters.Add("@GroupName", filter.GroupName);
            parameters.Add("@Active", filter.Active);
            parameters.Add("@PageNumber", filter.PageNumber <= 0 ? 1 : filter.PageNumber);
            parameters.Add("@PageSize", filter.PageSize <= 0 ? 10 : filter.PageSize);
            parameters.Add("@TotalCount", dbType: DbType.Int32, direction: ParameterDirection.Output);
            parameters.Add("@CompanyID", filter.CompanyID);

            var list = (await db.QueryAsync<SC_tblItemGroup>(
                "sp_SC_GetItemGroups",
                parameters,
                commandType: CommandType.StoredProcedure)).ToList();

            int totalCount = parameters.Get<int>("@TotalCount");

            return new ItemGroupListResult
            {
                ItemGroups = list,
                TotalCount = totalCount
            };
        }

        public async Task<SC_tblItemGroup> GetItemGroupById(long groupId)
        {
            using var db = new SqlConnection(_connectionString);

            var parameters = new DynamicParameters();
            parameters.Add("@GroupID", groupId);

            return await db.QueryFirstOrDefaultAsync<SC_tblItemGroup>(
                "sp_SC_GetItemGroupByID",
                parameters,
                commandType: CommandType.StoredProcedure);
        }

        public async Task<long> CreateItemGroup(SC_tblItemGroup group)
        {
            using var db = new SqlConnection(_connectionString);

            long newId = GetMaxID(TableNames.ItemGroup.TableName, TableNames.ItemGroup.PrimaryKey);
            group.GroupID = newId;

            var parameters = new DynamicParameters();
            parameters.Add("@GroupID", newId);
            parameters.Add("@GroupCode", group.GroupCode);
            parameters.Add("@GroupName", group.GroupName);
            parameters.Add("@Active", group.Active);
            parameters.Add("@CompanyID", group.CompanyID);

            await db.ExecuteAsync("sp_SC_CreateItemGroup", parameters, commandType: CommandType.StoredProcedure);
            return newId;
        }

        public async Task<int> UpdateItemGroup(SC_tblItemGroup group)
        {
            using var db = new SqlConnection(_connectionString);

            var parameters = new DynamicParameters();
            parameters.Add("@GroupID", group.GroupID);
            parameters.Add("@GroupCode", group.GroupCode);
            parameters.Add("@GroupName", group.GroupName);
            parameters.Add("@Active", group.Active);
            parameters.Add("@CompanyID", group.CompanyID);

            return await db.ExecuteAsync("sp_SC_UpdateItemGroup", parameters, commandType: CommandType.StoredProcedure);
        }

        public async Task<int> DeleteItemGroup(long groupId)
        {
            using var db = new SqlConnection(_connectionString);

            var parameters = new DynamicParameters();
            parameters.Add("@GroupID", groupId);

            return await db.ExecuteAsync("sp_SC_DeleteItemGroup", parameters, commandType: CommandType.StoredProcedure);
        }

        public async Task<int> DeleteMultipleItemGroups(List<long> groupIds)
        {
            using var db = new SqlConnection(_connectionString);
            db.Open();

            using var transaction = db.BeginTransaction();
            try
            {
                int totalRowsAffected = 0;

                foreach (var groupId in groupIds)
                {
                    string validation = objgeneral.CheckDeleteValidation("GroupID", groupId, TableNameEnum.SC_tblItemGroup.ToString());

                    if (string.IsNullOrEmpty(validation))
                    {
                        var parameters = new DynamicParameters();
                        parameters.Add("@GroupID", groupId);

                        int rowsAffected = await db.ExecuteAsync(
                            "sp_SC_DeleteItemGroup",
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

        #endregion
    }
}
