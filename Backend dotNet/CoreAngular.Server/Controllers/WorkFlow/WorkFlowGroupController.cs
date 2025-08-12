using BL_DLL.General;
using BL_DLL.WorkFlowRepo;
using ERP_BLL.Classes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MODELS_DLL.Models;
using MODELS_DLL.Models.WorkFlow;
using static ERP_BLL.Classes.clsGeneralFunction;

namespace CoreAngular.Server.Controllers.WorkFlow
{
    [ApiController]
    [Route("Client/[controller]")]
    [EnableCors("AllowAngularDevOrigin")]
    public class WorkFlowGroupController : ControllerBase
    {
        #region Prop

        private readonly ILogger<AdminFeatureController> _logger;
        private readonly WorkFlowGroupRepository _WorkFlowGroupRepository;
        private readonly clsEncryption _clsEncryptDecrypt;
        private readonly IHttpContextAccessor _httpContextAccessor;
        public int CompanyID { get; set; }
        public int UserID { get; set; }
        #endregion

        #region Ctor

        public WorkFlowGroupController(clsGeneralFunction configuration, clsEncryption clsEncryption, IHttpContextAccessor httpContextAccessor, clsGeneralFunction clsGeneralFunc)
        {
            _WorkFlowGroupRepository = new WorkFlowGroupRepository();
            _clsEncryptDecrypt = clsEncryption;
            _httpContextAccessor = httpContextAccessor;

            JWTReturnResponse response = clsGeneralFunc.GetJWTResponse(_httpContextAccessor.HttpContext);
            CompanyID = response.companyid > 0 ? response.companyid : 0;
            UserID = response.userid > 0 ? response.userid : 0;
        }

        #endregion

        #region Methods

        [Authorize]
        [HttpGet("GetWorkFlowGroups")]
        public ActionResult<List<CFG_WF_tblWorkFlowGrp>> GetAllWorkFlowGroups()
        {
            List<CFG_WF_tblWorkFlowGrp> list = new List<CFG_WF_tblWorkFlowGrp>();
            ApiResponse apiResponse = new ApiResponse();
            try
            {
                if (CompanyID == 0)
                    throw new Exception("CompanyID is Required!");

                list = _WorkFlowGroupRepository.GetAllWorkFlowGroups(CompanyID);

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
        [HttpGet("GetWorkFlowGroupByID/{pID}")]
        public ActionResult<CFG_WF_tblWorkFlowGrp> GetWorkFlowGroupByID(int pID)
        {
            CFG_WF_tblWorkFlowGrp featureParam = new CFG_WF_tblWorkFlowGrp();
            ApiResponse apiResponse = new ApiResponse();
            try
            {
                featureParam = _WorkFlowGroupRepository.GetWorkFlowGroupByWorkFlowGroupID(CompanyID, pID);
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
        [HttpPost("SaveWorkFlowGroup")]
        public ActionResult SaveWorkFlowGroup([FromBody] pWorkFlowGroupParamModel pParamModel)
        {
            CFG_WF_tblWorkFlowGrp saveModel = new CFG_WF_tblWorkFlowGrp();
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

                result = _WorkFlowGroupRepository.InsertWorkFlowGroupAndMapping(pParamModel);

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
        [HttpPut("UpdateWorkFlowGroup")]
        public ActionResult UpdateWorkFlowGroup([FromBody] pWorkFlowGroupParamModel pParamModel)
        {
            CFG_WF_tblWorkFlowGrp updateModel = new CFG_WF_tblWorkFlowGrp();
            ApiResponse apiResponse = new ApiResponse();
            try
            {
                int result = 0;
                pParamModel.pCompanyID = CompanyID;
                pParamModel.pUserID = UserID;

                result = _WorkFlowGroupRepository.UpdateWorkFlowGroupAndMapping(pParamModel);
                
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
        [HttpDelete("DeleteWorkFlowGroup")]
        public ActionResult DeleteWorkFlowGroup([FromBody] pGeneralParamModel pParamModel)
        {
            pWorkFlowGroupParamModel deleteModel = new pWorkFlowGroupParamModel();
            ApiResponse apiResponse = new ApiResponse();
            try
            {
                int result = 0;
                deleteModel.pCompanyID = CompanyID;
                deleteModel.pWFGroupID = pParamModel.pID;

                result = _WorkFlowGroupRepository.DeleteWorkFlowGroupAndMapping(deleteModel);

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

        #endregion
    }
}
