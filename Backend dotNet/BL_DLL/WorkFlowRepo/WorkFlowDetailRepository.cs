using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using DocumentFormat.OpenXml.Presentation;
using DocumentFormat.OpenXml.Wordprocessing;
using ERP_BLL.Classes;
using Microsoft.Data.SqlClient;
using MODELS_DLL.Models.WorkFlow;

namespace BL_DLL.WorkFlowRepo
{
    public class WorkFlowDetailRepository
    {
        #region Prop
        private readonly SqlConnection _con;

        #endregion

        #region Ctor

        public WorkFlowDetailRepository()
        {
            _con = new SqlConnection(clsGeneralFunction.GetConnectionString());
        }

        #endregion

        #region WorkFlow Detail CRUD Methods 

        public List<CFG_WF_tblWorkFlowDetail> GetAllWorkFlowDetails()
        {
            List<CFG_WF_tblWorkFlowDetail> list = new List<CFG_WF_tblWorkFlowDetail>();
            string strQuery = "", pWhereClause = "";
            try
            {
                if (_con.State == System.Data.ConnectionState.Closed)
                    _con.Open();

                strQuery = @$"SELECT * FROM [dbo].[CFG_WF_tblWorkFlowDetail] ";

                list = _con.Query<CFG_WF_tblWorkFlowDetail>(strQuery).ToList();

                _con.Close();
            }
            catch (Exception)
            {
                _con.Close();
                list = new List<CFG_WF_tblWorkFlowDetail>();
            }
            finally
            {
                if (_con.State == System.Data.ConnectionState.Open)
                    _con.Close();
            }

            return list;
        }

        public CFG_WF_tblWorkFlowDetail GetWorkFlowDetailsByID(int pID)
        {
            CFG_WF_tblWorkFlowDetail template = new CFG_WF_tblWorkFlowDetail();
            string strQuery = "", pWhereClause = "";
            try
            {
                if (_con.State == System.Data.ConnectionState.Closed)
                    _con.Open();

                strQuery = @$"SELECT * FROM [dbo].[CFG_WF_tblWorkFlowDetail] WHERE TranDtlID = @TranDtlID; ";

                template = _con.Query<CFG_WF_tblWorkFlowDetail>(strQuery, new { @TranDtlID = pID }).FirstOrDefault();

                _con.Close();
            }
            catch (Exception)
            {
                _con.Close();
                template = new CFG_WF_tblWorkFlowDetail();
            }
            finally
            {
                if (_con.State == System.Data.ConnectionState.Open)
                    _con.Close();
            }

            return template;

        }

        public List<CFG_WF_tblWorkFlowDetail> GetWorkFlowDetailsByWorkFlowID(int pWorkFlowID)
        {
            List<CFG_WF_tblWorkFlowDetail> list = new List<CFG_WF_tblWorkFlowDetail>();
            string strQuery = "", pWhereClause = "";
            try
            {
                if (_con.State == System.Data.ConnectionState.Closed)
                    _con.Open();

                strQuery = @$"SELECT * FROM [dbo].[CFG_WF_tblWorkFlowDetail] WHERE WorkFlowID = @WorkFlowID; ";

                list = _con.Query<CFG_WF_tblWorkFlowDetail>(strQuery, new { @WorkFlowID = pWorkFlowID }).ToList();

                _con.Close();
            }
            catch (Exception)
            {
                _con.Close();
                list = new List<CFG_WF_tblWorkFlowDetail>();
            }
            finally
            {
                if (_con.State == System.Data.ConnectionState.Open)
                    _con.Close();
            }

            return list;
        }

        public List<CFG_WF_tblWorkFlowDetail> GetWorkFlowDetailsByTaskID(int pTaskID)
        {
            List<CFG_WF_tblWorkFlowDetail> list = new List<CFG_WF_tblWorkFlowDetail>();
            string strQuery = "", pWhereClause = "";
            try
            {
                if (_con.State == System.Data.ConnectionState.Closed)
                    _con.Open();

                strQuery = @$"SELECT * FROM [dbo].[CFG_WF_tblWorkFlowDetail] WHERE TaskID = @TaskID; ";

                list = _con.Query<CFG_WF_tblWorkFlowDetail>(strQuery, new { @TaskID = pTaskID }).ToList();

                _con.Close();
            }
            catch (Exception)
            {
                _con.Close();
                list = new List<CFG_WF_tblWorkFlowDetail>();
            }
            finally
            {
                if (_con.State == System.Data.ConnectionState.Open)
                    _con.Close();
            }

            return list;
        }

        public int InsertRow(CFG_WF_tblWorkFlowDetail pParamModel)
        {
            int result = 0;
            string strQuery = "", pWhereClause = "";
            try
            {
                if (_con.State == System.Data.ConnectionState.Closed)
                    _con.Open();

                strQuery = @$"INSERT INTO [dbo].[CFG_WF_tblWorkFlowDetail] (TranDtlID, WorkFlowID, TaskID, NextTaskID, WFCondition, Active, CompanyID)
                            VALUES (@TranDtlID, @WorkFlowID, @TaskID, @NextTaskID, @WFCondition, @Active, @CompanyID); ";

                result = _con.Execute(strQuery, new
                {
                    @TranDtlID = pParamModel.TranDtlID,
                    @WorkFlowID = pParamModel.WorkFlowID,
                    @TaskID = pParamModel.TaskID,
                    @NextTaskID = pParamModel.NextTaskID,
                    @WFCondition = pParamModel.WFCondition,
                    @Active = pParamModel.Active,
                    @CompanyID = pParamModel.CompanyID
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

        public int UpdateRow(CFG_WF_tblWorkFlowDetail pParamModel)
        {
            int result = 0;
            string strQuery = "", pWhereClause = "";
            try
            {
                if (_con.State == System.Data.ConnectionState.Closed)
                    _con.Open();

                strQuery = @$"UPDATE [dbo].[CFG_WF_tblWorkFlowDetail] SET WorkFlowID = @WorkFlowID, TaskID = @TaskID, NextTaskID = @NextTaskID, WFCondition = @WFCondition,
                            Active = @Active WHERE TranDtlID = @TranDtlID; ";

                result = _con.Execute(strQuery, new
                {
                    @TranDtlID = pParamModel.TranDtlID,
                    @WorkFlowID = pParamModel.WorkFlowID,
                    @TaskID = pParamModel.TaskID,
                    @NextTaskID = pParamModel.NextTaskID,
                    @WFCondition = pParamModel.WFCondition,
                    @Active = pParamModel.Active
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

                strQuery = @$"DELETE FROM [dbo].[CFG_WF_tblWorkFlowDetail] WHERE TranDtlID = @TranDtlID; ";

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

        public List<NextTaskWFDetail> GetWFDetailByWFID(int pCompanyID, int pWorkFlowID)
        {
            List<NextTaskWFDetail> list = new List<NextTaskWFDetail>();
            string strQuery = "", pWhereClause = "";
            try
            {
                if (_con.State == System.Data.ConnectionState.Closed)
                    _con.Open();

                strQuery = @$"SELECT T.TaskID, T.TaskTitle, WFDetail.NextTaskID, T.WorkFlowID FROM [dbo].[CFG_WF_tblTask] T
                            INNER JOIN [dbo].[CFG_WF_tblWorkFlowDetail] WFDetail ON T.TaskID = WFDetail.TaskID AND t.WorkFlowID = WFDetail.WorkFlowID
                            WHERE T.TaskPosition <> 'End' AND T.WorkFlowID = @WorkFlowID AND T.CompanyID = @CompanyID; ";

                list = _con.Query<NextTaskWFDetail>(strQuery, new { @WorkFlowID = pWorkFlowID, @CompanyID = pCompanyID }).ToList();

                _con.Close();
            }
            catch (Exception)
            {
                _con.Close();
                list = new List<NextTaskWFDetail>();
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
