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
using static Org.BouncyCastle.Asn1.Cmp.Challenge;

namespace BL_DLL.WorkFlowRepo
{
    public class WFTransactionRepository
    {
        #region Prop
        private readonly SqlConnection _con;

        #endregion

        #region Ctor

        public WFTransactionRepository()
        {
            _con = new SqlConnection(clsGeneralFunction.GetConnectionString());
        }

        #endregion

        #region WFTransaction Detail CRUD Methods 

        public List<CFG_WF_tblWFTransaction> GetWFTransactionList(int pCompanyID)
        {
            List<CFG_WF_tblWFTransaction> list = new List<CFG_WF_tblWFTransaction>();
            string strQuery = "", pWhereClause = "";
            try
            {
                if (_con.State == System.Data.ConnectionState.Closed)
                    _con.Open();

                strQuery = @$"SELECT * FROM [dbo].[CFG_WF_tblWFTransaction] WHERE CompanyID = @CompanyID";

                list = _con.Query<CFG_WF_tblWFTransaction>(strQuery, new { @CompanyID = pCompanyID}).ToList();

                _con.Close();
            }
            catch (Exception)
            {
                _con.Close();
                list = new List<CFG_WF_tblWFTransaction>();
            }
            finally
            {
                if (_con.State == System.Data.ConnectionState.Open)
                    _con.Close();
            }

            return list;
        }

        public CFG_WF_tblWFTransaction GetWFTransactionDetailsByID(int pID)
        {
            CFG_WF_tblWFTransaction wftransaction = new CFG_WF_tblWFTransaction();
            string strQuery = "", pWhereClause = "";
            try
            {
                if (_con.State == System.Data.ConnectionState.Closed)
                    _con.Open();

                strQuery = @$"SELECT * FROM [dbo].[CFG_WF_tblWFTransaction] WHERE TranID = @TranID; ";

                wftransaction = _con.Query<CFG_WF_tblWFTransaction>(strQuery, new { @TranID = pID }).FirstOrDefault();

                _con.Close();
            }
            catch (Exception)
            {
                _con.Close();
                wftransaction = new CFG_WF_tblWFTransaction();
            }
            finally
            {
                if (_con.State == System.Data.ConnectionState.Open)
                    _con.Close();
            }

            return wftransaction;

        }

        public int Insert_tblWFTransaction(SqlConnection cn, SqlTransaction tr, ParamWFTransactionModel pParamModel)
        {
            int result = 0;
            string strQuery = "";
            try
            {
                strQuery = @$"INSERT INTO [dbo].[CFG_WF_tblWFTransaction]
                    (TranID ,RefTranID ,RefTransactionID ,WorkFlowID ,TaskID ,TaskDate ,TaskStatus ,UserID ,UserGroupID ,WFGroupID ,CompletionDate ,TaskActivity ,Remarks ,IsCompleted ,CompanyID ,CreatedDate ,CreatedUserID ,ModifiedDate ,ModifiedUserID)
                    VALUES (@TranID ,@RefTranID ,@RefTransactionID ,@WorkFlowID ,@TaskID ,@TaskDate ,@TaskStatus ,@UserID ,@UserGroupID ,@WFGroupID ,@CompletionDate ,@TaskActivity ,@Remarks ,@IsCompleted ,@CompanyID ,@CreatedDate ,@CreatedUserID ,@ModifiedDate ,@ModifiedUserID); 
                ";

                result = cn.Execute(strQuery, new
                {
                    @TranID = pParamModel.pTranID,
                    @RefTranID = pParamModel.pRefTranID,
                    @RefTransactionID = pParamModel.pRefTransactionID,
                    @WorkFlowID = pParamModel.pWorkFlowID,
                    @TaskID = pParamModel.pTaskID,
                    @TaskDate = pParamModel.pTaskDate,
                    @TaskStatus = pParamModel.pTaskStatus,
                    @UserID = pParamModel.pUserID,
                    @UserGroupID = pParamModel.pUserGroupID,
                    @WFGroupID = pParamModel.pWFGroupID,
                    @CompletionDate = pParamModel.pCompletionDate,
                    @TaskActivity = pParamModel.pTaskActivity,
                    @Remarks = pParamModel.pRemarks,
                    @IsCompleted = pParamModel.pIsCompleted,
                    @CompanyID = pParamModel.pCompanyID,
                    @CreatedDate = DateTime.Now,
                    @CreatedUserID = pParamModel.pUserID,
                    @ModifiedDate = DateTime.Now,
                    @ModifiedUserID = pParamModel.pUserID
                }, transaction: tr);
            }
            catch (Exception ex)
            {
                result = 0;
                throw new Exception(ex.Message);
            }

            return result;
        }

        public int Update_tblWFTransaction(SqlConnection cn, SqlTransaction tr, ParamWFTransactionModel pParamModel)
        {
            int result = 0;
            string strQuery = "", pWhereClause = "";
            try
            {
                strQuery = @$"UPDATE [dbo].[CFG_WF_tblWFTransaction] SET RefTranID = @RefTranID ,RefTransactionID = @RefTransactionID,
                          WorkFlowID = @WorkFlowID ,TaskID = @TaskID,TaskDate = @TaskDate ,TaskStatus = @TaskStatus,UserID = @UserID,UserGroupID = @UserGroupID,
                          WFGroupID = @WFGroupID,CompletionDate = @CompletionDate,TaskActivity = @TaskActivity,Remarks = @Remarks,IsCompleted = @IsCompleted,
                          CompanyID = @CompanyID ,ModifiedDate = @ModifiedDate ,
                          ModifiedUserID = @ModifiedUserID WHERE TranID = @TranID ";

                result = cn.Execute(strQuery, new
                {
                    @TranID = pParamModel.pTranID,
                    @RefTranID = pParamModel.pRefTranID,
                    @RefTransactionID = pParamModel.pRefTransactionID,
                    @WorkFlowID = pParamModel.pWorkFlowID,
                    @TaskID = pParamModel.pTaskID,
                    @TaskDate = pParamModel.pTaskDate,
                    @TaskStatus = pParamModel.pTaskStatus,
                    @UserID = pParamModel.pUserID,
                    @UserGroupID = pParamModel.pUserGroupID,
                    @WFGroupID = pParamModel.pWFGroupID,
                    @CompletionDate = pParamModel.pCompletionDate,
                    @TaskActivity = pParamModel.pTaskActivity,
                    @Remarks = pParamModel.pRemarks,
                    @IsCompleted = pParamModel.pIsCompleted,
                    @CompanyID = pParamModel.pCompanyID,
                    @ModifiedDate = DateTime.Now,
                    @ModifiedUserID = pParamModel.pUserID
                }, transaction: tr);
            }
            catch (Exception ex)
            {
                result = 0;
                throw new Exception(ex.Message);
            }

            return result;
        }

        public int DeleteWF_RequestRouting(SqlConnection cn, SqlTransaction tr, int pTranID)
        {
            int result = 0;
            string strQuery = "";
            try
            {
                if (_con.State == System.Data.ConnectionState.Closed)
                    _con.Open();

                strQuery = @$"DELETE FROM [dbo].[CFG_WF_tblWFTransaction] WHERE TranID = @TranID; ";

                result = _con.Execute(strQuery, new
                {
                    @TranID = pTranID
                }, transaction: tr);

            }
            catch (Exception ex)
            {
                result = 0;
                throw new Exception(ex.Message);
            }

            return result;
        }

        public int UpdateStatus(SqlConnection cn, SqlTransaction tr, ParamWFTransactionModel pParamModel)
        {
            int result = 0;
            string strQuery = "";
            try
            {
                strQuery = @$"UPDATE [dbo].[CFG_WF_tblWFTransaction] SET TaskStatus = @NewTaskStatus, UserID = @NewUserID, UserGroupID = @NewUserGroupID,
                          CompletionDate = @NewCompletionDate,Remarks = @NewRemarks, TaskActivity = @NewTaskActivity 
                          WHERE TranID = @TranID AND WorkFlowID = @WorkFlowID AND TaskID = @TaskID AND
                          CompanyID = @CompanyID AND TaskStatus <> @OldTaskStatus ";

                result = cn.Execute(strQuery, new
                {
                    @TranID = pParamModel.pTranID,
                    @WorkFlowID = pParamModel.pWorkFlowID,
                    @TaskID = pParamModel.pTaskID,
                    @CompanyID = pParamModel.pCompanyID,
                    @OldTaskStatus = pParamModel.pTaskStatus,
                    @NewTaskStatus = pParamModel.pTaskStatus,
                    @NewUserID = pParamModel.pUserID,
                    @NewUserGroupID = pParamModel.pUserGroupID,
                    @NewCompletionDate = pParamModel.pCompletionDate,
                    @NewRemarks = pParamModel.pRemarks,
                    @NewTaskActivity = pParamModel.pTaskActivity
                }, transaction: tr);
            }
            catch (Exception ex)
            {
                result = 0;
                throw new Exception(ex.Message);
            }

            return result;
        }

        public int UpdateStatusPartDone(SqlConnection cn, SqlTransaction tr, ParamWFTransactionModel pParamModel)
        {
            int result = 0;
            string strQuery = "";
            try
            {
                strQuery = @$"UPDATE [dbo].[CFG_WF_tblWFTransaction] SET TaskStatus = @NewTaskStatus
                          WHERE TranID = @TranID AND WorkFlowID = @WorkFlowID AND TaskID = @TaskID AND
                          CompanyID = @CompanyID ";

                result = cn.Execute(strQuery, new
                {
                    @TranID = pParamModel.pTranID,
                    @WorkFlowID = pParamModel.pWorkFlowID,
                    @TaskID = pParamModel.pTaskID,
                    @CompanyID = pParamModel.pCompanyID,
                    @NewTaskStatus = pParamModel.pTaskStatus,
                }, transaction: tr);
            }
            catch (Exception ex)
            {
                result = 0;
                throw new Exception(ex.Message);
            }

            return result;
        }

        public int ResetWFRoutingStatus(SqlConnection cn, SqlTransaction tr, ParamWFTransactionModel pParamModel)
        {
            int result = 0;
            string strQuery = "";
            try
            {
                strQuery = @$"UPDATE [dbo].[CFG_WF_tblWFTransaction] SET TaskStatus = @NewTaskStatus, UserID = @NewUserID, UserGroupID = @NewUserGroupID,
                          CompletionDate = @NewCompletionDate,Remarks = @NewRemarks, TaskActivity = @NewTaskActivity 
                          WHERE TaskStatus = 'Pending' AND RefTranID = @RefTranID AND WorkFlowID = @WorkFlowID AND
                          CompanyID = @CompanyID AND WFGroupID = @WFGroupID; ";

                result = cn.Execute(strQuery, new
                {
                    @RefTranID = pParamModel.pRefTranID,
                    @WorkFlowID = pParamModel.pWorkFlowID,
                    @CompanyID = pParamModel.pCompanyID,
                    @WFGroupID = pParamModel.pWFGroupID,
                    @NewTaskStatus = pParamModel.pTaskStatus,
                    @NewUserID = pParamModel.pUserID,
                    @NewUserGroupID = pParamModel.pUserGroupID,
                    @NewCompletionDate = pParamModel.pCompletionDate,
                    @NewRemarks = pParamModel.pRemarks,
                    @NewTaskActivity = pParamModel.pTaskActivity
                }, transaction: tr);
            }
            catch (Exception ex)
            {
                result = 0;
                throw new Exception(ex.Message);
            }

            return result;
        }

        public int MyUpdateRow(SqlConnection cn, SqlTransaction tr, ParamOldAndNewWFTransactionModel pParamModel)
        {
            int result = 0;
            string strQuery = "";
            try
            {
                strQuery = @$"UPDATE [dbo].[CFG_WF_tblWFTransaction] SET RefTranID = @RefTranID ,RefTransactionID = @RefTransactionID,
                          WorkFlowID = @WorkFlowID, TaskID = @TaskID,TaskDate = @TaskDate ,TaskStatus = @TaskStatus,UserID = @UserID,UserGroupID = @UserGroupID,
                          WFGroupID = @WFGroupID,CompletionDate = @CompletionDate,TaskActivity = @TaskActivity,Remarks = @Remarks,IsCompleted = @IsCompleted,
                          ModifiedDate = @ModifiedDate, ModifiedUserID = @ModifiedUserID 
                          WHERE TranID = @OldTranID AND WorkFlowID = @OldWorkFlowID AND TaskID = @OldTaskID AND UserID = @OldUserID AND UserGroupID = @OldUserGroupID
                          AND CompanyID = @CompanyID AND IsCompleted = @OldIsCompleted ";

                result = cn.Execute(strQuery, new
                {
                    @RefTranID = pParamModel.pRefTranID,
                    @RefTransactionID = pParamModel.pRefTransactionID,
                    @WorkFlowID = pParamModel.pWorkFlowID,
                    @TaskID = pParamModel.pTaskID,
                    @TaskDate = pParamModel.pTaskDate,
                    @TaskStatus = pParamModel.pTaskStatus,
                    @UserID = pParamModel.pUserID,
                    @UserGroupID = pParamModel.pUserGroupID,
                    @WFGroupID = pParamModel.pWFGroupID,
                    @CompletionDate = pParamModel.pCompletionDate,
                    @TaskActivity = pParamModel.pTaskActivity,
                    @Remarks = pParamModel.pRemarks,
                    @IsCompleted = pParamModel.pIsCompleted,
                    @ModifiedDate = DateTime.Now,
                    @ModifiedUserID = pParamModel.pUserID,
                    @OldTranID = pParamModel.pOldTranID,
                    @OldWorkFlowID = pParamModel.pOldWorkFlowID,
                    @OldTaskID = pParamModel.pOldTaskID,
                    @OldUserID = pParamModel.pOldUserID,
                    @OldUserGroupID = pParamModel.pOldUserGroupID,
                    @CompanyID = pParamModel.pCompanyID,
                    @OldIsCompleted = pParamModel.pOldIsCompleted,
                }, transaction: tr);
            }
            catch (Exception ex)
            {
                result = 0;
                throw new Exception(ex.Message);
            }

            return result;
        }

        public List<CFG_WF_tblWFTransaction> GetApprovalEndingTasksbyRequestHeadID(SqlConnection cn, SqlTransaction tr, int pCompanyID, int pRefTranID, int pWFID)
        {
            List<CFG_WF_tblWFTransaction> list = new List<CFG_WF_tblWFTransaction>();
            string strQuery = "", pWhereClause = "";
            try
            {
                strQuery = @$"SELECT CFG_WF_tblWFTransaction.*,CFG_WF_tblTask.TaskType FROM CFG_WF_tblWFTransaction WITH (NOLOCK) 
                                Inner Join CFG_WF_tblTask WITH (NOLOCK) on CFG_WF_tblWFTransaction.TaskID = CFG_WF_tblTask.TaskID 
                                WHERE CFG_WF_tblTask.TaskPosition='Final' AND CFG_WF_tblWFTransaction.CompanyID = @CompanyID AND
                                CFG_WF_tblWFTransaction.RefTranID = @TranID AND CFG_WF_tblWFTransaction.WorkFlowID = @WFID ";

                list = cn.Query<CFG_WF_tblWFTransaction>(strQuery, new { @CompanyID = pCompanyID, @TranID = pRefTranID, @WFID = pWFID },
                    transaction: tr).ToList();

            }
            catch (Exception)
            {
                list = new List<CFG_WF_tblWFTransaction>();
            }

            return list;
        }

        public List<CFG_WF_tblWFTransaction> GetEndingTasksbyRequestHeadID(SqlConnection cn, SqlTransaction tr, int pCompanyID, int pRefTranID)
        {
            List<CFG_WF_tblWFTransaction> list = new List<CFG_WF_tblWFTransaction>();
            string strQuery = "", pWhereClause = "";
            try
            {
                strQuery = @$"SELECT CFG_WF_tblWFTransaction.*,CFG_WF_tblTask.TaskType FROM CFG_WF_tblWFTransaction WITH (NOLOCK) 
                                Inner Join CFG_WF_tblTask WITH (NOLOCK)  on CFG_WF_tblWFTransaction.TaskID = CFG_WF_tblTask.TaskID 
                                WHERE CFG_WF_tblTask.TaskPosition = 'End' AND CFG_WF_tblWFTransaction.TaskStatus='Pending' AND
                                CFG_WF_tblWFTransaction.CompanyID = @CompanyID AND CFG_WF_tblWFTransaction.RefTranID = @RefTranID ";

                list = cn.Query<CFG_WF_tblWFTransaction>(strQuery, new { @CompanyID = pCompanyID, @RefTranID = pRefTranID }, transaction: tr).ToList();

            }
            catch (Exception)
            {
                list = new List<CFG_WF_tblWFTransaction>();
            }
           
            return list;
        }

        public List<CFG_WF_tblWFTransaction> GetEmailTask(SqlConnection cn, SqlTransaction tr, int pCompanyID, int pRefTranID)
        {
            List<CFG_WF_tblWFTransaction> list = new List<CFG_WF_tblWFTransaction>();
            string strQuery = "", pWhereClause = "";
            try
            {
                strQuery = @$"SELECT CFG_WF_tblWFTransaction.*,CFG_WF_tblTask.TaskType,CFG_WF_tblTask.TemplateID FROM CFG_WF_tblWFTransaction WITH (NOLOCK) 
                                Inner Join CFG_WF_tblTask WITH (NOLOCK)  on CFG_WF_tblWFTransaction.TaskID = CFG_WF_tblTask.TaskID 
                                WHERE CFG_WF_tblTask.TaskType = 'Email' AND CFG_WF_tblWFTransaction.TaskStatus = 'Pending' AND
                                CFG_WF_tblWFTransaction.CompanyID = @CompanyID AND CFG_WF_tblWFTransaction.RefTranID = @RefTranID ";

                list = cn.Query<CFG_WF_tblWFTransaction>(strQuery, new { @CompanyID = pCompanyID, @RefTranID = pRefTranID }, transaction: tr).ToList();
            }
            catch (Exception)
            {
                list = new List<CFG_WF_tblWFTransaction>();
            }

            return list;
        }

        public List<CFG_WF_tblWFTransaction> GetApprovalTransaction(SqlConnection cn, SqlTransaction tr, int pCompanyID, int pTranID, int pWFID, int pTaskID, int pUserID, int pUserGroupID, bool pIsCompleted)
        {
            List<CFG_WF_tblWFTransaction> list = new List<CFG_WF_tblWFTransaction>();
            string strQuery = "", pWhereClause = "";
            try
            {
                strQuery = @$"SELECT * FROM CFG_WF_tblWFTransaction WITH (Nolock) 
                            WHERE TranID = @TranID AND WorkFlowID = @WFID AND TaskID = @TaskID AND UserID = @UserID AND
                            UserGroupID = @UserGroupID AND CompanyID = @CompanyID AND IsCompleted = @IsCompleted ";

                list = cn.Query<CFG_WF_tblWFTransaction>(strQuery, new
                {
                    @CompanyID = pCompanyID,
                    @TranID = pTranID,
                    @WFID = pWFID,
                    @TaskID = pTaskID,
                    @UserID = pUserID,
                    @UserGroupID = pUserGroupID,
                    @IsCompleted = pIsCompleted
                }, transaction: tr).ToList();

            }
            catch (Exception)
            {
                list = new List<CFG_WF_tblWFTransaction>();
            }

            return list;
        }

        public List<CFG_WF_tblWFTransaction> GetWFTaskCompleted(SqlConnection cn, SqlTransaction tr, int pCompanyID, int pTranID, int pWFID, int pTaskID)
        {
            List<CFG_WF_tblWFTransaction> list = new List<CFG_WF_tblWFTransaction>();
            string strQuery = "", pWhereClause = "";
            try
            {
                strQuery = @$"SELECT * FROM CFG_WF_tblWFTransaction WITH (Nolock)
                            WHERE TaskStatus = 'Pending' AND TranID = @TranID AND WorkFlowID = @WFID AND TaskID = @TaskID AND 
                            CompanyID = @CompanyID ";

                list = cn.Query<CFG_WF_tblWFTransaction>(strQuery, new
                {
                    @CompanyID = pCompanyID,
                    @TranID = pTranID,
                    @WFID = pWFID,
                    @TaskID = pTaskID
                }, transaction: tr).ToList();

            }
            catch (Exception)
            {
                list = new List<CFG_WF_tblWFTransaction>();
            }
            
            return list;
        }

        public int UpdateStatusToPending(SqlConnection cn, SqlTransaction tr, ParamWFTransactionModel pParamModel)
        {
            int result = 0;
            string strQuery = "";
            try
            {
                strQuery = $@"Update [dbo].[CFG_WF_tblWFTransaction] SET TaskStatus = 'Pending' Where RefTranID = @RefTranID and 
                    WorkFlowID = @WFID and TaskID = @TaskID and CompanyID = @CompanyID AND
                    CompletionDate = (select Top 1 CompletionDate from [dbo].[CFG_WF_tblWFTransaction]
                    Where RefTranID = @RefTranID and WorkFlowID = @WFID and TaskID = @TaskID 
                    and CompanyID = @CompanyID order by CompletionDate Desc) ";

                result = cn.Execute(strQuery, new
                {
                    @RefTranID = pParamModel.pRefTranID,
                    @WFID = pParamModel.pWorkFlowID,
                    @TaskID = pParamModel.pTaskID,
                    @CompanyID = pParamModel.pCompanyID,
                }, transaction: tr);
            }
            catch (Exception ex)
            {
                result = 0;
                throw new Exception(ex.Message);
            }

            return result;
        }

        public List<WFTransactionApprovalStatus> GetApprovalStatus(int pCompanyID, int pRefTranID, int pWFID)
        {
            List<WFTransactionApprovalStatus> list = new List<WFTransactionApprovalStatus>();
            string strQuery = "", pWhereClause = "";
            try
            {
                if (_con.State == System.Data.ConnectionState.Closed)
                    _con.Open();

                strQuery = @$"SELECT * FROM [dbo].[vw_WFStatus] 
                    WHERE CompanyID = @CompanyID AND RefTranID = @RefTranID AND WorkFlowID = @WorkFlowID ";

                list = _con.Query<WFTransactionApprovalStatus>(strQuery, 
                    new { @CompanyID = pCompanyID, @RefTranID = pRefTranID, @WorkFlowID = pWFID }).ToList();

                _con.Close();
            }
            catch (Exception)
            {
                _con.Close();
                list = new List<WFTransactionApprovalStatus>();
            }
            finally
            {
                if (_con.State == System.Data.ConnectionState.Open)
                    _con.Close();
            }

            return list;
        }

        public CFG_WF_tblWFTransaction GetDataForApproval(int pCompanyID, int pRefTranID, int pWFID, string pTaskStatus)
        {
            CFG_WF_tblWFTransaction approval = new CFG_WF_tblWFTransaction();
            string strQuery = "", pWhereClause = "";
            try
            {
                if (_con.State == System.Data.ConnectionState.Closed)
                    _con.Open();

                if (!pTaskStatus.Equals("All"))
                    pWhereClause = @$" And TaskStatus = '{pTaskStatus}'";
                
                strQuery = @$"SELECT * FROM [dbo].[vw_WFStatus] 
                        WHERE RefTranID = @RefTranID And TaskType <> 'Email' And WorkFlowID = @WorkFlowID AND CompanyID = @CompanyID {pWhereClause} ";

                approval = _con.Query<CFG_WF_tblWFTransaction>(strQuery, new { @CompanyID = pCompanyID, @RefTranID = pRefTranID,
                    @WorkFlowID = pWFID
                }).FirstOrDefault();

                _con.Close();
            }
            catch (Exception)
            {
                _con.Close();
                approval = new CFG_WF_tblWFTransaction();
            }
            finally
            {
                if (_con.State == System.Data.ConnectionState.Open)
                    _con.Close();
            }

            return approval;
        }
        #endregion
    }
}
