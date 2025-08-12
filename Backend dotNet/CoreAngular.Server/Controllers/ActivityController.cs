using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Authorization;
using ERP_BLL.Classes;
using MODELS_DLL.Data;
using System.Threading.Tasks;
using BL_DLL.GeneralRepo;
using BL_DLL.AdminRepository;
using static ERP_BLL.Classes.clsGeneralFunction;
using BL_DLL.AdminRepository;
using MODELS_DLL.Models;

namespace CoreAngular.Server.Controllers
{
    [ApiController]
    [Route("[controller]")]
    [EnableCors("AllowAngularDevOrigin")]
    public class ActivityController : ControllerBase
    {
        private readonly ILogger<ActivityRepository> _logger;
        private readonly ActivityRepository activityRepository;
        private readonly clsGeneralFunction objgeneral;
        private readonly string _ipAddress;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly AdminRepository adminRepository;

        public ActivityController(ILogger<ActivityRepository> logger, clsGeneralFunction general, IHttpContextAccessor httpContextAccessor, AdminRepository _adminRepository)
        {
            _logger = logger;
            objgeneral = general;
            activityRepository = new ActivityRepository(general);
            _httpContextAccessor = httpContextAccessor;
            _ipAddress = httpContextAccessor.HttpContext?.Connection?.RemoteIpAddress?.ToString();
            this.adminRepository = adminRepository;
            adminRepository = _adminRepository;
        }
        [Authorize]
        [HttpGet("getActivities")]
        public async Task<ActionResult> GetActivities()
        {
            var jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

            try
            {
                var list = await activityRepository.getActivities();

                adminRepository.InsertAdminLogs(null, null, null, Convert.ToInt64(FeatureTable.Activity), Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "User viewed activity list", LogActionType.UserLog, jwt.companyid);

                return Ok(list);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while fetching activities.");

                adminRepository.InsertAdminLogs(null, null, ex, Convert.ToInt64(FeatureTable.Activity), Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "Error while fetching activity list", LogActionType.Exception, jwt.companyid);

                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    success = false,
                    message = "An error occurred while retrieving activities."
                });
            }
        }

        [Authorize]
        [HttpDelete("deleteActivity")]
        public async Task<ActionResult> DeleteActivity([FromBody] long id)
        {
            var jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

            try
            {
                bool output = await activityRepository.deleteActivity(id);

                if (output)
                    adminRepository.InsertAdminLogs(output, null, null, Convert.ToInt64(FeatureTable.Activity), Convert.ToInt64(Activity.Delete), jwt.userid, id, _ipAddress, "User deleted activity", LogActionType.UserLog, jwt.companyid);

                return Ok(output);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while deleting activity.");

                adminRepository.InsertAdminLogs(null, null, ex, Convert.ToInt64(FeatureTable.Activity), Convert.ToInt64(Activity.Delete), jwt.userid, id, _ipAddress, "Error while deleting activity", LogActionType.Exception, jwt.companyid);

                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
            }
        }
        [Authorize]
        [HttpDelete("deleteActivities")]
        public async Task<ActionResult<bool>> DeleteActivities([FromBody] List<long> ids)
        {
            var jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

            try
            {
                bool result = await activityRepository.DeleteActivities(ids);

                if (result)
                    adminRepository.InsertAdminLogs(ids, null, null, Convert.ToInt64(FeatureTable.Activity), Convert.ToInt64(Activity.Delete), jwt.userid, 0, _ipAddress, "User deleted multiple activities", LogActionType.UserLog, jwt.companyid);

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while deleting activities.");

                adminRepository.InsertAdminLogs(null, null, ex, Convert.ToInt64(FeatureTable.Activity), Convert.ToInt64(Activity.Delete), jwt.userid, 0, _ipAddress, "Error while deleting activities", LogActionType.Exception, jwt.companyid);

                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
            }
        }

        [Authorize]
        [HttpPut("updateActivity")]
        public async Task<ActionResult> UpdateActivity([FromBody] CFG_tblActivity request)
        {
            var jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

            try
            {
                int output = await activityRepository.updateActivity(request);

                if (output > 0)
                    adminRepository.InsertAdminLogs(request, null, null, Convert.ToInt64(FeatureTable.Activity), Convert.ToInt64(Activity.Edit), jwt.userid, request.ActivityID, _ipAddress, "User updated activity", LogActionType.UserLog, jwt.companyid);

                return Ok();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while updating activity.");

                adminRepository.InsertAdminLogs(null, null, ex, Convert.ToInt64(FeatureTable.Activity), Convert.ToInt64(Activity.Edit), jwt.userid, request.ActivityID, _ipAddress, "Error while updating activity", LogActionType.Exception, jwt.companyid);

                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    success = false,
                    message = "An error occurred while updating the activity."
                });
            }
        }
        [Authorize]
        [HttpPost("createActivity")]
        public async Task<ActionResult> CreateActivity([FromBody] CFG_tblActivity request)
        {
            var jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

            try
            {
                int output = await activityRepository.createActivity(request);

                if (output > 0)
                    adminRepository.InsertAdminLogs(request, null, null, Convert.ToInt64(FeatureTable.Activity), Convert.ToInt64(Activity.Create), jwt.userid, request.ActivityID, _ipAddress, "User created activity", LogActionType.UserLog, jwt.companyid);

                return Ok();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while creating activity.");

                adminRepository.InsertAdminLogs(null, null, ex, Convert.ToInt64(FeatureTable.Activity), Convert.ToInt64(Activity.Create), jwt.userid, 0, _ipAddress, "Error while creating activity", LogActionType.Exception, jwt.companyid);

                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    success = false,
                    message = "An error occurred while creating the activity."
                });
            }
        }

    }
}

