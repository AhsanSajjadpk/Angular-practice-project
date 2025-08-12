using BL_DLL.AdminRepo.Features;
using BL_DLL.AdminRepository;
using BL_DLL.Controller;
using BL_DLL.General;
using CoreAngular.Server.Controllers;
using ERP_BLL.Classes;
using Microsoft.AspNetCore.Authentication;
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
    public class FeatureParamController : AdminBaseController<FeatureParamRepository>
    {
        private readonly FeatureParamRepository _featureRepository;
        private readonly AdminRepository _adminRepository;
        public FeatureParamController(clsGeneralFunction general,
        IHttpContextAccessor httpContextAccessor, FeatureParamRepository featureParamRepository, AdminRepository adminRepository)
        : base(general, httpContextAccessor)
        {
            _featureRepository = featureParamRepository;
            _adminRepository = adminRepository;
        }

        #region -------------------Feature ParamSetup---------------------------------
        [Authorize]
        [HttpGet("getFeatureParam")]
        public async Task<IActionResult> GetFeatureParam()
        {
            var jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

            try
            {
                var result = await _featureRepository.GetAllFeatureParam();


                _adminRepository.InsertAdminLogs(null, null, null, Convert.ToInt64(FeatureTable.FeatureParam),
                    Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "User View FeatureParams", LogActionType.UserLog, jwt.companyid);


                return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Fetch);

            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.FeatureParam),
                    Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "Get FeatureParams", LogActionType.Exception, jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpGet("getfeatureParamById/{id}")]
        public async Task<IActionResult> GetfeatureParamById(long id)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

            try
            {
                var result = await _featureRepository.GetFeatureParamByID(id);
                _adminRepository.InsertAdminLogs(result, null, null, Convert.ToInt64(FeatureTable.FeatureParam), Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "User view the FeatureParam", LogActionType.UserLog, jwt.companyid);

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
                _adminRepository.InsertAdminLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.FeatureParam), Convert.ToInt64(Activity.View), jwt.userid, id, _ipAddress, "User Get FeatureParam By Id", LogActionType.Exception, jwt.companyid);
                return SetApiResponse("Error", StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpDelete("deletefeatureParam")]
        public async Task<IActionResult> deletefeatureParam([FromBody] DeleteFeatureParamRequest req)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

            try
            {
                string res = objgeneral.CheckDeleteValidation("ParameterID", req.ParameterID, TableNameEnum.CFG_tblFeatureParam.ToString());
                if (res == "")
                {
                    var FeatureParamId = req.ParameterID;
                    int result = await _featureRepository.DeleteFeatureParamAsync(req.ParameterID);

                    if (result == -1)
                    {
                        _adminRepository.InsertAdminLogs(null, null, null, Convert.ToInt64(FeatureTable.FeatureParam),
                        Convert.ToInt64(Activity.Delete), jwt.userid, FeatureParamId, _ipAddress, "User Delete FeatureParams", LogActionType.UserLog, jwt.companyid);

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
                _adminRepository.InsertAdminLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.FeatureParam), Convert.ToInt64(Activity.Delete), jwt.userid, req.ParameterID, _ipAddress, "Delete FeatureParam", LogActionType.Exception, jwt.companyid);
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
                int result = await _featureRepository.DeleteFeatureParam(req.Ids);
                if (result == -1)
                {
                    foreach (var FeatureParam in req.Ids)
                    {
                        _adminRepository.InsertAdminLogs(null, null, null, Convert.ToInt64(FeatureTable.FeatureParam),
                    Convert.ToInt64(Activity.Delete), jwt.userid, FeatureParam, _ipAddress, "User Delete FeatureParams", LogActionType.UserLog, jwt.companyid);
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

                _adminRepository.InsertAdminLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.FeatureParam), Convert.ToInt64(Activity.Delete), jwt.userid, req.Ids.First(), _ipAddress, "Delete FeatureParam", LogActionType.Exception, jwt.companyid);

                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpPut("updatefeatureParam")]
        public async Task<IActionResult> UpdatefeatureParam([FromBody] CFG_tblFeatureParam request)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {

                int result = await _featureRepository.UpdateFeatureParamAsync(request);
                if (result == -1)
                {
                    _adminRepository.InsertAdminLogs(request, null, null, Convert.ToInt64(FeatureTable.FeatureParam),
                        Convert.ToInt64(Activity.Edit), jwt.userid, request.ParameterID, _ipAddress, "User Update FeatureParams", LogActionType.UserLog, jwt.companyid);

                    return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Update);
                }
                else
                {
                    return SetApiResponse(AppMessages.NotFound, StatusCodes.Status404NotFound, null, AppMessages.NotFound);
                }

            }
            catch (Exception ex)
            {
                _adminRepository.InsertAdminLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.FeatureParam), Convert.ToInt64(Activity.Edit), jwt.userid, request.ParameterID, _ipAddress, "User Update the FeatureParam", LogActionType.Exception, jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }
        [Authorize]
        [HttpPost("createfeatureParam")]
        public async Task<IActionResult> CreatefeatureParam([FromBody] CFG_tblFeatureParam request)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                if (string.IsNullOrWhiteSpace(request.ParameterTitle))
                {
                    return SetApiResponse(AppMessages.Error, StatusCodes.Status400BadRequest, null, "FeatureParam name cannot be empty.");
                }
                long result = await _featureRepository.InsertFeatureParamAsync(request);
                if (result == -1)
                {
                    _adminRepository.InsertAdminLogs(request, null, null, Convert.ToInt64(FeatureTable.FeatureParam),
                        Convert.ToInt64(Activity.Create), jwt.userid, 0, _ipAddress, "User Create FeatureParams", LogActionType.UserLog, jwt.companyid);

                    return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, "FeatureParam created.");
                }
                else
                {
                    return SetApiResponse(AppMessages.NotFound, StatusCodes.Status404NotFound, null, AppMessages.NotFound);
                }

            }
            catch (Exception ex)
            {
                _adminRepository.InsertAdminLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.FeatureParam), Convert.ToInt64(Activity.Create), jwt.userid, 0, _ipAddress, "User Create a FeatureParam", LogActionType.Exception, jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        #endregion
    }

    public class DeleteFeatureParamRequest
    {
        public long ParameterID { get; set; }
    }
}
