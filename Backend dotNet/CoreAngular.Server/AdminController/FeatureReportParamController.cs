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
    public class FeatureReportParamController : AdminBaseController<FeatureReportParamRepository>
    {
        private readonly FeatureReportParamRepository _featureRepository;
        private readonly AdminRepository _adminRepository;
        public FeatureReportParamController(clsGeneralFunction general,
        IHttpContextAccessor httpContextAccessor, FeatureReportParamRepository FeatureReportParamRepository, AdminRepository adminRepository)
        : base(general, httpContextAccessor)
        {
            _featureRepository = FeatureReportParamRepository;
            _adminRepository = adminRepository;
        }

        #region -------------------Feature ParamSetup---------------------------------
        [Authorize]
        [HttpGet("getFeatureReportParam")]
        public async Task<IActionResult> GetFeatureReportParam()
        {
            var jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

            try
            {
                var result = await _featureRepository.GetAllFeatureReportParamsAsync();

                _adminRepository.InsertAdminLogs(null, null, null, Convert.ToInt64(FeatureTable.FeatureReportParam),
                    Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "User View FeatureReportParams", LogActionType.UserLog, jwt.companyid);


                return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Fetch);

            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.FeatureReportParam),
                    Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "Get FeatureReportParams", LogActionType.Exception, jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpGet("getfeatureReportParamById/{id}")]
        public async Task<IActionResult> GetfeatureReportParamById(long id)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

            try
            {
                var result = await _featureRepository.GetFeatureReportParamByIdAsync(id);
                _adminRepository.InsertAdminLogs(result, null, null, Convert.ToInt64(FeatureTable.FeatureReportParam), Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "User view the FeatureReportParam", LogActionType.UserLog, jwt.companyid);

                if (result != null)
                {
                    return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Fetch);
                }
                else
                {
                    return SetApiResponse(AppMessages.NotFound, StatusCodes.Status404NotFound, null, AppMessages.NotFound);
                }
            }
            catch (Exception ex)
            {
                _adminRepository.InsertAdminLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.FeatureReportParam), Convert.ToInt64(Activity.View), jwt.userid, id, _ipAddress, "User Get FeatureReportParam By Id", LogActionType.Exception, jwt.companyid);
                return SetApiResponse("Error", StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpDelete("deletefeatureReportParam")]
        public async Task<IActionResult> deletefeatureReportParam([FromBody] DeleteFeatureReportParamRequest req)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

            try
            {
                string res = objgeneral.CheckDeleteValidation("ReportParamID", req.ReportParamID, TableNameEnum.CFG_tblFeatureReportParam.ToString());
                if (res == "")
                {
                    var FeatureReportParamId = req.ReportParamID;
                    bool result = await _featureRepository.DeleteFeatureReportParamAsync(req.ReportParamID);

                    if (result == true)
                    {
                        _adminRepository.InsertAdminLogs(null, null, null, Convert.ToInt64(FeatureTable.FeatureReportParam),
                        Convert.ToInt64(Activity.Delete), jwt.userid, FeatureReportParamId, _ipAddress, "User Delete FeatureReportParams", LogActionType.UserLog, jwt.companyid);

                        return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Delete);
                    }
                    else
                    {
                        return SetApiResponse(AppMessages.NotFound, StatusCodes.Status404NotFound, null, AppMessages.NotFound);
                    }
                }
                else
                {
                    return SetApiResponse(AppMessages.DeleteInUsed, StatusCodes.Status409Conflict, null, res);
                }

            }
            catch (Exception ex)
            {
                _adminRepository.InsertAdminLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.FeatureReportParam), Convert.ToInt64(Activity.Delete), jwt.userid, req.ReportParamID, _ipAddress, "Delete FeatureReportParam", LogActionType.Exception, jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }
        [Authorize]
        [HttpDelete("deleteMultiple")]
        public async Task<IActionResult> DeleteMultiple([FromBody] DeleteMultipleRequest req)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

            try
            {
                bool result = await _featureRepository.DeleteFeatureReportParam(req.Ids);

                if (result == true)
                {
                    foreach (var FeatureReportParam in req.Ids)
                    {
                        _adminRepository.InsertAdminLogs(null, null, null, Convert.ToInt64(FeatureTable.FeatureReportParam),
                    Convert.ToInt64(Activity.Delete), jwt.userid, FeatureReportParam, _ipAddress, "User Delete FeatureReportParams", LogActionType.UserLog, jwt.companyid);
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

                _adminRepository.InsertAdminLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.FeatureReportParam), Convert.ToInt64(Activity.Delete), jwt.userid, req.Ids.First(), _ipAddress, "Delete FeatureReportParam", LogActionType.Exception, jwt.companyid);

                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpPut("updatefeatureReportParam")]
        public async Task<IActionResult> UpdatefeatureReportParam([FromBody] CFG_tblFeatureReportParam request)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {

                int result = await _featureRepository.UpdateFeatureReportParamAsync(request);
                if (result == -1)
                {
                    _adminRepository.InsertAdminLogs(request, null, null, Convert.ToInt64(FeatureTable.FeatureReportParam),
                        Convert.ToInt64(Activity.Edit), jwt.userid, request.ReportParamID, _ipAddress, "User Update FeatureReportParams", LogActionType.UserLog, jwt.companyid);

                    return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Update);
                }
                else
                {
                    return SetApiResponse(AppMessages.NotFound, StatusCodes.Status404NotFound, null, AppMessages.NotFound);
                }

            }
            catch (Exception ex)
            {
                _adminRepository.InsertAdminLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.FeatureReportParam), Convert.ToInt64(Activity.Edit), jwt.userid, request.ReportParamID, _ipAddress, "User Update the FeatureReportParam", LogActionType.Exception, jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }
        [Authorize]
        [HttpPost("createfeatureReportParam")]
        public async Task<IActionResult> CreatefeatureReportParam([FromBody] CFG_tblFeatureReportParam request)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                if (string.IsNullOrWhiteSpace(request.ReportParamName))
                {
                    return SetApiResponse(AppMessages.Error, StatusCodes.Status400BadRequest, null, "ReportParamName name cannot be empty.");
                }
                long result = await _featureRepository.InsertFeatureReportParamAsync(request);
                if (result == -1)
                {
                    _adminRepository.InsertAdminLogs(request, null, null, Convert.ToInt64(FeatureTable.FeatureReportParam),
                        Convert.ToInt64(Activity.Create), jwt.userid, 0, _ipAddress, "User Create FeatureReportParams", LogActionType.UserLog, jwt.companyid);

                    return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, "FeatureReportParam created.");
                }
                else
                {
                    return SetApiResponse(AppMessages.NotFound, StatusCodes.Status404NotFound, null, AppMessages.NotFound);
                }

            }
            catch (Exception ex)
            {
                _adminRepository.InsertAdminLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.FeatureReportParam), Convert.ToInt64(Activity.Create), jwt.userid, 0, _ipAddress, "User Create a FeatureReportParam", LogActionType.Exception, jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        #endregion
    }

    public class DeleteFeatureReportParamRequest
    {
        public long ReportParamID { get; set; }
    }
}