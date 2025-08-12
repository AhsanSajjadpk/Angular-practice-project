   using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Data.SqlClient;
    using System.Threading.Tasks;
    using static ERP_BLL.Classes.clsGeneralFunction;
    using ERP_BLL.Classes;
    using Dapper;
    using MODELS_DLL.Models;
    using System.Data;

    namespace BL_DLL.SupplyChainRepo
    {
        public class PartyGroupRepository
        {
            private readonly clsGeneralFunction objgeneral;

            public PartyGroupRepository(clsGeneralFunction general)
            {
                objgeneral = general;
            }

        #region -------------------Party Group Setup--------------------

        public async Task<PartyGroupListResult> GetPartyGroups(SC_tblPartyGroupFilter filter, long companyId)
        {
            using var connection = new SqlConnection(GetConnectionString());
            connection.Open();

            var parameters = new DynamicParameters();
            parameters.Add("@CompanyID", companyId);
            parameters.Add("@PartyGroupName", filter.PartyGroupName);
            parameters.Add("@Active", filter.Active);
            parameters.Add("@BranchID", filter.BranchID);
            parameters.Add("@PageNumber", filter.PageNumber <= 0 ? 1 : filter.PageNumber);
            parameters.Add("@PageSize", filter.PageSize <= 0 ? 10 : filter.PageSize);
            parameters.Add("@isCreatedLog", filter.isCreatedLog);
            parameters.Add("@TotalCount", dbType: DbType.Int32, direction: ParameterDirection.Output);

            var list = (await connection.QueryAsync<SC_tblPartyGroup>(
                "sp_SC_GetPartyGroups",
                parameters,
                commandType: CommandType.StoredProcedure
            )).ToList();

            int totalCount = parameters.Get<int>("@TotalCount");

            return new PartyGroupListResult
            {
                PartyGroups = list,
                TotalCount = totalCount
            };
        }

        public async Task<SC_tblPartyGroup> GetPartyGroupByID(long id)
            {
                using (IDbConnection db = new SqlConnection(GetConnectionString()))
                {
                    var parameters = new DynamicParameters();
                    parameters.Add("@PartyGroupID", id);

                    var record = db.Query<SC_tblPartyGroup>("sp_SC_GetPartyGroupByID", parameters, commandType: CommandType.StoredProcedure).FirstOrDefault();
                    return record;
                }
            }

            public async Task<long> CreatePartyGroup(SC_tblPartyGroup group)
            {
                using (IDbConnection db = new SqlConnection(GetConnectionString()))
                {
                    long newId = GetMaxID(TableNames.PartyGroup.TableName, TableNames.PartyGroup.PrimaryKey);
                    group.PartyGroupID = newId;

                    var parameters = new DynamicParameters();
                    parameters.Add("@PartyGroupID", group.PartyGroupID);
                    parameters.Add("@PartyGroupName", group.PartyGroupName);
                    parameters.Add("@Active", group.Active);
                    parameters.Add("@CompanyID", group.CompanyID);
                    parameters.Add("@BranchID", group.BranchID);
                    parameters.Add("@CreatedUserID", group.CreatedUserID);
                    parameters.Add("@ModifiedUserID", group.ModifiedUserID);

                    await db.ExecuteAsync("sp_SC_CreatePartyGroup", parameters, commandType: CommandType.StoredProcedure);
                    return newId;
                }
            }

            public async Task<int> UpdatePartyGroup(SC_tblPartyGroup group)
            {
                using (IDbConnection db = new SqlConnection(GetConnectionString()))
                {
                    var parameters = new DynamicParameters();
                    parameters.Add("@PartyGroupID", group.PartyGroupID);
                    parameters.Add("@PartyGroupName", group.PartyGroupName);
                    parameters.Add("@Active", group.Active);
                    parameters.Add("@CompanyID", group.CompanyID);
                    parameters.Add("@BranchID", group.BranchID);
                    parameters.Add("@ModifiedUserID", group.ModifiedUserID);

                    return await db.ExecuteAsync("sp_SC_UpdatePartyGroup", parameters, commandType: CommandType.StoredProcedure);
                }
            }

            public async Task<int> DeletePartyGroup(long partyGroupID)
            {
                using (IDbConnection db = new SqlConnection(GetConnectionString()))
                {
                    var parameters = new DynamicParameters();
                    parameters.Add("@PartyGroupID", partyGroupID);

                    return await db.ExecuteAsync("sp_SC_DeletePartyGroup", parameters, commandType: CommandType.StoredProcedure);
                }
            }
        public async Task<int> DeleteMultiplePartyGroups(List<long> partyGroupIds)
        {
            using IDbConnection db = new SqlConnection(GetConnectionString());
            db.Open();
            using var transaction = db.BeginTransaction();

            try
            {
                int totalRowsAffected = 0;

                foreach (var id in partyGroupIds)
                {
                    string validation = objgeneral.CheckDeleteValidation("PartyGroupID", id, TableNameEnum.SC_tblPartyGroup.ToString());

                    if (string.IsNullOrEmpty(validation))
                    {
                        var parameters = new DynamicParameters();
                        parameters.Add("@PartyGroupID", id);

                        int rowsAffected = await db.ExecuteAsync(
                            "sp_SC_DeletePartyGroup",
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


