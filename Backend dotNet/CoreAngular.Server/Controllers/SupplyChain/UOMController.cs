using System.Threading.Tasks;
using BL_DLL.Controller.SupplyChain;
using BL_DLL.General;
using ERP_BLL.Classes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using MODELS_DLL.Models;
using static CoreAngular.Server.Controllers.GeneralController;
using static ERP_BLL.Classes.clsGeneralFunction;

namespace CoreAngular.Server.Controllers.SupplyChain
{
    [ApiController]
    [Route("Client/[controller]")]
    [EnableCors("AllowAngularDevOrigin")]
    public class UOMController : BaseController<UOMRepository>
    {
        private readonly UOMRepository uomRepository;

        public UOMController(
                    clsGeneralFunction general,
                    IHttpContextAccessor httpContextAccessor,
                    UOMRepository _uomRepository)
                    : base(general, httpContextAccessor)
        {
            uomRepository = _uomRepository;
        }

        #region -------------------UOM Setup---------------------------------
        [Authorize]
        [HttpPost("getUOM")]
        public async Task<IActionResult> GetUOM([FromBody] UOMFilter filter)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.UOM), Convert.ToInt64(Activity.View), jwt.roleid))
                {
                    var result = await uomRepository.GetUOM(filter, jwt.companyid);
                    if (filter?.isCreateLog != false)
                    {
                        base.objgeneral.InsertSystemLogs(null, null, null, Convert.ToInt64(FeatureTable.UOM),
                            Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "User View Unit Of Measure", LogActionType.UserLog, jwt.companyid);
                    }
                    return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Fetch);
                }
                else
                {
                    return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status401Unauthorized, null, AppMessages.NoFetchRight);
                }
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.UOM), Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "GetUOMs", LogActionType.Exception, jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }


        [Authorize]
        [HttpGet("getUOMById/{id}")]
        public async Task<IActionResult> GetUOMById(long id)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.UOM), Convert.ToInt64(Activity.View), jwt.roleid))
                {
                    var result = await uomRepository.GetUOMById(id);
                    if (result != null)
                    {
                        return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Fetch);
                    }
                    else
                    {
                        return SetApiResponse(AppMessages.NotFound, StatusCodes.Status404NotFound, null, AppMessages.NotFound);
                    }

                }
                else
                {
                    return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status401Unauthorized, null, AppMessages.NoFetchRight);
                }
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.UOM), Convert.ToInt64(Activity.View), jwt.userid, id, _ipAddress, "GetUOMById", LogActionType.Exception, jwt.companyid);
                return SetApiResponse("Error", StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpDelete("deleteUOM")]
        public async Task<IActionResult> DeleteUOM([FromBody] DeleteUOMRequest req)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.UOM), Convert.ToInt64(Activity.Delete), jwt.roleid))
                {
                    string res = objgeneral.CheckDeleteValidation("UOMID", req.uomId, TableNameEnum.SC_tblUOM.ToString());
                    if (res == "")
                    {
                        bool result = await uomRepository.DeleteUOM(req.uomId);
                        if (result == true)
                        {
                            base.objgeneral.InsertSystemLogs(req, null, null, Convert.ToInt64(FeatureTable.UOM), (long)Activity.Delete, jwt.userid, req.uomId, _ipAddress, "UOM deleted", LogActionType.UserLog, jwt.companyid);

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
                else
                {
                    return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status401Unauthorized, null, AppMessages.NoDeleteRight);
                }
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.UOM), Convert.ToInt64(Activity.Delete), jwt.userid, req.uomId, _ipAddress, "Delete UOM", LogActionType.Exception, jwt.companyid);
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
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.UOM), Convert.ToInt64(Activity.Delete), jwt.roleid))
                {
                    foreach (var id in req.Ids)
                    {
                        string res = objgeneral.CheckDeleteValidation("UOMID", id, TableNameEnum.SC_tblUOM.ToString());
                        if (res != "")
                        {
                            return SetApiResponse(AppMessages.DeleteInUsed, StatusCodes.Status409Conflict, null, res);
                        }
                    }

                    int result = await uomRepository.DeleteMultipleUOM(req.Ids);
                    if (result > 0)
                    {
                        foreach (var id in req.Ids)
                        {
                            base.objgeneral.InsertSystemLogs(req, null, null, Convert.ToInt64(FeatureTable.UOM), (long)Activity.Delete, jwt.userid, id, _ipAddress, "UOM deleted", LogActionType.UserLog, jwt.companyid);
                        }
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
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.UOM), Convert.ToInt64(Activity.Delete), jwt.userid, req.Ids.First(), _ipAddress, "Delete UOM", LogActionType.Exception, jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpPut("updateUOM")]
        public async Task<IActionResult> UpdateUOM([FromBody] SC_tblUOM request)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                request.CompanyID = jwt.companyid;
                request.ModifiedUserID = jwt.userid;

                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.UOM), Convert.ToInt64(Activity.Edit), jwt.roleid))
                {
                    int result = await uomRepository.updateUOM(request);
                    if (result > 0)
                    {
                        base.objgeneral.InsertSystemLogs(request, null, null, Convert.ToInt64(FeatureTable.UOM), (long)Activity.Edit, jwt.userid, request.UOMID, _ipAddress, "User created UOM", LogActionType.UserLog, jwt.companyid);

                        return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Update);

                    }
                    else
                    {
                        return SetApiResponse(AppMessages.NotFound, StatusCodes.Status404NotFound, null, AppMessages.NotFound);
                    }

                }
                else
                {
                    return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status401Unauthorized, null, AppMessages.NoUpdateRight);
                }
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.UOM), Convert.ToInt64(Activity.Edit), jwt.userid, request.UOMID, _ipAddress, "Update UOM", LogActionType.Exception, jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }
        [Authorize]
        [HttpPost("createUOM")]
        public async Task<IActionResult> CreateUOM([FromBody] SC_tblUOM request)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                request.CompanyID = jwt.companyid;
                request.CreatedUserID = jwt.userid;

                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.UOM), Convert.ToInt64(Activity.Create), jwt.roleid))
                {
                    if (string.IsNullOrWhiteSpace(request.UOMName))
                    {
                        base.objgeneral.InsertSystemLogs(request, null, null, Convert.ToInt64(FeatureTable.UOM), (long)Activity.Create, jwt.userid, request.UOMID, _ipAddress, "created UOM", LogActionType.UserLog, jwt.companyid);

                        return SetApiResponse(AppMessages.Error, StatusCodes.Status400BadRequest, null, "UOM name cannot be empty.");
                    }
                    int result = await uomRepository.createUOM(request);
                    if (result > 0)
                    {
                        return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, "UOM created.");
                    }
                    else
                    {
                        return SetApiResponse(AppMessages.NotFound, StatusCodes.Status404NotFound, null, AppMessages.NotFound);
                    }

                }
                else
                {
                    return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status401Unauthorized, null, AppMessages.NoCreateRight);
                }
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.UOM), Convert.ToInt64(Activity.Create), jwt.userid, 0, _ipAddress, "Create UOM", LogActionType.Exception, jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }
        public class DeleteUOMRequest
        {
            public long uomId { get; set; }
        }
        #endregion
    }
}
