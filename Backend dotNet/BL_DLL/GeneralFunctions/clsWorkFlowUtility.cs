using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection.Metadata;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using BL_DLL.General;
using BL_DLL.GeneralRepo;
using BL_DLL.UserRepo;
using BL_DLL.WorkFlowRepo;
using ERP_BLL.Classes;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using MODELS_DLL.Models;
using MODELS_DLL.Models.Company;
using MODELS_DLL.Models.WorkFlow;
using static Org.BouncyCastle.Asn1.Cmp.Challenge;

namespace BL_DLL.GeneralFunctions
{
    public class clsWorkFlowUtility
    {
        private static clsEncryption _clsEncryption;
        private static clsGeneralFunction _clsGeneralFunction;
        private readonly TemplateRepository _templateRepository;
        private readonly TemplateDetailRepository _templateDetailRepository;
        private readonly UserGroupRepository _userGroupRepository;
        private readonly UserGroupMappingRepository _userGroupMappingRepository;
        private readonly WorkFlowGroupRepository _workFlowGroupRepository;
        private readonly WorkFlowTaskRepo _workFlowTaskRepo;
        private readonly WorkFlowRepository _workFlowRepository;
        private readonly WorkFlowDetailRepository _workFlowDetailRepository;
        private readonly BranchRepository _branchRepository;
        private readonly UserRoleRepository _userRepository;
        private readonly WFTransactionRepository _wfTransactionRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly clsNetworkUtils _network;
        private readonly Email _email;
        private readonly GeneralRepository _generalRepository;

        private readonly string _ipAddress;
        public static string ClientDateFormat = "dd/MM/yyyy";
        public static string ServerDateFormat = "MM/dd/yyyy";
        public static string pAdminEmail = "";
        public static string pSystemLink = "";

        public clsWorkFlowUtility(IConfiguration configuration, clsEncryption clsEncryption, clsGeneralFunction clsGeneralFunction)
        {
            _clsEncryption = clsEncryption;
            _templateRepository = new TemplateRepository();
            _templateDetailRepository = new TemplateDetailRepository();
            _userGroupRepository = new UserGroupRepository();
            _workFlowGroupRepository = new WorkFlowGroupRepository();
            _workFlowTaskRepo = new WorkFlowTaskRepo();
            _branchRepository = new BranchRepository(clsGeneralFunction);
            _userRepository = new UserRoleRepository(_network, _clsGeneralFunction, _email, _clsEncryption, new FeatureHeadRepository(_clsGeneralFunction, _clsEncryption));
            _wfTransactionRepository = new WFTransactionRepository();
            _workFlowRepository = new WorkFlowRepository();
            _generalRepository = new GeneralRepository(configuration, clsGeneralFunction, clsEncryption, _email);

            ServerDateFormat = configuration.GetSection("AppSettings:ServerDateFormat").Value ?? ServerDateFormat;
            ClientDateFormat = configuration.GetSection("AppSettings:ClientDateFormat").Value ?? ClientDateFormat;
            pAdminEmail = configuration.GetSection("EmailSettings:AdminEmail").Value ?? "";
            pSystemLink = configuration.GetSection("EmailSettings:Link").Value ?? "";
        }

        public void WFInitiateApproval(SqlConnection cn, SqlTransaction tr, long pTranDtlID, long pTranID, string pTransactionID,
        long pWFID, long pCompanyID, long pRequesterID, long pUserID, string pStatus, long pBranchID, Dictionary<string, string> pWFConditions)
        {
            try
            {
                var WFSL = new SortedList();
                WFSL.Clear();

                List<CFG_WF_tblWorkFlowGrp> dtWorkFlowGroup = _workFlowGroupRepository.GetWFGroupByUserID(pCompanyID, pRequesterID);
                Task<CFG_tblBranch> branch = _branchRepository.GetBranchById(pBranchID);

                string strUserGroupName = string.Empty;
                int intWorkFlowGroupID = 0;

                if (dtWorkFlowGroup.Count() > 0)
                {
                    strUserGroupName = dtWorkFlowGroup.FirstOrDefault().UserGroupName.ToString();
                }

                if (branch != null)
                    intWorkFlowGroupID = Convert.ToInt32(branch.Result?.WorkFlowGroupID);

                foreach (var WFCond in pWFConditions)
                {
                    WFSL.Add(WFCond.Key, WFCond.Value);
                }

                if (!WFSL.ContainsKey("UserGroupName"))
                    WFSL.Add("UserGroupName", strUserGroupName);

                SaveWFApprovalTransaction(cn, tr, WFSL, pTranDtlID, pTranID, pTransactionID, pWFID, pCompanyID, true, pRequesterID, 0, intWorkFlowGroupID, false,
                    "", pStatus);
            }
            catch (Exception ex)
            {
            }
        }

        public void BuildEmailWF(SqlConnection cnSave, SqlTransaction tr,
                       long pTranId, string pRefTransactionId, string pType, long pUserId,
                       List<EmailSchema> pEmailToUsers, long pCompanyId, long pWfId)
        {
            //var boCompany = new BO_Company();
            long defaultLanguageId = 0; // or fetch from boCompany

            long emailId = 0;
            CFG_WF_tblWorkFlow wfDetails = _workFlowRepository.GetWorkFlowByWorkFlowID((int)pCompanyId, (int)pWfId); // Assumes this returns a POCO or dictionary

            if (wfDetails != null)
            {
                if (pType == "Returned")
                    emailId = wfDetails.ReturnTemplateID;
                else if (pType == "Rejected")
                    emailId = wfDetails.RejectTemplateID;
                else if (pType == "Submitted")
                    emailId = wfDetails.SubmitTemplateID;
                else if (pType == "Approved")
                    emailId = wfDetails.ApprovedTemplateID;
            }

            var emailInfoList = new List<EmailInfo> {
                new EmailInfo
                {
                    RefTransactionId = pRefTransactionId,
                    TranId = pTranId,
                    WFId = pWfId,
                    EmailID = emailId,
                    UserID = pUserId,
                    CompanyID = pCompanyId
                }
            };

            var emailUserMap = new Dictionary<long, CFG_tblUser>();

            foreach (var email in emailInfoList)
            {
                var user = _userRepository.GetUserByUserId(email.UserID);
                if (user != null && !emailUserMap.ContainsKey(user.Result.UserID))
                    emailUserMap[user.Result.UserID] = user.Result;
            }

            var sender = _userRepository.GetUserByUserId(pUserId);
            var senderName = sender.Result?.UserFullName ?? string.Empty;

            // PopulateEmail using list instead of DataTable
            ComposeWorkflowEmails(cnSave, tr, emailUserMap.Values.ToList(), emailId,
                          senderName, defaultLanguageId, pRefTransactionId,
                          pTranId, "", pEmailToUsers);
        }

        public void ComposeWorkflowEmails(SqlConnection cnSave, SqlTransaction transaction, List<CFG_tblUser> emailUsers,
            long emailTemplateId, string senderName, long defaultLanguageId, string refTransactionId, long refTranId, string ccEmailAddress,
            List<EmailSchema> emailMessages)
        {
            foreach (var user in emailUsers)
            {
                var toEmail = user.Email;
                var userId = user.UserID;
                var userFullName = user.UserFullName;
                long languageId = 0; //user.LanguageID;

                string emailSubject = string.Empty;
                string emailBody = string.Empty;

                // Attempt to get email template based on user language
                var emailTemplate = _templateDetailRepository.GetTemplateDetailsByTemplateID((int)emailTemplateId)
                    ?? _templateDetailRepository.GetTemplateDetailsByTemplateID((int)emailTemplateId);

                var submitter = userFullName;
                var submittedDate = DateTime.Now;

                if (emailTemplate != null)
                {
                    string subjectTemplate = emailTemplate.Subject.ToString();
                    string bodyTemplate = emailTemplate.Text.ToString();

                    var tokens = ReplaceEmailTokens(cnSave, transaction, subjectTemplate, bodyTemplate,
                                                     refTransactionId, refTranId, userId, userFullName,
                                                     submitter, submittedDate);

                    emailSubject = tokens.Subject.ToString() ?? "";
                    emailBody = tokens.TemplateText.ToString() ?? "";
                }

                emailMessages.Add(new EmailSchema
                {
                    FromEmail = pAdminEmail,
                    Recepient = toEmail,
                    EmailSubject = emailSubject,
                    EmailText = emailBody
                });
            }
        }

        public List<WFEmailSchema> SetWFEmailSchema()
        {
            return new List<WFEmailSchema>();
        }

        public EmailTemplateResult ReplaceEmailTokens(SqlConnection cnSave, SqlTransaction transaction, string subjectTemplate,
            string emailTextTemplate, string refTransactionID, long refTranID, long userID, string userFullName, string submitter, DateTime submittedDate)
        {
            string systemLink = pSystemLink ?? string.Empty;
            string documentLink = $"<a href='{systemLink}'>{systemLink}</a>";
            string systemTime = DateTime.Now.ToString("g") + " " + TimeZoneInfo.Local.StandardName;
            string dateFormat = "dd/MM/yyyy"; // You can optionally load this from user preferences
            string strSubmittedDate = clsGeneralFunction.ConvertToFormattedDate(submittedDate.ToString(), dateFormat);

            string subject = subjectTemplate
                .Replace("{SubmittedDate}", strSubmittedDate)
                .Replace("{DocumentNo}", refTransactionID)
                //.Replace("#Systemtime", systemTime)
                .Replace("{Requester}", submitter)
                .Replace("{Approver}", userFullName)
                .Replace("{ERPLink}", documentLink);

            string emailText = emailTextTemplate
               .Replace("{SubmittedDate}", strSubmittedDate)
                .Replace("{DocumentNo}", refTransactionID)
                //.Replace("#Systemtime", systemTime)
                .Replace("{Requester}", submitter)
                .Replace("{Approver}", userFullName)
                .Replace("{ERPLink}", documentLink);

            return new EmailTemplateResult
            {
                Subject = subject,
                TemplateText = emailText
            };
        }

        public List<EmailSchema> SetEmailSchema()
        {
            return new List<EmailSchema>();
        }

        public void EmailTask(SqlConnection cn, SqlTransaction tr, long pRefTranID,
                     List<EmailSchema> pEmailToUsers, long pUserID, long pCompanyID)
        {
            var emailTasks = new List<WFEmailSchema>();
            List<CFG_WF_tblWFTransaction> tasks = _wfTransactionRepository.GetEmailTask(cn, tr, (int)pCompanyID, (int)pRefTranID);

            foreach (var task in tasks)
            {
                var wfCondition = new SortedList();
                var taskType = task.TaskType;
                var taskID = task.TaskID;
                var templateID = task.TemplateID;
                var refTransactionID = task.RefTransactionID;
                var tranID = task.TranID;
                var workFlowGroupID = task.WFGroupID;
                var wfID = task.WorkFlowID;
                var companyID = task.CompanyID;

                string userGroupName = "";
                var wfGroup = _workFlowGroupRepository.GetWFGroupByUserID(pCompanyID, pUserID);

                if (wfGroup.Count() > 0)
                    userGroupName = wfGroup.FirstOrDefault().UserGroupName;

                wfCondition.Add("UserGroupName", userGroupName);

                emailTasks.Add(new WFEmailSchema
                {
                    RefTransactionID = refTransactionID,
                    TranID = tranID,
                    WorkFlowGroupID = workFlowGroupID,
                    WFID = (int)wfID,
                    TaskID = taskID,
                    EmailID = templateID,
                    UserID = pUserID,
                    CompanyID = companyID
                });

                UpdateWFApprovalTransaction(
                    cn, tr, pRefTranID, tranID, refTransactionID, wfID,
                    taskID, 0, 0, companyID, taskType, workFlowGroupID,
                    "Update", "Done", "", "Email"
                );

                SaveWFApprovalTransaction(
                    cn, tr, wfCondition, pRefTranID, tranID, refTransactionID,
                    wfID, companyID, false, 0, taskID, workFlowGroupID, false, "", "Email"
                );
            }

            var distinctEmailTasks = emailTasks
                .GroupBy(t => new { t.RefTransactionID, t.WorkFlowGroupID, t.WFID, t.TaskID, t.EmailID, t.UserID, t.CompanyID })
                .Select(g => g.First())
                .ToList();

            foreach (var task in distinctEmailTasks)
            {
                SendEmail(cn, tr, task.RefTransactionID, 0,
                          task.WorkFlowGroupID, task.WFID, task.TaskID, task.EmailID,
                          task.UserID, task.CompanyID, pRefTranID, pEmailToUsers);
            }
        }

        public async Task SendEmail(SqlConnection cnSave, SqlTransaction transaction, string pRefTransactionID,
                      long pTranID, long pWorkflowGroupID, long pWfID,
                      long pTaskID, long pEmailID, long pRequesterID, long pCompanyID,
                      long pRefTranID, List<EmailSchema> pEmailToUsers)
        {
            //BOTask.m_Connection = cnSave;
            //BOTask.m_Transaction = transaction;

            List<CFG_tblUser> userGroup = _workFlowTaskRepo.GetDatabyTaskProcessWorkflowGroup((int)pCompanyID, (int)pTaskID, (int)pWfID, (int)pWorkflowGroupID);
            //List<User> userGroupCC = BOTask.GetDatabyTaskProcessWorkflowGroupCC(pTaskID, pWfID, pWorkflowGroupID);
            string ccEmailAddresses = ""; //GetEmailCC(userGroupCC);

            const long DefaultLanguageID = 1; // Hardcoded for now

            // Merge userGroup by UserID
            var emailUsersDict = new Dictionary<long, CFG_tblUser>();
            foreach (var user in userGroup)
            {
                if (!emailUsersDict.ContainsKey(user.UserID))
                {
                    emailUsersDict[user.UserID] = user;
                }
            }

            // Get sender info
            var requester = _userRepository.GetUserByUserId(pRequesterID);
            string senderName = requester.Result?.UserFullName ?? "";

            // Filter out requester from recipients
            var filteredEmailUsers = emailUsersDict.Values
                .Where(u => u.UserID != pRequesterID)
                .ToList();

            // Get other task data if needed
            var taskUsers = _workFlowTaskRepo.GetDatabyWFTask((int)pCompanyID, (int)pTaskID, (int)pWfID); // You can use this inside PopulateEmail if needed

            ComposeWorkflowEmails(cnSave, transaction, filteredEmailUsers, pEmailID, senderName, DefaultLanguageID, pRefTransactionID, pRefTranID,
                ccEmailAddresses, pEmailToUsers);
        }

        public void SaveWFApprovalTransaction(SqlConnection cnSave, SqlTransaction tr, SortedList pWfConditionSL, long pRefTranID, long pTranID, string pRefTransactionID,
            long pWFID, long pCompanyID, bool pIsStarting, long pEmployeeID, long pTaskID, long pWorkFlowGroupID, bool pIsUpdate, string pRemarks, string pTaskAction)
        {
            long currentTaskID = pTaskID;
            string TaskType = string.Empty;
            long endingTaskID = 0;

            var endingTasks = _workFlowTaskRepo.GetEndingWFTaskByWorkFlowID(pCompanyID, pWFID); // List<TaskModel>
            if (endingTasks != null)
            {
                endingTaskID = endingTasks.TaskID;
            }

            if (pIsStarting)
            {
                var startingTasks = _workFlowTaskRepo.GetStartingWFTaskByWorkFlowID(pCompanyID, pWFID); // List<TaskModel>
                if (startingTasks != null)
                {
                    currentTaskID = startingTasks.TaskID;
                    TaskType = startingTasks.TaskType;
                }

                UpdateWFApprovalTransaction(
                    cnSave, tr, pRefTranID, pTranID, pRefTransactionID, pWFID, currentTaskID, pEmployeeID,
                    0, pCompanyID, TaskType, pWorkFlowGroupID, "Insert", "Done", pRemarks, pTaskAction);
            }

            string Taskstatus = "Done";

            if (pIsUpdate)
            {
                UpdateWFApprovalTransaction(
                    cnSave, tr, pRefTranID, pTranID, pRefTransactionID, pWFID, currentTaskID, pEmployeeID,
                    0, pCompanyID, string.Empty, pWorkFlowGroupID, "Update", Taskstatus, pRemarks, pTaskAction);
            }

            if (Taskstatus == "Done")
            {
                CreateRowsForNextTask(
                    cnSave, tr, pWfConditionSL, pRefTranID, pTranID, pRefTransactionID, pWFID, pCompanyID,
                    currentTaskID, pWorkFlowGroupID, endingTaskID);
            }
        }

        public void UpdateWFApprovalTransaction(SqlConnection cn, SqlTransaction tr, long pRefTranID, long pTranID, string pRefTransactionID,
                long pWFID, long pTaskID, long pUserID, long pUserGroupID, long pCompanyID, string pTaskType,
                long pWorkFlowGroupID, string pMode, string pTaskstatus, string pRemarks, string pTaskAction)
        {
            try
            {
                //BOApprovalTran.m_Connection = cnSave;
                //BOApprovalTran.m_Transaction = tr;
                //BOTask.m_Connection = cnSave;
                //BOTask.m_Transaction = tr;
                ParamWFTransactionModel paramWFTransactionModel = new ParamWFTransactionModel();
                ParamOldAndNewWFTransactionModel pParamModel = new ParamOldAndNewWFTransactionModel();

                var Task = _workFlowTaskRepo.GetWFTaskByTaskID((int)pCompanyID, (int)pTaskID); // This should return a strongly-typed Task object

                if (Task != null)
                {
                    if (pMode == "Insert")
                    {
                        bool isCompleted = pTaskstatus.Equals("Pending") ? false : true;
                        var existingApproval = _wfTransactionRepository.GetApprovalTransaction(cn, tr, (int)pCompanyID, (int)pTranID, (int)pWFID, (int)pTaskID, (int)pUserID, (int)pUserGroupID, false);

                        if (existingApproval.Count() == 0)
                        {
                            paramWFTransactionModel.pTranID = pTranID;
                            paramWFTransactionModel.pRefTranID = pRefTranID;
                            paramWFTransactionModel.pRefTransactionID = pRefTransactionID;
                            paramWFTransactionModel.pWorkFlowID = pWFID;
                            paramWFTransactionModel.pTaskID = pTaskID;
                            paramWFTransactionModel.pTaskDate = DateTime.Now;
                            paramWFTransactionModel.pTaskStatus = pTaskstatus;
                            paramWFTransactionModel.pUserID = pUserID;
                            paramWFTransactionModel.pUserGroupID = pUserGroupID;
                            paramWFTransactionModel.pWFGroupID = pWorkFlowGroupID;
                            paramWFTransactionModel.pCompletionDate = DateTime.Now;
                            paramWFTransactionModel.pTaskActivity = pTaskAction;
                            paramWFTransactionModel.pRemarks = pRemarks;
                            paramWFTransactionModel.pIsCompleted = isCompleted;
                            paramWFTransactionModel.pCompanyID = pCompanyID;
                            paramWFTransactionModel.pCreatedDate = DateTime.Now;
                            paramWFTransactionModel.pCreatedUserID = pUserID;
                            paramWFTransactionModel.pModifiedDate = DateTime.Now;
                            paramWFTransactionModel.pModifiedUserID = pUserID;

                            _wfTransactionRepository.Insert_tblWFTransaction(cn, tr, paramWFTransactionModel);
                            //_wfTransactionRepository.Insert_tblWFTransaction(cn, tr,
                            //    pTranID, pRefTranID, 0, pRefTransactionID, pWFID, pTaskID,
                            //    DateTime.Now, pTaskstatus, pUserID, pUserGroupID, pCompanyID,
                            //    DateTime.Now, pWorkFlowGroupID, pRemarks, pTaskAction, isCompleted
                            //);
                        }
                        else
                        {
                            pParamModel.pTranID = pTranID;
                            pParamModel.pRefTranID = pRefTranID;
                            pParamModel.pRefTransactionID = pRefTransactionID;
                            pParamModel.pWorkFlowID = pWFID;
                            pParamModel.pTaskID = pTaskID;
                            pParamModel.pTaskDate = DateTime.Now;
                            pParamModel.pTaskStatus = pTaskstatus;
                            pParamModel.pUserID = pUserID;
                            pParamModel.pUserGroupID = pUserGroupID;
                            pParamModel.pWFGroupID = pWorkFlowGroupID;
                            pParamModel.pCompletionDate = DateTime.Now;
                            pParamModel.pTaskActivity = pTaskAction;
                            pParamModel.pRemarks = pRemarks;
                            pParamModel.pIsCompleted = isCompleted;
                            pParamModel.pCompanyID = pCompanyID;
                            pParamModel.pModifiedDate = DateTime.Now;
                            pParamModel.pModifiedUserID = pUserID;
                            pParamModel.pOldTranID = pTranID;
                            pParamModel.pOldWorkFlowID = pWFID;
                            pParamModel.pOldTaskID = pTaskID;
                            pParamModel.pOldUserID = pUserID;
                            pParamModel.pOldUserGroupID = pUserGroupID;
                            pParamModel.pCompanyID = pCompanyID;
                            pParamModel.pOldIsCompleted = false;

                            _wfTransactionRepository.MyUpdateRow(cn, tr, pParamModel);
                            //BOApprovalTran.MyUpdateRow(
                            //    pTranID, pRefTranID, pRefTransactionID, pWFID, pTaskID,
                            //    DateTime.Now, pTaskstatus, pUserID, pUserGroupID, pCompanyID,
                            //    DateTime.Now, pWorkFlowGroupID, pRemarks, pTaskAction, isCompleted,
                            //    pTranID, pWFID, pTaskID, pUserID, pUserGroupID, pCompanyID, false
                            //);
                        }
                    }
                    else if (pMode == "Update")
                    {

                        paramWFTransactionModel.pTranID = pTranID;
                        paramWFTransactionModel.pWorkFlowID = pWFID;
                        paramWFTransactionModel.pTaskID = pTaskID;
                        paramWFTransactionModel.pCompanyID = pCompanyID;
                        paramWFTransactionModel.pTaskStatus = pTaskstatus;
                        paramWFTransactionModel.pUserID = pUserID;
                        paramWFTransactionModel.pUserGroupID = pUserGroupID;
                        paramWFTransactionModel.pCompletionDate = DateTime.Now;
                        paramWFTransactionModel.pRemarks = pRemarks;
                        paramWFTransactionModel.pTaskActivity = pTaskAction;

                        _wfTransactionRepository.UpdateStatus(cn, tr, paramWFTransactionModel);
                        //BOApprovalTran.UpdateStatus(pTaskstatus, pUserID, pUserGroupID, DateTime.Now, pRemarks, pTaskAction, pTranID, pWFID, pTaskID, pCompanyID);
                    }
                    else if (pMode == "UpdatePartDone")
                    {
                        paramWFTransactionModel.pTranID = pTranID;
                        paramWFTransactionModel.pWorkFlowID = pWFID;
                        paramWFTransactionModel.pTaskID = pTaskID;
                        paramWFTransactionModel.pCompanyID = pCompanyID;
                        paramWFTransactionModel.pTaskStatus = pTaskstatus;

                        _wfTransactionRepository.UpdateStatusPartDone(cn, tr, paramWFTransactionModel);
                        //BOApprovalTran.UpdateStatusPartDone(pTaskstatus, pTranID, pWFID, pTaskID, pCompanyID);
                    }
                }

                if (pMode == "Reset")
                {
                    paramWFTransactionModel.pRefTranID = pRefTranID;
                    paramWFTransactionModel.pWorkFlowID = pWFID;
                    paramWFTransactionModel.pCompanyID = pCompanyID;
                    paramWFTransactionModel.pWFGroupID = pWorkFlowGroupID;
                    paramWFTransactionModel.pTaskStatus = "Done";
                    paramWFTransactionModel.pUserID = pUserID;
                    paramWFTransactionModel.pUserGroupID = pUserGroupID;
                    paramWFTransactionModel.pCompletionDate = DateTime.Now;
                    paramWFTransactionModel.pRemarks = pRemarks;
                    paramWFTransactionModel.pTaskActivity = pTaskAction;

                    paramWFTransactionModel.pTranID = pTranID;
                    paramWFTransactionModel.pWorkFlowID = pWFID;
                    paramWFTransactionModel.pTaskID = pTaskID;
                    paramWFTransactionModel.pCompanyID = pCompanyID;
                    paramWFTransactionModel.pTaskStatus = pTaskstatus;

                    _wfTransactionRepository.ResetWFRoutingStatus(cn, tr, paramWFTransactionModel);
                    //BOApprovalTran.ResetRoutingStatus("Done", pUserID, pUserGroupID, DateTime.Now, pRemarks, pTaskAction, pRefTranID, pWFID, pCompanyID, pWorkFlowGroupID);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error in Update Approval Transactions: " + ex.Message);
            }
        }

        public void CreateRowsForNextTask(SqlConnection cnSave, SqlTransaction tr, SortedList wfsl, long pRefTranID,
                                  long pTranID, string pRefTransactionID, long pWFID, long pCompanyID,
                                  long pTaskID, long pWorkFlowGroupID, long intEndingTaskID)
        {
            List<TaskModel> Tasks = _workFlowTaskRepo.GetDatabyWFTask((int)pCompanyID, (int)pTaskID, (int)pWFID); // Returns List<TaskData>

            var nonConditionalTasks = Tasks
                .Where(j => !string.Equals(j.RoutingType, "Conditional", StringComparison.OrdinalIgnoreCase))
                .ToList();

            foreach (var Task in nonConditionalTasks)
            {
                string TaskType = Task.TaskType;
                long nextTaskId = Task.NextTaskID;
                long templateId = Task.TemplateID;
                string routingType = Task.RoutingType;

                if (routingType == "Parallel-Conditional")
                {
                    string condition = Task.WFCondition;
                    bool conditionResult = clsRuntimeCodeExecutor.ExecuteCode(wfsl, condition);

                    if (conditionResult)
                    {
                        UpdateWFApprovalTransaction(cnSave, tr, pRefTranID, pTranID, pRefTransactionID, pWFID, nextTaskId, 0, 0,
                                                  pCompanyID, TaskType, pWorkFlowGroupID, "Insert", "Pending", "", "");
                    }
                }
                else
                {
                    UpdateWFApprovalTransaction(cnSave, tr, pRefTranID, pTranID, pRefTransactionID, pWFID, nextTaskId, 0, 0,
                                              pCompanyID, TaskType, pWorkFlowGroupID, "Insert", "Pending", "", "");
                }
            }

            var conditionalTasks = Tasks
                .Where(j => string.Equals(j.RoutingType, "Conditional", StringComparison.OrdinalIgnoreCase))
                .ToList();

            if (conditionalTasks.Count > 0)
            {
                bool isEndingTaskFound = false;
                var result = GetNextTask(conditionalTasks, wfsl, intEndingTaskID, isEndingTaskFound);

                isEndingTaskFound = result.Item1;
                long nextTaskId = result.Item2;

                if (isEndingTaskFound && nextTaskId == 0)
                {
                    UpdateWFApprovalTransaction(cnSave, tr, pRefTranID, pTranID, pRefTransactionID, pWFID, (int)intEndingTaskID, 0, 0,
                                              pCompanyID, "Unknown", pWorkFlowGroupID, "Insert", "Pending", "", "");
                }
                else if (isEndingTaskFound || nextTaskId > 0)
                {
                    UpdateWFApprovalTransaction(cnSave, tr, pRefTranID, pTranID, pRefTransactionID, pWFID, nextTaskId, 0, 0,
                                              pCompanyID, "Unknown", pWorkFlowGroupID, "Insert", "Pending", "", "");
                }
            }
        }

        public void WFDocumentApproval(SqlConnection cnSave, SqlTransaction transaction, long pTranDtlID, long pTranID, string pTransactionID,
                             long pWfID, long pTaskID, long pCompanyID, long pRequesterID, long pUserID, long pWorkflowGroupID,
                             Dictionary<string, string> pWfConditions, string pRemarks)
        {
            var wfConditionDict = new SortedList();

            // Get User Group Title
            var workflowGroup = _workFlowGroupRepository.GetWFGroupByUserID(pCompanyID, pRequesterID);
            string userGroupName = workflowGroup.Count() > 0 ? workflowGroup.FirstOrDefault()?.UserGroupName : "";

            // Add WFConditions to dictionary
            foreach (var cond in pWfConditions)
            {
                wfConditionDict.Add(cond.Key, cond.Value);
            }

            wfConditionDict["UserGroupTitle"] = userGroupName;

            if (IsTaskCompleted(cnSave, transaction, pTranDtlID, pWfID, pTaskID, pCompanyID))
            {
                // Task is completed. You might want to log or handle it here.
                // throw new InvalidOperationException("Task already completed.");
            }

            SaveWFApprovalTransaction(
                cnSave, transaction, wfConditionDict, pTranID, pTranDtlID, pTransactionID,
                pWfID, pCompanyID, false, pRequesterID, pTaskID,
                pWorkflowGroupID, true, pRemarks, "Approval"
            );
        }

        public void WFDocumentRejection(SqlConnection cnSave, SqlTransaction transaction, long pTranDtlID, long pTranID, string pTransactionID,
                              long pWfID, long pTaskID, long pCompanyID, long pRequesterID, long pUserID, long pWorkflowGroupID,
                              string pRemarks)
        {
            if (IsTaskCompleted(cnSave, transaction, pTranDtlID, pWfID, pTaskID, pCompanyID))
            {
                // Optionally log or throw exception here
                // throw new InvalidOperationException("Task already completed.");
            }

            UpdateWFApprovalTransaction(
                cnSave, transaction, pTranID, pTranDtlID, pTransactionID,
                pWfID, pTaskID, pRequesterID, 0, pCompanyID,
                string.Empty, pWorkflowGroupID, "Update", "Done", pRemarks, "Reject"
            );
        }

        public void WFDocumentReturn(SqlConnection cnSave, SqlTransaction transaction, long pTranDtlID, long pTranID, string pTransactionID,
                           long pWfID, long pTaskID, long pCompanyID, long pRequesterID, long pWorkflowGroupID,
                           string pRemarks, bool pIsResetApprovedDocument)
        {
            if (!pIsResetApprovedDocument)
            {
                if (IsTaskCompleted(cnSave, transaction, pTranDtlID, pWfID, pTaskID, pCompanyID))
                {
                    // Optional: Handle already completed task
                    // throw new InvalidOperationException("Task already completed.");
                }
            }
            else
            {
                ParamWFTransactionModel paramWFTransactionModel = new ParamWFTransactionModel();
                paramWFTransactionModel.pRefTranID = pTranDtlID;
                paramWFTransactionModel.pWorkFlowID = pWfID;
                paramWFTransactionModel.pTaskID = pTaskID;
                paramWFTransactionModel.pCompanyID = pCompanyID;

                //var approvalTran = new BO_ApprovalTran();
                _wfTransactionRepository.UpdateStatusToPending(cnSave, transaction, paramWFTransactionModel);
                //approvalTran.UpdateStatusToPending(cnSave, transaction, pTranDtlID, pWfID, pTaskID, pCompanyID);
            }

            WFResetApprovalTransaction(
                cnSave, transaction, pTranID, pTranDtlID, pTransactionID,
                pWfID, pCompanyID, pWorkflowGroupID, pRemarks, "Return", pRequesterID, 0
            );
        }

        public bool IsTaskCompleted(SqlConnection cn, SqlTransaction tr, long pTranID, long pWfID, long pTaskID, long pCompanyID)
        {
            var taskCompletionResults = _wfTransactionRepository.GetWFTaskCompleted(cn, tr, (int)pCompanyID, (int)pTranID, (int)pWfID, (int)pTaskID);

            return taskCompletionResults == null || taskCompletionResults.Count == 0;
        }

        public void WFResetApprovalTransaction(SqlConnection cnSave, SqlTransaction transaction, long pRefTranID, long pTranID,
                                     string pRefTransactionID, long pWfID, long pCompanyID, long pWorkflowGroupID,
                                     string pRemarks, string pTaskAction, long pUserID, long pUserGroupID)
        {
            UpdateWFApprovalTransaction(
                cnSave, transaction, pRefTranID, pTranID, pRefTransactionID, pWfID,
                0, pUserID, pUserGroupID, pCompanyID,
                string.Empty, pWorkflowGroupID, "Reset", string.Empty,
                pRemarks, pTaskAction);
        }

        public void WFApprovalEndTaskWF(SqlConnection cn, SqlTransaction tr, long pCompanyID, long pRefTranID,
                             long pWfID, List<EmailSchema> pEmailToUsers, List<long> pRequestIDs)
        {
            //BOApprovalTran.m_Connection = cnSave;
            //BOApprovalTran.m_Transaction = transaction;

            List<CFG_WF_tblWFTransaction> taskList = _wfTransactionRepository.GetApprovalEndingTasksbyRequestHeadID(cn, tr, (int)pCompanyID, (int)pRefTranID, (int)pWfID);

            foreach (var task in taskList)
            {
                string taskType = task.TaskType;
                long taskID = task.TaskID;
                string refTransactionID = task.RefTransactionID;
                long tranID = task.TranID;
                long workFlowGroupID = task.WFGroupID;
                long workflowID = task.WorkFlowID;
                long companyID = task.CompanyID;
                long userID = task.UserID;
                long userGroupID = task.UserGroupID;

                pRequestIDs.Add(tranID);

                // If SaveRequestRouting needs to be invoked, uncomment and implement it
                // SaveRequestRouting(cnSave, transaction, wfConditions, refTranID, tranID, refTransactionID, workflowID, companyID, false, 0, taskID, workFlowGroupID, 0, true, "", "Approved");

                UpdateWFApprovalTransaction(
                    cn, tr, pRefTranID, tranID, refTransactionID,
                    workflowID, taskID, userID, userGroupID, companyID,
                    string.Empty, workFlowGroupID, "Update", "Done",
                    string.Empty, "Approved"
                );
            }
        }

        public Tuple<bool, long> GetNextTask(List<TaskModel> pTaskRoutes, SortedList pSL, long pEndingTaskID, bool pIsEndingTaskFound)
        {
            foreach (var task in pTaskRoutes)
            {
                bool result = clsRuntimeCodeExecutor.ExecuteCode(pSL, task.WFCondition);

                if (task.NextTaskID == pEndingTaskID)
                {
                    pIsEndingTaskFound = true;
                }

                if (result)
                {
                    return Tuple.Create(pIsEndingTaskFound, task.NextTaskID);
                }
            }

            return Tuple.Create(pIsEndingTaskFound, 0L);
        }

        public void ApprovalEndTask(SqlConnection cn, SqlTransaction tr, long pCompanyID, long pRefTranID)
        {
            //BOApprovalTran.m_Connection = cnSave;
            //BOApprovalTran.m_Transaction = tr;

            List<CFG_WF_tblWFTransaction> taskList = _wfTransactionRepository.GetEndingTasksbyRequestHeadID(cn, tr, (int)pCompanyID, (int)pRefTranID);

            foreach (var task in taskList)
            {
                UpdateWFApprovalTransaction(cn, tr, pRefTranID, task.TranID, task.RefTransactionID, task.WorkFlowID, task.TaskID, 0, 0, task.CompanyID, task.TaskType, task.WFGroupID,
                    "Update", "Done", string.Empty, "End");
            }
        }

        //public string GetEmailCC(List<EmailRecipient> recipients)
        //{
        //    var result = new StringBuilder();

        //    foreach (var recipient in recipients)
        //    {
        //        if (!string.IsNullOrWhiteSpace(recipient.Email))
        //        {
        //            result.Append(recipient.Email).Append(",");
        //        }
        //    }

        //    // Remove trailing comma, if any
        //    if (result.Length > 0)
        //        result.Length--; // Remove last ','

        //    return result.ToString();
        //}

        public string ValidateWorkFlow(long pCompanyID, long pWorkflowId)
        {
            var messageBuilder = new StringBuilder();

            // Load all tasks by workflow
            List<CFG_WF_tblTask> tasks = _workFlowTaskRepo.GetAllWFTask((int)pCompanyID, (int)pWorkflowId);
            int taskCount = tasks.Count;

            // Start Tasks
            var startTasks = tasks.Where(j => j.TaskPosition == "Starting").ToList();
            if (startTasks.Count == 0)
                messageBuilder.AppendLine("- Start Task not found.");
            if (startTasks.Count > 1)
                messageBuilder.AppendLine("- More than 1 'Start' Tasks found.");

            // End Tasks
            var endTasks = tasks.Where(j => j.TaskPosition == "Ending").ToList();
            if (endTasks.Count == 0)
                messageBuilder.AppendLine("- End Task not found.");
            if (endTasks.Count > 1)
                messageBuilder.AppendLine("- More than 1 'End' Tasks found.");

            // Final Tasks
            var finalTasks = tasks.Where(j => j.TaskPosition == "Final").ToList();
            if (finalTasks.Count == 0)
                messageBuilder.AppendLine("- Final Task not found.");
            if (finalTasks.Count > 1)
                messageBuilder.AppendLine("- More than 1 'Final' Tasks found.");

            // Middle Tasks
            var middleTasks = tasks.Where(j => j.TaskPosition == "Middle").ToList();
            if (middleTasks.Count == 0)
                messageBuilder.AppendLine("- 1 middle task must be in Workflow.");

            // Positional validation
            if (taskCount > 0)
            {
                if (tasks[0].TaskPosition != "Starting")
                    messageBuilder.AppendLine("- First task must be 'Start' in Workflow.");

                if (taskCount >= 4 && tasks[taskCount - 2].TaskPosition != "Final")
                    messageBuilder.AppendLine("- Second Last task must be 'Final' in Workflow.");

                if (taskCount >= 4 && tasks[taskCount - 1].TaskPosition != "Ending")
                    messageBuilder.AppendLine("- Last task must be 'End' in Workflow.");
            }

            // User Group Mapping Check
            List<TaskUGMapping> taskUGMappings = _userGroupMappingRepository.GetTaskUGMapping((int)pCompanyID, (int)pWorkflowId);
            if (tasks.Count == 0)
                messageBuilder.AppendLine("- User mapping not found in work flow tasks.");

            foreach (var map in taskUGMappings)
            {
                if (map.UserGroupID == 0)
                    messageBuilder.AppendLine($"- User mapping not found for task '{map.TaskTitle}'.");
            }

            // Workflow Detail Next Task Check
            List<NextTaskWFDetail> wfDetails = _workFlowDetailRepository.GetWFDetailByWFID((int)pCompanyID, (int)pWorkflowId);
            foreach (var detail in wfDetails)
            {
                if (detail.NextTaskID == 0)
                    messageBuilder.AppendLine($"- Next task not defined for task '{detail.TaskTitle}'.");
            }

            return messageBuilder.ToString();
        }

        public Tuple<bool, string> SavingApproval(string pPrimaryTable, int pCompanyID, string pStatus, List<ParamModel> paramModel)
        {
            string strMessage = "";
            List<EmailSchema> pEmailToUsers = new List<EmailSchema>();
            CFG_WF_tblWFTransaction approvalList = new CFG_WF_tblWFTransaction();
            int pRefTranID = 0, pWorkFlowID = 0, pTaskID = 0, pWorkFlowGroupID = 0, pRequesterID = 0, pUserID = 0;
            string pRefTransactionID = "", pRemarks = "";
            try
            {
                pEmailToUsers = SetEmailSchema();
                if (paramModel.Count() > 0)
                {
                    foreach (var item in paramModel)
                    {
                        pRefTranID = item.pRefTranID;
                        pRefTransactionID = item.pRefTransactionID;
                        pWorkFlowID = item.pWorkFlowID;
                        pRemarks = item.pRemarks;

                        approvalList = _wfTransactionRepository.GetDataForApproval(pCompanyID, pRefTranID, pWorkFlowID, "Pending");

                        pTaskID = (int)approvalList.TaskID;
                        pWorkFlowGroupID = (int)approvalList.WFGroupID;
                        pRequesterID = (int)approvalList.UserID;
                        pUserID = (int)approvalList.UserID;

                        using var cn = new SqlConnection(clsGeneralFunction.GetConnectionString());
                        cn.Open();

                        var tr = cn.BeginTransaction();

                        try
                        {
                            if (pStatus == "Approved")
                            {
                                var wfParams = new Dictionary<string, string> { { "Status", pStatus } };

                                WFDocumentApproval(cn, tr, pRefTranID, pRefTranID, pRefTransactionID, pWorkFlowID, pTaskID, pCompanyID, pRequesterID, pUserID, pWorkFlowGroupID, wfParams, pRemarks);

                                //'Update Status of Transaction header Table
                                _generalRepository.UpdateStatus(cn, tr, pPrimaryTable, pRefTranID, "Approval");

                                //'Perform Ending Task
                                List<long> lstRequestID = new List<long>();
                                WFApprovalEndTaskWF(cn, tr, pCompanyID, pRefTranID, pWorkFlowID, pEmailToUsers, lstRequestID);

                                if (lstRequestID.Count() > 0)
                                {
                                    _generalRepository.UpdateStatus(cn, tr, pPrimaryTable, pRefTranID, "Approved");
                                    BuildEmailWF(cn, tr, pRefTranID, pRefTransactionID, pStatus, pUserID, pEmailToUsers, pCompanyID, pWorkFlowID);
                                }
                                else
                                {
                                    EmailTask(cn, tr, pRefTranID, pEmailToUsers, pUserID, pCompanyID);
                                }

                                ApprovalEndTask(cn, tr, pCompanyID, pRefTranID);

                                strMessage = "Successfully Approved.";
                            }
                            else if (pStatus == "Rejected") //Rejection
                            {
                                WFDocumentRejection(cn, tr, pRefTranID, pRefTranID, pRefTransactionID, pWorkFlowID, pTaskID, pCompanyID, pRequesterID, pUserID, pWorkFlowGroupID, pRemarks);

                                //'Update Status of Transaction header Table
                                _generalRepository.UpdateStatus(cn, tr, pPrimaryTable, pRefTranID, "Reject");

                                BuildEmailWF(cn, tr, pRefTranID, pRefTransactionID, "Reject", pUserID, pEmailToUsers, pCompanyID, pWorkFlowID);
                                strMessage = "Successfully Rejected.";
                            }
                            else if (pStatus == "Return") //Return to Requester
                            {
                                WFDocumentReturn(cn, tr, pRefTranID, pRefTranID, pRefTransactionID, pWorkFlowID, pTaskID, pCompanyID, pRequesterID, pWorkFlowGroupID, pRemarks, true);

                                //'Update Status of Transaction header Table
                                _generalRepository.UpdateStatus(cn, tr, pPrimaryTable, pRefTranID, "Draft");
                                BuildEmailWF(cn, tr, pRefTranID, pRefTransactionID, "Return", pUserID, pEmailToUsers, pCompanyID, pWorkFlowID);
                                strMessage = "Successfully Returned.";
                            }

                            tr.Commit();

                            //Sending Email Performing
                            if (pEmailToUsers.Count() > 0)
                            {
                                foreach (var email in pEmailToUsers)
                                {
                                    try
                                    {
                                        _email.SendEmail(email.Recepient, email.EmailSubject, email.EmailText, email.FromEmail, true);
                                    }
                                    catch (Exception)
                                    {
                                    }
                                }
                            }
                            //Sending Email Performing
                        }
                        catch (Exception)
                        {
                            tr.Rollback();
                            cn.Close();
                        }
                    }
                }
            }
            catch (Exception)
            {
                if (pStatus == "Approved")
                    strMessage = $"Cannot Approved. (Transaction ID = {pRefTransactionID}) , Try Again.";
                else if (pStatus == "Rejected")
                    strMessage = $"Cannot Reject. (Transaction ID = {pRefTransactionID}) , Try Again.";
                else if (pStatus == "Return")
                    strMessage = $"Cannot Return. (Transaction ID = {pRefTransactionID}) , Try Again.";
            }

            return Tuple.Create(true, strMessage);
        }
    }
}
