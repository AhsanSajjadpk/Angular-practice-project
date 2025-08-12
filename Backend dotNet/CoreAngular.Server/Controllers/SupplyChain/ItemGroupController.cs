using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using BL_DLL.GeneralRepo;
using ERP_BLL.Classes;
using static ERP_BLL.Classes.clsGeneralFunction;
using MODELS_DLL.Models;
using BL_DLL.General;

namespace CoreAngular.Server.Controllers
{
    [ApiController]
    [Route("Client/[controller]")]
    [EnableCors("AllowAngularDevOrigin")]
    public class ItemGroupController : BaseController<ItemGroupRepository>
    {
        private readonly ItemGroupRepository repository;

        public ItemGroupController(
            clsGeneralFunction general,
            IHttpContextAccessor httpContextAccessor,
            ItemGroupRepository _repository)
            : base(general, httpContextAccessor)
        {
            repository = _repository;
        }

        #region ----------- Item Group Setup ------------

        [Authorize]
        [HttpPost("getItemGroups")]
        public async Task<IActionResult> GetItemGroups([FromBody] SC_tblItemGroupFilter filter)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.ItemGroup), Convert.ToInt64(Activity.View), jwt.roleid))
                {
                    filter.CompanyID = jwt.companyid;
                    var result = await repository.GetItemGroups(filter);

                    if (filter?.isCreateLog != false)
                    {
                        objgeneral.InsertSystemLogs(null, null, null,
                            Convert.ToInt64(FeatureTable.ItemGroup),
                            Convert.ToInt64(Activity.View),
                            jwt.userid, 0, _ipAddress,
                            "User View Item Group", LogActionType.UserLog, jwt.companyid);
                    }

                    return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Fetch);
                }

                return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status403Forbidden, null, "Unauthorized access.");
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace,
                    Convert.ToInt64(FeatureTable.ItemGroup), Convert.ToInt64(Activity.View),
                    jwt.userid, 0, _ipAddress, "GetItemGroups", "EX", jwt.companyid);

                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpGet("getItemGroup/{id}")]
        public async Task<IActionResult> GetItemGroupById(long id)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.ItemGroup), Convert.ToInt64(Activity.View), jwt.roleid))
                {
                    var result = await repository.GetItemGroupById(id);
                    return result != null
                        ? SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Fetch)
                        : SetApiResponse(AppMessages.NotFound, StatusCodes.Status404NotFound, null, AppMessages.NotFound);
                }

                return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status401Unauthorized, null, AppMessages.NoViewRight);
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.ItemGroup), Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "GetItemGroupById", "EX", jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpPost("createItemGroup")]
        public async Task<IActionResult> CreateItemGroup([FromBody] SC_tblItemGroup request)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.ItemGroup), Convert.ToInt64(Activity.Create), jwt.roleid))
                {
                    if (string.IsNullOrWhiteSpace(request.GroupName))
                        return SetApiResponse(AppMessages.Error, StatusCodes.Status400BadRequest, null, "Group name cannot be empty.");

                    request.CompanyID = jwt.companyid;

                    long result = await repository.CreateItemGroup(request);
                    return result > 0
                        ? SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Insert)
                        : SetApiResponse(AppMessages.NotFound, StatusCodes.Status404NotFound, null, AppMessages.NotFound);
                }

                return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status401Unauthorized, null, AppMessages.NoCreateRight);
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.ItemGroup), Convert.ToInt64(Activity.Create), jwt.userid, request.GroupID, _ipAddress, "CreateItemGroup", "EX", jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpPut("updateItemGroup")]
        public async Task<IActionResult> UpdateItemGroup([FromBody] SC_tblItemGroup request)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.ItemGroup), Convert.ToInt64(Activity.Edit), jwt.roleid))
                {
                    request.CompanyID = jwt.companyid;
                    int result = await repository.UpdateItemGroup(request);
                    return result > 0
                        ? SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Update)
                        : SetApiResponse(AppMessages.NotFound, StatusCodes.Status404NotFound, null, AppMessages.NotFound);
                }

                return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status403Forbidden, null, AppMessages.NoUpdateRight);
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.ItemGroup), Convert.ToInt64(Activity.Edit), jwt.userid, request.GroupID, _ipAddress, "UpdateItemGroup", "EX", jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpDelete("deleteItemGroup")]
        public async Task<IActionResult> DeleteItemGroup([FromBody] DeleteItemGroupRequest req)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.ItemGroup), Convert.ToInt64(Activity.Delete), jwt.roleid))
                {
                    string validation = objgeneral.CheckDeleteValidation("GroupID", req.GroupID, TableNameEnum.SC_tblItemGroup.ToString());
                    if (string.IsNullOrEmpty(validation))
                    {
                        int result = await repository.DeleteItemGroup(req.GroupID);
                        return result > 0
                            ? SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Delete)
                            : SetApiResponse(AppMessages.NotFound, StatusCodes.Status404NotFound, null, AppMessages.NotFound);
                    }

                    return SetApiResponse(AppMessages.DeleteInUsed, StatusCodes.Status409Conflict, null, validation);
                }

                return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status401Unauthorized, null, AppMessages.NoDeleteRight);
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.ItemGroup), Convert.ToInt64(Activity.Delete), jwt.userid, req.GroupID, _ipAddress, "DeleteItemGroup", "EX", jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpDelete("deleteMultipleItemGroups")]
        public async Task<IActionResult> DeleteMultipleItemGroups([FromBody] DeleteMultipleRequest req)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.ItemGroup), Convert.ToInt64(Activity.Delete), jwt.roleid))
                {
                    int result = await repository.DeleteMultipleItemGroups(req.Ids);
                    if (result > 0)
                    {
                        objgeneral.InsertSystemLogs(result, null, null,
                            Convert.ToInt64(FeatureTable.ItemGroup), Convert.ToInt64(Activity.Delete),
                            jwt.userid, req.Ids.First(), _ipAddress, "User Delete Item Group", LogActionType.UserLog, jwt.companyid);

                        return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Delete);
                    }
                    else
                    {
                        return SetApiResponse(AppMessages.NotFound, StatusCodes.Status404NotFound, null, AppMessages.NotFound);
                    }
                }

                return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status401Unauthorized, null, AppMessages.NoDeleteRight);
            }
            catch (Exception ex)
            {
                if (ex.Message == "Delete conflict")
                {
                    return SetApiResponse(AppMessages.DeleteInUsed, StatusCodes.Status409Conflict, null, ex.Message);
                }

                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace,
                    Convert.ToInt64(FeatureTable.ItemGroup), Convert.ToInt64(Activity.Delete),
                    jwt.userid, 0, _ipAddress, "DeleteMultipleItemGroups", LogActionType.Exception, jwt.companyid);

                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        #endregion
    }
}
