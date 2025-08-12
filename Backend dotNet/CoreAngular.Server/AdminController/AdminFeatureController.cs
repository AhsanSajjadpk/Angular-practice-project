using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Authorization;
using ERP_BLL.Classes;
using MODELS_DLL.Data;
using static ERP_BLL.Classes.clsGeneralFunction;
using BL_DLL.General;
using System.Threading.Tasks;
using BL_DLL.GeneralRepo;
using MODELS_DLL.Models;

namespace CoreAngular.Server.Controllers
{
    [ApiController]
    [Route("FeatureHead")]
    [EnableCors("AllowAngularDevOrigin")]
    public class AdminFeatureController : Controller
    {
        private readonly ILogger<AdminFeatureController> _logger;
        private readonly FeatureHeadRepository featureRepository;
        private readonly clsGeneralFunction objgeneral;
        private readonly IHttpContextAccessor _httpContextAccessor;
        public AdminFeatureController(ILogger<AdminFeatureController> logger, IConfiguration configuration, clsGeneralFunction general, IHttpContextAccessor httpContextAccessor, clsEncryption encryption)
        {
            _logger = logger;
            objgeneral = general;
            featureRepository = new FeatureHeadRepository(general,encryption);
            _httpContextAccessor = httpContextAccessor;
        }

        [Authorize]
        [HttpGet("getActivitiesByFeature/{featureId}")]
        public async Task<ActionResult<List<CFG_tblActivity>>> GetActivitiesByFeature(long featureId)
        {
            JWTReturnResponse response = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                var activities = await featureRepository.GetActivitiesByFeatureIDAdmin(featureId);
                return Ok(activities);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error fetching activities for FeatureID {featureId}");
                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
            }
        }

        [Authorize]
        [HttpGet("getFeatures")]
        public async Task<ActionResult<List<CFG_tblFeatureHead>>> GetFeatures()
        {
            JWTReturnResponse response = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {                
                var list = await featureRepository.GetFeatureHeads(0);
                return Ok(list);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while fetching features.");
                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
            }
        }

        //[Authorize]
        //[HttpGet("getFeatureHeadAndDetail")]
        //public ActionResult<List<CFG_tblFeatureHead>> GetFeatureHeadAndDetail()
        //{
        //    try
        //    {
        //        var list = featureRepository.GetFeatureHeadAndDetails();

        //        return Ok(list);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error while fetching features.");
        //        return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
        //    }
        //}
        [Authorize]
        [HttpGet("getFeature/{id}")]
        public async Task<ActionResult<CFG_tblFeatureHead>> GetFeature(long id)
        {
            try
            {
                var feature = await featureRepository.GetFeatureHead(id);
                if (feature == null)
                    return NotFound();

                return Ok(feature);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while fetching feature.");
                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
            }
        }
        [Authorize]
        [HttpPost("createFeature")]
        public async Task<ActionResult<bool>> CreateFeature([FromBody] CFG_tblFeatureHead request)
        {
            try
            {
                int output = await featureRepository.CreateFeatureHead(request);
                return Ok(output != 0);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while creating feature.");
                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
            }
        }
        [Authorize]
        [HttpPut("updateFeature")]
        public async Task<ActionResult<bool>> UpdateFeature([FromBody] CFG_tblFeatureHead request)
        {
            try
            {
                if (request.FeatureURL == null)
                {
                    request.FeatureURL = string.Empty;
                }
                int output = await featureRepository.UpdateFeatureHead(request);
                return Ok(output != 0);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while updating feature.");
                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
            }
        }
        [Authorize]
        [HttpDelete("deleteFeature")]
        public async Task<ActionResult<bool>> DeleteFeature([FromBody] long featureId)
        {
            try
            {
                bool result = await featureRepository.DeleteFeatureHead(featureId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while deleting feature.");
                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
            }
        }
        [Authorize]
        [HttpDelete("deleteFeatures")]
        public async Task<ActionResult<bool>> DeleteFeatures([FromBody] List<long> featureIds)
        {
            try
            {
                bool result = await featureRepository.DeleteFeatureHeads(featureIds);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while deleting features.");
                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
            }
        }

       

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
        [Authorize]
        [HttpPost("addActivitiesToFeature")]
        public async Task<ActionResult<bool>> AddActivitiesToFeature([FromBody] FeatureActivitiesRequest request)
        {
            try
            {
                bool result = await featureRepository.AddActivitiesToFeature(request.FeatureID, request.ActivityIDs);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while adding multiple activities to feature.");
                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
            }
        }
        [Authorize]
        [HttpPost("removeActivityFromFeature")]
        public async Task<ActionResult<bool>> RemoveActivityFromFeature([FromBody] FeatureActivityRequest request)
        {
            try
            {
                bool result = await featureRepository.RemoveActivityFromFeature(request.FeatureID, request.ActivityID);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while removing activity from feature.");
                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
            }
        }
        [Authorize]
        [HttpPost("removeActivitiesFromFeature")]
        public async Task<ActionResult<bool>> RemoveActivitiesFromFeature([FromBody] FeatureActivitiesRequest request)
        {
            try
            {
                bool result = await featureRepository.RemoveActivitiesFromFeature(request.FeatureID, request.ActivityIDs);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while removing activities from feature.");
                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
            }
        }

    }
    
}
