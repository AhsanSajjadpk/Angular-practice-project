using BL_DLL.AdminRepo.Features;
using BL_DLL.AdminRepository;
using BL_DLL.General;
using CoreAngular.Server.Controllers;
using ERP_BLL.Classes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MODELS_DLL.Models;
using static CoreAngular.Server.Controllers.GeneralController;
using static ERP_BLL.Classes.clsGeneralFunction;

namespace CoreAngular.Server.AdminController
{
    [ApiController]
    [Route("Admin/[controller]")]
    [EnableCors("AllowAngularDevOrigin")]
    public class FeatureParamMappingController : AdminBaseController<FeatureParamMappingRepository>
    {
        private readonly FeatureParamMappingRepository _mappingRepository;
        private readonly AdminRepository _adminRepository;

        public FeatureParamMappingController(
            clsGeneralFunction general,
            IHttpContextAccessor httpContextAccessor,
            FeatureParamMappingRepository mappingRepository,
            AdminRepository adminRepository)
            : base(general, httpContextAccessor)
        {
            _mappingRepository = mappingRepository;
            _adminRepository = adminRepository;
        }

        #region ------------------- Feature Param Mapping --------------------------

        [Authorize]
        [HttpGet("getFeatureParamMappings")]
        public async Task<IActionResult> GetFeatureParamMappings()
        {
            var jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                var result = await _mappingRepository.GetAllFeatureParamMappingsAsync();

                _adminRepository.InsertAdminLogs(null, null, null, Convert.ToInt64(FeatureTable.FeatureParamMapping),
                    Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "User viewed FeatureParamMappings", LogActionType.UserLog, jwt.companyid);

                return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Fetch);
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.FeatureParamMapping),
                    Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "Get FeatureParamMappings", LogActionType.Exception, jwt.companyid);

                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpGet("getFeatureParamMappingById/{pmid}")]
        public async Task<IActionResult> GetFeatureParamMappingById(long pmid)
        {
            var jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                var result = await _mappingRepository.GetFeatureParamMappingByIdAsync(pmid);

                _adminRepository.InsertAdminLogs(result, null, null, Convert.ToInt64(FeatureTable.FeatureParamMapping),
                    Convert.ToInt64(Activity.View), jwt.userid, pmid, _ipAddress, "User viewed FeatureParamMapping by ID", LogActionType.UserLog, jwt.companyid);

                if (result != null)
                    return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Fetch);
                else
                    return SetApiResponse(AppMessages.NotFound, StatusCodes.Status404NotFound, null, AppMessages.NotFound);
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.FeatureParamMapping),
                    Convert.ToInt64(Activity.View), jwt.userid, pmid, _ipAddress, "Get FeatureParamMapping By ID", LogActionType.Exception, jwt.companyid);

                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpPost("createFeatureParamMapping")]
        public async Task<IActionResult> CreateFeatureParamMapping([FromBody] CFG_tblFeatureParamMapping request)
        {
            var jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

            try
            {
                long result = await _mappingRepository.InsertFeatureParamMappingAsync(request);

                if (result == -1)
                {
                    _adminRepository.InsertAdminLogs(request, null, null, Convert.ToInt64(FeatureTable.FeatureParamMapping),
                        Convert.ToInt64(Activity.Create), jwt.userid, 0, _ipAddress, "User created FeatureParamMapping", LogActionType.UserLog, jwt.companyid);

                    return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, "FeatureParamMapping created.");
                }
                else
                {
                    return SetApiResponse(AppMessages.Error, StatusCodes.Status400BadRequest, null, AppMessages.NotFound);
                }
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.FeatureParamMapping),
                    Convert.ToInt64(Activity.Create), jwt.userid, 0, _ipAddress, "Create FeatureParamMapping", LogActionType.Exception, jwt.companyid);

                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpPut("updateFeatureParamMapping")]
        public async Task<IActionResult> UpdateFeatureParamMapping([FromBody] CFG_tblFeatureParamMapping request)
        {
            var jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                int result = await _mappingRepository.UpdateFeatureParamMappingAsync(request);

                if (result == -1)
                {
                    _adminRepository.InsertAdminLogs(request, null, null, Convert.ToInt64(FeatureTable.FeatureParamMapping),
                        Convert.ToInt64(Activity.Edit), jwt.userid, request.PMID, _ipAddress, "User updated FeatureParamMapping", LogActionType.UserLog, jwt.companyid);

                    return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Update);
                }
                else
                {
                    return SetApiResponse(AppMessages.NotFound, StatusCodes.Status404NotFound, null, AppMessages.NotFound);
                }
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.FeatureParamMapping),
                    Convert.ToInt64(Activity.Edit), jwt.userid, request.PMID, _ipAddress, "Update FeatureParamMapping", LogActionType.Exception, jwt.companyid);

                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpDelete("deleteFeatureParamMapping/{pmid}")]
        public async Task<IActionResult> DeleteFeatureParamMapping(long pmid)
        {
            var jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                bool result = await _mappingRepository.DeleteFeatureParamMappingAsync(pmid);

                if (result)
                {
                    _adminRepository.InsertAdminLogs(null, null, null, Convert.ToInt64(FeatureTable.FeatureParamMapping),
                        Convert.ToInt64(Activity.Delete), jwt.userid, pmid, _ipAddress, "User deleted FeatureParamMapping", LogActionType.UserLog, jwt.companyid);

                    return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Delete);
                }
                else
                {
                    return SetApiResponse(AppMessages.NotFound, StatusCodes.Status404NotFound, null, AppMessages.NotFound);
                }
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.FeatureParamMapping),
                    Convert.ToInt64(Activity.Delete), jwt.userid, pmid, _ipAddress, "Delete FeatureParamMapping", LogActionType.Exception, jwt.companyid);

                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpDelete("deleteMultiple")]
        public async Task<IActionResult> DeleteMultiple([FromBody] DeleteMultipleRequest req)
        {
            var jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                bool result = await _mappingRepository.DeleteFeatureParamMapping(req.Ids);

                if (result)
                {
                    foreach (var id in req.Ids)
                    {
                        _adminRepository.InsertAdminLogs(null, null, null, Convert.ToInt64(FeatureTable.FeatureParamMapping),
                            Convert.ToInt64(Activity.Delete), jwt.userid, id, _ipAddress, "User deleted FeatureParamMapping", LogActionType.UserLog, jwt.companyid);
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
                foreach (var id in req.Ids)
                {
                    objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.FeatureParamMapping),
                    Convert.ToInt64(Activity.Delete), jwt.userid, id, _ipAddress, "Delete FeatureParamMapping", LogActionType.Exception, jwt.companyid);
                }
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        #endregion
    }
}

