using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using BL_DLL.SupplyChainRepo;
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
    public class AreaController : BaseController<AreaRepository>
    {
        private readonly AreaRepository repository;

        public AreaController(
            clsGeneralFunction general,
            IHttpContextAccessor httpContextAccessor,
            AreaRepository _repository)
            : base(general, httpContextAccessor)
        {
            repository = _repository;
        }

        #region ------------ Area Setup ------------
        [Authorize]
        [HttpPost("getAreas")]
        public async Task<IActionResult> GetAreas([FromBody] AreaFilter filter)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.Area), Convert.ToInt64(Activity.View), jwt.companyid))
                {
                    var result = await repository.GetAreas(jwt.companyid, filter);

                    if (filter?.isCreateLog != false)
                    {
                        objgeneral.InsertSystemLogs(null, null, null,
                            Convert.ToInt64(FeatureTable.Area),
                            Convert.ToInt64(Activity.View),
                            jwt.userid, 0, _ipAddress,
                            "User View Area", LogActionType.UserLog, jwt.companyid);
                    }

                    return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Fetch);
                }

                return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status403Forbidden, null, "Unauthorized access.");
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs(
                    "", null, ex + ex.StackTrace,
                    Convert.ToInt64(FeatureTable.Area), Convert.ToInt64(Activity.View),
                    jwt.userid, 0, _ipAddress, "GetAreas", "EX", jwt.companyid);

                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }


        [Authorize]
        [HttpGet("getArea/{id}")]
        public async Task<IActionResult> GetAreaById(int id)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.Area), Convert.ToInt64(Activity.View), jwt.roleid))
                {
                    var result = await repository.GetAreaByID(id);
                    return result != null
                        ? SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Fetch)
                        : SetApiResponse(AppMessages.NotFound, StatusCodes.Status404NotFound, null, AppMessages.NotFound);
                }

                return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status401Unauthorized, null, AppMessages.NoCreateRight);
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.Area), Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "GetAreaById", "EX", jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpDelete("deleteArea")]
        public async Task<IActionResult> DeleteArea([FromBody] DeleteAreaRequest req)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.Area), Convert.ToInt64(Activity.Delete), jwt.roleid))
                {
                    string validation = objgeneral.CheckDeleteValidation("AreaID", req.AreaID, TableNameEnum.GEN_tblArea.ToString());
                    if (string.IsNullOrEmpty(validation))
                    {
                        int result = await repository.DeleteArea(req.AreaID);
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
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.Area), Convert.ToInt64(Activity.Delete), jwt.userid, req.AreaID, _ipAddress, "DeleteArea", "EX", jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpPut("updateArea")]
        public async Task<IActionResult> UpdateArea([FromBody] GEN_tblArea request)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                request.CompanyID = jwt.companyid;

                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.Area), Convert.ToInt64(Activity.Edit), jwt.roleid))
                {
                    int result = await repository.UpdateArea(request);
                    return result > 0
                        ? SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Update)
                        : SetApiResponse(AppMessages.NotFound, StatusCodes.Status404NotFound, null, AppMessages.NotFound);
                }

                return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status403Forbidden, null, AppMessages.NoUpdateRight);
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.Area), Convert.ToInt64(Activity.Edit), jwt.userid, request.AreaID, _ipAddress, "UpdateArea", "EX", jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpPost("createArea")]
        public async Task<IActionResult> CreateArea([FromBody] GEN_tblArea request)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                request.CompanyID = jwt.companyid;

                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.Area), Convert.ToInt64(Activity.Create), jwt.roleid))
                {
                    if (string.IsNullOrWhiteSpace(request.AreaName))
                    {
                        return SetApiResponse(AppMessages.Error, StatusCodes.Status400BadRequest, null, "Area name cannot be empty.");
                    }

                    long result = await repository.CreateArea(request);
                    return result > 0
                        ? SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Insert)
                        : SetApiResponse(AppMessages.NotFound, StatusCodes.Status404NotFound, null, AppMessages.NotFound);
                }

                return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status401Unauthorized, null, AppMessages.NoCreateRight);
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.Area), Convert.ToInt64(Activity.Create), jwt.userid, request.AreaID, _ipAddress, "CreateArea", "EX", jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }
        [Authorize]
        [HttpDelete("deleteMultipleAreas")]
        public async Task<IActionResult> DeleteMultipleAreas([FromBody] DeleteMultipleRequest req)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.Area), Convert.ToInt64(Activity.Delete), jwt.roleid))
                {
                    int result = await repository.DeleteMultipleAreas(req.Ids.Select(id => (int)id).ToList());

                    if (result <= 0)
                    {
                        objgeneral.InsertSystemLogs(result, null, null,
                            Convert.ToInt64(FeatureTable.Area),
                            Convert.ToInt64(Activity.Delete),
                            jwt.userid, req.Ids.First(), _ipAddress,
                            "User Delete Area", LogActionType.UserLog, jwt.companyid);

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
                    Convert.ToInt64(FeatureTable.Area),
                    Convert.ToInt64(Activity.Delete),
                    jwt.userid, 0, _ipAddress, "DeleteMultipleAreas", LogActionType.Exception, jwt.companyid);

                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        #endregion
    }
}
