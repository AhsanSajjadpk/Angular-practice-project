using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Dapper;
using Microsoft.Extensions.Configuration;
using ERP_BLL.Classes;
using static ERP_BLL.Classes.clsGeneralFunction;
using System.Net.WebSockets;
using System.Linq;
using MODELS_DLL.Models;

namespace BL_DLL.Controller.Configuration
{
    public class PartyAdjustmentRepository
    {
        private readonly clsGeneralFunction _objgeneral;
        private readonly string _connectionString;

        public PartyAdjustmentRepository(clsGeneralFunction general)
        {
            _objgeneral = general;
            _connectionString = GetConnectionString();
        }
        private IDbConnection GetConnection() => new SqlConnection(_connectionString);

        public IEnumerable<SC_tblPartyAdjustment> GetAdjustments(int companyId)
        {
            using var conn = GetConnection();
            var parameters = new DynamicParameters();
            parameters.Add("@CompanyID", companyId);

            return conn.Query<SC_tblPartyAdjustment>(
                "sp_GetPartyAdjustment",
                parameters,
                commandType: CommandType.StoredProcedure
            );
        }

        public SC_tblPartyAdjustment GetAdjustmentById(long tranId)
        {
            using var conn = GetConnection();
            var parameters = new DynamicParameters();
            parameters.Add("@TranID", tranId);

            return conn.QueryFirstOrDefault<SC_tblPartyAdjustment>(
                "sp_SC_GetPartyAdjustmentById",
                parameters,
                commandType: CommandType.StoredProcedure
            );
        }

        

        public int UpdateAdjustment(SC_tblPartyAdjustment entity, string ipAddress)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@TranID", entity.TranID);
         
            parameters.Add("@RefID", entity.RefID);
            parameters.Add("@RefType", entity.RefType);
           
            parameters.Add("@AdjustmentDate", entity.AdjustmentDate);
            parameters.Add("@AdjustmentAmount", entity.AdjustmentAmount);
            parameters.Add("@VoucherTranID", entity.VoucherTranID);
            parameters.Add("@PostedTag", entity.PostedTag);
            parameters.Add("@CompanyID", entity.CompanyID);
            

            parameters.Add("@ModifiedUserID", entity.ModifiedUserID);

            using var conn = GetConnection();
            var result = conn.Execute("sp_SC_UpdatePartyAdjustment", parameters, commandType: CommandType.StoredProcedure);

            if (result > 0)
                return 0;
                //TryLog(entity, FeatureTable.Party, Activity.Edit, entity.ModifiedUserID, entity.TranID, ipAddress, "Updated party adjustment");

            return result;
        }

        public int CreateAdjustment(SC_tblPartyAdjustment[] entity, long companyId)
        {
            var result = -1;
            foreach (var item in entity)
            {
                var parameters = new DynamicParameters();
                parameters.Add("@TranID", item.TranID);
                parameters.Add("@RefID", item.RefID);
                parameters.Add("@RefType", item.RefType);
                parameters.Add("@DocumentTypeID", item.DocumentTypeID);
                parameters.Add("@AdjustmentDate", item.AdjustmentDate);
                parameters.Add("@AdjustmentAmount", item.AdjustmentAmount);
                parameters.Add("@VoucherTranID", item.VoucherTranID);
                parameters.Add("@PostedTag", item.PostedTag);
                parameters.Add("@CompanyID", companyId);
                parameters.Add("@IsManual", item.IsManual);
                parameters.Add("@CreatedUserID", item.CreatedUserID);

                using var conn = GetConnection();
                result = conn.Execute("sp_SC_InsertPartyAdjustment", parameters, commandType: CommandType.StoredProcedure);

               
            }
            return result;
        }
    }
}