using System;
using System.Threading.Tasks;
using BL_DLL.General;
using BL_DLL.GeneralRepo;
using BL_DLL.SupplyChainRepo;
using ERP_BLL.Classes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MODELS_DLL.Models;
using static CoreAngular.Server.Controllers.GeneralController;
using static ERP_BLL.Classes.clsGeneralFunction;

namespace CoreAngular.Server.Controllers
{
    [ApiController]
    [Route("Client/[controller]")]
    [EnableCors("AllowAngularDevOrigin")]
    public class PricelistController : BaseController<PricelistRepository>
    {
        private readonly PricelistRepository pricelistRepo;

        public PricelistController(
            clsGeneralFunction general,
            IHttpContextAccessor httpContextAccessor,
            PricelistRepository _pricelistRepo):base(general,httpContextAccessor)          
        {
            pricelistRepo = _pricelistRepo;
        }

        #region -------- Pricelist Master Setup --------

        [Authorize]
        [HttpPost("getPricelist")] 
        public async Task<IActionResult> GetPricelist([FromBody] PriceListFilter filter)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.PriceList), Convert.ToInt64(Activity.View), jwt.companyid))
                {
                    var result = await pricelistRepo.GetAllPriceListsWithDetails(jwt.companyid, filter);
                    return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Fetch);
                }
                return SetApiResponse(AppMessages.NotFound, StatusCodes.Status403Forbidden, null, "Unauthorized access.");
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.PriceList), Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "GetPricelistMasters", "EX", jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpGet("getPricelistById/{tranID}")]
        public async Task<IActionResult> GetPricelistByID(long tranID)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.PriceList), Convert.ToInt64(Activity.View), jwt.roleid))
                {
                    var result = await pricelistRepo.GetPriceListByTranID(tranID);
                    if (result != null)
                        return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Fetch);
                    else
                        return SetApiResponse(AppMessages.NotFound, StatusCodes.Status404NotFound, null, AppMessages.NotFound);
                }
                else
                {
                    return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status401Unauthorized, null, AppMessages.NoCreateRight);
                }
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.PriceList), Convert.ToInt64(Activity.View), jwt.userid, tranID, _ipAddress, "GetPricelistMasterByID", "EX", jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpPost("CreatePricelist")]
        public async Task<IActionResult> CreatePricelist([FromBody] SC_tblPricelistMaster request)
        {
            JWTReturnResponse response = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                request.CompanyID = response.companyid;
                request.CreatedUserID = response.userid;
                
                request.ModifiedUserID = response.userid;

                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.PriceList), Convert.ToInt64(Activity.Create), response.roleid))
                {
                    if (string.IsNullOrWhiteSpace(request.PriceListTitle))
                    {
                        return SetApiResponse(AppMessages.Error, StatusCodes.Status400BadRequest, null, "Price List title cannot be empty.");
                    }

                    var result = await pricelistRepo.CreatePricelistMasterWithDetails(request);
                    
                        return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Insert);
                    
                }
                else
                {
                    return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status401Unauthorized, null, AppMessages.NoCreateRight);
                }
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.PriceList), Convert.ToInt64(Activity.Create), response.userid, request.TranID, _ipAddress, "CreatePricelistMasterWithDetails", LogActionType.Exception, response.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpPut("updatePricelist")]
        public async Task<IActionResult> UpdatePricelist([FromBody] SC_tblPricelistMaster request)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                request.CompanyID = jwt.companyid;
                request.ModifiedUserID = jwt.userid;                

                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.PriceList), Convert.ToInt64(Activity.Edit), jwt.roleid))
                {
                    var result = await pricelistRepo.UpdatePricelistMasterWithDetails(request);
                   
                        return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Update);
                   
                }
                else
                {
                    return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status403Forbidden, null, AppMessages.NoUpdateRight);
                }
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.PriceList), Convert.ToInt64(Activity.Edit), jwt.userid, request.TranID, _ipAddress, "UpdatePricelistMaster", "EX", jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpDelete("deletePricelist")]
        public async Task<IActionResult> DeletePricelist([FromBody] DeletePricelistRequest req)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.PriceList), Convert.ToInt64(Activity.Delete), jwt.roleid))
                {
                    //string res = objgeneral.CheckDeleteValidation("TranID", req.TranID, "SC_tblPricelistMaster");
                    //if (res == "")
                    //{
                        int result = await pricelistRepo.DeletePricelistMaster(req.ZoneID);
                            return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Delete);
                   // }
                    //else
                    //{
                    //    return SetApiResponse(AppMessages.DeleteInUsed, StatusCodes.Status409Conflict, null, res);
                    //}
                }
                else
                {
                    return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status401Unauthorized, null, AppMessages.NoDeleteRight);
                }
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.PriceList), Convert.ToInt64(Activity.Delete), jwt.userid, req.ZoneID, _ipAddress, "DeletePricelistMaster", "EX", jwt.companyid);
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
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.PaymentTerm), Convert.ToInt64(Activity.Delete), jwt.roleid))
                {
                    int result = await pricelistRepo.DeletePricelistMaster(req.Ids);
                    if (result >= 0)
                    {
                        foreach (var id in req.Ids)
                        {
                            base.objgeneral.InsertSystemLogs(null, null, null, Convert.ToInt64(FeatureTable.PriceList),
                        Convert.ToInt64(Activity.Delete), jwt.userid, id, _ipAddress, "User delete Price List", LogActionType.UserLog, jwt.companyid);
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
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.PriceList), Convert.ToInt64(Activity.Delete), jwt.userid, 0, _ipAddress, "Delete PaymentMode", LogActionType.Exception, jwt.companyid);

                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }


        #endregion


    }
}
