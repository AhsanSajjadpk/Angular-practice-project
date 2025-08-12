using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Extensions.Configuration;
using MODELS_DLL.Models;
using ERP_BLL.Classes;
using Microsoft.EntityFrameworkCore;
using static ERP_BLL.Classes.clsGeneralFunction;
using MODELS_DLL.Data;
using System.Data;
using System.Threading;
using System.Data.SqlClient;
using Dapper;
using DocumentFormat.OpenXml.Spreadsheet;

namespace BL_DLL.UserRepo
{
    public class UserRepository
    {
        private readonly clsGeneralFunction _objgeneral;

        public UserRepository(clsGeneralFunction general)
        {
            _objgeneral = general;
        }

        #region User Mapping
        public async Task<List<CFG_tblUserMapping>> GetUserMappings(long userId, int companyId)
        {
            const string proc = "dbo.sp_GetUserMappings";

            await using var db = new SqlConnection(GetConnectionString());

            var rows = await db.QueryAsync<CFG_tblUserMapping>(
                sql: proc,
                param: new { UserID = userId, CompanyID = companyId },
            commandType: CommandType.StoredProcedure);

            return rows.AsList();
        }

        public async Task<List<CFG_tblUserMapping>> GetUserMappingById(long id)
        {
            const string proc = "dbo.sp_GetUserMappingByUserID";

            await using var db = new SqlConnection(GetConnectionString());

            var rows = await db.QueryAsync<CFG_tblUserMapping>(
            sql: proc,
                param: new { UserID = id },
                commandType: CommandType.StoredProcedure);

            return rows.AsList();
        }

        public async Task<int> UpdateUserMapping(CFG_tblUserMapping entity, string ipAddress)
        {
            const string proc = "dbo.sp_UpdateUserMapping";

            await using var db = new SqlConnection(GetConnectionString());

            var p = new DynamicParameters();
            p.Add("@TranID", entity.TranID);
            p.Add("@UserID", entity.UserID);
            p.Add("@BranchID", entity.BranchID);
            p.Add("@DivisionID", entity.DivisionID);
            p.Add("@WarehouseID", entity.WarehouseID);
            p.Add("@DepartmentID", entity.DepartmentID);
            p.Add("@VoucherTypeID", entity.VoucherTypeID);
            p.Add("@MapUserID", entity.MapUserID);
            p.Add("@ItemTypeID", entity.ItemTypeID);
            p.Add("@PartyCategoryID", entity.PartyCategoryID);
            p.Add("@CompanyID", entity.CompanyID);
            p.Add("@DocumentTypeID", entity.DocumentTypeID);
            p.Add("@ReturnVal", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);

            await db.ExecuteAsync(
                sql: proc,
                param: p,
                commandType: CommandType.StoredProcedure);

            int rowsAffected = p.Get<int>("@ReturnVal");

            if (rowsAffected == 1)
            {
                _objgeneral.InsertSystemLogs(
                    entity,
                    null,
                    "",
                    Convert.ToInt64(FeatureTable.UserMapping),
                    Convert.ToInt64(Activity.Edit),
                    entity.UserID,
                    entity.TranID,
                    ipAddress,
                    "User updated User Mapping",
                    "UL",
                    entity.CompanyID
                );
            }

            return rowsAffected;
        }

        public async Task<long?> CreateUserMapping(CFG_tblUserMapping entity, string ipAddress)
        {
            const string proc = "dbo.sp_InsertUserMapping";

            // 1️⃣  Generate primary key exactly like old EF code
            long newId = GetMaxID(
                TableNames.UserMapping.TableName,
                TableNames.UserMapping.PrimaryKey);

            entity.TranID = newId;

            // 2️⃣  Build parameters
            var p = new DynamicParameters();
            p.Add("@TranID", entity.TranID);
            p.Add("@UserID", entity.UserID);
            p.Add("@BranchID", entity.BranchID);
            p.Add("@DivisionID", entity.DivisionID);
            p.Add("@WarehouseID", entity.WarehouseID);
            p.Add("@DepartmentID", entity.DepartmentID);
            p.Add("@VoucherTypeID", entity.VoucherTypeID);
            p.Add("@MapUserID", entity.MapUserID);
            p.Add("@ItemTypeID", entity.ItemTypeID);
            p.Add("@PartyCategoryID", entity.PartyCategoryID);
            p.Add("@DocumentTypeID", entity.DocumentTypeID);
            p.Add("@CompanyID", entity.CompanyID);
            p.Add("@ReturnVal", dbType: DbType.Int32,
                                      direction: ParameterDirection.ReturnValue);

            // 3️⃣  Execute SP
            await using var db = new SqlConnection(GetConnectionString());

            await db.ExecuteAsync(
                proc,
                p,
                commandType: CommandType.StoredProcedure);

            int result = p.Get<int>("@ReturnVal");   // 1 = inserted, 0 = duplicate

            if (result == 1)
            {
                // 4️⃣  Audit-log
                _objgeneral.InsertSystemLogs(
                    entity,
                    null,
                    "",
                    Convert.ToInt64(FeatureTable.UserMapping),
                    Convert.ToInt64(Activity.Create),
                    entity.UserID,
                    entity.TranID,
                    ipAddress,
                    "User created new User Mapping",
                    "UL",
                    entity.CompanyID);

                return newId;         // success ⇒ return the new TranID
            }

            return null;

        }

        public async Task<bool> DeleteUserMapping(long userMappingId, string ipAddress)
        {

            const string proc = "dbo.sp_DeleteUserMapping";

            await using var db = new SqlConnection(GetConnectionString());
            var mapping = await db.QuerySingleAsync<CFG_tblUserMapping>(
                   "SELECT TOP 1 * FROM CFG_tblUserMapping WITH (NOLOCK) WHERE TranID = @id",
                   new { id = userMappingId });
            var p = new DynamicParameters();
            p.Add("@TranID", userMappingId);
            p.Add("@ReturnVal", dbType: DbType.Int32,
                                direction: ParameterDirection.ReturnValue);

            await db.ExecuteAsync(
                sql: proc,
                param: p,
                commandType: CommandType.StoredProcedure);

            bool deleted = p.Get<int>("@ReturnVal") == 1;

            if (deleted)
            {
                // We still need the full entity for logging
                // (optional): query minimal columns just for the log
               

                _objgeneral.InsertSystemLogs(
                    mapping,
                    null,
                    "",
                    Convert.ToInt64(FeatureTable.UserMapping),
                    Convert.ToInt64(Activity.Delete),
                    mapping.UserID,
                    mapping.TranID,
                    ipAddress,
                    "User deleted User Mapping",
                    "UL",
                    mapping.CompanyID);
            }

            return deleted;
        }
        #endregion

        #region Use Dapper

        public DataTable GetRightsMatrixUserWise(pParamModel pParamModel)
        {
            try
            {
                DataTable dtReport = new DataTable();
                string strSQL = "", pWhereClause = "";
                var parameters = new Dictionary<string, object>();

                if (pParamModel.pRoles.Count() > 0)
                    pWhereClause = " AND CFG_tblRole.RoleID IN @RoleID ";

                string activityColumnName = GetDefaultOneValue<string>(GetOneValue("CFG_tblActivity", "STRING_AGG('ISNULL([' + ActivityName + '], '''') AS ' + REPLACE(REPLACE(ActivityName, ' ', ''), '-', '') + 'Allowed', ', ')", ""));
                string activityColumnName2 = GetDefaultOneValue<string>(GetOneValue("CFG_tblActivity", "STRING_AGG('[' + ActivityName + ']', ', ')", ""));
                strSQL = $@"SELECT RoleTilte,/*UserName,*/ FeatureName, CASE WHEN FeatureType='M' THEN 'Master' ELSE CASE WHEN FeatureType='T' THEN 'Transaction' ELSE CASE WHEN FeatureType='U' 
                    	THEN 'Utility' ELSE CASE WHEN FeatureType='R' THEN 'Report' ELSE '' END END END END FeatureType,
                     Description, {activityColumnName} 
                 FROM
                 (
                     SELECT R.RoleTilte, /*U.UserName,*/ FH.FeatureName, FH.FeatureType, FH.Description, A.ActivityName,
                         CONVERT(int, ISNULL(RR.Allowed,0)) AS Allowed
                     FROM CFG_tblFeatureHead FH
                     INNER JOIN CFG_tblFeatureDetail FD ON FH.FeatureID = FD.FeatureID 
                     INNER JOIN CFG_tblActivity A ON FD.ActivityID = A.ActivityID
                     INNER JOIN CFG_tblRoleRights RR ON FH.FeatureID = RR.FeatureID AND RR.ActivityID = A.ActivityID 
                     INNER JOIN CFG_tblRole R ON RR.RoleID = R.RoleID 
                     --INNER JOIN CFG_tblUser U ON R.RoleID = U.RoleID
                     WHERE R.CompanyID = @CompanyID {pWhereClause} 
                 ) AS SourceTable
                 PIVOT
                 (
                     MAX(Allowed)
                     FOR ActivityName IN ({activityColumnName2})
                 ) AS PivotTable ";

                if (pParamModel.pRoles.Count() > 0)
                    parameters.Add("@RoleID", pParamModel.pRoles);

                parameters.Add("@CompanyID", pParamModel.pCompanyID);

                dtReport = LoadDataTableWithParams(strSQL, parameters);

                if (dtReport.Rows.Count > 0)
                    return dtReport;
                else
                    return new DataTable();

            }
            catch (Exception ex)
            {
                DataTable errorTable = new DataTable("Error");
                errorTable.Columns.Add("Message", typeof(string));
                errorTable.Rows.Add(ex.Message);
                return errorTable;
            }
        }

        #endregion
    }
}