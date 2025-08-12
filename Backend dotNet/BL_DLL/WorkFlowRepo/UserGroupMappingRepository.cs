using System;
using System.Collections.Generic;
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
    public class UserGroupMappingRepository
    {
        #region Prop
        private readonly SqlConnection _con;

        #endregion

        #region Ctor

        public UserGroupMappingRepository()
        {
            _con = new SqlConnection(clsGeneralFunction.GetConnectionString());
        }

        #endregion

        #region User Group Mapping CRUD Methods 

        public List<CFG_WF_tblUserGroupMapping> GetAllUserGroupMapping()
        {
            List<CFG_WF_tblUserGroupMapping> list = new List<CFG_WF_tblUserGroupMapping>();
            string strQuery = "", pWhereClause = "";
            try
            {
                if (_con.State == System.Data.ConnectionState.Closed)
                    _con.Open();

                strQuery = @$"SELECT * FROM [dbo].[CFG_WF_tblUserGroupMapping] ";

                list = _con.Query<CFG_WF_tblUserGroupMapping>(strQuery).ToList();

                _con.Close();
            }
            catch (Exception)
            {
                _con.Close();
                list = new List<CFG_WF_tblUserGroupMapping>();
            }
            finally
            {
                if (_con.State == System.Data.ConnectionState.Open)
                    _con.Close();
            }

            return list;
        }

        public CFG_WF_tblUserGroupMapping GetUserGroupMappingByID(int pID)
        {
            CFG_WF_tblUserGroupMapping template = new CFG_WF_tblUserGroupMapping();
            string strQuery = "", pWhereClause = "";
            try
            {
                if (_con.State == System.Data.ConnectionState.Closed)
                    _con.Open();

                strQuery = @$"SELECT * FROM [dbo].[CFG_WF_tblUserGroupMapping] WHERE TranDtlID = @TranDtlID; ";

                template = _con.Query<CFG_WF_tblUserGroupMapping>(strQuery, new { @TranDtlID = pID }).FirstOrDefault();

                _con.Close();
            }
            catch (Exception)
            {
                _con.Close();
                template = new CFG_WF_tblUserGroupMapping();
            }
            finally
            {
                if (_con.State == System.Data.ConnectionState.Open)
                    _con.Close();
            }

            return template;

        }

        public List<CFG_WF_tblUserGroupMapping> GetUserGroupMappingByUserGroupID(int pUserGroupID)
        {
            List<CFG_WF_tblUserGroupMapping> list = new List<CFG_WF_tblUserGroupMapping>();
            string strQuery = "", pWhereClause = "";
            try
            {
                if (_con.State == System.Data.ConnectionState.Closed)
                    _con.Open();

                strQuery = @$"SELECT * FROM [dbo].[CFG_WF_tblUserGroupMapping] WHERE UserGroupID = @UserGroupID; ";

                list = _con.Query<CFG_WF_tblUserGroupMapping>(strQuery, new { @UserGroupID = pUserGroupID }).ToList();

                _con.Close();
            }
            catch (Exception)
            {
                _con.Close();
                list = new List<CFG_WF_tblUserGroupMapping>();
            }
            finally
            {
                if (_con.State == System.Data.ConnectionState.Open)
                    _con.Close();
            }

            return list;
        }

        public List<CFG_WF_tblUserGroupMapping> GetUserGroupMappingByUserID(int pUserID)
        {
            List<CFG_WF_tblUserGroupMapping> list = new List<CFG_WF_tblUserGroupMapping>();
            string strQuery = "", pWhereClause = "";
            try
            {
                if (_con.State == System.Data.ConnectionState.Closed)
                    _con.Open();

                strQuery = @$"SELECT * FROM [dbo].[CFG_WF_tblUserGroupMapping] WHERE UserID = @UserID; ";

                list = _con.Query<CFG_WF_tblUserGroupMapping>(strQuery, new { @UserID = pUserID }).ToList();

                _con.Close();
            }
            catch (Exception)
            {
                _con.Close();
                list = new List<CFG_WF_tblUserGroupMapping>();
            }
            finally
            {
                if (_con.State == System.Data.ConnectionState.Open)
                    _con.Close();
            }

            return list;
        }

        public int InsertRow(CFG_WF_tblUserGroupMapping pParamModel)
        {
            int result = 0;
            string strQuery = "", pWhereClause = "";
            try
            {
                if (_con.State == System.Data.ConnectionState.Closed)
                    _con.Open();

                strQuery = @$"INSERT INTO [dbo].[CFG_WF_tblUserGroupMapping] (UserGroupID, TranDtlID,UserID, CompanyID, CreatedDate, CreatedUserID, ModifiedDate, ModifiedUserID)
                            VALUES (@UserGroupID, @TranDtlID, @UserID, @CompanyID, @CreatedDate, @CreatedUserID, @ModifiedDate, @ModifiedUserID); ";

                result = _con.Execute(strQuery, new
                {
                    @UserGroupID = pParamModel.UserGroupID,
                    @TranDtlID = pParamModel.TranDtlID,
                    @UserID = pParamModel.UserID,
                    @CompanyID = pParamModel.CompanyID,
                    @CreatedDate = pParamModel.CreatedDate,
                    @CreatedUserID = pParamModel.CreatedUserID,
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

        public int UpdateRow(CFG_WF_tblUserGroupMapping pParamModel)
        {
            int result = 0;
            string strQuery = "", pWhereClause = "";
            try
            {
                if (_con.State == System.Data.ConnectionState.Closed)
                    _con.Open();

                strQuery = @$"UPDATE [dbo].[CFG_WF_tblUserGroupMapping] SET UserGroupID = @UserGroupID, UserID = @UserID,
                            ModifiedDate = @ModifiedDate, ModifiedUserID = @ModifiedUserID WHERE TranDtlID = @TranDtlID; ";

                result = _con.Execute(strQuery, new
                {
                    @TranDtlID = pParamModel.TranDtlID,
                    @UserGroupID = pParamModel.UserGroupID,
                    @UserID = pParamModel.UserID,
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

        public int DeleteRow(int pTranDtlID)
        {
            int result = 0;
            string strQuery = "", pWhereClause = "";
            try
            {
                if (_con.State == System.Data.ConnectionState.Closed)
                    _con.Open();

                strQuery = @$"DELETE FROM [dbo].[CFG_WF_tblUserGroupMapping] WHERE TranDtlID = @TranDtlID; ";

                result = _con.Execute(strQuery, new
                {
                    @TranDtlID = pTranDtlID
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

        public List<TaskUGMapping> GetTaskUGMapping(int pCompanyID, int pWorkFlowID)
        {
            List<TaskUGMapping> list = new List<TaskUGMapping>();
            string strQuery = "", pWhereClause = "";
            try
            {
                if (_con.State == System.Data.ConnectionState.Closed)
                    _con.Open();

                strQuery = @$"SELECT T.TaskID,T.TaskTitle, TaskUGMap.UserGroupID FROM [dbo].[CFG_WF_tblTask] T
                        INNER JOIN [dbo].[CFG_WF_tblTaskUGMapping] TaskUGMap ON T.TaskID = TaskUGMap.TaskID AND T.WorkFlowID = TaskUGMap.WorkFlowID
                        WHERE T.TaskPosition IN ('Middle') AND T.WorkFlowID = @WorkFlowID AND T.CompanyID = @CompanyID; ";

                list = _con.Query<TaskUGMapping>(strQuery, new { @WorkFlowID = pWorkFlowID, @CompanyID = pCompanyID }).ToList();

                _con.Close();
            }
            catch (Exception)
            {
                _con.Close();
                list = new List<TaskUGMapping>();
            }
            finally
            {
                if (_con.State == System.Data.ConnectionState.Open)
                    _con.Close();
            }

            return list;
        }

        #endregion
    }
}
