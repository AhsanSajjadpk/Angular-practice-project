using BL_DLL.AdminRepo;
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
    [EnableCors("AllowAngular")]
    public class ReportDesignerController : AdminBaseController<ReportDesignerRepository>
    {
        private readonly ReportDesignerRepository _reportDesignerRepository;
        private readonly AdminRepository _adminRepository;

        public ReportDesignerController(clsGeneralFunction general,
            IHttpContextAccessor httpContextAccessor,
            ReportDesignerRepository reportDesignerRepository,
            AdminRepository adminRepository)
            : base(general, httpContextAccessor)
        {
            _reportDesignerRepository = reportDesignerRepository;
            _adminRepository = adminRepository;
        }
        [Authorize]
        [HttpGet("getAllDashboards")]
        public async Task<IActionResult> GetAllDashboards()
        {
            var jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

            try
            {
                var result = await _reportDesignerRepository.GetAllDashboardsAsync();

                _adminRepository.InsertAdminLogs(null, null, null, Convert.ToInt64(FeatureTable.ReportDesinger),
                    Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "User viewed Dashboards", LogActionType.UserLog, jwt.companyid);

                return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Fetch);
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.ReportDesinger),
                    Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "Get Dashboards", LogActionType.Exception, jwt.companyid);

                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpGet("getDashboardById/{tranId}")]
        public async Task<IActionResult> GetDashboardById(long tranId)
        {
            var jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

            try
            {
                var result = await _reportDesignerRepository.GetDashboardByIdAsync(tranId);

                _adminRepository.InsertAdminLogs(null, null, null, Convert.ToInt64(FeatureTable.ReportDesinger),
                    Convert.ToInt64(Activity.View), jwt.userid, tranId, _ipAddress, "User viewed Dashboard by ID", LogActionType.UserLog, jwt.companyid);

                return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Fetch);
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.ReportDesinger),
                    Convert.ToInt64(Activity.View), jwt.userid, tranId, _ipAddress, "Get Dashboard By Id", LogActionType.Exception, jwt.companyid);

                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpPost("createDashboard")]
        public async Task<IActionResult> CreateDashboard([FromBody] List<CFG_tblDashboards> request)
        {
            var jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

            try
            {
                var result = await _reportDesignerRepository.InsertDashboardAsync(request);

                _adminRepository.InsertAdminLogs(request, null, null, Convert.ToInt64(FeatureTable.ReportDesinger),
                    Convert.ToInt64(Activity.Create), jwt.userid, result, _ipAddress, "User created Dashboard", LogActionType.UserLog, jwt.companyid);

                return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Insert);
            }
            catch (Exception ex)
            {
                _adminRepository.InsertAdminLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.ReportDesinger),
                    Convert.ToInt64(Activity.Create), jwt.userid, 0, _ipAddress, "Create Dashboard", LogActionType.Exception, jwt.companyid);

                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpPut("updateDashboard")]
        public async Task<IActionResult> UpdateDashboard([FromBody] List<CFG_tblDashboards> request)
        {
            var jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

            try
            {
                var result = await _reportDesignerRepository.UpdateDashboardAsync(request);

                _adminRepository.InsertAdminLogs(request, null, null, Convert.ToInt64(FeatureTable.ReportDesinger),
                    Convert.ToInt64(Activity.Edit), jwt.userid, request[0].FeatureID, _ipAddress, "Update Dashboard", LogActionType.UserLog, jwt.companyid);

                return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Update);
            }
            catch (Exception ex)
            {
                _adminRepository.InsertAdminLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.ReportDesinger),
                    Convert.ToInt64(Activity.Edit), jwt.userid, request[0].FeatureID, _ipAddress, "Update Dashboard", LogActionType.Exception, jwt.companyid);

                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpDelete("deleteDashboard/{tranId}")]
        public async Task<IActionResult> DeleteDashboard(long tranId)
        {
            var jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

            try
            {
                int result = await _reportDesignerRepository.DeleteDashboardAsync(tranId);

                _adminRepository.InsertAdminLogs(null, null, null, Convert.ToInt64(FeatureTable.ReportDesinger),
                    Convert.ToInt64(Activity.Delete), jwt.userid, tranId, _ipAddress, "Delete Dashboard", LogActionType.UserLog, jwt.companyid);

                return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Delete);
            }
            catch (Exception ex)
            {
                _adminRepository.InsertAdminLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.ReportDesinger),
                    Convert.ToInt64(Activity.Delete), jwt.userid, tranId, _ipAddress, "Delete Dashboard", LogActionType.Exception, jwt.companyid);

                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }
        [Authorize]
        [HttpDelete("deleteMultiple")]
        public async Task<IActionResult> DeleteMultipleDashboards([FromBody] DeleteMultipleRequest req)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

            try
            {
                int result = await _reportDesignerRepository.DeleteDashboardsAsync(req.Ids); // Assumes this method exists

                if (result >0)
                {
                    foreach (var dashboardId in req.Ids)
                    {
                        _adminRepository.InsertAdminLogs(null, null, null, Convert.ToInt64(FeatureTable.ReportDesinger),
                            Convert.ToInt64(Activity.Delete), jwt.userid, dashboardId, _ipAddress, "User deleted Dashboard", LogActionType.UserLog, jwt.companyid);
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

                _adminRepository.InsertAdminLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.ReportDesinger),
                    Convert.ToInt64(Activity.Delete), jwt.userid, req.Ids.First(), _ipAddress, "Delete Dashboard", LogActionType.Exception, jwt.companyid);

                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

    }
}