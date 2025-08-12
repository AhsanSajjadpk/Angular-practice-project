//using Dapper;
using System.Data;
using System.Data.SqlClient;
using System.Threading;
using BL_DLL.Controller;
using BL_DLL.General;
using BL_DLL.GeneralRepo;
using Dapper;
using ERP_BLL.Classes;
using Microsoft.EntityFrameworkCore;
using MODELS_DLL.Models;
using static ERP_BLL.Classes.clsGeneralFunction;
using DataTable = System.Data.DataTable;

namespace BL_DLL.UserRepo
{
    public class UserRoleRepository
    {
        clsGeneralFunction objgeneral;
        private readonly Email email;
        private readonly clsEncryption encryption;
        private readonly FeatureHeadRepository featureRepository;

        public UserRoleRepository(clsNetworkUtils network, clsGeneralFunction general, Email _email, clsEncryption _encryption,
            FeatureHeadRepository _featureRepository)
        {
            objgeneral = general;
            email = _email;
            encryption = _encryption;
            featureRepository = _featureRepository;
        }

        public async Task<CFG_tblUser?> GetUser(UserLoginRequest login)
        {
            string base64Pwd = Convert.ToBase64String(
                           encryption.EncryptPass(login.Password));

            const string proc = "dbo.sp_GetUserByCredentials";

            await using var db = new SqlConnection(GetConnectionString());

            var param = new
            {
                UserName = login.UserName,
                PasswordBase64 = base64Pwd,
                CompanyPin = login.CompanyPin
            };

            return await db.QuerySingleOrDefaultAsync<CFG_tblUser>(
                sql: proc,
                param: param,
                commandType: CommandType.StoredProcedure);
        }

        public async Task<string> UpdateUserLastLogin(long userId)
        {
            const string proc = "dbo.sp_UpdateUserLastLogin";

            await using var db = new SqlConnection(GetConnectionString());

            var p = new DynamicParameters();
            p.Add("@UserID", userId);
            p.Add("@ReturnVal", dbType: DbType.Int32,
                               direction: ParameterDirection.ReturnValue);

            await db.ExecuteAsync(
                sql: proc,
                param: p,
                commandType: CommandType.StoredProcedure);

            return p.Get<int>("@ReturnVal") == 1 ? "OK" : "User not found.";
        }
        public async Task<string> UpdateUserLastPasswordChange(long userId)
        {
            const string proc = "dbo.sp_UpdateUserLastPasswordChange";

            await using var db = new SqlConnection(GetConnectionString());

            var p = new DynamicParameters();
            p.Add("@UserID", userId);
            p.Add("@ReturnVal", dbType: DbType.Int32,
                               direction: ParameterDirection.ReturnValue);

            await db.ExecuteAsync(
                sql: proc,
                param: p,
                commandType: CommandType.StoredProcedure);

            return p.Get<int>("@ReturnVal") == 1 ? "OK" : "User not found.";
        }

        public async Task<CFG_tblUser?> GetUserByUserId(long userId)
        {
            const string proc = "dbo.sp_GetUserByID";

            await using var db = new SqlConnection(GetConnectionString());

            return await db.QuerySingleOrDefaultAsync<CFG_tblUser>(
            sql: proc,
                param: new { UserID = userId },
                commandType: CommandType.StoredProcedure);
        }
        public async Task<UserProfile> GetUserByUserProfile(long userId)
        {
            const string proc = "dbo.sp_GetUserProfile";

            await using var db = new SqlConnection(GetConnectionString());

            return await db.QuerySingleOrDefaultAsync<UserProfile>(
            sql: proc,
                param: new { UserID = userId },
                commandType: CommandType.StoredProcedure);
        }

        public async Task<RoleResult> GetRoles(int companyId, RoleFilter filter)
        {
            const string proc = "dbo.sp_GetRolesByCompany";

            using var db = new SqlConnection(GetConnectionString());

            var parameters = new DynamicParameters();
            parameters.Add("@CompanyID", companyId);
            parameters.Add("@RoleTilte", filter.RoleTilte);
            parameters.Add("@Active", filter.Active);
            parameters.Add("@SystemDefault", filter.SystemDefault);
            parameters.Add("@PageNumber", filter.PageNumber);
            parameters.Add("@PageSize", filter.PageSize);
            parameters.Add("@TotalCount", dbType: DbType.Int32, direction: ParameterDirection.Output);

            var rows = await db.QueryAsync<CFG_tblRole>(
                sql: proc,
                param: parameters,
                commandType: CommandType.StoredProcedure
            );

            int totalCount = parameters.Get<int>("@TotalCount");

            return new RoleResult
            {
                Roles = rows.ToList(),
                TotalCount = totalCount
            };
        }
        public class RoleResult
        {
            public List<CFG_tblRole> Roles { get; set; }
            public int TotalCount { get; set; }
        }
        public async Task<List<CFG_tblRoleRight>> GetRoleRights(int roleId)
        {
            const string proc = "dbo.sp_GetRoleRightsByRole";

            await using var db = new SqlConnection(GetConnectionString());

            var rows = await db.QueryAsync<CFG_tblRoleRight>(
                sql: proc,
                param: new { RoleID = roleId },
                commandType: CommandType.StoredProcedure);

            return rows.AsList();
        }

        public async Task<int> UpdateRoleRights(List<CFG_tblRoleRight> rights)
        {
            if (rights == null || rights.Count == 0)
                return 0;

            long roleId = rights[0].RoleID;

            /* ── build TVP ─────────────────────────────────────────────── */
            var tvp = new DataTable();
            tvp.Columns.Add("RoleID", typeof(long));
            tvp.Columns.Add("FeatureID", typeof(long));
            tvp.Columns.Add("ActivityID", typeof(long));
            tvp.Columns.Add("Allowed", typeof(bool));

            foreach (var r in rights)
            {
                tvp.Rows.Add(
                    r.RoleID,
                    r.FeatureID,
                    r.ActivityID,
                    r.Allowed ?? false
                );
            }


            const string proc = "dbo.sp_UpdateRoleRights";

            await using var db = new SqlConnection(GetConnectionString());

            var p = new DynamicParameters();
            p.Add("@RoleID", roleId);
            p.Add("@Rights", tvp.AsTableValuedParameter("dbo.RoleRightList"));
            p.Add("@ReturnVal", dbType: DbType.Int32,
                                direction: ParameterDirection.ReturnValue);

            await db.ExecuteAsync(
                proc,
                p,
                commandType: CommandType.StoredProcedure);

            return p.Get<int>("@ReturnVal");
        }
        public async Task<UserResult> GetUsers(int companyId, UserFilter filter)
        {
            const string proc = "dbo.sp_GetUsersByCompany";

            using var db = new SqlConnection(GetConnectionString());

            var parameters = new DynamicParameters();
            parameters.Add("@CompanyID", companyId);
            parameters.Add("@UserName", filter.UserName);
            parameters.Add("@Email", filter.Email);
            parameters.Add("@RoleID", filter.RoleID);
            parameters.Add("@CustomeListID", filter.CustomeListID);
            parameters.Add("@Active", filter.Active);
            parameters.Add("@PageNumber", filter.PageNumber);
            parameters.Add("@PageSize", filter.PageSize);
            parameters.Add("@TotalCount", dbType: DbType.Int32, direction: ParameterDirection.Output);

            var rows = await db.QueryAsync<CFG_tblUser>(
                sql: proc,
                param: parameters,
                commandType: CommandType.StoredProcedure);

            int totalCount = parameters.Get<int>("@TotalCount");

            return new UserResult
            {
                Users = rows.AsList(),
                TotalCount = totalCount
            };
        }
        public class UserResult
        {
            public List<CFG_tblUser> Users { get; set; }
            public int TotalCount { get; set; }
        }

        #region --------------------- Role --------------------
        public async Task<int> createRole(CFG_tblRole entity)
        {
            const string proc = "dbo.sp_CreateRole";

            long roleId = GetMaxID(TableNames.Role.TableName, TableNames.Role.PrimaryKey); // Corrected TableNames
            entity.RoleID = roleId;

            var parameters = new DynamicParameters();
            parameters.Add("@RoleID", entity.RoleID);
            parameters.Add("@RoleTilte", entity.RoleTilte);
            parameters.Add("@SystemDefault", entity.SystemDefault);
            parameters.Add("@Active", entity.Active);
            parameters.Add("@CompanyID", entity.CompanyID);
            parameters.Add("@CreatedDate", entity.CreatedDate ?? DateTime.Now);
            parameters.Add("@CreatedUserID", entity.CreatedUserID ?? 0);

            await using var db = new SqlConnection(GetConnectionString());

            int result = await db.ExecuteAsync(
                sql: proc,
                param: parameters,
                commandType: CommandType.StoredProcedure);

            return result;
        }
        public async Task<int> updateRole(CFG_tblRole entity)
        {
            const string proc = "dbo.sp_UpdateRole";

            await using var db = new SqlConnection(GetConnectionString());

            var p = new DynamicParameters();
            p.Add("@RoleID", entity.RoleID);
            p.Add("@RoleTilte", entity.RoleTilte);
            p.Add("@SystemDefault", entity.SystemDefault);
            p.Add("@Active", entity.Active);
            p.Add("@CompanyID", entity.CompanyID);
            p.Add("@ModifiedDate", entity.ModifiedDate ?? DateTime.UtcNow);
            p.Add("@ModifiedUserID", entity.ModifiedUserID ?? 0);
            p.Add("@ReturnVal", dbType: DbType.Int32,
                                     direction: ParameterDirection.ReturnValue);

            await db.ExecuteAsync(
                sql: proc,
                param: p,
                commandType: CommandType.StoredProcedure);

            return p.Get<int>("@ReturnVal");
        }
        public async Task<int> deleteRole(long roleId)
        {
            const string proc = "dbo.sp_DeleteRole";

            await using var db = new SqlConnection(GetConnectionString());

            var p = new DynamicParameters();
            p.Add("@RoleID", roleId);
            p.Add("@ReturnVal", dbType: DbType.Int32,
                                direction: ParameterDirection.ReturnValue);

            await db.ExecuteAsync(
                sql: proc,
                param: p,
                commandType: CommandType.StoredProcedure);

            /* 1 ⇒ role deleted
               0 ⇒ users still linked **or** role not found */
            return p.Get<int>("@ReturnVal");
        }

        #endregion

        #region -----------------User Creation------------------
        public async Task<CFG_tblUser?> getUser(string email)
        {
            const string proc = "dbo.sp_GetUserByEmail";

            await using var db = new SqlConnection(GetConnectionString());

            return await db.QuerySingleOrDefaultAsync<CFG_tblUser>(
                sql: proc,
                param: new { Email = email },
                commandType: CommandType.StoredProcedure);
        }
        public async Task<int> createUser(CFG_tblUser entity, long companyId)
        {

            const string proc = "dbo.sp_CreateUser";

            // -- generate primary keys the same way your EF code did ----------
            long userId = GetMaxID(TableNames.User.TableName,
                                                 TableNames.User.PrimaryKey);
            long histTran = GetMaxID(TableNames.PasswordHistory.TableName,
                                                 TableNames.PasswordHistory.PrimaryKey);

            // -- encrypt the password (same algorithm) ------------------------
            string pwdBase64 = Convert.ToBase64String(
                                   encryption.EncryptPass(entity.Password));

            await using var db = new SqlConnection(GetConnectionString());

            var p = new DynamicParameters();
            p.Add("@UserID", userId);
            p.Add("@CompanyID", companyId);
            p.Add("@UserName", entity.UserName);
            p.Add("@UserFullName", entity.UserFullName);
            p.Add("@Email", entity.Email);
            p.Add("@PasswordBase64", pwdBase64);
            p.Add("@RoleID", entity.RoleID);
            p.Add("@Active", entity.Active);
            p.Add("@CreatedUserID", entity.CreatedUserID ?? 0);
            p.Add("@HistoryTranID", histTran);
            p.Add("@UserNature", entity.UserNature);
            p.Add("@CustomListID", entity.CustomeListID);
            p.Add("@ExpiryDate", entity.ExpiryDate.ToShortDateString());
            p.Add("@ExpiryComments", entity.ExpiryComments);
            p.Add("@Disable", entity.Disable);
            p.Add("@DisableComments", entity.DisableComments);
            p.Add("@ReturnVal", dbType: DbType.Int32,
                                     direction: ParameterDirection.ReturnValue);

            await db.ExecuteAsync(
                sql: proc,
                param: p,
                commandType: CommandType.StoredProcedure);

            return p.Get<int>("@ReturnVal");
        }

        public async Task<int> updateUser(CFG_tblUser entity)
        {
            const string proc = "dbo.sp_UpdateUser";

            /* ── Handle password exactly like the EF version ───────────── */
            string? pwdBase64 = null;

            if (!string.IsNullOrWhiteSpace(entity.Password))
            {
                // caller sent a new plain-text password
                pwdBase64 = Convert.ToBase64String(encryption.EncryptPass(entity.Password));
            }
            else
            {
                // caller sent empty string → keep existing password
                pwdBase64 = null;   // SP interprets NULL as “leave unchanged”
            }

            await using var db = new SqlConnection(GetConnectionString());

            var p = new DynamicParameters();
            p.Add("@UserID", entity.UserID);
            p.Add("@UserName", entity.UserName);
            p.Add("@UserFullName", entity.UserFullName);
            p.Add("@Email", entity.Email);
            p.Add("@PasswordBase64", pwdBase64);
            p.Add("@RoleID", entity.RoleID);
            p.Add("@Active", entity.Active);
            p.Add("@CompanyID", entity.CompanyID);
            p.Add("@ModifiedDate", DateTime.UtcNow);
            p.Add("@UserNature", entity.UserNature);
            p.Add("@CustomListID", entity.CustomeListID);
            p.Add("@ModifiedUserID", entity.ModifiedUserID ?? 0);
            p.Add("@ExpiryDate", entity.ExpiryDate.ToShortDateString());
            p.Add("@ExpiryComments", entity.ExpiryComments);
            p.Add("@Disable", entity.Disable);
            p.Add("@DisableComments", entity.DisableComments);
            p.Add("@ReturnVal", dbType: DbType.Int32,
                                     direction: ParameterDirection.ReturnValue);

            await db.ExecuteAsync(
                sql: proc,
                param: p,
                commandType: CommandType.StoredProcedure);

            /* 1 → updated, 0 → user not found */
            return p.Get<int>("@ReturnVal");
        }

        public async Task<int> updateUserPicture(CFG_tblUser user)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();

                parameters.Add("@UserID", user.UserID);
                parameters.Add("@UserPicture", user.UserPicture);

                return await db.ExecuteAsync("sp_UpdateUserPicture", parameters, commandType: CommandType.StoredProcedure);
            }
        }
        public async Task<int> DeleteMultipleUser(List<long> userId, int companyId, CancellationToken cancellationToken = default)
        {
            int totalRowsAffected = 0;
            foreach (long id in userId)
            {
                const string proc = "dbo.sp_DeleteUser";
                
                await using var db = new SqlConnection(GetConnectionString());

                var p = new DynamicParameters();
                p.Add("@UserID", userId);
                p.Add("@CompanyID", companyId);
                p.Add("@ReturnVal", dbType: DbType.Int32,
                                    direction: ParameterDirection.ReturnValue);

                int rowsAffected = await db.ExecuteAsync(
                    sql: proc,
                    param: p,
                    commandType: CommandType.StoredProcedure);
                totalRowsAffected += rowsAffected;
                /* 1 → user deleted
                   0 → user not deleted (either last in company or not found) */
                
            }
            return totalRowsAffected;
        }

        public async Task<int> deleteUser(long userId, int companyId, CancellationToken cancellationToken = default)
        {
            const string proc = "dbo.sp_DeleteUser";

            await using var db = new SqlConnection(GetConnectionString());

            var p = new DynamicParameters();
            p.Add("@UserID", userId);
            p.Add("@CompanyID", companyId);
            p.Add("@ReturnVal", dbType: DbType.Int32,
                                direction: ParameterDirection.ReturnValue);

            await db.ExecuteAsync(
                sql: proc,
                param: p,
                commandType: CommandType.StoredProcedure);

            /* 1 → user deleted
               0 → user not deleted (either last in company or not found) */
            return p.Get<int>("@ReturnVal");
        }


        public async Task<int> createUserRoleRights(List<CFG_tblRoleRight> rights)
        {
            if (rights is null || rights.Count == 0)
                return 0;

            /* ── build TVP ─────────────────────────────────────────────── */
            var tvp = new DataTable();
            tvp.Columns.Add("TranID", typeof(long));
            tvp.Columns.Add("RoleID", typeof(long));
            tvp.Columns.Add("FeatureID", typeof(long));
            tvp.Columns.Add("ActivityID", typeof(long));
            tvp.Columns.Add("Allowed", typeof(bool));

            foreach (var r in rights)
            {
                // If TranID is an IDENTITY column, pass DBNull.Value instead.
                tvp.Rows.Add(r.TranID, r.RoleID, r.FeatureID, r.ActivityID, r.Allowed);
            }

            const string proc = "dbo.sp_InsertRoleRights";

            await using var db = new SqlConnection(GetConnectionString());

            var p = new DynamicParameters();
            p.Add("@Rights", tvp.AsTableValuedParameter("dbo.RoleRightList"));
            p.Add("@ReturnVal", dbType: DbType.Int32,
                                direction: ParameterDirection.ReturnValue);

            await db.ExecuteAsync(
                sql: proc,
                param: p,
                commandType: CommandType.StoredProcedure);

            return p.Get<int>("@ReturnVal");
        }
        #endregion

        public async Task<CFG_tblPwdPolicy> GetPwdPolicyByCompanyId(int companyId)
        {
            const string proc = "dbo.sp_GetPwdPolicyByCompanyID";

            await using var db = new SqlConnection(GetConnectionString());

            //CFG_tblPwdPolicy result = (CFG_tblPwdPolicy)await db.QueryAsync<CFG_tblPwdPolicy>(
            //    sql: proc,
            //    param: new { CompanyID = companyId },
            //    commandType: CommandType.StoredProcedure);
            //return result;

            return await db.QuerySingleOrDefaultAsync<CFG_tblPwdPolicy>(
                sql: proc,
                param: new { CompanyID = companyId },
                commandType: CommandType.StoredProcedure);
        }


        public async Task<int> createUserFavourities(CFG_tblUserFavourite entity, long userid)
        {
            await using var db = new SqlConnection(GetConnectionString());

            var p = new DynamicParameters();
            p.Add("@UserID", userid);
            p.Add("@FeatureID", entity.FeatureID);
            p.Add("@SortIndex", entity.SortIndex);

            await db.ExecuteAsync(
                sql: "sp_CFG_InsertUserFavourite",
                param: p,
                commandType: CommandType.StoredProcedure);

            return 1;
        }
        public async Task<int> removeUserFavourities(CFG_tblUserFavourite entity, long userid)
        {
            await using var db = new SqlConnection(GetConnectionString());

            var p = new DynamicParameters();
            p.Add("@UserID", userid);
            p.Add("@FeatureID", entity.FeatureID);

            await db.ExecuteAsync(
                sql: "sp_CFG_DeleteUserFavourite",
                param: p,
                commandType: CommandType.StoredProcedure);

            return 1;
        }

        public async Task<List<CFG_tblUserFavourite>> getUserFavourites(long userid)
        {
            const string proc = "dbo.sp_GetUserFavourites";

            await using var db = new SqlConnection(GetConnectionString());

            var result = await db.QueryAsync<CFG_tblUserFavourite>(
                sql: proc,
                param: new { userid = userid },
                commandType: CommandType.StoredProcedure);

            return result.AsList();
        }

        #region -----------------UserPeriodSetting------------------
        public async Task<List<CFG_tblUserPeriodSetting>> getUserPeriodSettings(long userId, long companyId)
        {
            const string proc = "dbo.sp_GetUserPeriodSettings";

            await using var db = new SqlConnection(GetConnectionString());

            var rows = await db.QueryAsync<CFG_tblUserPeriodSetting>(
                sql: proc,
                param: new { UserID = userId, CompanyID = companyId },
                commandType: CommandType.StoredProcedure);

            return rows.AsList();
        }
        public async Task<CFG_tblUserPeriodSetting?> getUserPeriodSettingsById(long userId)
        {
            const string proc = "dbo.sp_GetUserPeriodSettingsByUser";

            await using var db = new SqlConnection(GetConnectionString());

            return await db.QuerySingleOrDefaultAsync<CFG_tblUserPeriodSetting>(
                sql: proc,
                param: new { UserID = userId },
                commandType: CommandType.StoredProcedure);
        }
        public async Task<CFG_tblUserPeriodSetting?> getUserPeriodSettingsByFeatureId(long branchId, long featureId, long companyId, long userId)
        {
            const string proc = "dbo.sp_GetUserPeriodSettingByFeature";

            var parameters = new
            {
                BranchID = branchId,
                FeatureID = featureId,
                CompanyID = companyId,
                UserID = userId
            };

            await using var db = new SqlConnection(GetConnectionString());

            return await db.QuerySingleOrDefaultAsync<CFG_tblUserPeriodSetting>(
                sql: proc,
                param: parameters,
                commandType: CommandType.StoredProcedure);
        }
        public async Task<int> InactiveUserPeriodSettings(long userId)
        {
            const string proc = "dbo.sp_InactivateUserPeriodSettings";

            await using var db = new SqlConnection(GetConnectionString());

            var p = new DynamicParameters();
            p.Add("@UserID", userId);
            p.Add("@ReturnVal", dbType: DbType.Int32,
                                direction: ParameterDirection.ReturnValue);

            await db.ExecuteAsync(
                sql: proc,
                param: p,
                commandType: CommandType.StoredProcedure);

            /* Same semantics as your EF code:
               number of rows updated (usually ≥ 0)                       */
            return p.Get<int>("@ReturnVal");
        }

        public async Task<int> createUserPeriodSetting(List<CFG_tblUserPeriodSetting> entities, long companyId)
        {
            var periodId = GetMaxID(
        TableNames.UserPeriodSetting.TableName,
        TableNames.UserPeriodSetting.PrimaryKey);
            int branchId = Convert.ToInt32(entities[0].BranchID);
            int userId = Convert.ToInt32(entities[0].UserID);

            // Build DataTable for TVP
            var table = new DataTable();
            table.Columns.Add("PeriodID", typeof(long));
            table.Columns.Add("BranchID", typeof(long));
            table.Columns.Add("UserID", typeof(long));
            table.Columns.Add("EntryFromDate", typeof(DateTime));
            table.Columns.Add("EntryToDate", typeof(DateTime));
            table.Columns.Add("FeatureID", typeof(long));
            table.Columns.Add("StartDate", typeof(DateTime));
            table.Columns.Add("EndDate", typeof(DateTime));
            table.Columns.Add("Active", typeof(bool));

            foreach (var e in entities)
            {
                table.Rows.Add(
                    periodId,
                    branchId,
                    userId,
                    e.EntryFromDate,
                    e.EntryToDate,
                    e.FeatureID,
                    e.StartDate,
                    e.EndDate,
                    e.Active
                );
            }

            await using var connection = new SqlConnection(GetConnectionString());

            var parms = new DynamicParameters();
            parms.Add("@CompanyID", companyId);
            parms.Add("@UserID", userId);
            parms.Add("@BranchID", branchId);
            parms.Add("@Settings", table.AsTableValuedParameter("dbo.UT_UserPeriodSetting"));
            parms.Add("@ReturnVal", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue); // ✅ Add this

            await connection.ExecuteAsync(
                "dbo.sp_CreateUserPeriodSettings",
                parms,
                commandType: CommandType.StoredProcedure);

            return parms.Get<int>("@ReturnVal");
        }

        public async Task<int> updateUserPeriodSetting(List<CFG_tblUserPeriodSetting> entityList, long companyId)
        {

            int userId = Convert.ToInt32(entityList[0].UserID);
            int periodId = Convert.ToInt32(entityList[0].PeriodID);
            int branchId = Convert.ToInt32(entityList[0].BranchID);
            var table = new DataTable();
            table.Columns.Add("PeriodID", typeof(long));
            table.Columns.Add("BranchID", typeof(long));
            table.Columns.Add("UserID", typeof(long));
            table.Columns.Add("EntryFromDate", typeof(DateTime));
            table.Columns.Add("EntryToDate", typeof(DateTime));
            table.Columns.Add("FeatureID", typeof(long));
            table.Columns.Add("StartDate", typeof(DateTime));
            table.Columns.Add("EndDate", typeof(DateTime));
            table.Columns.Add("Active", typeof(bool));

            foreach (var entity in entityList)
            {
                table.Rows.Add(
                    entity.PeriodID,
                    entity.BranchID,
                    entity.UserID,
                    entity.EntryFromDate,
                    entity.EntryToDate,
                    entity.FeatureID,
                    entity.StartDate,
                    entity.EndDate,
                    entity.Active
                );
            }

            var parameters = new DynamicParameters();
            parameters.Add("@CompanyID", companyId);
            parameters.Add("@UserID", userId);
            parameters.Add("@PeriodID", periodId);
            parameters.Add("@BranchID", branchId);
            parameters.Add("@Settings", table.AsTableValuedParameter("dbo.UT_UserPeriodSetting"));
            parameters.Add("@ReturnVal", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);

            await using var connection = new SqlConnection(GetConnectionString());

            await connection.ExecuteAsync(
                "dbo.sp_UpdateUserPeriodSettings",
                parameters,
                commandType: CommandType.StoredProcedure);

            return parameters.Get<int>("@ReturnVal");

        }


        public async Task<long> deleteUserPeriodSetting(long periodId)
        {
            const string proc = "dbo.sp_DeleteUserPeriodSetting";

            await using var db = new SqlConnection(GetConnectionString());

            var p = new DynamicParameters();
            p.Add("@PeriodID", periodId);
            p.Add("@ReturnVal", dbType: DbType.Int64,
                                direction: ParameterDirection.ReturnValue);

            await db.ExecuteAsync(
                proc,
                p,
                commandType: CommandType.StoredProcedure);

            return p.Get<long>("@ReturnVal");
        }


        #endregion
        public async Task<CFG_tblPwdPolicy?> getPasswordPolicy(long companyId)
        {
            const string proc = "dbo.sp_GetPasswordPolicy";

            await using var db = new SqlConnection(GetConnectionString());

            return await db.QuerySingleOrDefaultAsync<CFG_tblPwdPolicy>(
                sql: proc,
                param: new { CompanyID = companyId },
                commandType: CommandType.StoredProcedure);
        }
        public async Task<int> CreatePwdPolicy(CFG_tblPwdPolicy policy)
        {
            const string proc = "dbo.sp_CreatePwdPolicy";

            // Generate primary key (TranID)
            long tranId = GetMaxID(TableNames.PwdPolicy.TableName,
                                              TableNames.PwdPolicy.PrimaryKey);

            await using var db = new SqlConnection(GetConnectionString());

            var p = new DynamicParameters();
            p.Add("@TranID", tranId);
            p.Add("@MinimumCharacter", policy.MinimumCharacter);
            p.Add("@UpperCase", policy.UpperCase);
            p.Add("@LowerCase", policy.LowerCase);
            p.Add("@MinimumDigits", policy.MinimumDigits);
            p.Add("@SpecialCharacters", policy.SpecialCharacters);
            p.Add("@IdenticalPasswordCount", policy.IdenticalPasswordCount);
            p.Add("@PasswordValidityDays", policy.PasswordValidityDays);
            p.Add("@FailedLoginAttempts", policy.FailedLoginAttempts);
            p.Add("@CompanyID", policy.CompanyID);
            p.Add("@CreatedUserID", policy.CreatedUserID);
            p.Add("@ReturnVal", dbType: DbType.Int32, direction: ParameterDirection.Output);

            await db.ExecuteAsync(
                sql: proc,
                param: p,
                commandType: CommandType.StoredProcedure);

            return p.Get<int>("@ReturnVal");
        }
        public async Task<int> UpdatePwdPolicy(CFG_tblPwdPolicy policy)
        {
            const string proc = "dbo.sp_UpdatePwdPolicy";

            await using var db = new SqlConnection(GetConnectionString());

            var p = new DynamicParameters();
            p.Add("@TranID", policy.TranID);
            p.Add("@MinimumCharacter", policy.MinimumCharacter);
            p.Add("@UpperCase", policy.UpperCase);
            p.Add("@LowerCase", policy.LowerCase);
            p.Add("@MinimumDigits", policy.MinimumDigits);
            p.Add("@SpecialCharacters", policy.SpecialCharacters);
            p.Add("@IdenticalPasswordCount", policy.IdenticalPasswordCount);
            p.Add("@PasswordValidityDays", policy.PasswordValidityDays);
            p.Add("@FailedLoginAttempts", policy.FailedLoginAttempts);
            p.Add("@ModifiedDate", DateTime.Now);
            p.Add("@ModifiedUserID", policy.ModifiedUserID);
            p.Add("@ReturnVal", dbType: DbType.Int32, direction: ParameterDirection.Output);

            await db.ExecuteAsync(
                sql: proc,
                param: p,
                commandType: CommandType.StoredProcedure);

            return p.Get<int>("@ReturnVal"); // >0 means success
        }
        public async Task<int> DeletePwdPolicy(long tranId)
        {
            const string proc = "dbo.sp_DeletePwdPolicy";

            await using var db = new SqlConnection(GetConnectionString());

            var p = new DynamicParameters();
            p.Add("@TranID", tranId);
            p.Add("@ReturnVal", dbType: DbType.Int32, direction: ParameterDirection.Output);

            await db.ExecuteAsync(
                sql: proc,
                param: p,
                commandType: CommandType.StoredProcedure);

            return p.Get<int>("@ReturnVal"); // >0 means deleted
        }


        public async Task<string?> getFogetPasswordCode(string email)
        {
            const string proc = "dbo.sp_GetForgetPasswordCode";

            await using var db = new SqlConnection(GetConnectionString());

            return await db.QuerySingleOrDefaultAsync<string?>(
                sql: proc,
                param: new { Email = email },
                commandType: CommandType.StoredProcedure);
        }

        public async Task<string> ForgetPassword(CFG_tblForgetPassword dto)
        {
            const string userQuery = @"SELECT TOP 1 1 FROM CFG_tblUser WHERE Email = @Email";

            await using var db = new SqlConnection(GetConnectionString());

            // Step 1: Check if email exists
            var exists = await db.ExecuteScalarAsync<int>(
                userQuery,
                new { dto.Email });

            if (exists == 0)
                return "Email does not exists in our database";

            // Step 2: Send email with 2FA code
            email.SendEmail(
               dto.Email!,
               "Forget Password",
               $"Below is your code for changing the password.{Environment.NewLine}{dto._2FA}");

            // Step 3: Upsert 2FA code
            if (!string.IsNullOrWhiteSpace(dto._2FA))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@Email", dto.Email);
                parameters.Add("@_2FA", dto._2FA);
                parameters.Add("@ReturnVal", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);

                await db.ExecuteAsync(
                    "dbo.sp_UpsertForgetPassword",
                    parameters,
                    commandType: CommandType.StoredProcedure);

                var result = parameters.Get<int>("@ReturnVal");
                // Optional: handle result if needed
            }

            return "Email sent.";
        }


        public async Task<bool> ChangePassword(string code, string email, string newPlainPassword)
        {
            /* 1️⃣  Encrypt the new password the same way you did before */
            string newPwdB64 = Convert.ToBase64String(
                                   encryption.EncryptPass(newPlainPassword));

            /* 2️⃣  Call the procedure */
            const string proc = "dbo.sp_ChangePassword";

            await using var db = new SqlConnection(GetConnectionString());

            var p = new DynamicParameters();
            p.Add("@Email", email);
            p.Add("@Code", code);
            p.Add("@PasswordBase64", newPwdB64);
            p.Add("@ReturnVal", dbType: DbType.Int32,
                                     direction: ParameterDirection.ReturnValue);

            await db.ExecuteAsync(
                sql: proc,
                param: p,
                commandType: CommandType.StoredProcedure);

            return p.Get<int>("@ReturnVal") == 1;
        }
        public async Task<List<CFG_TblPwdHistory>> GetPasswordHistory(long userId, int companyId)
        {
            const string proc = "dbo.sp_GetPasswordHistory";

            var parameters = new DynamicParameters();
            parameters.Add("@UserId", userId, DbType.Int64);
            parameters.Add("@CompanyId", companyId, DbType.Int64);

            await using var db = new SqlConnection(GetConnectionString());

            var result = await db.QueryAsync<CFG_TblPwdHistory>(
                proc,
                param: parameters,
                commandType: CommandType.StoredProcedure);

            return result.AsList();
        }

        public async Task<CFG_tblPwdPolicy> GetPasswordPolicy()
        {
            const string proc = "dbo.sp_GetPwdPolicy";

            await using var db = new SqlConnection(GetConnectionString());

            // Maps the first (and only) row into your entity class
            return await db.QuerySingleAsync<CFG_tblPwdPolicy>(
                proc,
                commandType: CommandType.StoredProcedure);
        }
        public async Task<string> UserChangePassword(long userId, string plainPassword, int companyId)
        {
            // ── 1.  Get policy + history for validation ────────────────────
            CFG_tblPwdPolicy policy = await GetPasswordPolicy();


            // ── 2.  Run C# validation helpers ──────────────────────────────
            var errors = objgeneral.HasMinimumCharacterTypes(
                            plainPassword,
                            policy.UpperCase,
                            policy.LowerCase,
                            policy.MinimumDigits,
                            policy.SpecialCharacters,
                            policy.MinimumCharacter);

            List<CFG_TblPwdHistory> historyRows = await GetPasswordHistory(userId, companyId);
            string newPwdBase64 = Convert.ToBase64String(encryption.EncryptPass(plainPassword));
            List<string> previousPasswords = historyRows.Select(p => p.Password).ToList();
            string reuseError = objgeneral.IsPasswordReused(
                                    newPwdBase64,
                                    previousPasswords,
                                    policy.IdenticalPasswordCount);

            if (!string.IsNullOrEmpty(reuseError))
                errors.Add(reuseError);

            if (errors.Count > 0)
                return string.Join(", ", errors);

            const string proc = "dbo.sp_UserChangePassword";

            await using var db = new SqlConnection(GetConnectionString());

            var p = new DynamicParameters();
            p.Add("@UserID", userId);
            p.Add("@CompanyID", companyId);
            p.Add("@PasswordBase64", newPwdBase64);
            p.Add("@ReturnVal", dbType: DbType.Int32,
                                     direction: ParameterDirection.ReturnValue);

            await db.ExecuteAsync(
                sql: proc,
                param: p,
                commandType: CommandType.StoredProcedure);

            return p.Get<int>("@ReturnVal") == 1 ? "OK" : "User not found.";
        }

        public async Task<CFG_tblRole?> GetRoleId(string roleTitle)
        {
            const string proc = "dbo.sp_GetRoleIDByTitle";

            await using var db = new SqlConnection(GetConnectionString());

            // returns null when not found
            return await db.QuerySingleOrDefaultAsync<CFG_tblRole?>(
                proc,
                new { RoleTitle = roleTitle },
                commandType: CommandType.StoredProcedure);
        }
        public async Task<ApiResponse> UploadRoleRightsData(DataTable excel, int companyId, int userId)
        {
            var activityMap = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
            {
                ["Create"] = 1,
                ["Update"] = 2,
                ["Delete"] = 3,
                ["Edit"] = 4,
                ["View"] = 5,
                ["Print"] = 6,
                ["Export"] = 7,
                ["Import"] = 8,
                ["Email"] = 9,
                ["Copy"] = 10
            };

            /* ── 1️⃣  Parse DataTable → List<CFG_tblRoleRight> ─────────── */
            var rights = new List<CFG_tblRoleRight>();

            foreach (DataRow row in excel.Rows)
            {
                string roleName = row["Role"]?.ToString()?.Trim() ?? "";
                string featureName = row["Feature"]?.ToString()?.Trim() ?? "";
                if (roleName == "" || featureName == "") continue;

                var role = await GetRoleId(roleName);
                var feature = await featureRepository.GetFeatureId(featureName);
                if (role is null || feature is null) continue;

                foreach (var kvp in activityMap)
                {
                    if (!excel.Columns.Contains(kvp.Key)) continue;

                    var cell = row[kvp.Key]?.ToString()?.Trim();
                    bool allow = string.Equals(cell, "yes",
                                               StringComparison.OrdinalIgnoreCase);

                    /* Optional filter: feature must own this activity */
                    bool result = await CheckFeatureHasActivity(feature.FeatureID, kvp.Value);
                    if (!result)
                        continue;

                    rights.Add(new CFG_tblRoleRight
                    {
                        RoleID = role.RoleID,
                        FeatureID = feature.FeatureID,
                        ActivityID = kvp.Value,
                        Allowed = allow
                    });
                }
            }

            /* ── 2️⃣  Nothing to do? ───────────────────────────────────── */
            if (rights.Count == 0)
                return new ApiResponse
                {
                    StatusCode = 400,
                    Message = "No valid data found to insert."
                };

            /* ── 3️⃣  Build TVP ────────────────────────────────────────── */
            var tvp = new DataTable();
            tvp.Columns.Add("RoleID", typeof(long));
            tvp.Columns.Add("FeatureID", typeof(long));
            tvp.Columns.Add("ActivityID", typeof(int));
            tvp.Columns.Add("Allowed", typeof(bool));

            rights.ForEach(r =>
                tvp.Rows.Add(r.RoleID, r.FeatureID, r.ActivityID, r.Allowed));

            /* ── 4️⃣  Call SP with Dapper ─────────────────────────────── */
            await using var db = new SqlConnection(GetConnectionString());

            var p = new DynamicParameters();
            p.Add("@Rights", tvp.AsTableValuedParameter("dbo.RoleRightList"));
            p.Add("@CompanyID", companyId);
            p.Add("@UserID", userId);
            p.Add("@ReturnVal", dbType: DbType.Int32,
                                direction: ParameterDirection.ReturnValue);

            await db.ExecuteAsync(
                "dbo.sp_UploadRoleRights",
                p,
                commandType: CommandType.StoredProcedure);

            int inserted = p.Get<int>("@ReturnVal");

            /* ── 5️⃣  Build ApiResponse ───────────────────────────────── */
            return new ApiResponse
            {
                StatusCode = 200,
                Message = "Role rights uploaded and replaced successfully.",
                Data = $"Total Count : {inserted}"
            };
        }

        public async Task<bool> CheckFeatureHasActivity(long featureId, long activityId)
        {
            const string proc = "dbo.sp_CheckFeatureHasActivity";

            await using var db = new SqlConnection(GetConnectionString());

            var p = new DynamicParameters();
            p.Add("@FeatureID", featureId);
            p.Add("@ActivityID", activityId);
            p.Add("@Exists", dbType: DbType.Boolean,
                                 direction: ParameterDirection.Output);

            await db.ExecuteAsync(
                proc,
                p,
                commandType: CommandType.StoredProcedure);

            return p.Get<bool>("@Exists");
        }
    }

    public class UserLoginRequest
    {
        public string UserName { get; set; }
        public string Password { get; set; }
        public string CompanyPin { get; set; }
    }


    public sealed class DateOnlyHandler : SqlMapper.TypeHandler<DateOnly>
    {
        public override void SetValue(IDbDataParameter parameter, DateOnly value)
        {
            // Convert DateOnly to DateTime for SQL
            parameter.Value = value.ToDateTime(TimeOnly.MinValue);
        }

        public override DateOnly Parse(object value)
        {
            // Convert SQL DateTime to DateOnly
            return DateOnly.FromDateTime((DateTime)value);
        }
    }
}
