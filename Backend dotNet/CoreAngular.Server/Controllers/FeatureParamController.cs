using System.Collections.Generic;
using System.Configuration;
using System.Threading.Tasks;
using BL_DLL.AdminRepo.Features;
using BL_DLL.Controller;
using BL_DLL.General;
using ERP_BLL.Classes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MODELS_DLL.Models;


namespace CoreAngular.Server.Controllers
{
    [Route("Client/[controller]")]
    [ApiController]
    [EnableCors("AllowAngularDevOrigin")]
    public class FeatureParamController : ControllerBase
    {
        #region Prop

        private readonly ILogger<AdminFeatureController> _logger;
        private readonly FeatureParamRepository _fPRepository;
        private readonly clsEncryption _clsEncryptDecrypt;
        private readonly IHttpContextAccessor _httpContextAccessor;

        #endregion

        #region Ctor

        public FeatureParamController(clsGeneralFunction configuration, clsEncryption clsEncryption, IHttpContextAccessor httpContextAccessor, clsGeneralFunction clsGeneralFunc)
        {
            _fPRepository = new FeatureParamRepository(clsGeneralFunc);
            _clsEncryptDecrypt = clsEncryption;
            _httpContextAccessor = httpContextAccessor;
        }

        #endregion

        #region Methods

        [Authorize]
        [HttpGet("getFeaturesParam")]
        public async Task<ActionResult<List<CFG_tblFeatureParam>>> GetAllFeaturesParam()
        {
            List<CFG_tblFeatureParam> list = new List<CFG_tblFeatureParam>();
            ApiResponse apiResponse = new ApiResponse();
            try
            {
                list = await _fPRepository.GetAllFeatureParam();

                if (list.Count() > 0)
                    apiResponse = new ApiResponse() { Data = list, Message = "Records Found Successfully!", MessageStatus = "Success", StatusCode = StatusCodes.Status200OK };
                else
                    apiResponse = new ApiResponse() { Data = list, Message = "No Record Found!", MessageStatus = "Error", StatusCode = StatusCodes.Status204NoContent };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error: While Fetching Features Param.");
                apiResponse = new ApiResponse() { Data = list, Message = "Error: Internal Server error, While Fetching Features Param", MessageStatus = "Error", StatusCode = StatusCodes.Status500InternalServerError };
            }

            return Ok(apiResponse);
        }

        [Authorize]
        [HttpGet("getFeatureParam/{pId}")]
        public async Task<ActionResult<CFG_tblFeatureParam>> GetFeatureParamByID(long pId)
        {
            CFG_tblFeatureParam featureParam = new CFG_tblFeatureParam();
            ApiResponse apiResponse = new ApiResponse();
            try
            {
                featureParam = await _fPRepository.GetFeatureParamByID(pId);
                if (featureParam != null)
                    apiResponse = new ApiResponse() { Data = featureParam, Message = "Record Found Successfully!", MessageStatus = "Success", StatusCode = StatusCodes.Status200OK };
                else
                    apiResponse = new ApiResponse() { Data = featureParam, Message = "No Record Found!", MessageStatus = "Error", StatusCode = StatusCodes.Status204NoContent };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error: While Fetching Feature Param.");
                apiResponse = new ApiResponse() { Data = featureParam, Message = "Error: Internal Server error, While Fetching Feature Param.", MessageStatus = "Error", StatusCode = StatusCodes.Status500InternalServerError };
            }

            return Ok(apiResponse);
        }

        [Authorize]
        [HttpPost("getReportCriteriaByFP")]
        public async Task<ActionResult<List<pFeatureParamModel>>> GetFeatureParamByReport([FromBody] pParamModel pModel)
        {
            List<pFeatureParamModel> list = new List<pFeatureParamModel>();
            ApiResponse apiResponse = new ApiResponse();
            try
            {
                if (string.IsNullOrWhiteSpace(pModel.pFeatureID))
                    throw new Exception("Something went wrong!");

                long pFeatureID = clsGeneralFunction.GetDefaultOneValue<long>(_clsEncryptDecrypt.EncryptDecryptString(pModel.pFeatureID, "D"));
                //long pFeatureID = clsGeneralFunction.GetDefaultOneValue<long>(pModel.pFeatureID);
                list = await _fPRepository.GetFeatureParamByFeatureId(pFeatureID);

                if (list.Count() > 0)
                    apiResponse = new ApiResponse() { Data = list, Message = "Records Found Successfully!", MessageStatus = "Success", StatusCode = StatusCodes.Status200OK };
                else
                    apiResponse = new ApiResponse() { Data = list, Message = "No Record Found!", MessageStatus = "Error", StatusCode = StatusCodes.Status204NoContent };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error: While Fetching Features Param.");
                apiResponse = new ApiResponse() { Data = list, Message = $"Error: {ex.Message}", MessageStatus = "Error", StatusCode = StatusCodes.Status500InternalServerError };
            }

            return Ok(apiResponse);
        }

        #endregion
    }
}
