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
    public class TemplateDetailRepository
    {
        #region Prop
        private readonly SqlConnection _con;
        
        #endregion

        #region Ctor

        public TemplateDetailRepository()
        {
            _con = new SqlConnection(clsGeneralFunction.GetConnectionString());
        }

        #endregion

        #region Template Detail CRUD Methods 

        public List<CFG_tblTemplateDetail> GetAllTemplateDetails()
        {
            List<CFG_tblTemplateDetail> list = new List<CFG_tblTemplateDetail>();
            string strQuery = "", pWhereClause = "";
            try
            {
                if (_con.State == System.Data.ConnectionState.Closed)
                    _con.Open();

                strQuery = @$"SELECT * FROM [dbo].[CFG_tblTemplateDetail] ";

                list = _con.Query<CFG_tblTemplateDetail>(strQuery).ToList();

                _con.Close();
            }
            catch (Exception)
            {
                _con.Close();
                list = new List<CFG_tblTemplateDetail>();
            }
            finally
            {
                if (_con.State == System.Data.ConnectionState.Open)
                    _con.Close();
            }

            return list;
        }

        public CFG_tblTemplateDetail GetTemplateDetailsByID(int pID)
        {
            CFG_tblTemplateDetail template = new CFG_tblTemplateDetail();
            string strQuery = "", pWhereClause = "";
            try
            {
                if (_con.State == System.Data.ConnectionState.Closed)
                    _con.Open();

                strQuery = @$"SELECT * FROM [dbo].[CFG_tblTemplateDetail] WHERE TranDtlID = @TranDtlID; ";

                template = _con.Query<CFG_tblTemplateDetail>(strQuery, new { @TranDtlID = pID }).FirstOrDefault();

                _con.Close();
            }
            catch (Exception)
            {
                _con.Close();
                template = new CFG_tblTemplateDetail();
            }
            finally
            {
                if (_con.State == System.Data.ConnectionState.Open)
                    _con.Close();
            }

            return template;

        }

        public CFG_tblTemplateDetail GetTemplateDetailsByTemplateID(int pTemplateID)
        {
            CFG_tblTemplateDetail templateDetail = new CFG_tblTemplateDetail();
            string strQuery = "", pWhereClause = "";
            try
            {
                if (_con.State == System.Data.ConnectionState.Closed)
                    _con.Open();

                strQuery = @$"SELECT * FROM [dbo].[CFG_tblTemplateDetail] WHERE TemplateID = @TemplateID; ";

                templateDetail = _con.Query<CFG_tblTemplateDetail>(strQuery, new { @TemplateID = pTemplateID }).FirstOrDefault();

                _con.Close();
            }
            catch (Exception)
            {
                _con.Close();
                templateDetail = new CFG_tblTemplateDetail();
            }
            finally
            {
                if (_con.State == System.Data.ConnectionState.Open)
                    _con.Close();
            }

            return templateDetail;
        }

        public int InsertRow(CFG_tblTemplateDetail pParamModel)
        {
            int result = 0;
            string strQuery = "", pWhereClause = "";
            try
            {
                if (_con.State == System.Data.ConnectionState.Closed)
                    _con.Open();

                strQuery = @$"INSERT INTO [dbo].[CFG_tblTemplateDetail] (TranDtlID, TemplateID, Subject, Text)
                            VALUES (@TranDtlID, @TemplateID, @Subject, @Text); ";

                result = _con.Execute(strQuery, new
                {
                    @TranDtlID = pParamModel.TranDtlID,
                    @TemplateID = pParamModel.TemplateID,
                    @Subject = pParamModel.Subject,
                    @Text = pParamModel.Text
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

        public int UpdateRow(CFG_tblTemplateDetail pParamModel)
        {
            int result = 0;
            string strQuery = "", pWhereClause = "";
            try
            {
                if (_con.State == System.Data.ConnectionState.Closed)
                    _con.Open();

                strQuery = @$"UPDATE [dbo].[CFG_tblTemplateDetail] SET TemplateID = @TemplateID, Subject = @Subject, Text = @Text WHERE TranDtlID = @TranDtlID; ";

                result = _con.Execute(strQuery, new
                {
                    @TranDtlID = pParamModel.TranDtlID,
                    @TemplateID = pParamModel.TemplateID,
                    @Subject = pParamModel.Subject,
                    @Text = pParamModel.Text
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

        public int DeleteRow(int pTemplateID)
        {
            int result = 0;
            string strQuery = "", pWhereClause = "";
            try
            {
                if (_con.State == System.Data.ConnectionState.Closed)
                    _con.Open();

                strQuery = @$"DELETE FROM [dbo].[CFG_tblTemplateDetail] WHERE TemplateID = @TemplateID; ";

                result = _con.Execute(strQuery, new
                {
                    @TemplateID = pTemplateID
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
