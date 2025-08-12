using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using DocumentFormat.OpenXml.Spreadsheet;
using ERP_BLL.Classes;
using Microsoft.Data.SqlClient;
using MODELS_DLL.Models.WorkFlow;

namespace BL_DLL.WorkFlowRepo
{
    public class UserGroupRepository
    {
        #region Prop
        private readonly SqlConnection _con;

        #endregion

        #region Ctor

        public UserGroupRepository()
        {
            _con = new SqlConnection(clsGeneralFunction.GetConnectionString());
        }

        #endregion

        #region UserGroup CRUD Methods 

        public List<CFG_WF_tblUserGrp> GetAllUserGroups(int pCompanyID)
        {
            var lookup = new Dictionary<long, CFG_WF_tblUserGrp>();

            string strQuery = @"SELECT UG.*, UGM.* 
                            FROM [dbo].[CFG_WF_tblUserGrp] UG
                            INNER JOIN [dbo].[CFG_WF_tblUserGroupMapping] UGM 
                                ON UG.UserGroupID = UGM.UserGroupID
                            WHERE UG.CompanyID = @CompanyID";

            try
            {
                if (_con.State == ConnectionState.Closed)
                    _con.Open();

                _con.Query<CFG_WF_tblUserGrp, CFG_WF_tblUserGroupMapping, CFG_WF_tblUserGrp>(
                    strQuery,
                    (group, mapping) =>
                    {
                        if (!lookup.TryGetValue(group.UserGroupID, out var userGroup))
                        {
                            userGroup = group;
                            userGroup.UserGroupMapping = new List<CFG_WF_tblUserGroupMapping>();
                            lookup.Add(group.UserGroupID, userGroup);
                        }

                        if (mapping != null)
                        {
                            userGroup.UserGroupMapping.Add(mapping);
                        }

                        return userGroup;
                    },
                    new { CompanyID = pCompanyID },
                    splitOn: "UserGroupID"
                ).ToList();

                return lookup.Values.ToList();
            }
            catch (Exception ex)
            {
                // TODO: optionally log exception
                return new List<CFG_WF_tblUserGrp>();
            }
            finally
            {
                if (_con.State == ConnectionState.Open)
                    _con.Close();
            }
        }


        public CFG_WF_tblUserGrp GetUserGroupByUserGroupID(int pCompanyID, int pUserGroupID)
        {
            CFG_WF_tblUserGrp template = new CFG_WF_tblUserGrp();
            string strQuery = "", pWhereClause = "";
            try
            {
                if (_con.State == System.Data.ConnectionState.Closed)
                    _con.Open();

                strQuery = @$"SELECT * FROM [dbo].[CFG_WF_tblUserGrp] WHERE Active = @Active AND CompanyID = @CompanyID AND UserGroupID = @UserGroupID; ";

                template = _con.Query<CFG_WF_tblUserGrp>(strQuery, new { @Active = true, @CompanyID = pCompanyID, @UserGroupID = pUserGroupID }).FirstOrDefault();

                _con.Close();
            }
            catch (Exception)
            {
                _con.Close();
                template = new CFG_WF_tblUserGrp();
            }
            finally
            {
                if (_con.State == System.Data.ConnectionState.Open)
                    _con.Close();
            }

            return template;
        }

        public int InsertRow(CFG_WF_tblUserGrp pParamModel)
        {
            if (_con.State == System.Data.ConnectionState.Closed)
                _con.Open();

            int result = 0;
            var trans = _con.BeginTransaction();
            string strQuery = "", pWhereClause = "";
            try
            {

                strQuery = @$"INSERT INTO [dbo].[CFG_WF_tblUserGrp] (UserGroupID, UserGroupName, Active, CompanyID, CreatedDate, CreatedUserID, ModifiedDate, ModifiedUserID)
                            VALUES (@UserGroupID, @UserGroupName, @Active, @CompanyID, @CreatedDate, @CreatedUserID, @ModifiedDate, @ModifiedUserID) ";

                result = _con.Execute(strQuery, new
                {
                    @UserGroupID = pParamModel.UserGroupID,
                    @UserGroupName = pParamModel.UserGroupName,
                    @Active = pParamModel.Active,
                    @CompanyID = pParamModel.CompanyID,
                    @CreatedDate = pParamModel.CreatedDate,
                    @CreatedUserID = pParamModel.CreatedUserID,
                    @ModifiedDate = pParamModel.ModifiedDate,
                    @ModifiedUserID = pParamModel.ModifiedUserID
                }, transaction: trans);

                _con.Close();
            }
            catch (Exception)
            {
                trans.Rollback();
                _con.Close();
                result = 0;
            }
            finally
            {
                trans.Rollback();
                if (_con.State == System.Data.ConnectionState.Open)
                    _con.Close();
            }

            return result;
        }

        public int UpdateRow(CFG_WF_tblUserGrp pParamModel)
        {
            int result = 0;
            string strQuery = "", pWhereClause = "";
            try
            {
                if (_con.State == System.Data.ConnectionState.Closed)
                    _con.Open();

                strQuery = @$"UPDATE [dbo].[CFG_WF_tblUserGrp] SET UserGroupName = @UserGroupName, Active = @Active, 
                            ModifiedDate = @ModifiedDate, ModifiedUserID = @ModifiedUserID WHERE UserGroupID = @UserGroupID;  ";

                result = _con.Execute(strQuery, new
                {
                    @UserGroupID = pParamModel.UserGroupID,
                    @UserGroupName = pParamModel.UserGroupName,
                    @Active = pParamModel.Active,
                    @ModifiedDate = pParamModel.ModifiedDate,
                    @ModifiedUserID = pParamModel.ModifiedUserID
                });

                _con.Close();
            }
            catch (Exception)
            {
                _con.Close();
                result = 0;
            }
            finally
            {
                if (_con.State == System.Data.ConnectionState.Open)
                    _con.Close();
            }

            return result;
        }

        public int DeleteRow(int pCompanyID, int pUserGroupID)
        {
            int result = 0;
            string strQuery = "", pWhereClause = "";
            try
            {
                if (_con.State == System.Data.ConnectionState.Closed)
                    _con.Open();

                strQuery = @$"DELETE FROM [dbo].[CFG_WF_tblUserGrp] WHERE CompanyID = @CompanyID AND UserGroupID = @UserGroupID; ";

                result = _con.Execute(strQuery, new
                {
                    @CompanyID = pCompanyID,
                    @UserGroupID = pUserGroupID
                });

                _con.Close();
            }
            catch (Exception)
            {
                _con.Close();
                result = 0;
            }
            finally
            {
                if (_con.State == System.Data.ConnectionState.Open)
                    _con.Close();
            }

            return result;
        }

        #endregion

        public int InsertUserGroupAndMapping(pUserGroupParamModel pParamModel)
        {
            if (_con.State == System.Data.ConnectionState.Closed)
                _con.Open();

            int result = 0;
            var trans = _con.BeginTransaction();
            string strQuery = "", pWhereClause = "";
            try
            {
                int maxUserGroupID = clsGeneralFunction.GetDefaultOneValue<int>(clsGeneralFunction.GetMaxID("CFG_WF_tblUserGrp WITH (NOLOCK)", "UserGroupID"));

                if (maxUserGroupID == 0)
                    throw new Exception("User Group ID was not generated!");

                strQuery = @$"INSERT INTO [dbo].[CFG_WF_tblUserGrp] (UserGroupID, UserGroupName, Active, CompanyID, CreatedDate, CreatedUserID, ModifiedDate, ModifiedUserID)
                            VALUES (@UserGroupID, @UserGroupName, @Active, @CompanyID, @CreatedDate, @CreatedUserID, @ModifiedDate, @ModifiedUserID) ";

                result = _con.Execute(strQuery, new
                {
                    @UserGroupID = maxUserGroupID,
                    @UserGroupName = pParamModel.pUserGroupName,
                    @Active = pParamModel.pActive,
                    @CompanyID = pParamModel.pCompanyID,
                    @CreatedDate = DateTime.Now,
                    @CreatedUserID = pParamModel.pUserID,
                    @ModifiedDate = DateTime.Now,
                    @ModifiedUserID = pParamModel.pUserID
                }, transaction: trans);

                if (result == 1)
                {
                    if (pParamModel.pUserGroupMapping.Count() > 0)
                    {
                        strQuery = @$"INSERT INTO [dbo].[CFG_WF_tblUserGroupMapping] (UserGroupID, TranDtlID,UserID, CompanyID, CreatedDate, CreatedUserID, ModifiedDate, ModifiedUserID)
                            VALUES (@UserGroupID, @TranDtlID, @UserID, @CompanyID, @CreatedDate, @CreatedUserID, @ModifiedDate, @ModifiedUserID); ";
                        foreach (var user in pParamModel.pUserGroupMapping)
                        {
                            int maxTranDtlID = clsGeneralFunction.GetDefaultOneValue<int>(clsGeneralFunction.GetMaxID("CFG_WF_tblUserGroupMapping WITH (NOLOCK)", "TranDtlID"));

                            result += _con.Execute(strQuery, new
                            {
                                @UserGroupID = maxUserGroupID,
                                @TranDtlID = maxTranDtlID,
                                @UserID = user.pUserID,
                                @CompanyID = pParamModel.pCompanyID,
                                @CreatedDate = DateTime.Now,
                                @CreatedUserID = pParamModel.pUserID,
                                @ModifiedDate = DateTime.Now,
                                @ModifiedUserID = pParamModel.pUserID
                            }, transaction: trans);
                        }
                    }
                }
            }
            catch (Exception)
            {
                trans.Rollback();
                _con.Close();
                result = 0;
            }
            finally
            {
                if (result == 1)
                    trans.Rollback();
                else
                    trans.Commit();

                if (_con.State == System.Data.ConnectionState.Open)
                    _con.Close();
            }

            return result;
        }

        public int UpdateUserGroupAndMapping(pUserGroupParamModel pParamModel)
        {
            if (_con.State == System.Data.ConnectionState.Closed)
                _con.Open();

            int result = 0;
            var trans = _con.BeginTransaction();
            string strQuery = "", strInsertQuery = "", strUpdateQuery = "", strDeleteQuery = "", pWhereClause = "";
            try
            {
                strQuery = @$"UPDATE [dbo].[CFG_WF_tblUserGrp] SET UserGroupName = @UserGroupName, Active = @Active, 
                            ModifiedDate = @ModifiedDate, ModifiedUserID = @ModifiedUserID WHERE UserGroupID = @UserGroupID;  ";

                result = _con.Execute(strQuery, new
                {
                    @UserGroupID = pParamModel.pUserGroupID,
                    @UserGroupName = pParamModel.pUserGroupName,
                    @Active = pParamModel.pActive,
                    @ModifiedDate = DateTime.Now,
                    @ModifiedUserID = pParamModel.pUserID
                }, transaction: trans);

                if (pParamModel.pUserGroupMapping.Count() > 0)
                {
                    strInsertQuery = @$"INSERT INTO [dbo].[CFG_WF_tblUserGroupMapping] (UserGroupID, TranDtlID,UserID, CompanyID, CreatedDate, CreatedUserID, ModifiedDate, ModifiedUserID)
                            VALUES (@UserGroupID, @TranDtlID, @UserID, @CompanyID, @CreatedDate, @CreatedUserID, @ModifiedDate, @ModifiedUserID); ";

                    strUpdateQuery = @$"UPDATE [dbo].[CFG_WF_tblUserGroupMapping] SET UserGroupID = @UserGroupID, UserID = @UserID,
                            ModifiedDate = @ModifiedDate, ModifiedUserID = @ModifiedUserID WHERE TranDtlID = @TranDtlID; ";

                    strDeleteQuery = @$"DELETE FROM [dbo].[CFG_WF_tblUserGroupMapping] WHERE TranDtlID = @TranDtlID ; ";

                    foreach (var user in pParamModel.pUserGroupMapping)
                    {
                        if (user.pTranDtlID == 0 && user.pUserID > 0)
                        {
                            int maxTranDtlID = clsGeneralFunction.GetDefaultOneValue<int>(clsGeneralFunction.GetMaxID("CFG_WF_tblUserGroupMapping WITH (NOLOCK)", "TranDtlID"));

                            result += _con.Execute(strInsertQuery, new
                            {
                                @UserGroupID = pParamModel.pUserGroupID,
                                @TranDtlID = maxTranDtlID,
                                @UserID = user.pUserID,
                                @CompanyID = pParamModel.pCompanyID,
                                @CreatedDate = DateTime.Now,
                                @CreatedUserID = pParamModel.pUserID,
                                @ModifiedDate = DateTime.Now,
                                @ModifiedUserID = pParamModel.pUserID
                            }, transaction: trans);
                        }
                        else if (user.pTranDtlID > 0 && user.pUserID == 0)
                        {
                            result += _con.Execute(strDeleteQuery, new
                            {
                                @TranDtlID = user.pTranDtlID
                            }, transaction: trans);
                        }
                        else
                        {
                            result += _con.Execute(strUpdateQuery, new
                            {
                                @TranDtlID = user.pTranDtlID,
                                @UserGroupID = pParamModel.pUserGroupID,
                                @UserID = user.pUserID,
                                @ModifiedDate = DateTime.Now,
                                @ModifiedUserID = pParamModel.pUserID
                            }, transaction: trans);
                        }
                    }
                }

            }
            catch (Exception)
            {
                trans.Rollback();
                _con.Close();
                result = 0;
            }
            finally
            {
                if (result == 1)
                    trans.Rollback();
                else
                    trans.Commit();

                if (_con.State == System.Data.ConnectionState.Open)
                    _con.Close();
            }

            return result;
        }

        public int DeleteUserGroupAndMapping(pUserGroupParamModel pParamModel)
        {
            if (_con.State == System.Data.ConnectionState.Closed)
                _con.Open();

            int result = 0;
            var trans = _con.BeginTransaction();
            string strQuery = "";
            try
            {
                strQuery = @$"DELETE FROM [dbo].[CFG_WF_tblUserGroupMapping] WHERE UserGroupID = @UserGroupID AND CompanyID = @CompanyID ; ";

                result = _con.Execute(strQuery, new
                {
                    @UserGroupID = pParamModel.pUserGroupID,
                    @CompanyID = pParamModel.pCompanyID
                }, transaction: trans);

                if (result > 0)
                {
                    strQuery = @$"DELETE FROM [dbo].[CFG_WF_tblUserGrp] WHERE UserGroupID = @UserGroupID AND CompanyID = @CompanyID ; ";

                    result += _con.Execute(strQuery, new
                    {
                        @UserGroupID = pParamModel.pUserGroupID,
                        @CompanyID = pParamModel.pCompanyID
                    }, transaction: trans);
                }

            }
            catch (Exception)
            {
                trans.Rollback();
                _con.Close();
                result = 0;
            }
            finally
            {
                if (result == 1)
                    trans.Rollback();
                else
                    trans.Commit();

                if (_con.State == System.Data.ConnectionState.Open)
                    _con.Close();
            }

            return result;
        }
    }
}
