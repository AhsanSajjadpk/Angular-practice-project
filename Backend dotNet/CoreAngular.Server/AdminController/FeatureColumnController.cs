using BL_DLL.AdminRepo.Features;
using BL_DLL.AdminRepository;
using BL_DLL.General;
using ERP_BLL.Classes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using MODELS_DLL.Models;
using static CoreAngular.Server.Controllers.GeneralController;
using static ERP_BLL.Classes.clsGeneralFunction;

namespace CoreAngular.Server.AdminController
{
    [ApiController]
    [Route("Admin/[controller]")]
    [EnableCors("AllowAngularDevOrigin")]
    public class FeatureColumnController : AdminBaseController<FeatureColumnRepository>
    {
        private readonly FeatureColumnRepository _featureColumnRepository;
        private readonly AdminRepository _adminRepository;

        public FeatureColumnController(clsGeneralFunction general,
            IHttpContextAccessor httpContextAccessor,
            FeatureColumnRepository featureColumnRepository,
            AdminRepository adminRepository)
            : base(general, httpContextAccessor)
        {
            _featureColumnRepository = featureColumnRepository;
            _adminRepository = adminRepository;
        }


        [Authorize]
        [HttpGet("getFeatureColumns")]
        public async Task<IActionResult> GetFeatureColumns()
        {
            var jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

            try
            {
                var result = await _featureColumnRepository.GetAllFeatureColumnsAsync();

                _adminRepository.InsertAdminLogs(null, null, null, Convert.ToInt64(FeatureTable.FeatureColumn),
                    Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "User viewed FeatureColumns", LogActionType.UserLog, jwt.companyid);

                return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Fetch);
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.FeatureColumn),
                    Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "Get FeatureColumns", LogActionType.Exception, jwt.companyid);

                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpGet("getFeatureColumns/{featureId}")]
        public async Task<IActionResult> GetFeatureColumns(long featureId)
        {
            var jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

            try
            {
                var result = await _featureColumnRepository.GetFeatureColumnsByFeatureIDAsync(featureId);

                _adminRepository.InsertAdminLogs(null, null, null, Convert.ToInt64(FeatureTable.FeatureParam),
                    Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "View Feature Columns", LogActionType.UserLog, jwt.companyid);

                return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Fetch);
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.FeatureParam),
                    Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "Get Feature Columns", LogActionType.Exception, jwt.companyid);

                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpPost("createFeatureColumn")]
        public async Task<IActionResult> CreateFeatureColumn([FromBody] CFG_tblFeatureColumn request)
        {
            var jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

            try
            {
                if (string.IsNullOrWhiteSpace(request.FeatureColumnName))
                    return SetApiResponse(AppMessages.Error, StatusCodes.Status400BadRequest, null, "Column name is required.");

                var result = await _featureColumnRepository.InsertFeatureColumnAsync(request);

                _adminRepository.InsertAdminLogs(request, null, null, Convert.ToInt64(FeatureTable.FeatureParam),
                    Convert.ToInt64(Activity.Create), jwt.userid, 0, _ipAddress, "Create Feature Column", LogActionType.UserLog, jwt.companyid);

                return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Insert);
            }
            catch (Exception ex)
            {
                _adminRepository.InsertAdminLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.FeatureParam),
                    Convert.ToInt64(Activity.Create), jwt.userid, 0, _ipAddress, "Create Feature Column", LogActionType.Exception, jwt.companyid);

                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpPut("updateFeatureColumn")]
        public async Task<IActionResult> UpdateFeatureColumn([FromBody] CFG_tblFeatureColumn request)
        {
            var jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

            try
            {
                var result = await _featureColumnRepository.UpdateFeatureColumnAsync(request);

                _adminRepository.InsertAdminLogs(request, null, null, Convert.ToInt64(FeatureTable.FeatureParam),
                    Convert.ToInt64(Activity.Edit), jwt.userid, request.FeatureColumnID, _ipAddress, "Update Feature Column", LogActionType.UserLog, jwt.companyid);

                return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Update);
            }
            catch (Exception ex)
            {
                _adminRepository.InsertAdminLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.FeatureParam),
                    Convert.ToInt64(Activity.Edit), jwt.userid, request.FeatureColumnID, _ipAddress, "Update Feature Column", LogActionType.Exception, jwt.companyid);

                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpDelete("deleteFeatureColumn/{id}")]
        public async Task<IActionResult> DeleteFeatureColumn(long id)
        {
            var jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

            try
            {
                int result = await _featureColumnRepository.DeleteFeatureColumnAsync(id);

                _adminRepository.InsertAdminLogs(null, null, null, Convert.ToInt64(FeatureTable.FeatureParam),
                    Convert.ToInt64(Activity.Delete), jwt.userid, id, _ipAddress, "Delete Feature Column", LogActionType.UserLog, jwt.companyid);

                return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Delete);
            }
            catch (Exception ex)
            {
                _adminRepository.InsertAdminLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.FeatureParam),
                    Convert.ToInt64(Activity.Delete), jwt.userid, id, _ipAddress, "Delete Feature Column", LogActionType.Exception, jwt.companyid);

                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpDelete("deleteMultiple")]
        public async Task<IActionResult> DeleteMultipleColumns([FromBody] DeleteMultipleRequest req)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

            try
            {
                int result = await _featureColumnRepository.DeleteFeatureColumnsAsync(req.Ids); // Repository method for batch delete

                if (result == -1)
                {
                    foreach (var featureColumnId in req.Ids)
                    {
                        _adminRepository.InsertAdminLogs(null, null, null, Convert.ToInt64(FeatureTable.FeatureColumn),
                            Convert.ToInt64(Activity.Delete), jwt.userid, featureColumnId, _ipAddress, "User deleted FeatureColumn", LogActionType.UserLog, jwt.companyid);
                    }

                    return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Delete);
                }
                else
                {
                    return SetApiResponse(AppMessages.NotFound, StatusCodes.Status404NotFound, null, AppMessages.NotFound);
                }
            }
            catch (Exception ex)
            {
                if (ex.Message == "Delete conflict")
                {
                    return SetApiResponse(AppMessages.DeleteInUsed, StatusCodes.Status409Conflict, null, ex.Message);
                }

                _adminRepository.InsertAdminLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.FeatureColumn),
                    Convert.ToInt64(Activity.Delete), jwt.userid, req.Ids.First(), _ipAddress, "Delete FeatureColumn", LogActionType.Exception, jwt.companyid);

                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

    }
}
