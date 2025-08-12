using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using Dapper;
using ERP_BLL.Classes;
using MODELS_DLL.Models;
using static ERP_BLL.Classes.clsGeneralFunction;

namespace BL_DLL.SupplyChainRepo
{
    public class TransporterRepository
    {
        private readonly clsGeneralFunction objgeneral;

        public TransporterRepository(clsGeneralFunction general)
        {
            objgeneral = general;
        }

        #region -------------------Transport Setup--------------------

        public async Task<TransporterListResult> GetTransporters(TransporterFilter filter, long companyId)
        {
            using var db = new SqlConnection(GetConnectionString());
            var parameters = new DynamicParameters();

            parameters.Add("@CompanyID", companyId);
            parameters.Add("@TransporterCode", filter.TransporterCode);
            parameters.Add("@TransporterName", filter.TransporterName);
            parameters.Add("@ContactPerson", filter.ContactPerson);
            parameters.Add("@PhoneNumber", filter.PhoneNumber);
            parameters.Add("@Email", filter.Email);
            parameters.Add("@City", filter.City);
            parameters.Add("@Active", filter.Active);
            parameters.Add("@PageNumber", filter.PageNumber <= 0 ? 1 : filter.PageNumber);
            parameters.Add("@PageSize", filter.PageSize <= 0 ? 10 : filter.PageSize);
            parameters.Add("@TotalCount", dbType: DbType.Int32, direction: ParameterDirection.Output);

            var list = (await db.QueryAsync<SC_tblTransporter>(
                "sp_SC_GetTransporters", parameters, commandType: CommandType.StoredProcedure)).ToList();

            int totalCount = parameters.Get<int>("@TotalCount");

            return new TransporterListResult
            {
                Transporters = list,
                TotalCount = totalCount
            };
        }


        public async Task<SC_tblTransporter> GetTransporterByID(long tranID)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@TranID", tranID);

                return db.Query<SC_tblTransporter>("sp_SC_GetTransporterByID", parameters, commandType: CommandType.StoredProcedure).FirstOrDefault();
            }
        }

        public async Task<long> CreateTransporter(SC_tblTransporter transport)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                long newTranID = GetMaxID("SC_tblTransporter", "TranID");
                transport.TranID = newTranID;
                transport.TransporterCode = GenerateTransactionID(Convert.ToInt64(FeatureTable.Transporter), transport.CompanyID, DateTime.Now, newTranID, 0);

                var parameters = new DynamicParameters();
                parameters.Add("@TranID", transport.TranID);
                parameters.Add("@TransporterCode", transport.TransporterCode);
                parameters.Add("@TransporterName", transport.TransporterName);
                parameters.Add("@ContactPerson", transport.ContactPerson);
                parameters.Add("@PhoneNumber", transport.PhoneNumber);
                parameters.Add("@Email", transport.Email);
                parameters.Add("@Address", transport.Address);
                parameters.Add("@City", transport.City);
                parameters.Add("@Gst_number", transport.Gst_number);
                parameters.Add("@IsActive", transport.IsActive);
                parameters.Add("@CreatedUserID", transport.CreatedUserID);
                parameters.Add("@Narration", transport.Narration);
                parameters.Add("@CompanyID", transport.CompanyID);

                await db.ExecuteAsync("sp_SC_CreateTransporter", parameters, commandType: CommandType.StoredProcedure);
                return newTranID;
            }
        }

        public async Task<int> UpdateTransporter(SC_tblTransporter transport)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@TranID", transport.TranID);
                parameters.Add("@TransporterCode", transport.TransporterCode);
                parameters.Add("@TransporterName", transport.TransporterName);
                parameters.Add("@ContactPerson", transport.ContactPerson);
                parameters.Add("@PhoneNumber", transport.PhoneNumber);
                parameters.Add("@Email", transport.Email);
                parameters.Add("@Address", transport.Address);
                parameters.Add("@City", transport.City);
                parameters.Add("@Gst_number", transport.Gst_number);
                parameters.Add("@IsActive", transport.IsActive);
                parameters.Add("@ModifiedUserID", transport.ModifiedUserID);
                parameters.Add("@Narration", transport.Narration);
                parameters.Add("@CompanyID", transport.CompanyID);

                return await db.ExecuteAsync("sp_SC_UpdateTransporter", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<int> DeleteTransporter(long tranID)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@TranID", tranID);

                return await db.ExecuteAsync("sp_SC_DeleteTransporter", parameters, commandType: CommandType.StoredProcedure);
            }
        }
        public async Task<int> DeleteMultipleTransporters(List<long> tranIds)
        {
            using IDbConnection db = new SqlConnection(GetConnectionString());
            db.Open();
            using var transaction = db.BeginTransaction();

            try
            {
                int totalRowsAffected = 0;

                foreach (var id in tranIds)
                {
                    //string validation = objgeneral.CheckDeleteValidation("TranID", id, TableNameEnum.SC_tblTransporter.ToString());

                    //if (string.IsNullOrEmpty(validation))
                    //{
                        var parameters = new DynamicParameters();
                        parameters.Add("@TranID", id);

                        int rowsAffected = await db.ExecuteAsync(
                            "sp_SC_DeleteTransporter",
                            parameters,
                            transaction: transaction,
                            commandType: CommandType.StoredProcedure
                        );

                        totalRowsAffected += rowsAffected;
                    //}
                    //else
                    //{
                    //    throw new Exception("Delete conflict");
                    //}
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
