using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Authorization;
using ERP_BLL.Classes;
using static ERP_BLL.Classes.clsGeneralFunction;
using MODELS_DLL.Data;
using DocumentFormat.OpenXml.Office2021.MipLabelMetaData;
using BL_DLL.General;
using System.Threading.Tasks;
using BL_DLL.GeneralRepo;
using BL_DLL.AdminRepository;
using MODELS_DLL.Models;

namespace CoreAngular.Server.Controllers
{
    [ApiController]
    [Route("Client/[controller]")]
    [EnableCors("AllowAngularDevOrigin")]
    public class FeatureController : Controller
    {
        private readonly ILogger<FeatureController> _logger;
        private readonly IConfiguration _configuration;
        private readonly FeatureHeadRepository featureRepository;
        private readonly clsGeneralFunction objgeneral;
        private readonly string _ipAddress;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly AdminRepository adminRepository;
        public FeatureController(ILogger<FeatureController> logger, IConfiguration configuration, clsGeneralFunction general, IHttpContextAccessor httpContextAccessor, clsEncryption encryption, AdminRepository _adminRepository)
        {
            _logger = logger;
            _configuration = configuration;
            objgeneral = general;
            featureRepository = new FeatureHeadRepository(general, encryption);
            _httpContextAccessor = httpContextAccessor;
            _ipAddress = httpContextAccessor.HttpContext?.Connection?.RemoteIpAddress?.ToString();
            this.adminRepository = adminRepository;
            adminRepository = _adminRepository;

        }

        [Authorize]
        [HttpGet("getActivitiesByFeature/{featureId}")]
        public async Task<ActionResult<List<CFG_tblActivity>>> GetActivitiesByFeature(long featureId)
        {
            JWTReturnResponse response = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

            try
            {
                var activities = await featureRepository.GetActivitiesByFeatureID(featureId, response.roleid);

                adminRepository.InsertAdminLogs(null, null, null, featureId, Convert.ToInt64(Activity.View), response.userid, featureId, _ipAddress, $"User fetched activities by featureId {featureId}", LogActionType.UserLog, response.companyid);

                return Ok(activities);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error fetching activities for FeatureID {featureId}");

                adminRepository.InsertAdminLogs(null, null, ex, featureId, Convert.ToInt64(Activity.View), response.userid, featureId, _ipAddress, $"Error fetching activities for featureId {featureId}", LogActionType.Exception, response.companyid);

                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
            }
        }

        [Authorize]
        [HttpGet("getFeatures")]
        public async Task<ActionResult<List<CFG_tblFeatureHead>>> GetFeatures()
        {
            try
            {
                JWTReturnResponse response = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
                var list = await featureRepository.GetFeatureHeads(0);

                adminRepository.InsertAdminLogs(null, null, null, Convert.ToInt64(FeatureTable.Feature), Convert.ToInt64(Activity.View), response.userid, 0, _ipAddress, "User fetched feature list", LogActionType.UserLog, response.companyid);

                return Ok(list);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while fetching features.");

                JWTReturnResponse response = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
                adminRepository.InsertAdminLogs(null, null, ex, Convert.ToInt64(FeatureTable.Feature), Convert.ToInt64(Activity.View), response.userid, 0, _ipAddress, "Error while fetching feature list", LogActionType.Exception, response.companyid);

                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
            }
        }


        [Authorize]
        [HttpGet("getFeatureHeadAndDetail")]
        public async Task<ActionResult<List<CFG_tblFeatureHead>>> GetFeatureHeadAndDetail()
        {
            JWTReturnResponse response = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                var list = await featureRepository.GetFeatureHeadAndDetails(response.companyid);

                return Ok(list);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while fetching features.");
                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
            }
        }
        [Authorize]
        [HttpGet("getFeatureHeadAndDetailById/{featureID?}")]
        public async Task<ActionResult<List<RoleRightFeature>>> GetFeatureHeadAndDetail(long featureID)
        {
            JWTReturnResponse response = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                var list = await featureRepository.GetFeatureHeadAndDetailsById(response.roleid, featureID);

                return Ok(list);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while fetching features.");
                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
            }
        }
        [Authorize]
        [HttpPost("getFeatureHeadAndDetailByIds")]
        public async Task<ActionResult<List<RoleRightFeature>>> GetFeatureHeadAndDetail([FromBody] FeatureRequest req)
        {
            JWTReturnResponse response = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                // Parse the comma-separated featureIDs into a list of longs
                List<RoleRightFeature> list = await featureRepository.GetFeatureHeadAndDetailsByIds(req.FeatureID, response.roleid);

                return Ok(list);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while fetching features.");
                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
            }
        }

        

        //[Authorize]
        //[HttpGet("getFeature/{id}")]
        //public ActionResult<CFG_tblFeatureHead> GetFeature(long id)
        //{
        //    try
        //    {
        //        var feature = featureRepository.GetFeatureHead(id);
        //        if (feature == null)
        //            return NotFound();

        //        return Ok(feature);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error while fetching feature.");
        //        return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
        //    }
        //}
        //[Authorize]
        //[HttpPost("createFeature")]
        //public ActionResult<bool> CreateFeature([FromBody] CFG_tblFeatureHead request)
        //{
        //    try
        //    {
        //        int output = featureRepository.CreateFeatureHead(request);
        //        return Ok(output != 0);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error while creating feature.");
        //        return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
        //    }
        //}
        //[Authorize]
        //[HttpPost("updateFeature")]
        //public ActionResult<bool> UpdateFeature([FromBody] CFG_tblFeatureHead request)
        //{
        //    try
        //    {
        //        int output = featureRepository.UpdateFeatureHead(request);
        //        return Ok(output != 0);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error while updating feature.");
        //        return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
        //    }
        //}
        //[Authorize]
        //[HttpPost("deleteFeature")]
        //public ActionResult<bool> DeleteFeature([FromBody] long featureId)
        //{
        //    try
        //    {
        //        bool result = featureRepository.DeleteFeatureHead(featureId);
        //        return Ok(result);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error while deleting feature.");
        //        return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
        //    }
        //}
        //[Authorize]
        //[HttpPost("deleteFeatures")]
        //public ActionResult<bool> DeleteFeatures([FromBody] List<long> featureIds)
        //{
        //    try
        //    {
        //        bool result = featureRepository.DeleteFeatureHeads(featureIds);
        //        return Ok(result);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error while deleting features.");
        //        return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
        //    }
        //}

        //[Authorize]
        //[HttpGet("getActivitiesByFeature/{featureId}")]
        //public ActionResult<List<CFG_tblActivity>> GetActivitiesByFeature(long featureId)
        //{
        //    try
        //    {
        //        var activities = featureRepository.GetActivitiesByFeatureID(featureId);
        //        return Ok(activities);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, $"Error fetching activities for FeatureID {featureId}");
        //        return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
        //    }
        //}

        [Authorize]
        [HttpPost("addActivityToFeature")]
        public async Task<ActionResult<bool>> AddActivityToFeature([FromBody] FeatureActivityRequest request)
        {
            try
            {
                bool result = await featureRepository.AddActivityToFeature(request.FeatureID, request.ActivityID);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while adding activity to feature.");
                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
            }
        }
        //[Authorize]
        //[HttpPost("addActivitiesToFeature")]
        //public ActionResult<bool> AddActivitiesToFeature([FromBody] FeatureActivitiesRequest request)
        //{
        //    try
        //    {
        //        bool result = featureRepository.AddActivitiesToFeature(request.FeatureID, request.ActivityIDs);
        //        return Ok(result);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error while adding multiple activities to feature.");
        //        return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
        //    }
        //}
        //[Authorize]
        //[HttpPost("removeActivityFromFeature")]
        //public ActionResult<bool> RemoveActivityFromFeature([FromBody] FeatureActivityRequest request)
        //{
        //    try
        //    {
        //        bool result = featureRepository.RemoveActivityFromFeature(request.FeatureID, request.ActivityID);
        //        return Ok(result);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error while removing activity from feature.");
        //        return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
        //    }
        //}
        //[Authorize]
        //[HttpPost("removeActivitiesFromFeature")]
        //public ActionResult<bool> RemoveActivitiesFromFeature([FromBody] FeatureActivitiesRequest request)
        //{
        //    try
        //    {
        //        bool result = featureRepository.RemoveActivitiesFromFeature(request.FeatureID, request.ActivityIDs);
        //        return Ok(result);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error while removing activities from feature.");
        //        return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
        //    }
        //}

    }

    // Request DTOs
   
}
