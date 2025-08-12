using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using ERP_BLL.Classes;
using Microsoft.Data.SqlClient;
using MODELS_DLL.Models.WorkFlow;

namespace BL_DLL.WorkFlowRepo
{
    public class WFGroupMappingRepository
    {
        #region Prop
        private readonly SqlConnection _con;

        #endregion

        #region Ctor

        public WFGroupMappingRepository()
        {
            _con = new SqlConnection(clsGeneralFunction.GetConnectionString());
        }

        #endregion

        #region WorkFlow Group Mapping CRUD Methods 

        public List<CFG_WF_tblWFGroupMapping> GetAllWFGroupMapping()
        {
            List<CFG_WF_tblWFGroupMapping> list = new List<CFG_WF_tblWFGroupMapping>();
            string strQuery = "", pWhereClause = "";
            try
            {
                if (_con.State == System.Data.ConnectionState.Closed)
                    _con.Open();

                strQuery = @$"SELECT * FROM [dbo].[CFG_WF_tblWFGroupMapping] ";

                list = _con.Query<CFG_WF_tblWFGroupMapping>(strQuery).ToList();

                _con.Close();
            }
            catch (Exception)
            {
                _con.Close();
                list = new List<CFG_WF_tblWFGroupMapping>();
            }
            finally
            {
                if (_con.State == System.Data.ConnectionState.Open)
                    _con.Close();
            }

            return list;
        }

        public CFG_WF_tblWFGroupMapping GetWFGroupMappingByID(int pID)
        {
            CFG_WF_tblWFGroupMapping template = new CFG_WF_tblWFGroupMapping();
            string strQuery = "", pWhereClause = "";
            try
            {
                if (_con.State == System.Data.ConnectionState.Closed)
                    _con.Open();

                strQuery = @$"SELECT * FROM [dbo].[CFG_WF_tblWFGroupMapping] WHERE TranDtlID = @TranDtlID; ";

                template = _con.Query<CFG_WF_tblWFGroupMapping>(strQuery, new { @TranDtlID = pID }).FirstOrDefault();

                _con.Close();
            }
            catch (Exception)
            {
                _con.Close();
                template = new CFG_WF_tblWFGroupMapping();
            }
            finally
            {
                if (_con.State == System.Data.ConnectionState.Open)
                    _con.Close();
            }

            return template;

        }

        public List<CFG_WF_tblWFGroupMapping> GetWFGroupMappingByWFGroupID(int pWFGroupID)
        {
            List<CFG_WF_tblWFGroupMapping> list = new List<CFG_WF_tblWFGroupMapping>();
            string strQuery = "", pWhereClause = "";
            try
            {
                if (_con.State == System.Data.ConnectionState.Closed)
                    _con.Open();

                strQuery = @$"SELECT * FROM [dbo].[CFG_WF_tblWFGroupMapping] WHERE WFGroupID = @WFGroupID; ";

                list = _con.Query<CFG_WF_tblWFGroupMapping>(strQuery, new { @WFGroupID = pWFGroupID }).ToList();

                _con.Close();
            }
            catch (Exception)
            {
                _con.Close();
                list = new List<CFG_WF_tblWFGroupMapping>();
            }
            finally
            {
                if (_con.State == System.Data.ConnectionState.Open)
                    _con.Close();
            }

            return list;
        }

        public List<CFG_WF_tblWFGroupMapping> GetWFGroupMappingByUserGroupID(int pUserGroupID)
        {
            List<CFG_WF_tblWFGroupMapping> list = new List<CFG_WF_tblWFGroupMapping>();
            string strQuery = "", pWhereClause = "";
            try
            {
                if (_con.State == System.Data.ConnectionState.Closed)
                    _con.Open();

                strQuery = @$"SELECT * FROM [dbo].[CFG_WF_tblWFGroupMapping] WHERE UserGroupID = @UserGroupID; ";

                list = _con.Query<CFG_WF_tblWFGroupMapping>(strQuery, new { @UserGroupID = pUserGroupID }).ToList();

                _con.Close();
            }
            catch (Exception)
            {
                _con.Close();
                list = new List<CFG_WF_tblWFGroupMapping>();
            }
            finally
            {
                if (_con.State == System.Data.ConnectionState.Open)
                    _con.Close();
            }

            return list;
        }

        public int InsertRow(CFG_WF_tblWFGroupMapping pParamModel)
        {
            int result = 0;
            string strQuery = "", pWhereClause = "";
            try
            {
                if (_con.State == System.Data.ConnectionState.Closed)
                    _con.Open();

                strQuery = @$"INSERT INTO [dbo].[CFG_WF_tblWFGroupMapping] (WFGroupID, TranDtlID,UserGroupID, CompanyID, CreatedDate, CreatedUserID, ModifiedDate, ModifiedUserID)
                            VALUES (@WFGroupID, @TranDtlID, @UserGroupID, @CompanyID, @CreatedDate, @CreatedUserID, @ModifiedDate, @ModifiedUserID); ";

                result = _con.Execute(strQuery, new
                {
                    @WFGroupID = pParamModel.WFGroupID,
                    @TranDtlID = pParamModel.TranDtlID,
                    @UserGroupID = pParamModel.UserGroupID,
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

        public int UpdateRow(CFG_WF_tblWFGroupMapping pParamModel)
        {
            int result = 0;
            string strQuery = "", pWhereClause = "";
            try
            {
                if (_con.State == System.Data.ConnectionState.Closed)
                    _con.Open();

                strQuery = @$"UPDATE [dbo].[CFG_WF_tblWFGroupMapping] SET WFGroupID = @WFGroupID, UserGroupID = @UserGroupID,
                            ModifiedDate = @ModifiedDate, ModifiedUserID = @ModifiedUserID WHERE TranDtlID = @TranDtlID; ";

                result = _con.Execute(strQuery, new
                {
                    @TranDtlID = pParamModel.TranDtlID,
                    @WFGroupID = pParamModel.WFGroupID,
                    @UserGroupID = pParamModel.UserGroupID,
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

                strQuery = @$"DELETE FROM [dbo].[CFG_WF_tblWFGroupMapping] WHERE TranDtlID = @TranDtlID; ";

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

        #endregion
    }
}
