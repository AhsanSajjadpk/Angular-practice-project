using BL_DLL.General;
using BL_DLL.WorkFlowRepo;
using DocumentFormat.OpenXml.Wordprocessing;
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
    public class UserGroupController : ControllerBase
    {
        #region Prop

        private readonly ILogger<AdminFeatureController> _logger;
        private readonly UserGroupRepository _userGroupRepository;
        private readonly UserGroupMappingRepository _userGroupMappingRepository;
        private readonly clsEncryption _clsEncryptDecrypt;
        private readonly IHttpContextAccessor _httpContextAccessor;
        public int CompanyID { get; set; }
        public int UserID { get; set; }
        #endregion

        #region Ctor

        public UserGroupController(clsGeneralFunction configuration, clsEncryption clsEncryption, IHttpContextAccessor httpContextAccessor, clsGeneralFunction clsGeneralFunc)
        {
            _userGroupRepository = new UserGroupRepository();
            _userGroupMappingRepository = new UserGroupMappingRepository();
            _clsEncryptDecrypt = clsEncryption;
            _httpContextAccessor = httpContextAccessor;

            JWTReturnResponse response = clsGeneralFunc.GetJWTResponse(_httpContextAccessor.HttpContext);
            CompanyID = response.companyid > 0 ? response.companyid : 0;
            UserID = response.userid > 0 ? response.userid : 0;
        }

        #endregion

        #region Methods

        [Authorize]
        [HttpGet("GetUserGroups")]
        public ActionResult<List<CFG_WF_tblUserGrp>> GetAllUserGroups()
        {
            List<CFG_WF_tblUserGrp> list = new List<CFG_WF_tblUserGrp>();
            ApiResponse apiResponse = new ApiResponse();
            try
            {
                if (CompanyID == 0)
                    throw new Exception("CompanyID is Required!");

                list = _userGroupRepository.GetAllUserGroups(CompanyID);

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
        [HttpGet("GetUserGroupByID/{pID}")]
        public ActionResult<CFG_WF_tblUserGrp> GetUserGroupByID(int pID)
        {
            CFG_WF_tblUserGrp featureParam = new CFG_WF_tblUserGrp();
            ApiResponse apiResponse = new ApiResponse();
            try
            {
                featureParam = _userGroupRepository.GetUserGroupByUserGroupID(CompanyID, pID);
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
        [HttpPost("SaveUserGroup")]
        public ActionResult SaveUserGroup([FromBody] pUserGroupParamModel pParamModel)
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

                result = _userGroupRepository.InsertUserGroupAndMapping(pParamModel);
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
        [HttpPut("UpdateUserGroup")]
        public ActionResult UpdateUserGroup([FromBody] pUserGroupParamModel pParamModel)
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

                result = _userGroupRepository.UpdateUserGroupAndMapping(pParamModel);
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
        [HttpDelete("DeleteUserGroup")]
        public ActionResult DeleteUserGroup([FromBody] pGeneralParamModel pParamModel)
        {
            pUserGroupParamModel deleteModel = new pUserGroupParamModel();
            ApiResponse apiResponse = new ApiResponse();
            try
            {
                if (CompanyID == 0)
                    throw new Exception("CompanyID is Required!");

                int result = 0;
                deleteModel.pCompanyID = CompanyID;
                deleteModel.pUserGroupID = pParamModel.pID;

                result = _userGroupRepository.DeleteUserGroupAndMapping(deleteModel);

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
