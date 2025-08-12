using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using DocumentFormat.OpenXml.Wordprocessing;
using ERP_BLL.Classes;
using Microsoft.AspNetCore.Server.IISIntegration;
using Microsoft.Data.SqlClient;
using MODELS_DLL.Models.WorkFlow;
using Org.BouncyCastle.Bcpg.Sig;

namespace BL_DLL.WorkFlowRepo
{
    public class WorkFlowRepository
    {
        #region Prop
        private readonly SqlConnection _con;

        #endregion

        #region Ctor

        public WorkFlowRepository()
        {
            _con = new SqlConnection(clsGeneralFunction.GetConnectionString());
        }

        #endregion

        #region WorkFlow CRUD Methods 

        public List<CFG_WF_tblWorkFlow> GetAllWorkFlow(int pCompanyID)
        {
            List<CFG_WF_tblWorkFlow> list = new List<CFG_WF_tblWorkFlow>();
            string strQuery = "", pWhereClause = "";
            try
            {
                if (_con.State == System.Data.ConnectionState.Closed)
                    _con.Open();

                strQuery = @$"SELECT WF.WorkFlowID,WF.WorkFlowName,WF.FeatureID, FH.FeatureName, WF.SubmitTemplateID, SubmitTemplate.TemplateName AS  SubmitTemplateName,
                                WF.ApprovedTemplateID, ApprovedTemplate.TemplateName AS  ApprovedTemplateName, WF.ReturnTemplateID, ReturnTemplate.TemplateName AS ReturnTemplateName,
                                WF.RejectTemplateID, RejectTemplate.TemplateName AS  RejectTemplateName, WF.IsDefault, WF.Active
                                FROM [dbo].[CFG_WF_tblWorkFlow] WF 
                                INNER JOIN CFG_tblFeatureHead FH ON  WF.FeatureID= FH.FeatureID 
                                INNER JOIN CFG_tblTemplate SubmitTemplate ON WF.SubmitTemplateID = SubmitTemplate.TemplateID
                                INNER JOIN CFG_tblTemplate ApprovedTemplate ON WF.ApprovedTemplateID = ApprovedTemplate.TemplateID
                                INNER JOIN CFG_tblTemplate ReturnTemplate ON WF.ReturnTemplateID = ReturnTemplate.TemplateID
                                INNER JOIN CFG_tblTemplate RejectTemplate ON WF.RejectTemplateID = RejectTemplate.TemplateID
                                WHERE WF.CompanyID =  @CompanyID; ";

                list = _con.Query<CFG_WF_tblWorkFlow>(strQuery, new { @CompanyID = pCompanyID }).ToList();

                _con.Close();
            }
            catch (Exception)
            {
                _con.Close();
                list = new List<CFG_WF_tblWorkFlow>();
            }
            finally
            {
                if (_con.State == System.Data.ConnectionState.Open)
                    _con.Close();
            }

            return list;
        }

        public CFG_WF_tblWorkFlow GetWorkFlowByWorkFlowID(int pCompanyID, int pWorkFlowID)
        {
            CFG_WF_tblWorkFlow template = new CFG_WF_tblWorkFlow();
            string strQuery = "", pWhereClause = "";
            try
            {
                if (_con.State == System.Data.ConnectionState.Closed)
                    _con.Open();

                strQuery = @$"SELECT * FROM [dbo].[CFG_WF_tblWorkFlow] WHERE Active = @Active AND CompanyID = @CompanyID AND WorkFlowID = @WorkFlowID; ";

                template = _con.Query<CFG_WF_tblWorkFlow>(strQuery, new { @Active = true, @CompanyID = pCompanyID, @WorkFlowID = pWorkFlowID }).FirstOrDefault();

                _con.Close();
            }
            catch (Exception)
            {
                _con.Close();
                template = new CFG_WF_tblWorkFlow();
            }
            finally
            {
                if (_con.State == System.Data.ConnectionState.Open)
                    _con.Close();
            }

            return template;
        }

        public int InsertRow(CFG_WF_tblWorkFlow pParamModel)
        {
            int result = 0;
            string strQuery = "", pWhereClause = "";
            try
            {
                if (_con.State == System.Data.ConnectionState.Closed)
                    _con.Open();

                strQuery = @$"INSERT INTO [dbo].[CFG_WF_tblWorkFlow] (WorkFlowID ,WorkFlowName ,FeatureID ,SubmitTemplateID ,ApprovedTemplateID ,ReturnTemplateID ,RejectTemplateID ,IsDefault ,Active ,CompanyID ,CreatedDate ,CreatedUserID ,ModifiedDate ,ModifiedUserID)
                VALUES (@WorkFlowID ,@WorkFlowName ,@FeatureID ,@SubmitTemplateID ,@ApprovedTemplateID ,@ReturnTemplateID ,@RejectTemplateID ,@IsDefault ,@Active ,@CompanyID ,@CreatedDate ,@CreatedUserID ,@ModifiedDate ,@ModifiedUserID) ";

                result = _con.Execute(strQuery, new
                {
                    @WorkFlowID = pParamModel.WorkFlowID,
                    @WorkFlowName = pParamModel.WorkFlowName,
                    @FeatureID = pParamModel.FeatureID,
                    @SubmitTemplateID = pParamModel.SubmitTemplateID,
                    @ApprovedTemplateID = pParamModel.ApprovedTemplateID,
                    @ReturnTemplateID = pParamModel.ReturnTemplateID,
                    @RejectTemplateID = pParamModel.RejectTemplateID,
                    @IsDefault = pParamModel.IsDefault,
                    @Active = pParamModel.Active,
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

        public int UpdateRow(CFG_WF_tblWorkFlow pParamModel)
        {
            int result = 0;
            string strQuery = "", pWhereClause = "";
            try
            {
                if (_con.State == System.Data.ConnectionState.Closed)
                    _con.Open();

                strQuery = @$"UPDATE [dbo].[CFG_WF_tblWorkFlow] SET WorkFlowName = @WorkFlowName, FeatureID = @FeatureID, SubmitTemplateID = @SubmitTemplateID,
                            ApprovedTemplateID = @ApprovedTemplateID, ReturnTemplateID = @ReturnTemplateID, RejectTemplateID = @RejectTemplateID,
                            IsDefault = @IsDefault, Active = @Active, ModifiedDate = @ModifiedDate, ModifiedUserID = @ModifiedUserID
                            WHERE WorkFlowID = @WorkFlowID; ";

                result = _con.Execute(strQuery, new
                {
                    @WorkFlowID = pParamModel.WorkFlowID,
                    @WorkFlowName = pParamModel.WorkFlowName,
                    @FeatureID = pParamModel.FeatureID,
                    @SubmitTemplateID = pParamModel.SubmitTemplateID,
                    @ApprovedTemplateID = pParamModel.ApprovedTemplateID,
                    @ReturnTemplateID = pParamModel.ReturnTemplateID,
                    @RejectTemplateID = pParamModel.RejectTemplateID,
                    @IsDefault = pParamModel.IsDefault,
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

        public int DeleteRow(int pCompanyID, int pWorkFlowID)
        {
            int result = 0;
            string strQuery = "", pWhereClause = "";
            try
            {
                if (_con.State == System.Data.ConnectionState.Closed)
                    _con.Open();

                strQuery = @$"DELETE FROM [dbo].[CFG_WF_tblWorkFlow] WHERE CompanyID = @CompanyID AND WorkFlowID = @WorkFlowID; ";

                result = _con.Execute(strQuery, new
                {
                    @CompanyID = pCompanyID,
                    @WorkFlowID = pWorkFlowID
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

        public List<CFG_WF_tblWorkFlow> GetAllWorkFlowByFeatureID(int pCompanyID, int pFeatureID)
        {
            List<CFG_WF_tblWorkFlow> list = new List<CFG_WF_tblWorkFlow>();
            string strQuery = "", pWhereClause = "";
            try
            {
                if (_con.State == System.Data.ConnectionState.Closed)
                    _con.Open();

                strQuery = @$"SELECT * FROM [dbo].[CFG_WF_tblWorkFlow] WHERE CompanyID =  @CompanyID And FeatureID = @FeatureID; ";

                list = _con.Query<CFG_WF_tblWorkFlow>(strQuery, new { @CompanyID = pCompanyID, @FeatureID = pFeatureID}).ToList();
                _con.Close();
            }
            catch (Exception)
            {
                _con.Close();
                list = new List<CFG_WF_tblWorkFlow>();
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
