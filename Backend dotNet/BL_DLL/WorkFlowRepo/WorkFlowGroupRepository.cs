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
    public class WorkFlowGroupRepository
    {
        #region Prop
        private readonly SqlConnection _con;

        #endregion

        #region Ctor

        public WorkFlowGroupRepository()
        {
            _con = new SqlConnection(clsGeneralFunction.GetConnectionString());
        }

        #endregion

        #region WorkFlowGroup CRUD Methods 

        public List<CFG_WF_tblWorkFlowGrp> GetAllWorkFlowGroups(int pCompanyID)
        {
            var lookup = new Dictionary<long, CFG_WF_tblWorkFlowGrp>();
            
            string strQuery = @$"SELECT WFG.*, WFGM.* FROM [dbo].[CFG_WF_tblWorkFlowGrp] WFG
                        INNER JOIN [dbo].[CFG_WF_tblWFGroupMapping] WFGM ON WFG.WFGroupID = WFGM.WFGroupID
                        WHERE WFG.CompanyID = @CompanyID; "; ;
            try
            {
                if (_con.State == ConnectionState.Closed)
                    _con.Open();

                _con.Query<CFG_WF_tblWorkFlowGrp, CFG_WF_tblWFGroupMapping, CFG_WF_tblWorkFlowGrp>(
                    strQuery,
                    (group, mapping) =>
                    {
                        if (!lookup.TryGetValue(group.WFGroupID, out var userGroup))
                        {
                            userGroup = group;
                            userGroup.WFGroupMapping = new List<CFG_WF_tblWFGroupMapping>();
                            lookup.Add(group.WFGroupID, userGroup);
                        }

                        if (mapping != null)
                        {
                            userGroup.WFGroupMapping.Add(mapping);
                        }

                        return userGroup;
                    },
                    new { CompanyID = pCompanyID },
                    splitOn: "WFGroupID"
                ).ToList();

                return lookup.Values.ToList();
            }
            catch (Exception ex)
            {
                return new List<CFG_WF_tblWorkFlowGrp>();
            }
            finally
            {
                if (_con.State == ConnectionState.Open)
                    _con.Close();
            }
        }

        public CFG_WF_tblWorkFlowGrp GetWorkFlowGroupByWorkFlowGroupID(int pCompanyID, int pWFGroupID)
        {
            CFG_WF_tblWorkFlowGrp template = new CFG_WF_tblWorkFlowGrp();
            string strQuery = "", pWhereClause = "";
            try
            {
                if (_con.State == System.Data.ConnectionState.Closed)
                    _con.Open();

                strQuery = @$"SELECT * FROM [dbo].[CFG_WF_tblWorkFlowGrp] WHERE Active = @Active AND CompanyID = @CompanyID AND WFGroupID = @WFGroupID; ";

                template = _con.Query<CFG_WF_tblWorkFlowGrp>(strQuery, new { @Active = true, @CompanyID = pCompanyID, @WFGroupID = pWFGroupID }).FirstOrDefault();

                _con.Close();
            }
            catch (Exception)
            {
                _con.Close();
                template = new CFG_WF_tblWorkFlowGrp();
            }
            finally
            {
                if (_con.State == System.Data.ConnectionState.Open)
                    _con.Close();
            }

            return template;
        }

        public int InsertRow(CFG_WF_tblWorkFlowGrp pParamModel)
        {
            int result = 0;
            string strQuery = "", pWhereClause = "";
            try
            {
                if (_con.State == System.Data.ConnectionState.Closed)
                    _con.Open();

                strQuery = @$"INSERT INTO [dbo].[CFG_WF_tblWorkFlowGrp] (WFGroupID, WFGroupName, Active, CompanyID, CreatedDate, CreatedUserID, ModifiedDate, ModifiedUserID)
                            VALUES (@WFGroupID, @WFGroupName, @Active, @CompanyID, @CreatedDate, @CreatedUserID, @ModifiedDate, @ModifiedUserID) ";

                result = _con.Execute(strQuery, new
                {
                    @WFGroupID = pParamModel.WFGroupID,
                    @WFGroupName = pParamModel.WFGroupName,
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

        public int UpdateRow(CFG_WF_tblWorkFlowGrp pParamModel)
        {
            int result = 0;
            string strQuery = "", pWhereClause = "";
            try
            {
                if (_con.State == System.Data.ConnectionState.Closed)
                    _con.Open();

                strQuery = @$"UPDATE [dbo].[CFG_WF_tblWorkFlowGrp] SET WFGroupName = @WFGroupName, Active = @Active, 
                            ModifiedDate = @ModifiedDate, ModifiedUserID = @ModifiedUserID WHERE WFGroupID = @WFGroupID;  ";

                result = _con.Execute(strQuery, new
                {
                    @WFGroupID = pParamModel.WFGroupID,
                    @WorkFlowGroupName = pParamModel.WFGroupName,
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

        public int DeleteRow(int pCompanyID, int pWFGroupID)
        {
            int result = 0;
            string strQuery = "", pWhereClause = "";
            try
            {
                if (_con.State == System.Data.ConnectionState.Closed)
                    _con.Open();

                strQuery = @$"DELETE FROM [dbo].[CFG_WF_tblWorkFlowGrp] WHERE CompanyID = @CompanyID AND WFGroupID = @WFGroupID; ";

                result = _con.Execute(strQuery, new
                {
                    @CompanyID = pCompanyID,
                    @WFGroupID = pWFGroupID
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

        public int InsertWorkFlowGroupAndMapping(pWorkFlowGroupParamModel pParamModel)
        {
            if (_con.State == System.Data.ConnectionState.Closed)
                _con.Open();

            int result = 0;
            var trans = _con.BeginTransaction();
            string strQuery = "", pWhereClause = "";
            try
            {
                int maxWFGroupID = clsGeneralFunction.GetDefaultOneValue<int>(clsGeneralFunction.GetMaxID("CFG_WF_tblWorkFlowGrp WITH (NOLOCK)", "WFGroupID"));

                if (maxWFGroupID == 0)
                    throw new Exception("WorkFlow Group ID was not generated!");

                strQuery = @$"INSERT INTO [dbo].[CFG_WF_tblWorkFlowGrp] (WFGroupID, WFGroupName, Active, CompanyID, CreatedDate, CreatedUserID, ModifiedDate, ModifiedUserID)
                            VALUES (@WFGroupID, @WFGroupName, @Active, @CompanyID, @CreatedDate, @CreatedUserID, @ModifiedDate, @ModifiedUserID) ";

                result = _con.Execute(strQuery, new
                {
                    @WFGroupID = maxWFGroupID,
                    @WFGroupName = pParamModel.pWFGroupName,
                    @Active = pParamModel.pActive,
                    @CompanyID = pParamModel.pCompanyID,
                    @CreatedDate = DateTime.Now,
                    @CreatedUserID = pParamModel.pUserID,
                    @ModifiedDate = DateTime.Now,
                    @ModifiedUserID = pParamModel.pUserID
                }, transaction: trans);

                if (result == 1)
                {
                    if (pParamModel.pWFGroupMapping.Count() > 0)
                    {
                        strQuery = @$"INSERT INTO [dbo].[CFG_WF_tblWFGroupMapping] (WFGroupID, TranDtlID,UserGroupID, CompanyID, CreatedDate, CreatedUserID, ModifiedDate, ModifiedUserID)
                            VALUES (@WFGroupID, @TranDtlID, @UserGroupID, @CompanyID, @CreatedDate, @CreatedUserID, @ModifiedDate, @ModifiedUserID); ";

                        foreach (var wfMap in pParamModel.pWFGroupMapping)
                        {
                            int maxTranDtlID = clsGeneralFunction.GetDefaultOneValue<int>(clsGeneralFunction.GetMaxID("CFG_WF_tblWFGroupMapping WITH (NOLOCK)", "TranDtlID"));

                            result += _con.Execute(strQuery, new
                            {
                                @WFGroupID = maxWFGroupID,
                                @TranDtlID = maxTranDtlID,
                                @UserGroupID = wfMap.pUserGroupID,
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

        public int UpdateWorkFlowGroupAndMapping(pWorkFlowGroupParamModel pParamModel)
        {
            if (_con.State == System.Data.ConnectionState.Closed)
                _con.Open();

            int result = 0;
            var trans = _con.BeginTransaction();
            string strQuery = "", strInsertQuery = "", strUpdateQuery = "", strDeleteQuery = "", pWhereClause = "";
            try
            {
                strQuery = @$"UPDATE [dbo].[CFG_WF_tblWorkFlowGrp] SET WFGroupName = @WFGroupName, Active = @Active, 
                            ModifiedDate = @ModifiedDate, ModifiedUserID = @ModifiedUserID WHERE WFGroupID = @WFGroupID; ";

                result = _con.Execute(strQuery, new
                {
                    @WFGroupID = pParamModel.pWFGroupID,
                    @WorkFlowGroupName = pParamModel.pWFGroupName,
                    @Active = pParamModel.pActive,
                    @ModifiedDate = DateTime.Now,
                    @ModifiedUserID = pParamModel.pUserID
                }, transaction: trans);

                if (pParamModel.pWFGroupMapping.Count() > 0)
                {
                    strInsertQuery = @$"INSERT INTO [dbo].[CFG_WF_tblWFGroupMapping] (WFGroupID, TranDtlID,UserGroupID, CompanyID, CreatedDate, CreatedUserID, ModifiedDate, ModifiedUserID)
                            VALUES (@WFGroupID, @TranDtlID, @UserGroupID, @CompanyID, @CreatedDate, @CreatedUserID, @ModifiedDate, @ModifiedUserID); ";

                    strUpdateQuery = @$"UPDATE [dbo].[CFG_WF_tblWFGroupMapping] SET WFGroupID = @WFGroupID, UserGroupID = @UserGroupID,
                            ModifiedDate = @ModifiedDate, ModifiedUserID = @ModifiedUserID WHERE TranDtlID = @TranDtlID; ";

                    strDeleteQuery = @$"DELETE FROM [dbo].[CFG_WF_tblWFGroupMapping] WHERE TranDtlID = @TranDtlID; ";

                    foreach (var wfMap in pParamModel.pWFGroupMapping)
                    {
                        if (wfMap.pTranDtlID == 0 && wfMap.pUserGroupID > 0)
                        {
                            int maxTranDtlID = clsGeneralFunction.GetDefaultOneValue<int>(clsGeneralFunction.GetMaxID("CFG_WF_tblUserGroupMapping WITH (NOLOCK)", "TranDtlID"));

                            result = _con.Execute(strQuery, new
                            {
                                @WFGroupID = pParamModel.pWFGroupID,
                                @TranDtlID = maxTranDtlID,
                                @UserGroupID = wfMap.pUserGroupID,
                                @CompanyID = pParamModel.pCompanyID,
                                @CreatedDate = DateTime.Now,
                                @CreatedUserID = pParamModel.pUserID,
                                @ModifiedDate = DateTime.Now,
                                @ModifiedUserID = pParamModel.pUserID
                            }, transaction: trans);
                        }
                        else if (wfMap.pTranDtlID > 0 && wfMap.pUserGroupID == 0)
                        {
                            result += _con.Execute(strDeleteQuery, new
                            {
                                @TranDtlID = wfMap.pTranDtlID
                            }, transaction: trans);
                        }
                        else
                        {
                            result = _con.Execute(strUpdateQuery, new
                            {
                                @TranDtlID = wfMap.pTranDtlID,
                                @WFGroupID = pParamModel.pWFGroupID,
                                @UserGroupID = wfMap.pUserGroupID,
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

        public int DeleteWorkFlowGroupAndMapping(pWorkFlowGroupParamModel pParamModel)
        {
            if (_con.State == System.Data.ConnectionState.Closed)
                _con.Open();

            int result = 0;
            var trans = _con.BeginTransaction();
            string strQuery = "";
            try
            {
                strQuery = @$"DELETE FROM [dbo].[CFG_WF_tblWFGroupMapping] WHERE WFGroupID = @WFGroupID AND CompanyID = @CompanyID; ";

                result = _con.Execute(strQuery, new
                {
                    @WFGroupID = pParamModel.pWFGroupID,
                    @CompanyID = pParamModel.pCompanyID
                }, transaction: trans);

                if (result > 0)
                {
                    strQuery = @$"DELETE FROM [dbo].[CFG_WF_tblWorkFlowGrp] WHERE CompanyID = @CompanyID AND WFGroupID = @WFGroupID; ";

                    result += _con.Execute(strQuery, new
                    {
                        @WFGroupID = pParamModel.pWFGroupID,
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

        public List<CFG_WF_tblWorkFlowGrp> GetWFGroupByUserID(long pCompanyID, long pUserID)
        {
            List<CFG_WF_tblWorkFlowGrp> template = new List<CFG_WF_tblWorkFlowGrp>();
            string strQuery = "", pWhereClause = "";
            try
            {
                if (_con.State == System.Data.ConnectionState.Closed)
                    _con.Open();

                strQuery = @$"SELECT WFGroupMap.WFGroupID, UGroup.UserGroupID, UGroup.UserGroupName FROM [dbo].[CFG_WF_tblWFGroupMapping] WFGroupMap 
                        INNER JOIN [dbo].[CFG_WF_tblWorkFlowGrp] WFGroup on WFGroupMap.WFGroupID = WFGroup.WFGroupID
                        INNER JOIN [dbo].[CFG_WF_tblUserGrp] UGroup ON WFGroupMap.UserGroupID = UGroup.UserGroupID
                        INNER JOIN [dbo].[CFG_WF_tblUserGroupMapping] UGroupMap ON WFGroupMap.UserGroupID = UGroupMap.UserGroupID
                        WHERE UGroupMap.UserID = @UserID AND UGroupMap.CompanyID = @CompanyID; ";

                template = _con.Query<CFG_WF_tblWorkFlowGrp>(strQuery, new { @CompanyID = pCompanyID, @UserID = pUserID }).ToList();

                _con.Close();
            }
            catch (Exception)
            {
                _con.Close();
                template = new List<CFG_WF_tblWorkFlowGrp>();
            }
            finally
            {
                if (_con.State == System.Data.ConnectionState.Open)
                    _con.Close();
            }

            return template;
        }

    }
}
