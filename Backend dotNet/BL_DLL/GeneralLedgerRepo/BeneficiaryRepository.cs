using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BL_DLL.Controller.Configuration;
using ClosedXML.Excel;
using Dapper;
using DocumentFormat.OpenXml.Wordprocessing;
using ERP_BLL.Classes;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using MODELS_DLL.Data;
using MODELS_DLL.Models;
using static ERP_BLL.Classes.clsGeneralFunction;

namespace BL_DLL.Controller.GeneralLedger
{
    public class BeneficiaryRepository
    {
    private readonly clsGeneralFunction objgeneral;

    public BeneficiaryRepository(clsGeneralFunction general)
    {
        objgeneral = general;
    }

        #region -------------------Beneficiary Setup--------------------
        public async Task<BeneficiaryResult> GetBeneficiaries(long companyId, BeneficiaryFilter filter)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@companyId", companyId);
                parameters.Add("@active", filter.Active);
                parameters.Add("@BeneficiaryCode", string.IsNullOrEmpty(filter.BeneficiaryCode) ? null : filter.BeneficiaryCode);
                parameters.Add("@BeneficiaryName", string.IsNullOrEmpty(filter.BeneficiaryName) ? null : filter.BeneficiaryName);
                parameters.Add("@ContactNo", string.IsNullOrEmpty(filter.ContactNo) ? null : filter.ContactNo);
                parameters.Add("@Address", string.IsNullOrEmpty(filter.Address) ? null : filter.Address);
                parameters.Add("@PageNumber", filter.PageNumber );
                parameters.Add("@PageSize", filter.PageSize );
                parameters.Add("@TotalCount", dbType: DbType.Int32, direction: ParameterDirection.Output);

                List<GL_tblBeneficiary> list = db.Query<GL_tblBeneficiary>("sp_GetBeneficiaries", parameters, null, commandType: CommandType.StoredProcedure).ToList();
                int totalCount = parameters.Get<int>("@TotalCount");

                return new BeneficiaryResult
                {
                    Beneficiaries = list,
                    TotalCount = totalCount
                };
            }
        }
        

        public async Task<GL_tblBeneficiary> GetBeneficiaryById(long id)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@Id", id);

                GL_tblBeneficiary record = db.Query<GL_tblBeneficiary>("sp_GetBeneficiaryById", parameters, null, commandType: CommandType.StoredProcedure).FirstOrDefault();

                return record;
            }
        }
        public async Task<int> updateBeneficiary(GL_tblBeneficiary entity)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@BeneficiaryID", entity.BeneficiaryID);
                parameters.Add("@BeneficiaryCode", entity.BeneficiaryCode);
                parameters.Add("@BeneficiaryName", entity.BeneficiaryName);
                parameters.Add("@Address", entity.Address);
                parameters.Add("@CityID", entity.CityID);
                parameters.Add("@ContactNo", entity.ContactNo);
                parameters.Add("@Active", entity.Active);
                parameters.Add("@CompanyID", entity.CompanyID);

                return await db.ExecuteAsync("sp_UpdateBeneficiary", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<long> createBeneficiary(GL_tblBeneficiary entity)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                long newId = GetMaxID(TableNames.Beneficiary.TableName, TableNames.Beneficiary.PrimaryKey);
                entity.BeneficiaryID = newId;
                entity.BeneficiaryCode = GenerateTransactionID(Convert.ToInt64(FeatureTable.Beneficiary), entity.CompanyID, DateTime.Now, newId, 0);

                parameters.Add("@BeneficiaryID", entity.BeneficiaryID, DbType.Int64, ParameterDirection.InputOutput);
                parameters.Add("@BeneficiaryCode", entity.BeneficiaryCode);
                parameters.Add("@BeneficiaryName", entity.BeneficiaryName);
                parameters.Add("@Address", entity.Address);
                parameters.Add("@CityID", entity.CityID);
                parameters.Add("@ContactNo", entity.ContactNo);
                parameters.Add("@Active", entity.Active);
                parameters.Add("@CompanyID", entity.CompanyID);

                await db.ExecuteAsync("sp_CreateBeneficiary", parameters, commandType: CommandType.StoredProcedure);

                return entity.BeneficiaryID;
            }
        }
        public async Task<int> DeleteBeneficiary(long beneficiaryId)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@BeneficiaryID", beneficiaryId);

                return await db.ExecuteAsync("sp_DeleteBeneficiary", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        #endregion

    }
}