using Azure;
using BL_DLL.Controller.GeneralLedger;
using BL_DLL.Controller.SupplyChain;
using BL_DLL.General;
using BL_DLL.GeneralRepo;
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
    public class ItemController : BaseController<ItemRepository>
    {
        private readonly ItemRepository itemRepository;

        public ItemController(
            clsGeneralFunction general,
            IHttpContextAccessor httpContextAccessor,
            ItemRepository _itemRepository)
            : base(general, httpContextAccessor)
        {

            itemRepository = _itemRepository;
        }

        #region -------------------Item Setup---------------------------------

        [Authorize]
        [HttpPost("getItems")]
        public IActionResult GetItems([FromBody] ItemFilter filter)
        {
            var jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                if (objgeneral.CheckFeatureHasActivity((long)FeatureTable.Item, (long)Activity.View, jwt.roleid))
                {
                    var result = itemRepository.GetItems(filter, jwt.companyid);
                    if (filter?.isCreateLog != false)
                    {
                        base.objgeneral.InsertSystemLogs(null, null, null, Convert.ToInt64(FeatureTable.Item),
                        Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "User View Item", LogActionType.UserLog, jwt.companyid);
                    }
                    return SetApiResponse(AppMessages.Success, 200, result, AppMessages.Fetch);
                }

                return SetApiResponse(AppMessages.NotAccess, 200, null, AppMessages.NoFetchRight);
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs(
                    "", null, ex + ex.StackTrace,
                    (long)FeatureTable.Item, (long)Activity.View,
                    jwt.userid, 0, _ipAddress, "User Get Items", LogActionType.Exception, jwt.companyid);

                return SetApiResponse(AppMessages.Error, 500, null, ex.Message);
            }
        }


        [Authorize]
        [HttpGet("getItemById/{id}")]
        public IActionResult GetItemById(long id)
        {
            var jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                if (objgeneral.CheckFeatureHasActivity((long)FeatureTable.Item, (long)Activity.View, jwt.roleid))
                {
                    var result = itemRepository.GetItemById(id);

                    base.objgeneral.InsertSystemLogs(result, null, null, Convert.ToInt64(FeatureTable.Item),
                            Convert.ToInt64(Activity.View), jwt.userid, id, _ipAddress, "User Get Item", LogActionType.UserLog, jwt.companyid);


                    if (result != null)
                        return SetApiResponse(AppMessages.Success, 200, result, AppMessages.Fetch);

                    return SetApiResponse(AppMessages.NotFound, 404, null, AppMessages.NotFound);
                }
                return SetApiResponse(AppMessages.NotAccess, 200, null, AppMessages.NoFetchRight);
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs(
                    "", null, ex + ex.StackTrace,
                    (long)FeatureTable.Item, (long)Activity.View,
                    jwt.userid, id, _ipAddress, "Get Item By Id", LogActionType.Exception, jwt.companyid);
                return SetApiResponse(AppMessages.Error, 500, null, ex.Message);
            }
        }

        [Authorize]
        [HttpDelete("deleteItem")]
        public IActionResult DeleteItem([FromBody] DeleteItemRequest req)
        {
            var jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.Item), Convert.ToInt64(Activity.Delete), jwt.roleid))
                {
                    string res = objgeneral.CheckDeleteValidation("ItemID", req.TranId, TableNameEnum.SC_tblItem.ToString());
                    if (res == "")
                    {
                        bool result = itemRepository.DeleteItem(req.TranId, _ipAddress);
                        if (result == true)
                        {
                            base.objgeneral.InsertSystemLogs(result, null, null, Convert.ToInt64(FeatureTable.Item),
                            Convert.ToInt64(Activity.Delete), jwt.userid, req.TranId, _ipAddress, "User Delete Item", LogActionType.UserLog, jwt.companyid);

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
                objgeneral.InsertSystemLogs(
                    "", null, ex + ex.StackTrace,
                    (long)FeatureTable.Item, (long)Activity.Delete,
                    jwt.userid, req.TranId, _ipAddress, "DeleteItem", LogActionType.Exception, jwt.companyid);
                return SetApiResponse(AppMessages.Error, 500, null, ex.Message);
            }
        }
        [Authorize]
        [HttpDelete("deleteMultiple")]
        public async Task<IActionResult> DeleteMultiple([FromBody] DeleteMultipleRequest req)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.Item), Convert.ToInt64(Activity.Delete), jwt.roleid))
                {
                    int result = await itemRepository.DeleteMultipleItem(req.Ids);
                    if (result > 0)
                    {
                        foreach (var id in req.Ids)
                        {
                            objgeneral.InsertSystemLogs(null, null, null, Convert.ToInt64(FeatureTable.Item),
                        Convert.ToInt64(Activity.Delete), jwt.userid, id, _ipAddress, "User Delete Items", LogActionType.UserLog, jwt.companyid);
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
                if (ex.Message == "Delete conflict")
                {
                    return SetApiResponse(AppMessages.DeleteInUsed, StatusCodes.Status409Conflict, null, ex.Message);
                }

                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.Item), Convert.ToInt64(Activity.Delete), jwt.userid, req.Ids.First(), _ipAddress, "Delete Bank", LogActionType.Exception, jwt.companyid);

                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpPut("updateItem")]
        public IActionResult UpdateItem([FromBody] SC_tblItem request)
        {
            var jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                request.CompanyID = jwt.companyid;
                request.ModifiedUserID = jwt.userid;

                if (objgeneral.CheckFeatureHasActivity((long)FeatureTable.Item, (long)Activity.Edit, jwt.roleid))
                {
                    int result = itemRepository.UpdateItem(request, _ipAddress);

                    base.objgeneral.InsertSystemLogs(result, null, null, Convert.ToInt64(FeatureTable.Item),
                            Convert.ToInt64(Activity.Edit), jwt.userid, request.ItemID, _ipAddress, "User Update Item", LogActionType.UserLog, jwt.companyid);


                    return result > 0
                        ? SetApiResponse(AppMessages.Success, 200, result, AppMessages.Update)
                        : SetApiResponse(AppMessages.NotFound, 404, null, AppMessages.NotFound);
                }
                return SetApiResponse(AppMessages.NotAccess, 200, null, AppMessages.NoUpdateRight);
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs(
                    "", null, ex + ex.StackTrace,
                    (long)FeatureTable.Item, (long)Activity.Edit,
                    jwt.userid, request.ItemID, _ipAddress, "UpdateItem", LogActionType.Exception, jwt.companyid);
                return SetApiResponse(AppMessages.Error, 500, null, ex.Message);
            }
        }

        [Authorize]
        [HttpPost("createItem")]
        public IActionResult CreateItem([FromBody] SC_tblItem request)
        {
            var jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                request.CompanyID = jwt.companyid;
                request.CreatedUserID = jwt.userid;

                if (objgeneral.CheckFeatureHasActivity((long)FeatureTable.Item, (long)Activity.Create, jwt.roleid))
                {
                    int result = itemRepository.CreateItem(request, _ipAddress);

                    base.objgeneral.InsertSystemLogs(result, null, null, Convert.ToInt64(FeatureTable.Item),
                            Convert.ToInt64(Activity.Create), jwt.userid, request.ItemID, _ipAddress, "User Create Item", LogActionType.UserLog, jwt.companyid);


                    return result > 0
                        ? SetApiResponse(AppMessages.Success, 200, result, "Item created.")
                        : SetApiResponse(AppMessages.NotFound, 404, null, AppMessages.NotFound);
                }
                return SetApiResponse(AppMessages.NotAccess, 200, null, AppMessages.NoCreateRight);
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs(
                    "", null, ex + ex.StackTrace,
                    (long)FeatureTable.Item, (long)Activity.Create,
                    jwt.userid, 0, _ipAddress, "CreateItem", LogActionType.Exception, jwt.companyid);
                return SetApiResponse(AppMessages.Error, 500, null, ex.Message);
            }
        }


        #endregion
    }
}
