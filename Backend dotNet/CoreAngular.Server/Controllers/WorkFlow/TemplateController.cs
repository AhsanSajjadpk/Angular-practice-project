using Azure;
using BL_DLL.General;
using BL_DLL.GeneralRepo;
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
    public class TemplateController : ControllerBase
    {
        #region Prop

        private readonly ILogger<AdminFeatureController> _logger;
        private readonly TemplateRepository _templateRepository;
        private readonly clsEncryption _clsEncryptDecrypt;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly clsGeneralFunction _clsGeneralFunction;
        public int CompanyID { get; set; }
        public int UserID { get; set; }
        #endregion

        #region Ctor

        public TemplateController(clsGeneralFunction configuration, clsEncryption clsEncryption, IHttpContextAccessor httpContextAccessor, clsGeneralFunction clsGeneralFunc)
        {
            _templateRepository = new TemplateRepository();
            _clsEncryptDecrypt = clsEncryption;
            _httpContextAccessor = httpContextAccessor;
            _clsGeneralFunction = clsGeneralFunc;

            JWTReturnResponse response = clsGeneralFunc.GetJWTResponse(_httpContextAccessor.HttpContext);
            CompanyID = response.companyid > 0 ? response.companyid : 0;
            UserID = response.userid > 0 ? response.userid : 0;
        }

        #endregion

        #region Methods

        [Authorize]
        [HttpGet("GetTemplates")]
        public ActionResult<List<CFG_tblTemplate>> GetAllTemplates()
        {
            List<CFG_tblTemplate> list = new List<CFG_tblTemplate>();
            ApiResponse apiResponse = new ApiResponse();
            try
            {
                if (CompanyID == 0)
                    throw new Exception("CompanyID is Required!");

                list = _templateRepository.GetAllTemplates(CompanyID);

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
        [HttpGet("GetTemplateByID/{pID}")]
        public ActionResult<CFG_tblTemplate> GetTemplateByID(int pID)
        {
            CFG_tblTemplate featureParam = new CFG_tblTemplate();
            ApiResponse apiResponse = new ApiResponse();
            try
            {
                featureParam = _templateRepository.GetTemplateByTemplateID(CompanyID,pID);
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
        [HttpPost("SaveTemplate")]
        public ActionResult SaveTemplate([FromBody] pTemplateParamModel pParamModel)
        {
            CFG_tblTemplate saveModel = new CFG_tblTemplate();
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

                result = _templateRepository.InsertTempateAndDetail(pParamModel);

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
        [HttpPut("UpdateTemplate")]
        public ActionResult UpdateTemplate([FromBody] pTemplateParamModel pParamModel)
        {
            CFG_tblTemplate updateModel = new CFG_tblTemplate();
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

                result = _templateRepository.UpdateTempateAndDetail(pParamModel);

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
        [HttpDelete("DeleteTemplate")]
        public ActionResult DeleteTemplate([FromBody] pGeneralParamModel pParamModel)
        {
            pTemplateParamModel deleteModel = new pTemplateParamModel();
            ApiResponse apiResponse = new ApiResponse();
            try
            {
                if (CompanyID == 0)
                    throw new Exception("CompanyID is Required!");

                int result = 0;
                deleteModel.pCompanyID = CompanyID;
                deleteModel.pTemplateID = pParamModel.pID;

                result = _templateRepository.DeleteTempateAndDetail(deleteModel);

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
