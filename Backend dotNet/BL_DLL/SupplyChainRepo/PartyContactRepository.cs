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
    public class PartyContactRepository
    {
        private readonly clsGeneralFunction objgeneral;

        public PartyContactRepository(clsGeneralFunction general)
        {
            objgeneral = general;
        }

        #region -------------------Party Contact Setup--------------------
        public async Task<PartyContactListResult> GetPartyContacts(PartyContactFilter filter, long companyId)
        {
            using var connection = new SqlConnection(GetConnectionString());
            connection.Open();

            var parameters = new DynamicParameters();
            parameters.Add("@CompanyID", companyId);
            parameters.Add("@PartyContactCode", filter.PartyContactCode);
            parameters.Add("@PartyContactName", filter.PartyContactName);
            parameters.Add("@Active", filter.Active);
            parameters.Add("@DepartmentID", filter.DepartmentID);
            parameters.Add("@ContactPhoneNumber", filter.ContactPhoneNumber);
            parameters.Add("@Email", filter.Email);
            parameters.Add("@BranchID", filter.BranchID);
            parameters.Add("@PageNumber", filter.PageNumber <= 0 ? 1 : filter.PageNumber);
            parameters.Add("@PageSize", filter.PageSize <= 0 ? 10 : filter.PageSize);
            parameters.Add("@TotalCount", dbType: DbType.Int32, direction: ParameterDirection.Output);

            var list = (await connection.QueryAsync<SC_tblPartyContact>(
                "sp_SC_GetPartyContacts",
                parameters,
                commandType: CommandType.StoredProcedure
            )).ToList();

            int totalCount = parameters.Get<int>("@TotalCount");

            return new PartyContactListResult
            {
                PartyContacts = list,
                TotalCount = totalCount
            };
        }



        public async Task<SC_tblPartyContact> GetPartyContactByID(long id)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@PartyContactID", id);

                var record = db.Query<SC_tblPartyContact>("sp_SC_GetPartyContactByID", parameters, commandType: CommandType.StoredProcedure).FirstOrDefault();
                return record;
            }
        }

        public async Task<long> CreatePartyContact(SC_tblPartyContact contact)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                long newId = GetMaxID(TableNames.PartyContact.TableName, TableNames.PartyContact.PrimaryKey);
                contact.PartyContactID = newId;

                var parameters = new DynamicParameters();
                parameters.Add("@PartyContactID", contact.PartyContactID);
                parameters.Add("@PartyContactCode", contact.PartyContactCode);
                parameters.Add("@PartyContactName", contact.PartyContactName);
                parameters.Add("@Active", contact.Active);
                parameters.Add("@Designation", contact.Designation);
                parameters.Add("@DepartmentID", contact.DepartmentID);
                parameters.Add("@ContactPhoneNumber", contact.ContactPhoneNumber);
                parameters.Add("@ContactCellNumber", contact.ContactCellNumber);
                parameters.Add("@Email", contact.Email);
                parameters.Add("@CompanyID", contact.CompanyID);
                parameters.Add("@BranchID", contact.BranchID);
                parameters.Add("@CreatedUserID", contact.CreatedUserID);
                parameters.Add("@ModifiedUserID", contact.ModifiedUserID);

                await db.ExecuteAsync("sp_SC_CreatePartyContact", parameters, commandType: CommandType.StoredProcedure);
                return newId;
            }
        }

        public async Task<int> UpdatePartyContact(SC_tblPartyContact contact)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@PartyContactID", contact.PartyContactID);
                parameters.Add("@PartyContactCode", contact.PartyContactCode);
                parameters.Add("@PartyContactName", contact.PartyContactName);
                parameters.Add("@Active", contact.Active);
                parameters.Add("@Designation", contact.Designation);
                parameters.Add("@DepartmentID", contact.DepartmentID);
                parameters.Add("@ContactPhoneNumber", contact.ContactPhoneNumber);
                parameters.Add("@ContactCellNumber", contact.ContactCellNumber);
                parameters.Add("@Email", contact.Email);
                parameters.Add("@CompanyID", contact.CompanyID);
                parameters.Add("@BranchID", contact.BranchID);
                parameters.Add("@ModifiedUserID", contact.ModifiedUserID);

                return await db.ExecuteAsync("sp_SC_UpdatePartyContact", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<int> DeletePartyContact(long partyContactID)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@PartyContactID", partyContactID);

                return await db.ExecuteAsync("sp_SC_DeletePartyContact", parameters, commandType: CommandType.StoredProcedure);
            }
        }
        public async Task<int> DeleteMultiplePartyContacts(List<long> partyContactIds)
        {
            using IDbConnection db = new SqlConnection(GetConnectionString());
            db.Open();
            using var transaction = db.BeginTransaction();

            try
            {
                int totalRowsAffected = 0;

                foreach (var id in partyContactIds)
                {
                    string validation = objgeneral.CheckDeleteValidation("PartyContactID", id, TableNameEnum.SC_tblPartyContact.ToString());

                    if (string.IsNullOrEmpty(validation))
                    {
                        var parameters = new DynamicParameters();
                        parameters.Add("@PartyContactID", id);

                        int rowsAffected = await db.ExecuteAsync(
                            "sp_SC_DeletePartyContact",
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
