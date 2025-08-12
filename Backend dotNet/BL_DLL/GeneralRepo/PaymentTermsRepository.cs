using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using ERP_BLL.Classes;
using Microsoft.Extensions.Configuration;
using MODELS_DLL.Data;
using MODELS_DLL.Models;
using static BL_DLL.GeneralRepo.DocumentTypeRepository;
using static ERP_BLL.Classes.clsGeneralFunction;

namespace BL_DLL.GeneralRepo
{
    public class PaymentTermsRepository
    {
        private readonly clsGeneralFunction objgeneral;

        public PaymentTermsRepository(clsGeneralFunction general)
        {
            objgeneral = general;
        }

        #region -----------------Payment Terms------------------
        public async Task<PeymentTermResult> getPaymentTerms(int companyId, PaymentTermFilter filter)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@CompanyId", companyId);
                parameters.Add("@PaymentTermCode", string.IsNullOrWhiteSpace(filter.PaymentTermCode) ? null : filter.PaymentTermCode);
                parameters.Add("@PaymentTermName", string.IsNullOrWhiteSpace(filter.PaymentTermName) ? null : filter.PaymentTermName);
                parameters.Add("@Active", filter.Active);
                parameters.Add("@PageNumber", filter.PageNumber);
                parameters.Add("@PageSize", filter.PageSize);
                parameters.Add("@TotalCount", dbType: DbType.Int32, direction: ParameterDirection.Output);


                var list = db.Query<GEN_tblPaymentTerm>(
                    "sp_GetPaymentTerms", parameters, null, commandType: CommandType.StoredProcedure).ToList();

                foreach (var term in list)
                {
                    bool res = await objgeneral.CheckIsInUse("PaymentTermID", term.PaymentTermID, TableNameEnum.GEN_tblPaymentTerm.ToString());
                    term.IsInUse = res;
                }

                int totalCount = parameters.Get<int>("@TotalCount");

                return new PeymentTermResult
                {
                    PaymentTerms = list,
                    TotalCount = totalCount
                };
            }
        }
       
        public async Task<GEN_tblPaymentTerm> GetPaymentTermById(long id)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@Id", id);

                GEN_tblPaymentTerm record = db.Query<GEN_tblPaymentTerm>("sp_GetPaymentModeById", parameters, null, commandType: CommandType.StoredProcedure).FirstOrDefault();
                return record;
            }
        }

        public long GetPaymentTermByName(string name)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                try
                {
                    var parameters = new DynamicParameters();
                    parameters.Add("@Name", name);

                    var record = db.QueryFirstOrDefault<GEN_tblPaymentTerm>(
                        "sp_GetPaymentTermByName",
                        parameters,
                        commandType: CommandType.StoredProcedure
                    );

                    return record?.PaymentTermID ?? 0;
                }
                catch (Exception ex)
                {
                    // Optional: log the exception or rethrow as needed
                    Console.WriteLine($"Error in GetPaymentTermByName('{name}'): {ex.Message}");
                    return 0;
                }
            }
        }

        public async Task<int> updatePaymentTerm(GEN_tblPaymentTerm term)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@PaymentTermID", term.PaymentTermID);
                parameters.Add("@PaymentTermCode", term.PaymentTermCode);
                parameters.Add("@PaymentTermName", term.PaymentTermName);
                parameters.Add("@CreditDays", term.CreditDays);
                parameters.Add("@Active", term.Active);
                parameters.Add("@CompanyID", term.CompanyID);
                parameters.Add("@ModifiedDate", term.ModifiedDate);
                parameters.Add("@ModifiedUserID", term.ModifiedUserID);

                return await db.ExecuteAsync("sp_UpdatePaymentTerm", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<long> createPaymentTerm(GEN_tblPaymentTerm term)
        {
            int newId = GetMaxID(TableNames.PaymentTerm.TableName, TableNames.PaymentTerm.PrimaryKey);
            term.PaymentTermID = newId;
            term.PaymentTermCode = GenerateTransactionID(Convert.ToInt64(FeatureTable.PaymentTerm), term.CompanyID, DateTime.Now, newId, 0);
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {

                var parameters = new DynamicParameters();
                parameters.Add("@PaymentTermID", newId, DbType.Int64, ParameterDirection.InputOutput);
                parameters.Add("@PaymentTermCode", term.PaymentTermCode);
                parameters.Add("@PaymentTermName", term.PaymentTermName);
                parameters.Add("@CreditDays", term.CreditDays);
                parameters.Add("@Active", term.Active);
                parameters.Add("@CompanyID", term.CompanyID);
                parameters.Add("@CreatedDate", DateTime.Now);
                parameters.Add("@CreatedUserID", term.CreatedUserID);

                await db.ExecuteAsync("sp_InsertPaymentTerm", parameters, commandType: CommandType.StoredProcedure);
                return newId;
            }
        }

        public async Task<int> DeletePaymentTerm(long paymentTermId)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@PaymentTermID", paymentTermId);

                return await db.ExecuteAsync("sp_DeletePaymentTerm", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<int> DeleteMultiplePaymentTerm(List<long> Ids)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                db.Open();
                using (var transaction = db.BeginTransaction())
                {
                    try
                    {
                        int totalRowsAffected = 0;
                        foreach (var paymentTermId in Ids)
                        {
                            string res = objgeneral.CheckDeleteValidation("PaymentTermId", paymentTermId, TableNameEnum.GEN_tblPaymentTerm.ToString());
                            if (res == "")
                            {
                                var parameters = new DynamicParameters();
                                parameters.Add("@PaymentTermID", paymentTermId);

                                int rowsAffected = await db.ExecuteAsync(
                                    "sp_DeletePaymentTerm",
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
