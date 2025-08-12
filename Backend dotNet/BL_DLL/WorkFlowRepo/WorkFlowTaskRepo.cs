using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using DocumentFormat.OpenXml.Wordprocessing;
using ERP_BLL.Classes;
using Microsoft.Data.SqlClient;
using MODELS_DLL.Models;
using MODELS_DLL.Models.WorkFlow;
using Org.BouncyCastle.Bcpg.Sig;

namespace BL_DLL.WorkFlowRepo
{
    public class WorkFlowTaskRepo
    {
        #region Prop
        private readonly SqlConnection _con;

        #endregion

        #region Ctor

        public WorkFlowTaskRepo()
        {
            _con = new SqlConnection(clsGeneralFunction.GetConnectionString());
        }

        #endregion

        #region WorkFlow Task CRUD Methods 

        //public List<CFG_WF_tblTask> GetAllWFTask(int pCompanyID, int pWorkflowID)
        //{
        //    List<CFG_WF_tblTask> list = new List<CFG_WF_tblTask>();
        //    string strQuery = "", pWhereClause = "";
        //    try
        //    {
        //        if (_con.State == System.Data.ConnectionState.Closed)
        //            _con.Open();

        //        strQuery = @$"SELECT t.TaskID, t.TaskTitle, t.SortIndex, t.WorkFlowID, t.TaskPosition,
        //                    t.TaskType, t.FeatureID, t.TemplateID, t.RoutingType,
        //                    t.TaskLPos, t.TaskTPos, t.Active, t.CompanyID, t.CreatedDate,
        //                    t.CreatedUserID, t.ModifiedDate, t.ModifiedUserID,
        //                    wfD.TranDtlID, wfD.TaskID, wfD.WorkFlowID, wfD.NextTaskID, wfD.WFCondition
        //                FROM CFG_WF_tblTask t
        //                LEFT JOIN CFG_WF_tblWorkFlowDetail wfD ON t.TaskID = wfD.TaskID
        //                WHERE t.CompanyID = @CompanyID AND WorkFlowID = @WorkFlowID; ";

        //        list = _con.Query<CFG_WF_tblTask>(strQuery, new { @CompanyID = pCompanyID, @WorkFlowID = pWorkflowID }).ToList();

        //        _con.Close();
        //    }
        //    catch (Exception)
        //    {
        //        _con.Close();
        //        list = new List<CFG_WF_tblTask>();
        //    }
        //    finally
        //    {
        //        if (_con.State == System.Data.ConnectionState.Open)
        //            _con.Close();
        //    }

        //    return list;
        //}

        //public CFG_WF_tblTask GetWFTaskByTaskID(int pCompanyID, int pTaskID)
        //{
        //    CFG_WF_tblTask template = new CFG_WF_tblTask();
        //    string strQuery = "", pWhereClause = "";
        //    try
        //    {
        //        if (_con.State == System.Data.ConnectionState.Closed)
        //            _con.Open();

        //        strQuery = @$"SELECT t.*, wfD.* FROM [dbo].[CFG_WF_tblTask] t
        //                    INNER JOIN [dbo].[CFG_WF_tblWorkFlowDetail] wfD ON t.TaskID = wfD.TaskID
        //                    WHERE t.Active = @Active AND t.CompanyID = @CompanyID AND t.TaskID = @TaskID; ";

        //        template = _con.Query<CFG_WF_tblTask>(strQuery, new { @Active = true, @CompanyID = pCompanyID, @TaskID = pTaskID }).FirstOrDefault();

        //        _con.Close();
        //    }
        //    catch (Exception)
        //    {
        //        _con.Close();
        //        template = new CFG_WF_tblTask();
        //    }
        //    finally
        //    {
        //        if (_con.State == System.Data.ConnectionState.Open)
        //            _con.Close();
        //    }

        //    return template;
        //}

        public List<CFG_WF_tblTask> GetAllWFTask(int pCompanyID, int pWorkflowID)
        {
            var taskDict = new Dictionary<long, CFG_WF_tblTask>();
            string strQuery = @"
        SELECT 
            t.TaskID, t.TaskTitle, t.SortIndex, t.WorkFlowID, t.TaskPosition,
            t.TaskType, t.FeatureID, t.TemplateID, t.RoutingType,
            t.TaskLPos, t.TaskTPos, t.Active, t.CompanyID, t.CreatedDate,
            t.CreatedUserID, t.ModifiedDate, t.ModifiedUserID,
            wfD.TranDtlID, wfD.TaskID, wfD.WorkFlowID AS WFDetailWorkFlowID,
            wfD.NextTaskID, wfD.WFCondition
        FROM CFG_WF_tblTask t
        LEFT JOIN CFG_WF_tblWorkFlowDetail wfD ON t.TaskID = wfD.TaskID
        WHERE t.CompanyID = @CompanyID AND t.WorkFlowID = @WorkFlowID;
    ";

            try
            {
                if (_con.State == ConnectionState.Closed)
                    _con.Open();

                var list = _con.Query<CFG_WF_tblTask, CFG_WF_tblWorkFlowDetail, CFG_WF_tblTask>(
                    strQuery,
                    (task, detail) =>
                    {
                        if (!taskDict.TryGetValue(task.TaskID, out var currentTask))
                        {
                            currentTask = task;
                            currentTask.WorkFlowDetail = new List<CFG_WF_tblWorkFlowDetail>();
                            taskDict.Add(currentTask.TaskID, currentTask);
                        }

                        if (detail != null && detail.TranDtlID != 0)
                        {
                            currentTask.WorkFlowDetail.Add(detail);
                        }

                        return currentTask;
                    },
                    new { CompanyID = pCompanyID, WorkFlowID = pWorkflowID },
                    splitOn: "TranDtlID"
                ).Distinct().ToList();

                return list;
            }
            catch (Exception)
            {
                return new List<CFG_WF_tblTask>();
            }
            finally
            {
                if (_con.State == ConnectionState.Open)
                    _con.Close();
            }
        }

        public CFG_WF_tblTask GetWFTaskByTaskID(int pCompanyID, int pTaskID)
        {
            CFG_WF_tblTask task = null;

            string sql = @"SELECT t.TaskID, t.TaskTitle, t.SortIndex, t.WorkFlowID, t.TaskPosition,
                            t.TaskType, t.FeatureID, t.TemplateID, t.RoutingType,
                            t.TaskLPos, t.TaskTPos, t.Active, t.CompanyID, t.CreatedDate,
                            t.CreatedUserID, t.ModifiedDate, t.ModifiedUserID,
                            wfD.TranDtlID, wfD.TaskID, wfD.WorkFlowID, wfD.NextTaskID, wfD.WFCondition
                        FROM CFG_WF_tblTask t
                        LEFT JOIN CFG_WF_tblWorkFlowDetail wfD ON t.TaskID = wfD.TaskID
                        WHERE t.Active = @Active AND t.CompanyID = @CompanyID AND t.TaskID = @TaskID;";

            try
            {
                if (_con.State == ConnectionState.Closed)
                    _con.Open();

                var taskDictionary = new Dictionary<long, CFG_WF_tblTask>();

                _con.Query<CFG_WF_tblTask, CFG_WF_tblWorkFlowDetail, CFG_WF_tblTask>(
                    sql,
                    (t, wfDetail) =>
                    {
                        if (!taskDictionary.TryGetValue(t.TaskID, out var taskEntry))
                        {
                            taskEntry = t;
                            taskEntry.WorkFlowDetail = new List<CFG_WF_tblWorkFlowDetail>();
                            taskDictionary.Add(taskEntry.TaskID, taskEntry);
                        }

                        if (wfDetail != null && wfDetail.TranDtlID > 0)
                        {
                            taskEntry.WorkFlowDetail.Add(wfDetail);
                        }

                        return taskEntry;
                    },
                    new { Active = true, CompanyID = pCompanyID, TaskID = pTaskID },
                    splitOn: "TranDtlID"
                );

                task = taskDictionary.Values.FirstOrDefault();
            }
            catch (Exception)
            {
                task = new CFG_WF_tblTask();
            }
            finally
            {
                if (_con.State == ConnectionState.Open)
                    _con.Close();
            }

            return task;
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

        public int DeleteRow(int pCompanyID, int pTaskID)
        {
            int result = 0;
            //string strQuery = "", pWhereClause = "";
            //try
            //{
            //    if (_con.State == System.Data.ConnectionState.Closed)
            //        _con.Open();

            //    strQuery = @$"DELETE FROM [dbo].[CFG_WF_tblTask] WHERE CompanyID = @CompanyID AND TaskID = @TaskID; ";

            //    result = _con.Execute(strQuery, new
            //    {
            //        @CompanyID = pCompanyID,
            //        @TaskID = pTaskID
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

        #endregion

        public int InsertWFTaskAndDetail(pWorkFlowTaskParamModel pParamModel)
        {
            if (_con.State == System.Data.ConnectionState.Closed)
                _con.Open();

            int result = 0;
            var trans = _con.BeginTransaction();
            string strQuery = "", pWhereClause = "";
            try
            {
                int maxTaskID = clsGeneralFunction.GetDefaultOneValue<int>(clsGeneralFunction.GetMaxID("CFG_WF_tblTask WITH (NOLOCK)", "TaskID"));

                if (maxTaskID == 0)
                    throw new Exception("Task ID was not generated!");

                strQuery = @$"INSERT INTO [dbo].[CFG_WF_tblTask] (TaskID ,TaskTitle ,SortIndex ,WorkFlowID ,TaskPosition ,TaskType ,FeatureID ,TemplateID ,RoutingType ,TaskLPos ,TaskTPos ,Active ,CompanyID ,CreatedDate ,CreatedUserID ,ModifiedDate ,ModifiedUserID)
                    VALUES (@TaskID ,@TaskTitle ,@SortIndex ,@WorkFlowID ,@TaskPosition ,@TaskType ,@FeatureID ,@TemplateID ,@RoutingType ,@TaskLPos ,@TaskTPos ,@Active ,@CompanyID ,@CreatedDate ,@CreatedUserID ,@ModifiedDate ,@ModifiedUserID); ";

                result = _con.Execute(strQuery, new
                {
                    @TaskID = maxTaskID,
                    @TaskTitle = pParamModel.pTaskTitle,
                    @SortIndex = pParamModel.pSortIndex,
                    @WorkFlowID = pParamModel.pWorkFlowID,
                    @TaskPosition = pParamModel.pTaskPosition,
                    @TaskType = pParamModel.pTaskType,
                    @FeatureID = pParamModel.pFeatureID,
                    @TemplateID = pParamModel.pTemplateID,
                    @RoutingType = pParamModel.pRoutingType,
                    @TaskLPos = pParamModel.pTaskLPos,
                    @TaskTPos = pParamModel.pTaskTPos,
                    @Active = pParamModel.pActive,
                    @CompanyID = pParamModel.pCompanyID,
                    @CreatedDate = DateTime.Now,
                    @CreatedUserID = pParamModel.pUserID,
                    @ModifiedDate = DateTime.Now,
                    @ModifiedUserID = pParamModel.pUserID
                }, transaction: trans);

                if (result == 1)
                {
                    if (pParamModel.pWorkFlowDetail.Count() > 0)
                    {
                        strQuery = @$"INSERT INTO [dbo].[CFG_WF_tblWorkFlowDetail] (TranDtlID, WorkFlowID, TaskID, NextTaskID, WFCondition, Active, CompanyID)
                            VALUES (@TranDtlID, @WorkFlowID, @TaskID, @NextTaskID, @WFCondition, @Active, @CompanyID); ";
                        foreach (var wfDetail in pParamModel.pWorkFlowDetail)
                        {
                            int maxTranDtlID = clsGeneralFunction.GetDefaultOneValue<int>(clsGeneralFunction.GetMaxID("CFG_WF_tblWorkFlowDetail WITH (NOLOCK)", "TranDtlID"));

                            result += _con.Execute(strQuery, new
                            {
                                @TranDtlID = maxTranDtlID,
                                @WorkFlowID = pParamModel.pWorkFlowID,
                                @TaskID = maxTaskID,
                                @NextTaskID = wfDetail.pNextTaskID,
                                @WFCondition = wfDetail.pWFCondition,
                                @Active = pParamModel.pActive,
                                @CompanyID = pParamModel.pCompanyID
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

        public int UpdateWFTaskAndDetail(pWorkFlowTaskParamModel pParamModel)
        {
            if (_con.State == System.Data.ConnectionState.Closed)
                _con.Open();

            int result = 0;
            var trans = _con.BeginTransaction();
            string strQuery = "", strInsertQuery = "", strUpdateQuery = "", strDeleteQuery = "", pWhereClause = "";
            try
            {
                strQuery = @$"UPDATE [dbo].[CFG_WF_tblTask] SET TaskTitle = @TaskTitle ,SortIndex = @SortIndex ,WorkFlowID = @WorkFlowID,
                            TaskPosition = @TaskPosition,TaskType = @TaskType,FeatureID = @FeatureID,TemplateID = @TemplateID ,RoutingType = @RoutingType,
                            Active = @Active, ModifiedDate = @ModifiedDate ,ModifiedUserID = @ModifiedUserID
                            WHERE TaskID = @TaskID; ";

                result = _con.Execute(strQuery, new
                {
                    @TaskID = pParamModel.pTaskID,
                    @TaskTitle = pParamModel.pTaskTitle,
                    @SortIndex = pParamModel.pSortIndex,
                    @WorkFlowID = pParamModel.pWorkFlowID,
                    @TaskPosition = pParamModel.pTaskPosition,
                    @TaskType = pParamModel.pTaskType,
                    @FeatureID = pParamModel.pFeatureID,
                    @TemplateID = pParamModel.pTemplateID,
                    @RoutingType = pParamModel.pRoutingType,
                    @Active = pParamModel.pActive,
                    @ModifiedDate = DateTime.Now,
                    @ModifiedUserID = pParamModel.pUserID
                }, transaction: trans);

                if (pParamModel.pWorkFlowDetail.Count() > 0)
                {
                    strInsertQuery = @$"INSERT INTO [dbo].[CFG_WF_tblWorkFlowDetail] (TranDtlID, WorkFlowID, TaskID, NextTaskID, WFCondition, Active, CompanyID)
                            VALUES (@TranDtlID, @WorkFlowID, @TaskID, @NextTaskID, @WFCondition, @Active, @CompanyID); ";

                    strUpdateQuery = @$"UPDATE [dbo].[CFG_WF_tblWorkFlowDetail] SET NextTaskID = @NextTaskID, WFCondition = @WFCondition,
                            Active = @Active WHERE TranDtlID = @TranDtlID; ";

                    foreach (var wfDetail in pParamModel.pWorkFlowDetail)
                    {
                        string strWhereClause = $"WHERE WorkFlowID = {wfDetail.pWorkFlowID} AND TaskID = {wfDetail.pTaskID} AND FeatureID = {pParamModel.pFeatureID}";

                        string fieldName = clsGeneralFunction.GetDefaultOneValue<string>(clsGeneralFunction.GetOneValue("CFG_WF_tblCondition WITH (NOLOCK)", "FieldName", strWhereClause));
                        string criteria = clsGeneralFunction.GetDefaultOneValue<string>(clsGeneralFunction.GetOneValue("CFG_WF_tblCondition WITH (NOLOCK)", "Criteria", strWhereClause));
                        string value = clsGeneralFunction.GetDefaultOneValue<string>(clsGeneralFunction.GetOneValue("CFG_WF_tblCondition WITH (NOLOCK)", "Value", strWhereClause));

                        wfDetail.pWFCondition = clsGeneralFunction.BuildSqlCondition(fieldName, criteria, value);

                        if (wfDetail.pTranDtlID == 0 && wfDetail.pNextTaskID > 0)
                        {
                            int maxTranDtlID = clsGeneralFunction.GetDefaultOneValue<int>(clsGeneralFunction.GetMaxID("CFG_WF_tblWorkFlowDetail WITH (NOLOCK)", "TranDtlID"));

                            result += _con.Execute(strInsertQuery, new
                            {
                                @TranDtlID = maxTranDtlID,
                                @WorkFlowID = pParamModel.pWorkFlowID,
                                @TaskID = pParamModel.pTaskID,
                                @NextTaskID = wfDetail.pNextTaskID,
                                @WFCondition = wfDetail.pWFCondition,
                                @Active = pParamModel.pActive,
                                @CompanyID = pParamModel.pCompanyID
                            }, transaction: trans);
                        }
                        else
                        {
                            result += _con.Execute(strUpdateQuery, new
                            {
                                @TranDtlID = wfDetail.pTranDtlID,
                                @NextTaskID = wfDetail.pNextTaskID,
                                @WFCondition = wfDetail.pWFCondition,
                                @Active = pParamModel.pActive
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

        public int DeleteWFTaskAndDetail(pWorkFlowTaskParamModel pParamModel)
        {
            if (_con.State == System.Data.ConnectionState.Closed)
                _con.Open();

            int result = 0;
            var trans = _con.BeginTransaction();
            string strQuery = "";
            try
            {
                strQuery = @$"DELETE FROM [dbo].[CFG_WF_tblWorkFlowDetail] WHERE TaskID = @TaskID;";

                result = _con.Execute(strQuery, new
                {
                    @TaskID = pParamModel.pTaskID
                }, transaction: trans);

                if (result > 0)
                {
                    strQuery = @$"DELETE FROM [dbo].[CFG_WF_tblTask] WHERE CompanyID = @CompanyID AND TaskID = @TaskID; ";

                    result += _con.Execute(strQuery, new
                    {
                        @CompanyID = pParamModel.pCompanyID,
                        @TaskID = pParamModel.pTaskID,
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

        public int SaveFlowChart(List<pWorkFlowTaskParamModel> pParamModel, int pUserID)
        {
            if (_con.State == System.Data.ConnectionState.Closed)
                _con.Open();

            int result = 0;
            var trans = _con.BeginTransaction();
            string strQuery = "", strInsertQuery = "", strUpdateQuery = "", strDeleteQuery = "", pWhereClause = "";
            try
            {
                if (pParamModel.Count() > 0)
                {
                    foreach (var fCPositions in pParamModel)
                    {
                        strQuery = @$"UPDATE [dbo].[CFG_WF_tblTask] SET TaskLPos = @TaskLPos,TaskTPos = @TaskTPos, ModifiedDate = @ModifiedDate,
                            ModifiedUserID = @ModifiedUserID WHERE TaskID = @TaskID; ";

                        result += _con.Execute(strQuery, new
                        {
                            @TaskID = fCPositions.pTaskID,
                            @TaskLPos = fCPositions.pTaskLPos,
                            @TaskTPos = fCPositions.pTaskTPos,
                            @ModifiedDate = DateTime.Now,
                            @ModifiedUserID = pUserID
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
                if (result == 0)
                    trans.Rollback();
                else
                    trans.Commit();

                if (_con.State == System.Data.ConnectionState.Open)
                    _con.Close();
            }

            return result;
        }

        public List<CFG_WF_tblTaskUGMapping> GetTaskUGByTaskID(int pCompanyID, int pTaskID)
        {
            List<CFG_WF_tblTaskUGMapping> list = new List<CFG_WF_tblTaskUGMapping>();
            string strQuery = "";
            try
            {
                if (_con.State == System.Data.ConnectionState.Closed)
                    _con.Open();

                strQuery = @$"SELECT * FROM CFG_WF_tblTaskUGMapping WHERE CompanyID = @CompanyID AND TaskID = @TaskID; ";

                list = _con.Query<CFG_WF_tblTaskUGMapping>(strQuery, new { @CompanyID = pCompanyID, @TaskID = pTaskID }).ToList();

                _con.Close();
            }
            catch (Exception)
            {
                _con.Close();
                list = new List<CFG_WF_tblTaskUGMapping>();
            }
            finally
            {
                if (_con.State == System.Data.ConnectionState.Open)
                    _con.Close();
            }

            return list;
        }
        public int SaveTaskUserGroupMapping(List<pTaskUGMappingParamModel> pParamModel, int pCompanyID)
        {
            if (_con.State == System.Data.ConnectionState.Closed)
                _con.Open();

            int result = 0;
            var trans = _con.BeginTransaction();
            string strInsertQuery = "", strUpdateQuery = "";
            try
            {
                if (pParamModel.Count() > 0)
                {
                    strInsertQuery = @$"INSERT INTO [dbo].[CFG_WF_tblTaskUGMapping] (TranDtlID ,TaskID ,WorkFlowID ,UserGroupID ,CompanyID)
                        VALUES (@TranDtlID ,@TaskID ,@WorkFlowID ,@UserGroupID ,@CompanyID); ";

                    strUpdateQuery = @$"UPDATE [dbo].[CFG_WF_tblTaskUGMapping] SET UserGroupID = @UserGroupID WHERE TranDtlID = @TranDtlID; ";

                    foreach (var taskUGMap in pParamModel)
                    {
                        if (taskUGMap.pTranDtlID == 0 && taskUGMap.pUserGroupID > 0)
                        {
                            int maxTranDtlID = clsGeneralFunction.GetDefaultOneValue<int>(clsGeneralFunction.GetMaxID("CFG_WF_tblTaskUGMapping WITH (NOLOCK)", "TranDtlID"));

                            result += _con.Execute(strInsertQuery, new
                            {
                                @TranDtlID = maxTranDtlID,
                                @TaskID = taskUGMap.pTaskID,
                                @WorkFlowID = taskUGMap.pWorkFlowID,
                                @UserGroupID = taskUGMap.pUserGroupID,
                                @CompanyID = pCompanyID
                            }, transaction: trans);
                        }
                        else if (taskUGMap.pTranDtlID > 0)
                        {
                            result += _con.Execute(strUpdateQuery, new
                            {
                                @TranDtlID = taskUGMap.pTranDtlID,
                                @UserGroupID = taskUGMap.pUserGroupID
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
                if (result == 0)
                    trans.Rollback();
                else
                    trans.Commit();

                if (_con.State == System.Data.ConnectionState.Open)
                    _con.Close();
            }

            return result;
        }

        public int SaveWFTaskConditions(List<pWFTaskConditionParamModel> pParamModel, int pCompanyID)
        {
            if (_con.State == System.Data.ConnectionState.Closed)
                _con.Open();

            int result = 0;
            var trans = _con.BeginTransaction();
            string strInsertQuery = "", strUpdateQuery = "", strUpdateConditionQuery = "";
            try
            {
                if (pParamModel.Count() > 0)
                {
                    strInsertQuery = @$"INSERT INTO [dbo].[CFG_WF_tblCondition] (TranDtlID ,WorkFlowID ,TaskID ,FeatureID ,NextTaskID ,FieldName ,Criteria ,Value ,CompanyID)
                            VALUES (@TranDtlID, @WorkFlowID, @TaskID, @FeatureID, @NextTaskID, @FieldName, @Criteria, @Value, @CompanyID); ";

                    strUpdateQuery = @$"UPDATE [dbo].[CFG_WF_tblCondition] SET WorkFlowID = @WorkFlowID,TaskID = @TaskID ,FeatureID = @FeatureID,
                                    NextTaskID = @NextTaskID,FieldName = @FieldName ,Criteria = @Criteria,Value = @Value WHERE TranDtlID = @TranDtlID ";

                    strUpdateConditionQuery = @$"UPDATE [dbo].[CFG_WF_tblWorkFlowDetail] SET NextTaskID = @NextTaskID, WFCondition = @WFCondition
                                    WHERE TranDtlID = @TranDtlID; ";

                    foreach (var wfTaskCondition in pParamModel)
                    {
                        if (wfTaskCondition.pTranDtlID == 0)
                        {
                            int maxTranDtlID = clsGeneralFunction.GetDefaultOneValue<int>(clsGeneralFunction.GetMaxID("CFG_WF_tblCondition WITH (NOLOCK)", "TranDtlID"));

                            result += _con.Execute(strInsertQuery, new
                            {
                                @TranDtlID = maxTranDtlID,
                                @WorkFlowID = wfTaskCondition.pWorkFlowID,
                                @TaskID = wfTaskCondition.pTaskID,
                                @FeatureID = wfTaskCondition.pFeatureID,
                                @NextTaskID = wfTaskCondition.pNextTaskID,
                                @FieldName = wfTaskCondition.pFieldName,
                                @Criteria = wfTaskCondition.pCriteria,
                                @Value = wfTaskCondition.pValue,
                                @CompanyID = pCompanyID
                            }, transaction: trans);
                        }
                        else if (wfTaskCondition.pTranDtlID > 0)
                        {
                            result += _con.Execute(strUpdateQuery, new
                            {
                                @TranDtlID = wfTaskCondition.pTranDtlID,
                                @WorkFlowID = wfTaskCondition.pWorkFlowID,
                                @TaskID = wfTaskCondition.pTaskID,
                                @FeatureID = wfTaskCondition.pFeatureID,
                                @NextTaskID = wfTaskCondition.pNextTaskID,
                                @FieldName = wfTaskCondition.pFieldName,
                                @Criteria = wfTaskCondition.pCriteria,
                                @Value = wfTaskCondition.pValue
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
                if (result == 0)
                    trans.Rollback();
                else
                    trans.Commit();

                if (_con.State == System.Data.ConnectionState.Open)
                    _con.Close();
            }

            return result;
        }

        public CFG_WF_tblTask GetStartingWFTaskByWorkFlowID(long pCompanyID, long pWorkFlowID)
        {
            CFG_WF_tblTask endingTask = new CFG_WF_tblTask();
            string strQuery = "", pWhereClause = "";
            try
            {
                if (_con.State == System.Data.ConnectionState.Closed)
                    _con.Open();

                strQuery = @$"SELECT t.* FROM CFG_WF_tblTask t
                        LEFT JOIN CFG_WF_tblWorkFlowDetail wfD ON t.TaskID = wfD.TaskID
                        WHERE t.Active = @Active AND t.TaskPosition = 'Start' AND t.CompanyID = @CompanyID AND t.WorkFlowID = @WorkFlowID; ";

                endingTask = _con.Query<CFG_WF_tblTask>(strQuery, new { @Active = true, @CompanyID = pCompanyID, @WorkFlowID = pWorkFlowID }).FirstOrDefault();

                _con.Close();
            }
            catch (Exception)
            {
                _con.Close();
                endingTask = new CFG_WF_tblTask();
            }
            finally
            {
                if (_con.State == System.Data.ConnectionState.Open)
                    _con.Close();
            }

            return endingTask;
        }

        public CFG_WF_tblTask GetEndingWFTaskByWorkFlowID(long pCompanyID, long pWorkFlowID)
        {
            CFG_WF_tblTask endingTask = new CFG_WF_tblTask();
            string strQuery = "", pWhereClause = "";
            try
            {
                if (_con.State == System.Data.ConnectionState.Closed)
                    _con.Open();

                strQuery = @$"SELECT t.* FROM CFG_WF_tblTask t
                        LEFT JOIN CFG_WF_tblWorkFlowDetail wfD ON t.TaskID = wfD.TaskID
                        WHERE t.Active = @Active AND t.TaskPosition = 'End' AND t.CompanyID = @CompanyID AND t.WorkFlowID = @WorkFlowID; ";

                endingTask = _con.Query<CFG_WF_tblTask>(strQuery, new { @Active = true, @CompanyID = pCompanyID, @WorkFlowID = pWorkFlowID }).FirstOrDefault();

                _con.Close();
            }
            catch (Exception)
            {
                _con.Close();
                endingTask = new CFG_WF_tblTask();
            }
            finally
            {
                if (_con.State == System.Data.ConnectionState.Open)
                    _con.Close();
            }

            return endingTask;
        }

        public List<TaskModel> GetDatabyWFTask(int pCompanyID, int pTaskID, int pWorkflowID)
        {
            List<TaskModel> endingTask = new List<TaskModel>();
            string strQuery = "", pWhereClause = "";
            try
            {
                if (_con.State == System.Data.ConnectionState.Closed)
                    _con.Open();

                strQuery = @"SELECT t.TaskID, t.TaskTitle, t.SortIndex, t.WorkFlowID, t.TaskPosition,
                        t.TaskType, t.FeatureID, t.TemplateID, t.RoutingType, t.TaskLPos, t.TaskTPos, t.Active, t.CompanyID, t.CreatedDate,
                        t.CreatedUserID, t.ModifiedDate, t.ModifiedUserID, wfD.TranDtlID, wfD.TaskID, wfD.WorkFlowID AS WFDetailWorkFlowID,
                        wfD.NextTaskID, wfD.WFCondition FROM CFG_WF_tblTask t
                        LEFT JOIN CFG_WF_tblWorkFlowDetail wfD ON t.TaskID = wfD.TaskID
                        WHERE t.CompanyID = @CompanyID AND t.TaskID = @TaskID AND t.WorkFlowID = @WorkFlowID; ";

                endingTask = _con.Query<TaskModel>(strQuery, new { @CompanyID = pCompanyID, @TaskID = pTaskID, @WorkFlowID = pWorkflowID }).ToList();

                _con.Close();
            }
            catch (Exception)
            {
                _con.Close();
                endingTask = new List<TaskModel>();
            }
            finally
            {
                if (_con.State == System.Data.ConnectionState.Open)
                    _con.Close();
            }

            return endingTask;
        }

        public List<CFG_tblUser> GetDatabyTaskProcessWorkflowGroup(int pCompanyID, int pTaskID, int pWorkflowID, int pWFGroupID)
        {
            List<CFG_tblUser> list = new List<CFG_tblUser>();
            string strQuery = "", pWhereClause = "";
            var parameters = new Dictionary<string, object>();
            try
            {
                if (_con.State == System.Data.ConnectionState.Closed)
                    _con.Open();

                strQuery = @"SELECT Distinct CFG_tblUser.UserID, CFG_tblUser.UserFullName, CFG_tblUser.Email  
                        FROM CFG_WF_tblTaskUGMapping  
                        LEFT JOIN CFG_WF_tblWFGroupMapping ON CFG_WF_tblTaskUGMapping.UserGroupID = CFG_WF_tblWFGroupMapping.UserGroupID 
                        INNER JOIN CFG_WF_tblUserGroupMapping ON CFG_WF_tblWFGroupMapping.UserGroupID = CFG_WF_tblUserGroupMapping.UserGroupID 
                        INNER JOIN CFG_tblUser ON CFG_WF_tblUserGroupMapping.UserID = CFG_tblUser.UserID  
                        WHERE CFG_WF_tblTaskUGMapping.CompanyID = @CompanyID AND CFG_WF_tblTaskUGMapping.TaskID = @TaskID AND CFG_WF_tblTaskUGMapping.WorkFlowID = @WorkFlowID ";

                if (pWFGroupID > 0)
                    strQuery += "And CFG_WF_tblWFGroupMapping.WFGroupID = @WFGroupID ";

                parameters.Add("@CompanyID", pCompanyID);
                parameters.Add("@TaskID", pTaskID);
                parameters.Add("@WorkFlowID", pWorkflowID);

                if (pWFGroupID > 0)
                    parameters.Add("@WFGroupID", pWFGroupID);

                list = _con.Query<CFG_tblUser>(strQuery, parameters).ToList();

                _con.Close();
            }
            catch (Exception)
            {
                _con.Close();
                list = new List<CFG_tblUser>();
            }
            finally
            {
                if (_con.State == System.Data.ConnectionState.Open)
                    _con.Close();
            }

            return list;
        }

    }
}
