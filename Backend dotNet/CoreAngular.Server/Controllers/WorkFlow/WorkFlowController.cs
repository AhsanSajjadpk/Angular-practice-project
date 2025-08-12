using BL_DLL.General;
using BL_DLL.GeneralFunctions;
using BL_DLL.GeneralRepo;
using BL_DLL.UserRepo;
using BL_DLL.WorkFlowRepo;
using ERP_BLL.Classes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using MODELS_DLL.Models;
using MODELS_DLL.Models.WorkFlow;
using static ERP_BLL.Classes.clsGeneralFunction;

namespace CoreAngular.Server.Controllers.WorkFlow
{
    [ApiController]
    [Route("Client/[controller]")]
    [EnableCors("AllowAngularDevOrigin")]
    public class WorkFlowController : ControllerBase
    {
        #region Prop

        private readonly ILogger<AdminFeatureController> _logger;
        private readonly WorkFlowRepository _workFlowRepository;
        private readonly WorkFlowTaskRepo _workFlowTaskRepo;
        private readonly WFConditionRepo _wFConditionRepo;
        private readonly clsEncryption _clsEncryptDecrypt;
        private readonly clsGeneralFunction _clsGeneralFunction;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly WFTransactionRepository _wfTransactionRepository;
        private readonly GeneralRepository _generalRepository;
        private readonly UserRoleRepository _userRepository;
        private readonly FeatureHeadRepository _featureRepository;
        clsWorkFlowUtility clsWFUtility;

        public int CompanyID { get; set; }
        public int UserID { get; set; }
        #endregion

        #region Ctor

        public WorkFlowController(IConfiguration configuration, clsEncryption clsEncryption, IHttpContextAccessor httpContextAccessor, 
            clsGeneralFunction clsGeneralFunc, Email email, clsNetworkUtils clsNetworkUtils, FeatureHeadRepository featureRepository)
        {
            _workFlowRepository = new WorkFlowRepository();
            _workFlowTaskRepo = new WorkFlowTaskRepo();
            _wFConditionRepo = new WFConditionRepo();
            _wfTransactionRepository = new WFTransactionRepository();
            _featureRepository = new FeatureHeadRepository(clsGeneralFunc, clsEncryption);
            _userRepository = new UserRoleRepository(clsNetworkUtils, clsGeneralFunc, email, clsEncryption, featureRepository);
            _clsEncryptDecrypt = clsEncryption;
            _httpContextAccessor = httpContextAccessor;
            _generalRepository = new GeneralRepository(configuration, clsGeneralFunc, clsEncryption, email);
            clsWFUtility = new clsWorkFlowUtility(configuration, clsEncryption, clsGeneralFunc);

            JWTReturnResponse response = clsGeneralFunc.GetJWTResponse(_httpContextAccessor.HttpContext);
            CompanyID = response.companyid > 0 ? response.companyid : 0;
            UserID = response.userid > 0 ? response.userid : 0;
        }

        #endregion

        #region WorkFlow Methods 

        [Authorize]
        [HttpGet("GetWorkFlows")]
        public ActionResult<List<CFG_WF_tblWorkFlow>> GetAllWorkFlows()
        {
            List<CFG_WF_tblWorkFlow> list = new List<CFG_WF_tblWorkFlow>();
            ApiResponse apiResponse = new ApiResponse();
            try
            {
                if (CompanyID == 0)
                    throw new Exception("CompanyID is Required!");

                list = _workFlowRepository.GetAllWorkFlow(CompanyID);

                if (list.Count() > 0)
                    apiResponse = new ApiResponse() { Data = list, Message = "Records Found Successfully!", MessageStatus = "Success", StatusCode = StatusCodes.Status200OK };
                else
                    apiResponse = new ApiResponse() { Data = list, Message = "No Record Found!", MessageStatus = "NotFound", StatusCode = StatusCodes.Status404NotFound };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error: While Fetching Features Param.");
                apiResponse = new ApiResponse() { Data = list, Message = "Error: Internal Server error, While Fetching Features Param", MessageStatus = "Error", StatusCode = StatusCodes.Status500InternalServerError };
            }

            return Ok(apiResponse);
        }

        [Authorize]
        [HttpGet("GetWorkFlowByID/{pID}")]
        public ActionResult<CFG_WF_tblWorkFlow> GetWorkFlowByID(int pID)
        {
            CFG_WF_tblWorkFlow featureParam = new CFG_WF_tblWorkFlow();
            ApiResponse apiResponse = new ApiResponse();
            try
            {
                featureParam = _workFlowRepository.GetWorkFlowByWorkFlowID(CompanyID, pID);
                if (featureParam != null)
                    apiResponse = new ApiResponse() { Data = featureParam, Message = "Record Found Successfully!", MessageStatus = "Success", StatusCode = StatusCodes.Status200OK };
                else
                    apiResponse = new ApiResponse() { Data = featureParam, Message = "No Record Found!", MessageStatus = "NotFound", StatusCode = StatusCodes.Status404NotFound };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error: While Fetching Feature Param.");
                apiResponse = new ApiResponse() { Data = featureParam, Message = "Error: Internal Server error, While Fetching Feature Param.", MessageStatus = "Error", StatusCode = StatusCodes.Status500InternalServerError };
            }

            return Ok(apiResponse);
        }

        [Authorize]
        [HttpPost("SaveWorkFlow")]
        public ActionResult SaveWorkFlow([FromBody] pWorkFlowParamModel pParamModel)
        {
            CFG_WF_tblWorkFlow saveModel = new CFG_WF_tblWorkFlow();
            ApiResponse apiResponse = new ApiResponse();
            try
            {
                int maxWorkFlowID = GetDefaultOneValue<int>(GetMaxID("CFG_WF_tblWorkFlow WITH (NOLOCK)", "WorkFlowID"));

                if (CompanyID == 0)
                    throw new Exception("CompanyID is Required!");

                if (UserID == 0)
                    throw new Exception("UserID is Required!");

                if (maxWorkFlowID == 0)
                    throw new Exception("WorkFlow ID was not generated!");

                int result = 0;

                saveModel = new CFG_WF_tblWorkFlow
                {
                    WorkFlowID = maxWorkFlowID,
                    WorkFlowName = pParamModel.pWorkFlowName,
                    FeatureID = pParamModel.pFeatureID,
                    SubmitTemplateID = pParamModel.pSubmitTemplateID,
                    ApprovedTemplateID = pParamModel.pApprovedTemplateID,
                    ReturnTemplateID = pParamModel.pReturnTemplateID,
                    RejectTemplateID = pParamModel.pRejectTemplateID,
                    IsDefault = pParamModel.pIsDefault,
                    Active = pParamModel.pActive,
                    CompanyID = CompanyID,
                    CreatedDate = DateTime.Now,
                    CreatedUserID = UserID,
                    ModifiedDate = DateTime.Now,
                    ModifiedUserID = UserID,
                };

                result = _workFlowRepository.InsertRow(saveModel);

                if (result > 0)
                    apiResponse = new ApiResponse() { Data = "", Message = "Record Saved Successfully!", MessageStatus = "Success", StatusCode = StatusCodes.Status200OK };
                else
                    apiResponse = new ApiResponse() { Data = "", Message = "Record Not Saved!", MessageStatus = "Error", StatusCode = StatusCodes.Status204NoContent };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error: While Fetching Features Param.");
                apiResponse = new ApiResponse() { Data = "", Message = $"Error: {ex.Message}", MessageStatus = "Error", StatusCode = StatusCodes.Status500InternalServerError };
            }

            return Ok(apiResponse);
        }

        [Authorize]
        [HttpPut("UpdateWorkFlow")]
        public ActionResult UpdateWorkFlow([FromBody] pWorkFlowParamModel pParamModel)
        {
            CFG_WF_tblWorkFlow updateModel = new CFG_WF_tblWorkFlow();
            ApiResponse apiResponse = new ApiResponse();
            try
            {
                if (CompanyID == 0)
                    throw new Exception("CompanyID is Required!");

                if (UserID == 0)
                    throw new Exception("UserID is Required!");

                int result = 0;

                updateModel = new CFG_WF_tblWorkFlow
                {
                    WorkFlowID = pParamModel.pWorkFlowID,
                    WorkFlowName = pParamModel.pWorkFlowName,
                    FeatureID = pParamModel.pFeatureID,
                    SubmitTemplateID = pParamModel.pSubmitTemplateID,
                    ApprovedTemplateID = pParamModel.pApprovedTemplateID,
                    ReturnTemplateID = pParamModel.pReturnTemplateID,
                    RejectTemplateID = pParamModel.pRejectTemplateID,
                    IsDefault = pParamModel.pIsDefault,
                    Active = pParamModel.pActive,
                    CompanyID = CompanyID,
                    CreatedDate = DateTime.Now,
                    CreatedUserID = UserID,
                    ModifiedDate = DateTime.Now,
                    ModifiedUserID = UserID,
                };

                result = _workFlowRepository.UpdateRow(updateModel);

                if (result > 0)
                    apiResponse = new ApiResponse() { Data = "", Message = "Record Updated Successfully!", MessageStatus = "Success", StatusCode = StatusCodes.Status200OK };
                else
                    apiResponse = new ApiResponse() { Data = "", Message = "Record Not Updated!", MessageStatus = "Error", StatusCode = StatusCodes.Status204NoContent };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error: While Fetching Features Param.");
                apiResponse = new ApiResponse() { Data = "", Message = $"Error: {ex.Message}", MessageStatus = "Error", StatusCode = StatusCodes.Status500InternalServerError };
            }

            return Ok(apiResponse);
        }

        [Authorize]
        [HttpDelete("DeleteWorkFlow")]
        public ActionResult DeleteWorkFlow([FromBody] pGeneralParamModel pParamModel)
        {
            CFG_WF_tblWorkFlow saveModel = new CFG_WF_tblWorkFlow();
            ApiResponse apiResponse = new ApiResponse();
            try
            {
                if (CompanyID == 0)
                    throw new Exception("CompanyID is Required!");

                int result = 0;

                result = _workFlowRepository.DeleteRow(CompanyID, pParamModel.pID);

                if (result > 0)
                    apiResponse = new ApiResponse() { Data = "", Message = "Record Deleted Successfully!", MessageStatus = "Success", StatusCode = StatusCodes.Status200OK };
                else
                    apiResponse = new ApiResponse() { Data = "", Message = "Record Not Deleted!", MessageStatus = "Error", StatusCode = StatusCodes.Status204NoContent };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error: While Fetching Features Param.");
                apiResponse = new ApiResponse() { Data = "", Message = $"Error: {ex.Message}", MessageStatus = "Error", StatusCode = StatusCodes.Status500InternalServerError };
            }

            return Ok(apiResponse);
        }

        [Authorize]
        [HttpGet("GetWorkFlowsByFID/{fID}")]
        public ActionResult<List<CFG_WF_tblWorkFlow>> GetAllWorkFlowsByFeatureID(int fID)
        {
            List<CFG_WF_tblWorkFlow> list = new List<CFG_WF_tblWorkFlow>();
            ApiResponse apiResponse = new ApiResponse();
            try
            {
                if (CompanyID == 0)
                    throw new Exception("CompanyID is Required!");

                if (fID == 0)
                    throw new Exception("FeatrueID is Required!");

                list = _workFlowRepository.GetAllWorkFlowByFeatureID(CompanyID, fID);

                if (list.Count() > 0)
                    apiResponse = new ApiResponse() { Data = list, Message = "Records Found Successfully!", MessageStatus = "Success", StatusCode = StatusCodes.Status200OK };
                else
                    apiResponse = new ApiResponse() { Data = list, Message = "No Record Found!", MessageStatus = "NotFound", StatusCode = StatusCodes.Status404NotFound };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error: While Fetching Features Param.");
                apiResponse = new ApiResponse() { Data = list, Message = "Error: Internal Server error, While Fetching Features Param", MessageStatus = "Error", StatusCode = StatusCodes.Status500InternalServerError };
            }

            return Ok(apiResponse);
        }

        #endregion

        #region WorkFlow Task Methods 

        [Authorize]
        [HttpGet("GetWFTasksByWFID/{pID}")]
        public ActionResult<List<CFG_WF_tblTask>> GetAllWFTasksByWorkFlowID(int pID)
        {
            List<CFG_WF_tblTask> list = new List<CFG_WF_tblTask>();
            ApiResponse apiResponse = new ApiResponse();
            try
            {
                if (CompanyID == 0)
                    throw new Exception("CompanyID is Required!");

                if (pID == 0)
                    throw new Exception("WorkFlow Id is Required!");

                list = _workFlowTaskRepo.GetAllWFTask(CompanyID, pID);

                if (list.Count() > 0)
                    apiResponse = new ApiResponse() { Data = list, Message = "Records Found Successfully!", MessageStatus = "Success", StatusCode = StatusCodes.Status200OK };
                else
                    apiResponse = new ApiResponse() { Data = list, Message = "No Record Found!", MessageStatus = "NotFound", StatusCode = StatusCodes.Status404NotFound };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error: While Fetching Features Param.");
                apiResponse = new ApiResponse() { Data = list, Message = "Error: Internal Server error, While Fetching Features Param", MessageStatus = "Error", StatusCode = StatusCodes.Status500InternalServerError };
            }

            return Ok(apiResponse);
        }

        [Authorize]
        [HttpGet("GetWFTaskByID/{pID}")]
        public ActionResult<CFG_WF_tblTask> GetWFTaskByID(int pID)
        {
            CFG_WF_tblTask task = new CFG_WF_tblTask();
            ApiResponse apiResponse = new ApiResponse();
            try
            {
                task = _workFlowTaskRepo.GetWFTaskByTaskID(CompanyID,pID);
                if (task != null)
                    apiResponse = new ApiResponse() { Data = task, Message = "Record Found Successfully!", MessageStatus = "Success", StatusCode = StatusCodes.Status200OK };
                else
                    apiResponse = new ApiResponse() { Data = task, Message = "No Record Found!", MessageStatus = "NotFound", StatusCode = StatusCodes.Status404NotFound };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error: While Fetching Feature Param.");
                apiResponse = new ApiResponse() { Data = task, Message = "Error: Internal Server error, While Fetching Feature Param.", MessageStatus = "Error", StatusCode = StatusCodes.Status500InternalServerError };
            }

            return Ok(apiResponse);
        }

        [Authorize]
        [HttpPost("SaveWFTask")]
        public ActionResult SaveWFTask([FromBody] pWorkFlowTaskParamModel pParamModel)
        {
            ApiResponse apiResponse = new ApiResponse();
            try
            {
                if (CompanyID == 0)
                    throw new Exception("CompanyID is Required!");

                if (UserID == 0)
                    throw new Exception("UserID is Required!");

                int result = 0;
                pParamModel.pCompanyID = CompanyID;
                pParamModel.pUserID = UserID;

                result = _workFlowTaskRepo.InsertWFTaskAndDetail(pParamModel);
                if (result > 1)
                    apiResponse = new ApiResponse() { Data = true, Message = "Record Saved Successfully!", MessageStatus = "Success", StatusCode = StatusCodes.Status200OK };
                else
                    apiResponse = new ApiResponse() { Data = false, Message = "Record Not Saved!", MessageStatus = "Error", StatusCode = StatusCodes.Status204NoContent };

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error: While Fetching Features Param.");
                apiResponse = new ApiResponse() { Data = "", Message = $"Error: {ex.Message}", MessageStatus = "Error", StatusCode = StatusCodes.Status500InternalServerError };
            }

            return Ok(apiResponse);
        }

        [Authorize]
        [HttpPut("UpdateWFTask")]
        public ActionResult UpdateWFTask([FromBody] pWorkFlowTaskParamModel pParamModel)
        {
            ApiResponse apiResponse = new ApiResponse();
            try
            {
                if (CompanyID == 0)
                    throw new Exception("CompanyID is Required!");

                if (UserID == 0)
                    throw new Exception("UserID is Required!");

                int result = 0;
                pParamModel.pCompanyID = CompanyID;
                pParamModel.pUserID = UserID;

                result = _workFlowTaskRepo.UpdateWFTaskAndDetail(pParamModel);

                if (result > 0)
                    apiResponse = new ApiResponse() { Data = "", Message = "Record Updated Successfully!", MessageStatus = "Success", StatusCode = StatusCodes.Status200OK };
                else
                    apiResponse = new ApiResponse() { Data = "", Message = "Record Not Updated!", MessageStatus = "Error", StatusCode = StatusCodes.Status204NoContent };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error: While Fetching Features Param.");
                apiResponse = new ApiResponse() { Data = "", Message = $"Error: {ex.Message}", MessageStatus = "Error", StatusCode = StatusCodes.Status500InternalServerError };
            }

            return Ok(apiResponse);
        }

        [Authorize]
        [HttpDelete("DeletWFTask")]
        public ActionResult DeletWFTask([FromBody] pGeneralParamModel pParamModel)
        {
            pWorkFlowTaskParamModel deleteModel = new pWorkFlowTaskParamModel();
            ApiResponse apiResponse = new ApiResponse();
            try
            {
                if (CompanyID == 0)
                    throw new Exception("CompanyID is Required!");

                int result = 0;
                deleteModel.pCompanyID = CompanyID;
                deleteModel.pTaskID = pParamModel.pID;

                result = _workFlowTaskRepo.DeleteWFTaskAndDetail(deleteModel);

                if (result > 0)
                    apiResponse = new ApiResponse() { Data = "", Message = "Record Deleted Successfully!", MessageStatus = "Success", StatusCode = StatusCodes.Status200OK };
                else
                    apiResponse = new ApiResponse() { Data = "", Message = "Record Not Deleted!", MessageStatus = "Error", StatusCode = StatusCodes.Status204NoContent };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error: While Fetching Features Param.");
                apiResponse = new ApiResponse() { Data = "", Message = $"Error: {ex.Message}", MessageStatus = "Error", StatusCode = StatusCodes.Status500InternalServerError };
            }

            return Ok(apiResponse);
        }

        [Authorize]
        [HttpPut("SaveFlowChart")]
        public ActionResult SaveFlowChart([FromBody] List<pWorkFlowTaskParamModel> pParamModel)
        {
            ApiResponse apiResponse = new ApiResponse();
            try
            {
                if (UserID == 0)
                    throw new Exception("UserID is Required!");

                int result = 0;

                result = _workFlowTaskRepo.SaveFlowChart(pParamModel, UserID);

                if (result > 0)
                    apiResponse = new ApiResponse() { Data = "", Message = "Record Updated Successfully!", MessageStatus = "Success", StatusCode = StatusCodes.Status200OK };
                else
                    apiResponse = new ApiResponse() { Data = "", Message = "Record Not Updated!", MessageStatus = "Error", StatusCode = StatusCodes.Status204NoContent };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error: While Fetching Features Param.");
                apiResponse = new ApiResponse() { Data = "", Message = $"Error: {ex.Message}", MessageStatus = "Error", StatusCode = StatusCodes.Status500InternalServerError };
            }

            return Ok(apiResponse);
        }

        [Authorize]
        [HttpGet("GetTaskUGByID/{pID}")]
        public ActionResult<List<CFG_WF_tblTaskUGMapping>> GetTaskUGByID(int pID)
        {
            List<CFG_WF_tblTaskUGMapping> list = new List<CFG_WF_tblTaskUGMapping>();
            ApiResponse apiResponse = new ApiResponse();
            try
            {
                list = _workFlowTaskRepo.GetTaskUGByTaskID(CompanyID, pID);

                if (list != null)
                    apiResponse = new ApiResponse() { Data = list, Message = "Record Found Successfully!", MessageStatus = "Success", StatusCode = StatusCodes.Status200OK };
                else
                    apiResponse = new ApiResponse() { Data = list, Message = "No Record Found!", MessageStatus = "NotFound", StatusCode = StatusCodes.Status404NotFound };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error: While Fetching Feature Param.");
                apiResponse = new ApiResponse() { Data = list, Message = "Error: Internal Server error, While Fetching Feature Param.", MessageStatus = "Error", StatusCode = StatusCodes.Status500InternalServerError };
            }

            return Ok(apiResponse);
        }

        [Authorize]
        [HttpPut("SaveUpdateTaskUG")]
        public ActionResult SaveAndUpdateTaskUGMapping([FromBody] List<pTaskUGMappingParamModel> pParamModel)
        {
            ApiResponse apiResponse = new ApiResponse();
            try
            {
                if (CompanyID == 0)
                    throw new Exception("CompanyID is Required!");

                int result = 0;

                result = _workFlowTaskRepo.SaveTaskUserGroupMapping(pParamModel, CompanyID);

                if (result > 0)
                    apiResponse = new ApiResponse() { Data = "", Message = "Record Saved Successfully!", MessageStatus = "Success", StatusCode = StatusCodes.Status200OK };
                else
                    apiResponse = new ApiResponse() { Data = "", Message = "Record Not Updated!", MessageStatus = "Error", StatusCode = StatusCodes.Status204NoContent };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error: While Fetching Features Param.");
                apiResponse = new ApiResponse() { Data = "", Message = $"Error: {ex.Message}", MessageStatus = "Error", StatusCode = StatusCodes.Status500InternalServerError };
            }

            return Ok(apiResponse);
        }
        #endregion

        #region WorkFlow Conditions

        [Authorize]
        [HttpGet("GetWFConditionColumnsByFID/{pID}")]
        public ActionResult<List<CFG_WF_tblConditionColumn>> GetWFConditionColumnsByFeatureID(int pID)
        {
            List<CFG_WF_tblConditionColumn> conditionColumns = new List<CFG_WF_tblConditionColumn>();
            ApiResponse apiResponse = new ApiResponse();
            try
            {
                conditionColumns = _wFConditionRepo.GetConditionFieldsbyFeatureID(CompanyID, pID);
                if (conditionColumns != null)
                    apiResponse = new ApiResponse() { Data = conditionColumns, Message = "Record Found Successfully!", MessageStatus = "Success", StatusCode = StatusCodes.Status200OK };
                else
                    apiResponse = new ApiResponse() { Data = conditionColumns, Message = "No Record Found!", MessageStatus = "NotFound", StatusCode = StatusCodes.Status404NotFound };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error: While Fetching Feature Param.");
                apiResponse = new ApiResponse() { Data = conditionColumns, Message = "Error: Internal Server error, While Fetching Feature Param.", MessageStatus = "Error", StatusCode = StatusCodes.Status500InternalServerError };
            }

            return Ok(apiResponse);
        }

        [Authorize]
        [HttpGet("GetWFConditionsByNTID/{pID}")]
        public ActionResult<List<CFG_WF_tblCondition>> GetWFConditionsByNextTaskID(int pID)
        {
            List<CFG_WF_tblCondition> conditionColumns = new List<CFG_WF_tblCondition>();
            ApiResponse apiResponse = new ApiResponse();
            try
            {
                conditionColumns = _wFConditionRepo.GetConditionsbyNextTaskID(CompanyID, pID);
                if (conditionColumns != null)
                    apiResponse = new ApiResponse() { Data = conditionColumns, Message = "Record Found Successfully!", MessageStatus = "Success", StatusCode = StatusCodes.Status200OK };
                else
                    apiResponse = new ApiResponse() { Data = conditionColumns, Message = "No Record Found!", MessageStatus = "NotFound", StatusCode = StatusCodes.Status404NotFound };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error: While Fetching Feature Param.");
                apiResponse = new ApiResponse() { Data = conditionColumns, Message = "Error: Internal Server error, While Fetching Feature Param.", MessageStatus = "Error", StatusCode = StatusCodes.Status500InternalServerError };
            }

            return Ok(apiResponse);
        }

        [Authorize]
        [HttpPut("SaveWFTaskConditions")]
        public ActionResult SaveWFTaskConditions([FromBody] List<pWFTaskConditionParamModel> pParamModel)
        {
            ApiResponse apiResponse = new ApiResponse();
            try
            {
                if (CompanyID == 0)
                    throw new Exception("CompanyID is Required!");

                int result = 0;

                result = _workFlowTaskRepo.SaveWFTaskConditions(pParamModel, CompanyID);

                if (result > 0)
                    apiResponse = new ApiResponse() { Data = "", Message = "Record Updated Successfully!", MessageStatus = "Success", StatusCode = StatusCodes.Status200OK };
                else
                    apiResponse = new ApiResponse() { Data = "", Message = "Record Not Updated!", MessageStatus = "Error", StatusCode = StatusCodes.Status204NoContent };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error: While Fetching Features Param.");
                apiResponse = new ApiResponse() { Data = "", Message = $"Error: {ex.Message}", MessageStatus = "Error", StatusCode = StatusCodes.Status500InternalServerError };
            }

            return Ok(apiResponse);
        }

        [Authorize]
        [HttpDelete("DeleteWFTaskConditions")]
        public ActionResult DeleteWFTaskConditions([FromBody] pGeneralParamModel pParamModel)
        {
            ApiResponse apiResponse = new ApiResponse();
            try
            {
                if (CompanyID == 0)
                    throw new Exception("CompanyID is Required!");

                int result = 0;

                result = _wFConditionRepo.DeleteRow(CompanyID, pParamModel.pID);

                if (result > 0)
                    apiResponse = new ApiResponse() { Data = "", Message = "Record Deleted Successfully!", MessageStatus = "Success", StatusCode = StatusCodes.Status200OK };
                else
                    apiResponse = new ApiResponse() { Data = "", Message = "Record Not Deleted!", MessageStatus = "Error", StatusCode = StatusCodes.Status204NoContent };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error: While Fetching Features Param.");
                apiResponse = new ApiResponse() { Data = "", Message = $"Error: {ex.Message}", MessageStatus = "Error", StatusCode = StatusCodes.Status500InternalServerError };
            }

            return Ok(apiResponse);
        }

        [Authorize]
        [HttpPost("GetApprovalStatus")]
        public ActionResult<List<WFTransactionApprovalStatus>> GetApprovalStatus([FromBody] ParamModel pParamModel)
        {
            List<WFTransactionApprovalStatus> list = new List<WFTransactionApprovalStatus>();
            ApiResponse apiResponse = new ApiResponse();
            try
            {
                list = _wfTransactionRepository.GetApprovalStatus(CompanyID, pParamModel.pRefTranID, pParamModel.pWorkFlowID);

                if (list != null)
                    apiResponse = new ApiResponse() { Data = list, Message = "Record Found Successfully!", MessageStatus = "Success", StatusCode = StatusCodes.Status200OK };
                else
                    apiResponse = new ApiResponse() { Data = list, Message = "No Record Found!", MessageStatus = "NotFound", StatusCode = StatusCodes.Status404NotFound };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error: While Fetching Feature Param.");
                apiResponse = new ApiResponse() { Data = list, Message = "Error: Internal Server error, While Fetching Feature Param.", MessageStatus = "Error", StatusCode = StatusCodes.Status500InternalServerError };
            }

            return Ok(apiResponse);
        }

        [Authorize]
        [HttpPost("ApproveTransaction")]
        public ActionResult WFApproveTransaction([FromBody] List<ParamModel> pParamModel)
        {
            ApiResponse apiResponse = new ApiResponse();
            try
            {
                if (CompanyID == 0)
                    throw new Exception("CompanyID is Required!");

                Tuple<bool, string> result = clsWFUtility.SavingApproval("GL_tblVoucherHead", CompanyID, "Approved", pParamModel);

                if (result.Item1)
                    apiResponse = new ApiResponse() { Data = result.Item2, Message = "Record Approved Successfully!", MessageStatus = "Success", StatusCode = StatusCodes.Status200OK };
                else
                    apiResponse = new ApiResponse() { Data = result.Item2, Message = "Record Not Approved!", MessageStatus = "NotApproved", StatusCode = StatusCodes.Status404NotFound };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error: While Fetching Feature Param.");
                apiResponse = new ApiResponse() { Data = null, Message = "Error: Internal Server error.", MessageStatus = "Error", StatusCode = StatusCodes.Status500InternalServerError };
            }

            return Ok(apiResponse);
        }

        [Authorize]
        [HttpPost("RejectTransaction")]
        public ActionResult WFRejectTransaction([FromBody] List<ParamModel> pParamModel)
        {
            ApiResponse apiResponse = new ApiResponse();
            try
            {
                Tuple<bool, string> result = clsWFUtility.SavingApproval("GL_tblVoucherHead", CompanyID, "Rejected", pParamModel);

                if (result.Item1)
                    apiResponse = new ApiResponse() { Data = result.Item2, Message = "Record Rejected Successfully!", MessageStatus = "Success", StatusCode = StatusCodes.Status200OK };
                else
                    apiResponse = new ApiResponse() { Data = result.Item2, Message = "Record Not Rejected!", MessageStatus = "NotRejected", StatusCode = StatusCodes.Status404NotFound };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error: While Fetching.");
                apiResponse = new ApiResponse() { Data = null, Message = "Error: Internal Server error.", MessageStatus = "Error", StatusCode = StatusCodes.Status500InternalServerError };
            }

            return Ok(apiResponse);
        }

        [Authorize]
        [HttpPost("ReturnTransaction")]
        public ActionResult WFReturnTransaction([FromBody] List<ParamModel> pParamModel)
        {
            ApiResponse apiResponse = new ApiResponse();
            try
            {
                Tuple<bool, string> result = clsWFUtility.SavingApproval("GL_tblVoucherHead", CompanyID, "Return", pParamModel);

                if (result.Item1)
                    apiResponse = new ApiResponse() { Data = result.Item2, Message = "Record Return Successfully!", MessageStatus = "Success", StatusCode = StatusCodes.Status200OK };
                else
                    apiResponse = new ApiResponse() { Data = result.Item2, Message = "Record Not Return!", MessageStatus = "NotReturn", StatusCode = StatusCodes.Status404NotFound };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error: While Fetching.");
                apiResponse = new ApiResponse() { Data = null, Message = "Error: Internal Server error.", MessageStatus = "Error", StatusCode = StatusCodes.Status500InternalServerError };
            }

            return Ok(apiResponse);
        }
        #endregion
    }
}
