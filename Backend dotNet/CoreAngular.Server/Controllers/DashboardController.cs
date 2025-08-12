using System.Threading.Tasks;
using BL_DLL.General;
using BL_DLL.GeneralRepo;
using ERP_BLL.Classes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using MODELS_DLL.Data;
using MODELS_DLL.Models;
using static ERP_BLL.Classes.clsGeneralFunction;

namespace CoreAngular.Server.Controllers
{
    [ApiController]
    [Route("Client/[controller]")]
    [EnableCors("AllowAngularDevOrigin")]
    public class DashboardController : Controller
    {
        private readonly FeatureHeadRepository featureRepository;
        private readonly IConfiguration _configuration;
        private readonly ILogger<DashboardController> _logger;
        private readonly clsGeneralFunction objgeneral;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly string _ipAddress;
        private readonly clsEncryption _clsEncryptDecrypt;
        private readonly clsReportsData _clsReportsData;
        private readonly GeneralRepository generalRepository;

        public DashboardController(ILogger<DashboardController> logger, IConfiguration configuration, clsGeneralFunction general,
            IHttpContextAccessor httpContextAccessor, clsEncryption encryption, GeneralRepository generalRepository, clsReportsData clsReportsData)
        {
            _logger = logger;
            _configuration = configuration;
            objgeneral = general;
            featureRepository = new FeatureHeadRepository(general, encryption);
            _httpContextAccessor = httpContextAccessor;
            _clsEncryptDecrypt = encryption;
            _clsReportsData = clsReportsData;
            _ipAddress = httpContextAccessor.HttpContext?.Connection?.RemoteIpAddress?.ToString();
            this.generalRepository = generalRepository;
        }
        //public IActionResult Index()
        //{
        //    return View();
        //}
        [Authorize]
        [HttpGet("GetDashboard/{featureId?}")]
        public ActionResult<ApiResponse> getDashboard(long featureId)
        {
            ApiResponse apiResponse = new ApiResponse();
            var jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

            List<CFG_tblDashboards> result = generalRepository.GetDashboard(featureId);
            if (result.Count == 0)
            {
                apiResponse = new ApiResponse() { Data = result, Message = AppMessages.Success, StatusCode = StatusCodes.Status200OK };
            }
            return Ok(result);
        }
        [HttpGet("getFeatures")]
        public async Task<ActionResult<List<CFG_tblFeatureHead>>> GetFeatures()
        {
            try
            {
                JWTReturnResponse response = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
                var list = await featureRepository.GetFeatureHeads(response.roleid);
                return Ok(list);
            }
            catch (Exception ex)
            {
                // _logger.LogError(ex, "Error while fetching features.");
                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
            }
        }

        #region Dashboard Reports APIs

        //[Authorize]
        [HttpPost("GetDashboardTilesData")]
        public IActionResult GetDashboardTilesData([FromBody] pParamModel pModel)
        {
            ApiResponse apiResponse = new ApiResponse();
            try
            {
                JWTReturnResponse response = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

                if (string.IsNullOrWhiteSpace(pModel.pFeatureID))
                    throw new Exception("FeatureID is Required!");

                if (string.IsNullOrWhiteSpace(pModel.pFeatureID))
                    throw new Exception("Frx is Required!");

                if (response == null)
                    throw new Exception("Something Went Wrong");

                if (response.companyid == 0)
                    throw new Exception("CompanyID is Required!");

                pModel.BetweenFromDate = ConvertToFormattedDate(pModel.BetweenFromDate);
                pModel.BetweenToDate = ConvertToFormattedDate(pModel.BetweenToDate);
                pModel.pTxtDate = ConvertToFormattedDate(pModel.pTxtDate);

                pModel.pCompanyID = response.companyid > 0 ? response.companyid : 1;

                long pFeatureID = GetDefaultOneValue<long>(_clsEncryptDecrypt.EncryptDecryptString(pModel.pFeatureID, "D"));
                long pfrx = GetDefaultOneValue<long>(_clsEncryptDecrypt.EncryptDecryptString(pModel.pFrx, "D"));

                DashboardTilesAndChartData result = _clsReportsData.GetGenericDashboardData<DashboardTilesAndChartData>(pModel);

                if (result != null)
                    apiResponse = new ApiResponse { Data = result, Message = "Records Found Successfully!", MessageStatus = "Success", StatusCode = StatusCodes.Status200OK };
                else
                    apiResponse = new ApiResponse { Data = null, Message = "No Record Found!", MessageStatus = "NotFound", StatusCode = StatusCodes.Status404NotFound };

            }
            catch (Exception ex)
            {
                apiResponse = new ApiResponse { Data = null, Message = ex.Message, MessageStatus = "Error", StatusCode = StatusCodes.Status500InternalServerError };
            }

            return Ok(apiResponse);
        }

        //[Authorize]
        [HttpPost("GetDashboardChartData")]
        public IActionResult GetDashboardChartData([FromBody] pParamModel pModel)
        {
            ApiResponse apiResponse = new ApiResponse();
            try
            {
                JWTReturnResponse response = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

                if (string.IsNullOrWhiteSpace(pModel.pFeatureID))
                    throw new Exception("FeatureID is Required!");

                if (string.IsNullOrWhiteSpace(pModel.pFeatureID))
                    throw new Exception("Frx is Required!");

                if (response == null)
                    throw new Exception("Something Went Wrong");

                if (response.companyid == 0)
                    throw new Exception("CompanyID is Required!");

                pModel.BetweenFromDate = ConvertToFormattedDate(pModel.BetweenFromDate);
                pModel.BetweenToDate = ConvertToFormattedDate(pModel.BetweenToDate);
                pModel.pTxtDate = ConvertToFormattedDate(pModel.pTxtDate);

                pModel.pCompanyID = response.companyid > 0 ? response.companyid : 1;

                long pFeatureID = GetDefaultOneValue<long>(_clsEncryptDecrypt.EncryptDecryptString(pModel.pFeatureID, "D"));
                long pfrx = GetDefaultOneValue<long>(_clsEncryptDecrypt.EncryptDecryptString(pModel.pFrx, "D"));

                List<DashboardTilesAndChartData> result = _clsReportsData.GetGenericReportData<DashboardTilesAndChartData>(pModel);

                if (result != null)
                    apiResponse = new ApiResponse { Data = result, Message = "Records Found Successfully!", MessageStatus = "Success", StatusCode = StatusCodes.Status200OK };
                else
                    apiResponse = new ApiResponse { Data = null, Message = "No Record Found!", MessageStatus = "NotFound", StatusCode = StatusCodes.Status404NotFound };

            }
            catch (Exception ex)
            {
                apiResponse = new ApiResponse { Data = null, Message = ex.Message, MessageStatus = "Error", StatusCode = StatusCodes.Status500InternalServerError };
            }

            return Ok(apiResponse);
        }

        #endregion
    }
}
