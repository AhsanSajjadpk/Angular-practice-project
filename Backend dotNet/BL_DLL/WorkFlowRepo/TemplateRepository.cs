using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using ERP_BLL.Classes;
using Microsoft.Extensions.Configuration;
using MODELS_DLL.Data;
using MODELS_DLL.Models;
using MODELS_DLL.Models.WorkFlow;
using Org.BouncyCastle.Bcpg.Sig;

namespace BL_DLL.WorkFlowRepo
{
    public class TemplateRepository
    {
        #region Prop
        private readonly SqlConnection _con;

        #endregion

        #region Ctor

        public TemplateRepository()
        {
            _con = new SqlConnection(clsGeneralFunction.GetConnectionString());
        }

        #endregion

        #region Template CRUD Methods 

        public List<CFG_tblTemplate> GetAllTemplates(int pCompanyID)
        {
            var lookup = new Dictionary<long, CFG_tblTemplate>();

            string strQuery = "";
            strQuery = @$"SELECT template.TemplateID, template.TemplateName, template.TemplateMethod, templateMethod.CustomListName AS TemplateMethodName,
                            template.TemplateType, templateType.CustomListName AS TemplateTypeName, template.Active, template.CreatedDate, template.ModifiedDate,
                            tempDetail.TranDtlID, tempDetail.Subject, tempDetail.Text
                            FROM [dbo].[CFG_tblTemplate] template
                            INNER JOIN [dbo].[CFG_tblTemplateDetail] tempDetail ON template.TemplateID = tempDetail.TemplateID
                            INNER JOIN [dbo].[CFG_tblCustomList] templateMethod ON template.TemplateMethod = templateMethod.CustomListValue AND templateMethod.FillType = 'TemplateMethod'
                            INNER JOIN [dbo].[CFG_tblCustomList] templateType ON template.TemplateType = templateType.CustomListValue AND templateType.FillType = 'TemplateType'
                            WHERE CompanyID = @CompanyID; ";

            try
            {
                if (_con.State == ConnectionState.Closed)
                    _con.Open();

                _con.Query<CFG_tblTemplate, CFG_tblTemplateDetail, CFG_tblTemplate>(
                    strQuery,
                    (template, detail) =>
                    {
                        if (!lookup.TryGetValue(template.TemplateID, out var tpl))
                        {
                            tpl = template;
                            tpl.TemplateDetail = detail;
                            lookup.Add(tpl.TemplateID, tpl);
                        }

                        return tpl;
                    },
                    new { CompanyID = pCompanyID },
                    splitOn: "TranDtlID"
                ).ToList();

                return lookup.Values.ToList();
            }
            catch (Exception ex)
            {
                return new List<CFG_tblTemplate>();
            }
            finally
            {
                if (_con.State == ConnectionState.Open)
                    _con.Close();
            }

            //try
            //{
            //    if (_con.State == System.Data.ConnectionState.Closed)
            //        _con.Open();

            //    strQuery = @$"SELECT template.TemplateID, template.TemplateName, template.TemplateMethod, templateMethod.CustomListName AS TemplateMethodName,
            //                template.TemplateType, templateType.CustomListName AS TemplateTypeName, template.Active, template.CreatedDate, template.ModifiedDate,
            //                tempDetail.TranDtlID, tempDetail.Subject, tempDetail.Text
            //                FROM [dbo].[CFG_tblTemplate] template
            //                INNER JOIN [dbo].[CFG_tblTemplateDetail] tempDetail ON template.TemplateID = tempDetail.TemplateID
            //                INNER JOIN [dbo].[CFG_tblCustomList] templateMethod ON template.TemplateMethod = templateMethod.CustomListValue AND templateMethod.FillType = 'TemplateMethod'
            //                INNER JOIN [dbo].[CFG_tblCustomList] templateType ON template.TemplateType = templateType.CustomListValue AND templateType.FillType = 'TemplateType'
            //                WHERE CompanyID = @CompanyID; ";

            //    list = _con.Query<CFG_tblTemplate>(strQuery, new { @CompanyID = pCompanyID }).ToList();

            //    _con.Close();
            //}
            //catch (Exception)
            //{
            //    _con.Close();
            //    list = new List<CFG_tblTemplate>();
            //}
            //finally
            //{
            //    if (_con.State == System.Data.ConnectionState.Open)
            //        _con.Close();
            //}

            //return list;
        }

        public CFG_tblTemplate GetTemplateByTemplateID(int pCompanyID, int pTemplateID)
        {
            CFG_tblTemplate template = new CFG_tblTemplate();
            string strQuery = "", pWhereClause = "";
            try
            {
                if (_con.State == System.Data.ConnectionState.Closed)
                    _con.Open();

                strQuery = @$"SELECT * FROM [dbo].[CFG_tblTemplate] WHERE Active = @Active AND CompanyID = @CompanyID AND TemplateID = @TemplateID; ";

                template = _con.Query<CFG_tblTemplate>(strQuery, new { @Active = true, @CompanyID = pCompanyID, @TemplateID = pTemplateID }).FirstOrDefault();

                _con.Close();
            }
            catch (Exception)
            {
                _con.Close();
                template = new CFG_tblTemplate();
            }
            finally
            {
                if (_con.State == System.Data.ConnectionState.Open)
                    _con.Close();
            }

            return template;
        }

        public int InsertRow(CFG_tblTemplate pParamModel)
        {
            int result = 0;
            string strQuery = "", pWhereClause = "";
            try
            {
                if (_con.State == System.Data.ConnectionState.Closed)
                    _con.Open();

                strQuery = @$"INSERT INTO [dbo].[CFG_tblTemplate] (TemplateID, TemplateName, TemplateMethod, TemplateType, Active, CompanyID, CreatedDate, CreatedUserID, ModifiedDate, ModifiedUserID)
                            VALUES (@TemplateID, @TemplateName, @TemplateMethod, @TemplateType, @Active, @CompanyID, @CreatedDate, @CreatedUserID, @ModifiedDate, @ModifiedUserID) ";

                result = _con.Execute(strQuery, new
                {
                    @TemplateID = pParamModel.TemplateID,
                    @TemplateName = pParamModel.TemplateName,
                    @TemplateMethod = pParamModel.TemplateMethod,
                    @TemplateType = pParamModel.TemplateType,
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

        public int UpdateRow(CFG_tblTemplate pParamModel)
        {
            int result = 0;
            string strQuery = "", pWhereClause = "";
            try
            {
                if (_con.State == System.Data.ConnectionState.Closed)
                    _con.Open();

                strQuery = @$"UPDATE [dbo].[CFG_tblTemplate] SET TemplateName = @TemplateName, TemplateMethod = @TemplateMethod, TemplateType = @TemplateType, Active = @Active, 
                            ModifiedDate = @ModifiedDate, ModifiedUserID = @ModifiedUserID WHERE TemplateID = @TemplateID;  ";

                result = _con.Execute(strQuery, new
                {
                    @TemplateID = pParamModel.TemplateID,
                    @TemplateName = pParamModel.TemplateName,
                    @TemplateMethod = pParamModel.TemplateMethod,
                    @TemplateType = pParamModel.TemplateType,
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

        public int DeleteRow(int pCompanyID, int pTemplateID)
        {
            int result = 0;
            string strQuery = "", pWhereClause = "";
            try
            {
                if (_con.State == System.Data.ConnectionState.Closed)
                    _con.Open();

                strQuery = @$"DELETE FROM [dbo].[CFG_tblTemplate] WHERE CompanyID = @CompanyID AND TemplateID = @TemplateID; ";

                result = _con.Execute(strQuery, new
                {
                    @CompanyID = pCompanyID,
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

        public int InsertTempateAndDetail(pTemplateParamModel pParamModel)
        {
            if (_con.State == System.Data.ConnectionState.Closed)
                _con.Open();

            int result = 0;
            var trans = _con.BeginTransaction();
            string strQuery = "", pWhereClause = "";
            try
            {
                int maxTemplateID = clsGeneralFunction.GetDefaultOneValue<int>(clsGeneralFunction.GetMaxID("CFG_tblTemplate WITH (NOLOCK)", "TemplateID"));

                if (maxTemplateID == 0)
                    throw new Exception("Template ID was not generated!");

                strQuery = @$"INSERT INTO [dbo].[CFG_tblTemplate] (TemplateID, TemplateName, TemplateMethod, TemplateType, Active, CompanyID, CreatedDate, CreatedUserID, ModifiedDate, ModifiedUserID)
                            VALUES (@TemplateID, @TemplateName, @TemplateMethod, @TemplateType, @Active, @CompanyID, @CreatedDate, @CreatedUserID, @ModifiedDate, @ModifiedUserID) ";

                result = _con.Execute(strQuery, new
                {
                    @TemplateID = maxTemplateID,
                    @TemplateName = pParamModel.pTemplateName,
                    @TemplateMethod = pParamModel.pTemplateMethod,
                    @TemplateType = pParamModel.pTemplateType,
                    @Active = pParamModel.pActive,
                    @CompanyID = pParamModel.pCompanyID,
                    @CreatedDate = DateTime.Now,
                    @CreatedUserID = pParamModel.pUserID,
                    @ModifiedDate = DateTime.Now,
                    @ModifiedUserID = pParamModel.pUserID
                }, transaction: trans);

                if (result == 1)
                {
                    if (pParamModel.pTemplateDetail != null)
                    {
                        strQuery = @$"INSERT INTO [dbo].[CFG_tblTemplateDetail] (TranDtlID, TemplateID, Subject, Text)
                            VALUES (@TranDtlID, @TemplateID, @Subject, @Text); ";

                        int maxTranDtlID = clsGeneralFunction.GetDefaultOneValue<int>(clsGeneralFunction.GetMaxID("CFG_tblTemplateDetail WITH (NOLOCK)", "TranDtlID"));

                        result += _con.Execute(strQuery, new
                        {
                            @TranDtlID = maxTranDtlID,
                            @TemplateID = maxTemplateID,
                            @Subject = pParamModel.pTemplateDetail.pSubject,
                            @Text = pParamModel.pTemplateDetail.pDescription
                        }, transaction: trans);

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

        public int UpdateTempateAndDetail(pTemplateParamModel pParamModel)
        {
            if (_con.State == System.Data.ConnectionState.Closed)
                _con.Open();

            int result = 0;
            var trans = _con.BeginTransaction();
            string strQuery = "", strInsertQuery = "", strUpdateQuery = "", strDeleteQuery = "", pWhereClause = "";
            try
            {
                strQuery = @$"UPDATE [dbo].[CFG_tblTemplate] SET TemplateName = @TemplateName, TemplateMethod = @TemplateMethod, TemplateType = @TemplateType, Active = @Active, 
                            ModifiedDate = @ModifiedDate, ModifiedUserID = @ModifiedUserID WHERE TemplateID = @TemplateID;  ";

                result = _con.Execute(strQuery, new
                {
                    @TemplateID = pParamModel.pTemplateID,
                    @TemplateName = pParamModel.pTemplateName,
                    @TemplateMethod = pParamModel.pTemplateMethod,
                    @TemplateType = pParamModel.pTemplateType,
                    @Active = pParamModel.pActive,
                    @ModifiedDate = DateTime.Now,
                    @ModifiedUserID = pParamModel.pUserID
                }, transaction: trans);

                if (pParamModel.pTemplateDetail != null)
                {
                    strQuery = @$"UPDATE [dbo].[CFG_tblTemplateDetail] SET Subject = @Subject, Text = @Text WHERE TranDtlID = @TranDtlID; ";

                    result += _con.Execute(strQuery, new
                    {
                        @TranDtlID = pParamModel.pTemplateDetail.pTranDtlID,
                        @Subject = pParamModel.pTemplateDetail.pSubject,
                        @Text = pParamModel.pTemplateDetail.pDescription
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

        public int DeleteTempateAndDetail(pTemplateParamModel pParamModel)
        {
            if (_con.State == System.Data.ConnectionState.Closed)
                _con.Open();

            int result = 0;
            var trans = _con.BeginTransaction();
            string strQuery = "";
            try
            {
                strQuery = @$"DELETE FROM [dbo].[CFG_tblTemplateDetail] WHERE TemplateID = @TemplateID; ";

                result = _con.Execute(strQuery, new
                {
                    @TemplateID = pParamModel.pTemplateID
                }, transaction: trans);

                if (result > 0)
                {
                    strQuery = @$"DELETE FROM [dbo].[CFG_tblTemplate] WHERE CompanyID = @CompanyID AND TemplateID = @TemplateID; ";

                    result = _con.Execute(strQuery, new
                    {
                        @CompanyID = pParamModel.pCompanyID,
                        @TemplateID = pParamModel.pTemplateID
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
