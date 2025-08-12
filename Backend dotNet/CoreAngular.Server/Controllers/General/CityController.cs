using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ERP_BLL.Classes;
using static CoreAngular.Server.Controllers.GeneralController;
using static ERP_BLL.Classes.clsGeneralFunction;
using BL_DLL.General;
using MODELS_DLL.Models;
using BL_DLL.GeneralRepo;

namespace CoreAngular.Server.Controllers
{
    [ApiController]
    [Route("Client/[controller]")]
    [EnableCors("AllowAngularDevOrigin")]
    public class CityController : BaseController<CityRepository>
    {
        private readonly CityRepository repository;

        public CityController(
            clsGeneralFunction general,
            IHttpContextAccessor httpContextAccessor,
            CityRepository _repository)
            : base(general, httpContextAccessor)
        {
            repository = _repository;
        }

        #region ------------ City Setup ------------
        [Authorize]
        [HttpPost("getCities")]
        public async Task<IActionResult> GetCities([FromBody] CityFilter filter)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.City), Convert.ToInt64(Activity.View), jwt.companyid))
                {
                    var result = await repository.GetCities(jwt.companyid, filter);

                    if (filter?.isCreateLog != false)
                    {
                        objgeneral.InsertSystemLogs(null, null, null,
                            Convert.ToInt64(FeatureTable.City),
                            Convert.ToInt64(Activity.View),
                            jwt.userid, 0, _ipAddress,
                            "User View City", LogActionType.UserLog, jwt.companyid);
                    }

                    return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Fetch);
                }

                return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status403Forbidden, null, "Unauthorized access.");
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs(
                    "", null, ex + ex.StackTrace,
                    Convert.ToInt64(FeatureTable.City), Convert.ToInt64(Activity.View),
                    jwt.userid, 0, _ipAddress, "GetCities", "EX", jwt.companyid);

                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }


        [Authorize]
        [HttpGet("getCity/{id}")]
        public async Task<IActionResult> GetCityById(int id)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.City), Convert.ToInt64(Activity.View), jwt.roleid))
                {
                    var result = await repository.GetCityByID(id);
                    return result != null
                        ? SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Fetch)
                        : SetApiResponse(AppMessages.NotFound, StatusCodes.Status404NotFound, null, AppMessages.NotFound);
                }

                return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status401Unauthorized, null, AppMessages.NoCreateRight);
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.City), Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "GetCityById", "EX", jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpDelete("deleteCity")]
        public async Task<IActionResult> DeleteCity([FromBody] DeleteCityRequest req)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.City), Convert.ToInt64(Activity.Delete), jwt.roleid))
                {
                    string validation = objgeneral.CheckDeleteValidation("CityID", req.CityID, TableNameEnum.GEN_tblCity.ToString());
                    if (string.IsNullOrEmpty(validation))
                    {
                        int result = await repository.DeleteCity(req.CityID);
                        return result == -1
                            ? SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Delete)
                            : SetApiResponse(AppMessages.NotFound, StatusCodes.Status404NotFound, null, AppMessages.NotFound);
                    }

                    return SetApiResponse(AppMessages.DeleteInUsed, StatusCodes.Status409Conflict, null, validation);
                }

                return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status401Unauthorized, null, AppMessages.NoDeleteRight);
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.City), Convert.ToInt64(Activity.Delete), jwt.userid, req.CityID, _ipAddress, "DeleteCity", "EX", jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpPut("updateCity")]
        public async Task<IActionResult> UpdateCity([FromBody] GEN_tblCity request)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                request.CompanyID = jwt.companyid;

                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.City), Convert.ToInt64(Activity.Edit), jwt.roleid))
                {
                    int result = await repository.UpdateCity(request);
                    return result > 0
                        ? SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Update)
                        : SetApiResponse(AppMessages.NotFound, StatusCodes.Status404NotFound, null, AppMessages.NotFound);
                }

                return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status403Forbidden, null, AppMessages.NoUpdateRight);
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.City), Convert.ToInt64(Activity.Edit), jwt.userid, request.CityID, _ipAddress, "UpdateCity", "EX", jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpPost("createCity")]
        public async Task<IActionResult> CreateCity([FromBody] GEN_tblCity request)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                request.CompanyID = jwt.companyid;

                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.City), Convert.ToInt64(Activity.Create), jwt.roleid))
                {
                    if (string.IsNullOrWhiteSpace(request.CityName))
                    {
                        return SetApiResponse(AppMessages.Error, StatusCodes.Status400BadRequest, null, "City name cannot be empty.");
                    }

                    long result = await repository.CreateCity(request);
                    return result > 0
                        ? SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Insert)
                        : SetApiResponse(AppMessages.NotFound, StatusCodes.Status404NotFound, null, AppMessages.NotFound);
                }

                return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status401Unauthorized, null, AppMessages.NoCreateRight);
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.City), Convert.ToInt64(Activity.Create), jwt.userid, request.CityID, _ipAddress, "CreateCity", "EX", jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }
        [Authorize]
        [HttpDelete("deleteMultipleCities")]
        public async Task<IActionResult> DeleteMultipleCities([FromBody] DeleteMultipleRequest req)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.City), Convert.ToInt64(Activity.Delete), jwt.roleid))
                {
                    int result = await repository.DeleteMultipleCities(req.Ids.Select(id => (int)id).ToList());

                    if (result <= 0)
                    {
                        objgeneral.InsertSystemLogs(result, null, null,
                            Convert.ToInt64(FeatureTable.City),
                            Convert.ToInt64(Activity.Delete),
                            jwt.userid, req.Ids.First(), _ipAddress,
                            "User Delete City", LogActionType.UserLog, jwt.companyid);

                        return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Delete);
                    }
                    else
                    {
                        return SetApiResponse(AppMessages.NotFound, StatusCodes.Status404NotFound, null, AppMessages.NotFound);
                    }
                }
                else
                {
                    return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status401Unauthorized, null, AppMessages.NoDeleteRight);
                }
            }
            catch (Exception ex)
            {
                if (ex.Message == "Delete conflict")
                {
                    return SetApiResponse(AppMessages.DeleteInUsed, StatusCodes.Status409Conflict, null, ex.Message);
                }

                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace,
                    Convert.ToInt64(FeatureTable.City),
                    Convert.ToInt64(Activity.Delete),
                    jwt.userid, 0, _ipAddress, "DeleteMultipleCities", LogActionType.Exception, jwt.companyid);

                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        #endregion

    }
}
