using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using ERP_BLL.Classes;
using Microsoft.Data.SqlClient;
using MODELS_DLL.Models.WorkFlow;

namespace BL_DLL.WorkFlowRepo
{
    public class WFConditionRepo
    {
        #region Prop
        private readonly SqlConnection _con;

        #endregion

        #region Ctor

        public WFConditionRepo()
        {
            _con = new SqlConnection(clsGeneralFunction.GetConnectionString());
        }

        #endregion

        #region WorkFlow Condition Columns CRUD Methods 

        public List<CFG_WF_tblConditionColumn> GetConditionFieldsbyFeatureID(int pCompanyID, int pFeatureID)
        {
            List<CFG_WF_tblConditionColumn> list = new List<CFG_WF_tblConditionColumn>();
            string strQuery = "", pWhereClause = "";
            try
            {
                if (_con.State == System.Data.ConnectionState.Closed)
                    _con.Open();

                strQuery = @$"SELECT * FROM [dbo].[CFG_WF_tblConditionColumn] 
                        WHERE FeatureID = @FeatureID; ";

                list = _con.Query<CFG_WF_tblConditionColumn>(strQuery, new { @FeatureID = pFeatureID }).ToList();

                _con.Close();
            }
            catch (Exception)
            {
                _con.Close();
                list = new List<CFG_WF_tblConditionColumn>();
            }
            finally
            {
                if (_con.State == System.Data.ConnectionState.Open)
                    _con.Close();
            }

            return list;
        }

        public List<CFG_WF_tblCondition> GetConditionsbyNextTaskID(int pCompanyID, int pNextTaskID)
        {
            List<CFG_WF_tblCondition> list = new List<CFG_WF_tblCondition>();
            string strQuery = "", pWhereClause = "";
            try
            {
                if (_con.State == System.Data.ConnectionState.Closed)
                    _con.Open();

                strQuery = @$"SELECT * FROM [dbo].[CFG_WF_tblCondition] 
                        WHERE NextTaskID = @NextTaskID; ";

                list = _con.Query<CFG_WF_tblCondition>(strQuery, new { @NextTaskID = pNextTaskID }).ToList();

                _con.Close();
            }
            catch (Exception)
            {
                _con.Close();
                list = new List<CFG_WF_tblCondition>();
            }
            finally
            {
                if (_con.State == System.Data.ConnectionState.Open)
                    _con.Close();
            }

            return list;
        }


        public int InsertRow(CFG_WF_tblTask pParamModel)
        {
            int result = 0;
            //string strQuery = "", pWhereClause = "";
            //try
            //{
            //    if (_con.State == System.Data.ConnectionState.Closed)
            //        _con.Open();

            //    strQuery = @$"INSERT INTO [dbo].[CFG_WF_tblTask] (WorkFlowID ,WorkFlowName ,FeatureID ,SubmitTemplateID ,ApprovedTemplateID ,ReturnTemplateID ,RejectTemplateID ,IsDefault ,Active ,CompanyID ,CreatedDate ,CreatedUserID ,ModifiedDate ,ModifiedUserID)
            //    VALUES (@TaskID ,@WorkFlowName ,@FeatureID ,@SubmitTemplateID ,@ApprovedTemplateID ,@ReturnTemplateID ,@RejectTemplateID ,@IsDefault ,@Active ,@CompanyID ,@CreatedDate ,@CreatedUserID ,@ModifiedDate ,@ModifiedUserID) ";

            //    result = _con.Execute(strQuery, new
            //    {
            //        @TaskID = pParamModel.WorkFlowID,
            //        @WorkFlowName = pParamModel.WorkFlowName,
            //        @FeatureID = pParamModel.FeatureID,
            //        @SubmitTemplateID = pParamModel.SubmitTemplateID,
            //        @ApprovedTemplateID = pParamModel.ApprovedTemplateID,
            //        @ReturnTemplateID = pParamModel.ReturnTemplateID,
            //        @RejectTemplateID = pParamModel.RejectTemplateID,
            //        @IsDefault = pParamModel.IsDefault,
            //        @Active = pParamModel.Active,
            //        @CompanyID = pParamModel.CompanyID,
            //        @CreatedDate = pParamModel.CreatedDate,
            //        @CreatedUserID = pParamModel.CreatedUserID,
            //        @ModifiedDate = pParamModel.ModifiedDate,
            //        @ModifiedUserID = pParamModel.ModifiedUserID
            //    });

            //    _con.Close();
            //}
            //catch (Exception)
            //{
            //    _con.Close();
            //    result = 0;
            //}
            //finally
            //{
            //    if (_con.State == System.Data.ConnectionState.Open)
            //        _con.Close();
            //}

            return result;
        }

        public int UpdateRow(CFG_WF_tblTask pParamModel)
        {
            int result = 0;
            //string strQuery = "", pWhereClause = "";
            //try
            //{
            //    if (_con.State == System.Data.ConnectionState.Closed)
            //        _con.Open();

            //    strQuery = @$"UPDATE [dbo].[CFG_WF_tblTask] SET WorkFlowName = @WorkFlowName, FeatureID = @FeatureID, SubmitTemplateID = @SubmitTemplateID,
            //                ApprovedTemplateID = @ApprovedTemplateID, ReturnTemplateID = @ReturnTemplateID, RejectTemplateID = @RejectTemplateID,
            //                IsDefault = @IsDefault, Active = @Active, ModifiedDate = @ModifiedDate, ModifiedUserID = @ModifiedUserID
            //                WHERE WorkFlowID = @TaskID; ";

            //    result = _con.Execute(strQuery, new
            //    {
            //        @TaskID = pParamModel.WorkFlowID,
            //        @WorkFlowName = pParamModel.WorkFlowName,
            //        @FeatureID = pParamModel.FeatureID,
            //        @SubmitTemplateID = pParamModel.SubmitTemplateID,
            //        @ApprovedTemplateID = pParamModel.ApprovedTemplateID,
            //        @ReturnTemplateID = pParamModel.ReturnTemplateID,
            //        @RejectTemplateID = pParamModel.RejectTemplateID,
            //        @IsDefault = pParamModel.IsDefault,
            //        @Active = pParamModel.Active,
            //        @ModifiedDate = pParamModel.ModifiedDate,
            //        @ModifiedUserID = pParamModel.ModifiedUserID
            //    });

            //    _con.Close();
            //}
            //catch (Exception)
            //{
            //    _con.Close();
            //    result = 0;
            //}
            //finally
            //{
            //    if (_con.State == System.Data.ConnectionState.Open)
            //        _con.Close();
            //}

            return result;
        }

        public int DeleteRow(int pCompanyID, int pID)
        {
            int result = 0;
            string strQuery = "", pWhereClause = "";
            try
            {
                if (_con.State == System.Data.ConnectionState.Closed)
                    _con.Open();

                strQuery = @$"DELETE FROM [dbo].[CFG_WF_tblCondition] WHERE CompanyID = @CompanyID AND TranDtlID = @TranDtlID; ";

                result = _con.Execute(strQuery, new
                {
                    @CompanyID = pCompanyID,
                    @TranDtlID = pID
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
