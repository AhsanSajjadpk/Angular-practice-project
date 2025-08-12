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
using BL_DLL.General;
using MODELS_DLL.Models;
using Azure;

namespace CoreAngular.Server.Controllers
{
    [ApiController]
    [Route("Client/[controller]")]
    [EnableCors("AllowAngularDevOrigin")]
    public class StockTypeController : BaseController<StocktypeRepository>
    {
        private readonly StocktypeRepository repository;

        public StockTypeController(
            clsGeneralFunction general,
            IHttpContextAccessor httpContextAccessor,
            StocktypeRepository _repository)
            : base(general, httpContextAccessor)
        {
            repository = _repository;
        }

        #region ----------- StockType Setup ------------

        [Authorize]
        [HttpPost("getStockTypes")]
        public async Task<IActionResult> GetStockTypes([FromBody] SC_tblStockTypeFilter filter)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.StockType), Convert.ToInt64(Activity.View), jwt.roleid))
                {
                    var result = await repository.GetStocktypes(filter);

                    if (filter?.isCreateLog != false)
                    {
                        objgeneral.InsertSystemLogs(null, null, null,
                            Convert.ToInt64(FeatureTable.StockType),
                            Convert.ToInt64(Activity.View),
                            jwt.userid, 0, _ipAddress,
                            "User View StockType", LogActionType.UserLog, jwt.companyid);
                    }

                    return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Fetch);
                }

                return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status403Forbidden, null, "Unauthorized access.");
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace,
                    Convert.ToInt64(FeatureTable.StockType), Convert.ToInt64(Activity.View),
                    jwt.userid, 0, _ipAddress, "GetStockTypes", "EX", jwt.companyid);

                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpGet("getStockType/{id}")]
        public async Task<IActionResult> GetStockTypeById(long id)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.StockType), Convert.ToInt64(Activity.View), jwt.roleid))
                {
                    var result = await repository.GetStocktypeById(id);
                    return result != null
                        ? SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Fetch)
                        : SetApiResponse(AppMessages.NotFound, StatusCodes.Status404NotFound, null, AppMessages.NotFound);
                }

                return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status401Unauthorized, null, AppMessages.NoCreateRight);
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.StockType), Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "GetStockTypeById", "EX", jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpPost("createStockType")]
        public async Task<IActionResult> CreateStockType([FromBody] SC_tblStockType request)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.StockType), Convert.ToInt64(Activity.Create), jwt.roleid))
                {
                    if (string.IsNullOrWhiteSpace(request.StocktypeName))
                        return SetApiResponse(AppMessages.Error, StatusCodes.Status400BadRequest, null, "StockType name cannot be empty.");
                    request.CompanyID = jwt.companyid;
                    request.CreatedUserID = jwt.userid;
                    request.ModifiedUserID = jwt.userid;
                    long result = await repository.CreateStocktype(request);
                    return result > 0
                        ? SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Insert)
                        : SetApiResponse(AppMessages.NotFound, StatusCodes.Status404NotFound, null, AppMessages.NotFound);
                }

                return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status401Unauthorized, null, AppMessages.NoCreateRight);
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.StockType), Convert.ToInt64(Activity.Create), jwt.userid, 0, _ipAddress, "CreateStockType", "EX", jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpPut("updateStockType")]
        public async Task<IActionResult> UpdateStockType([FromBody] SC_tblStockType request)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.StockType), Convert.ToInt64(Activity.Edit), jwt.roleid))
                {
                    request.CompanyID = jwt.companyid;
                    request.ModifiedUserID = jwt.userid;
                    int result = await repository.UpdateStocktype(request);
                    return result > 0
                        ? SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Update)
                        : SetApiResponse(AppMessages.NotFound, StatusCodes.Status404NotFound, null, AppMessages.NotFound);
                }

                return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status403Forbidden, null, AppMessages.NoUpdateRight);
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.StockType), Convert.ToInt64(Activity.Edit), jwt.userid, request.StocktypeID, _ipAddress, "UpdateStockType", "EX", jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpDelete("deleteStockType")]
        public async Task<IActionResult> DeleteStockType([FromBody] DeleteStockTypeRequest req)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.StockType), Convert.ToInt64(Activity.Delete), jwt.roleid))
                {
                    string validation = objgeneral.CheckDeleteValidation("StockTypeID", req.StocktypeID, TableNameEnum.SC_tblStockType.ToString());
                    if (string.IsNullOrEmpty(validation))
                    {
                        int result = await repository.DeleteStocktype(req.StocktypeID);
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
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.StockType), Convert.ToInt64(Activity.Delete), jwt.userid, req.StocktypeID, _ipAddress, "DeleteStockType", "EX", jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpDelete("deleteMultipleStockTypes")]
        public async Task<IActionResult> DeleteMultipleStockTypes([FromBody] DeleteMultipleRequest req)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.StockType), Convert.ToInt64(Activity.Delete), jwt.roleid))
                {
                    int result = await repository.DeleteMultipleStocktype(req.Ids);
                    if (result > 0)
                    {
                        objgeneral.InsertSystemLogs(result, null, null,
                            Convert.ToInt64(FeatureTable.StockType), Convert.ToInt64(Activity.Delete),
                            jwt.userid, req.Ids.First(), _ipAddress, "User Delete StockType", LogActionType.UserLog, jwt.companyid);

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
                    Convert.ToInt64(FeatureTable.StockType), Convert.ToInt64(Activity.Delete),
                    jwt.userid, 0, _ipAddress, "Delete StockType", LogActionType.Exception, jwt.companyid);

                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        #endregion
    }
}
