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
    public class TypeController : BaseController<TypeRepository>
    {
        private readonly TypeRepository typeRepository;

        public TypeController(
            clsGeneralFunction general,
            IHttpContextAccessor httpContextAccessor,
            TypeRepository _typeRepository)
            : base(general, httpContextAccessor)
        {
            typeRepository = new TypeRepository(general);
        }

        #region -------------------Type Setup---------------------------------

        [HttpPost("getItemTypes")]
        public async Task<IActionResult> GetItemTypes([FromBody] ItemTypeFilter filter)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.ItemType), Convert.ToInt64(Activity.View), jwt.roleid))
                {
                    var result = await typeRepository.GetTypes(jwt.companyid, jwt.roleid, filter);
                    if (filter?.isCreateLog != false)
                    {
                        base.objgeneral.InsertSystemLogs(null, null, null, Convert.ToInt64(FeatureTable.ItemType),
                        Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "User View Item Type", LogActionType.UserLog, jwt.companyid);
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
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.ItemType),
                    Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "GetTypes", LogActionType.Exception, jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }


        [Authorize]
        [HttpGet("getItemTypeById/{id}")]
        public async Task<IActionResult> GetItemTypeById(long id)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.ItemType), Convert.ToInt64(Activity.View), jwt.roleid))
                {
                    var result = await typeRepository.GetTypeById(id);
                    return result != null
                        ? SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Fetch)
                        : SetApiResponse(AppMessages.NotFound, StatusCodes.Status404NotFound, null, AppMessages.NotFound);
                }
                else
                {
                    return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status401Unauthorized, null, AppMessages.NoFetchRight);
                }
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.ItemType), Convert.ToInt64(Activity.View), jwt.userid, id, _ipAddress, "GetTypeById", LogActionType.Exception, jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpDelete("deleteItemType")]
        public async Task<IActionResult> DeleteItemType([FromBody] DeleteTypeRequest req)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.ItemType), Convert.ToInt64(Activity.Delete), jwt.roleid))
                {
                    string res = objgeneral.CheckDeleteValidation("TypeID", req.TypeId, TableNameEnum.SC_tblItemType.ToString());
                    if (res == "")
                    {
                        bool result = await typeRepository.DeleteType(req.TypeId);
                        if (result == true)
                        {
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
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.ItemType), Convert.ToInt64(Activity.Delete), jwt.userid, req.TypeId, _ipAddress, "Delete Type", LogActionType.Exception, jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpDelete("deleteMultiple")]
        public async Task<IActionResult> DeleteItemType([FromBody] DeleteMultipleRequest req)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.ItemType), Convert.ToInt64(Activity.Delete), jwt.roleid))
                {
                    foreach (var id in req.Ids)
                    {
                        string res = objgeneral.CheckDeleteValidation("TypeID", id, TableNameEnum.SC_tblItemType.ToString());
                        if (res != "")
                        {
                            return SetApiResponse(AppMessages.DeleteInUsed, StatusCodes.Status409Conflict, null, res);
                        }
                    }

                    int result = await typeRepository.DeleteMultipleType(req.Ids);
                    if (result > 0)
                    {
                        foreach (var id in req.Ids)
                        {
                            base.objgeneral.InsertSystemLogs(null, null, null, Convert.ToInt64(FeatureTable.ItemType),
                            Convert.ToInt64(Activity.Delete), jwt.userid, id, _ipAddress, "User delete Item Type", LogActionType.UserLog, jwt.companyid);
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
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.ItemType), Convert.ToInt64(Activity.Delete), jwt.userid, req.Ids.First(), _ipAddress, "Delete Item Type", LogActionType.Exception, jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpPut("updateItemType")]
        public async Task<IActionResult> UpdateItemType([FromBody] SC_tblItemType request)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                request.CompanyID = jwt.companyid;
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.ItemType), Convert.ToInt64(Activity.Edit), jwt.roleid))
                {
                    int result = await typeRepository.UpdateType(request);
                    return result > 0
                        ? SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Update)
                        : SetApiResponse(AppMessages.NotFound, StatusCodes.Status404NotFound, null, AppMessages.NotFound);
                }
                else
                {
                    return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status401Unauthorized, null, AppMessages.NoUpdateRight);
                }
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.ItemType), Convert.ToInt64(Activity.Edit), jwt.userid, request.TypeID, _ipAddress, "Update Type", LogActionType.Exception, jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpPost("createItemType")]
        public async Task<IActionResult> CreateItemType([FromBody] SC_tblItemType request)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                request.CompanyID = jwt.companyid;
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.ItemType), Convert.ToInt64(Activity.Create), jwt.roleid))
                {
                    if (string.IsNullOrWhiteSpace(request.TypeName))
                    {
                        return SetApiResponse(AppMessages.Error, StatusCodes.Status400BadRequest, null, "Item Type name cannot be empty.");
                    }
                    int result = await typeRepository.CreateType(request);
                    return result > 0
                        ? SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, "Type created.")
                        : SetApiResponse(AppMessages.NotFound, StatusCodes.Status404NotFound, null, AppMessages.NotFound);
                }
                else
                {
                    return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status401Unauthorized, null, AppMessages.NoCreateRight);
                }
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.ItemType), Convert.ToInt64(Activity.Create), jwt.userid, 0, _ipAddress, "Create Type", LogActionType.Exception, jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }
    }
    #endregion

   
}