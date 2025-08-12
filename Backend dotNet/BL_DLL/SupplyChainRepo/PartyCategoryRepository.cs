using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading;
using Dapper;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Wordprocessing;
using ERP_BLL.Classes;
using Microsoft.Extensions.Configuration;
using MODELS_DLL.Data;
using MODELS_DLL.Models;
using static ERP_BLL.Classes.clsGeneralFunction;

namespace BL_DLL.Controller.SupplyChain
{
    public class PartyCategoryRepository
    {
        private readonly clsGeneralFunction objgeneral;

        public PartyCategoryRepository(clsGeneralFunction general)
        {
            objgeneral = general;
        }

        #region -------------------Party Category Setup--------------------

        public async Task<List<SC_TblPartyCategory>> GetPartyCategories(int companyId, PartyCategoryFilter filter)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@CompanyID", companyId);
                parameters.Add("@PartyCategoryName", filter.PartyCategoryName);
                parameters.Add("@PartyCategoryCode", filter.PartyCategoryCode);
                parameters.Add("@Active", filter.Active);
                parameters.Add("@PageNumber", filter.PageNumber);
                parameters.Add("@PageSize", filter.PageSize);

                return db.Query<SC_TblPartyCategory>(
                    "sp_GetPartyCategories",
                    parameters,
                    commandType: CommandType.StoredProcedure
                ).ToList();
            }
        }


        public async Task<SC_TblPartyCategory> GetPartyCategoryById(long id)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@PartyCategoryID", id);

                SC_TblPartyCategory record = db.Query<SC_TblPartyCategory>("sp_GetPartyCategoryByID", parameters, null, commandType: CommandType.StoredProcedure).FirstOrDefault();

                return record;
            }
        }
        public async Task<SC_TblPartyCategory> GetPartyCategoryByName(string Name)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@PartyCategoryName", Name);

                SC_TblPartyCategory record = db.Query<SC_TblPartyCategory>("sp_GetPartyCategoryByName", parameters, null, commandType: CommandType.StoredProcedure).FirstOrDefault();

                return record;
            }
        }

        public async Task<int> UpdatePartyCategory(SC_TblPartyCategory entity)
        {
            using var db = new SqlConnection(GetConnectionString());

            var p = new DynamicParameters();
            p.Add("@PartyCategoryID", entity.PartyCategoryID);
            p.Add("@PartyCategoryName", entity.PartyCategoryName);
            p.Add("@PartyCategoryCode", entity.PartyCategoryCode);
            p.Add("@Active", entity.Active);
            p.Add("@CompanyID", entity.CompanyID);
            p.Add("@ModifiedDate", DateTime.Now);
            p.Add("@ModifiedUserID", entity.ModifiedUserID);
            p.Add("@ReturnVal", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);

            await db.ExecuteAsync(
                sql: "dbo.sp_UpdatePartyCategory",
                param: p,
                commandType: CommandType.StoredProcedure,
            commandTimeout: 30);

            return p.Get<int>("@ReturnVal");
        }

        public async Task<int> CreatePartyCategory(SC_TblPartyCategory entity)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                int tranId = GetMaxID(TableNames.PartyCategory.TableName, TableNames.PartyCategory.PrimaryKey);
                entity.PartyCategoryID = tranId;
                entity.CreatedDate = DateTime.Now;

                string code = GenerateTransactionID(Convert.ToInt64(FeatureTable.PartyCategory), entity.CompanyID, DateTime.Now, tranId, 0);

                entity.PartyCategoryCode = code;
                var p = new DynamicParameters();
                p.Add("@PartyCategoryID", tranId);
                p.Add("@PartyCategoryCode", code);
                p.Add("@PartyCategoryName", entity.PartyCategoryName);
                p.Add("@Active", entity.Active);
                p.Add("@CompanyID", entity.CompanyID);
                p.Add("@CreatedDate", DateTime.Now);      // supply whatever you need
                p.Add("@CreatedUserID", entity.CreatedUserID);

                await db.ExecuteAsync("sp_InsertPartyCategory", p, commandType: CommandType.StoredProcedure);

                return tranId;
            }
        }

        public async Task<bool> DeletePartyCategory(long partyCategoryId)
        {
            const string proc = "dbo.sp_DeletePartyCategory";

            using var db = new SqlConnection(GetConnectionString());

            var p = new DynamicParameters();
            p.Add("@PartyCategoryID", partyCategoryId);
            p.Add("@ReturnVal", dbType: DbType.Int32,
                               direction: ParameterDirection.ReturnValue);

            await db.ExecuteAsync(sql: proc, param: p, commandType: CommandType.StoredProcedure);

            int rows = p.Get<int>("@ReturnVal");
            return rows > 0;
        }
        public async Task<int> DeleteMultiplePartyCategory(List<long> ids)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                db.Open();
                using (var transaction = db.BeginTransaction())
                {
                    try
                    {
                        int totalRowsAffected = 0;
                        foreach (var id in ids)
                        {
                            string res = objgeneral.CheckDeleteValidation("PartyCategoryID", id, TableNameEnum.SC_tblPartyCategory.ToString());
                            if (res == "")
                            {
                                var parameters = new DynamicParameters();
                                parameters.Add("@PartyCategoryID", id);
                                parameters.Add("@ReturnVal", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);

                                int rowsAffected = await db.ExecuteAsync(
                                    "sp_DeletePartyCategory",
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
