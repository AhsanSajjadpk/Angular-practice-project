using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using BL_DLL.SupplyChainRepo;
using ERP_BLL.Classes;
using MODELS_DLL.Models;

using static ERP_BLL.Classes.clsGeneralFunction;
using BL_DLL.General;

namespace CoreAngular.Server.Controllers.SupplyChainRepo
{
    [ApiController]
    [Route("Client/[controller]")]
    [EnableCors("AllowAngularDevOrigin")]
    public class PartyDeliveryLocationController : BaseController<PartyDeliveryLocationRepository>
    {
        private readonly PartyDeliveryLocationRepository repository;

        public PartyDeliveryLocationController(
            clsGeneralFunction objgeneral,
            IHttpContextAccessor httpContextAccessor,
            PartyDeliveryLocationRepository repo)
            : base(objgeneral, httpContextAccessor)
        {
            repository = repo;
        }

        #region -------------- Party Delivery Location ---------------------

        [Authorize]
        [HttpPost("getPartyDeliveryLocations")]
        public async Task<IActionResult> GetPartyDeliveryLocations([FromBody] PartyDeliveryLocationFilter filter)
        {
            var jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

            try
            {
                if (objgeneral.CheckFeatureHasActivity((long)FeatureTable.PartyDeliveryLocation, (long)Activity.View, jwt.companyid))
                {
                    var result = await repository.GetPartyDeliveryLocations(jwt.companyid, filter);

                    if (filter?.isCreatedLog != false)
                    {
                        objgeneral.InsertSystemLogs(null, null, null,
                            Convert.ToInt64(FeatureTable.PartyDeliveryLocation),
                            Convert.ToInt64(Activity.View),
                            jwt.userid, 0, _ipAddress,
                            "User View Party Delivery Locations", LogActionType.UserLog, jwt.companyid);
                    }

                    return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Fetch);
                }

                return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status403Forbidden, null, "Unauthorized access.");
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace,
                    Convert.ToInt64(FeatureTable.PartyDeliveryLocation), Convert.ToInt64(Activity.View),
                    jwt.userid, 0, _ipAddress, "GetPartyDeliveryLocations", "EX", jwt.companyid);

                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }


        [Authorize]
        [HttpGet("getPartyDeliveryLocation/{id}")]
        public async Task<IActionResult> GetPartyDeliveryLocationById(long id)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.PartyDeliveryLocation), Convert.ToInt64(Activity.View), jwt.roleid))
                {
                    var result = await repository.GetPartyDeliveryLocationByID(id);
                    return result != null
                        ? SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Fetch)
                        : SetApiResponse(AppMessages.NotFound, StatusCodes.Status404NotFound, null, AppMessages.NotFound);
                }

                return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status401Unauthorized, null, AppMessages.NoCreateRight);
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.PartyDeliveryLocation), Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "GetPartyDeliveryLocationById", "EX", jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpDelete("deletePartyDeliveryLocation")]
        public async Task<IActionResult> DeletePartyDeliveryLocation([FromBody] DeleteLocationRequest req)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.PartyDeliveryLocation), Convert.ToInt64(Activity.Delete), jwt.roleid))
                {
                    string validation = objgeneral.CheckDeleteValidation("LocationID", req.LocationID, TableNameEnum.SC_tblPartyDeliveryLocation.ToString());
                    if (string.IsNullOrEmpty(validation))
                    {
                        int result = await repository.DeletePartyDeliveryLocation(req.LocationID);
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
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.PartyDeliveryLocation), Convert.ToInt64(Activity.Delete), jwt.userid, req.LocationID, _ipAddress, "DeletePartyDeliveryLocation", "EX", jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpPut("updatePartyDeliveryLocation")]
        public async Task<IActionResult> UpdatePartyDeliveryLocation([FromBody] SC_tblPartyDeliveryLocation request)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                request.CompanyID = jwt.companyid;
                request.ModifiedUserID = jwt.userid;

                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.PartyDeliveryLocation), Convert.ToInt64(Activity.Edit), jwt.roleid))
                {
                    int result = await repository.UpdatePartyDeliveryLocation(request);
                    return result > 0
                        ? SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Update)
                        : SetApiResponse(AppMessages.NotFound, StatusCodes.Status404NotFound, null, AppMessages.NotFound);
                }

                return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status403Forbidden, null, AppMessages.NoUpdateRight);
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.PartyDeliveryLocation), Convert.ToInt64(Activity.Edit), jwt.userid, request.LocationID, _ipAddress, "UpdatePartyDeliveryLocation", "EX", jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpPost("createPartyDeliveryLocation")]
        public async Task<IActionResult> CreatePartyDeliveryLocation([FromBody] SC_tblPartyDeliveryLocation request)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                request.CompanyID = jwt.companyid;
                request.CreatedUserID = jwt.userid;
                request.ModifiedUserID = jwt.userid;
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.PartyDeliveryLocation), Convert.ToInt64(Activity.Create), jwt.roleid))
                {
                    if (string.IsNullOrWhiteSpace(request.LocationName))
                    {
                        return SetApiResponse(AppMessages.Error, StatusCodes.Status400BadRequest, null, "Location name cannot be empty.");
                    }

                    long result = await repository.CreatePartyDeliveryLocation(request);
                    return result > 0
                        ? SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Insert)
                        : SetApiResponse(AppMessages.NotFound, StatusCodes.Status404NotFound, null, AppMessages.NotFound);
                }

                return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status401Unauthorized, null, AppMessages.NoCreateRight);
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.PartyDeliveryLocation), Convert.ToInt64(Activity.Create), jwt.userid, request.LocationID, _ipAddress, "CreatePartyDeliveryLocation", "EX", jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }
        [Authorize]
        [HttpDelete("deleteMultiplePartyDeliveryLocations")]
        public async Task<IActionResult> DeleteMultiplePartyDeliveryLocations([FromBody] DeleteMultipleRequest req)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.PartyDeliveryLocation), Convert.ToInt64(Activity.Delete), jwt.roleid))
                {
                    int result = await repository.DeleteMultiplePartyDeliveryLocations(req.Ids);

                    if (result > 0)
                    {
                        objgeneral.InsertSystemLogs(result, null, null,
                            Convert.ToInt64(FeatureTable.PartyDeliveryLocation), Convert.ToInt64(Activity.Delete),
                            jwt.userid, req.Ids.FirstOrDefault(), _ipAddress, "User Deleted Party Delivery Locations", LogActionType.UserLog, jwt.companyid);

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
                    Convert.ToInt64(FeatureTable.PartyDeliveryLocation), Convert.ToInt64(Activity.Delete),
                    jwt.userid, 0, _ipAddress, "DeleteMultiplePartyDeliveryLocations", LogActionType.Exception, jwt.companyid);

                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        #endregion


    }
}
