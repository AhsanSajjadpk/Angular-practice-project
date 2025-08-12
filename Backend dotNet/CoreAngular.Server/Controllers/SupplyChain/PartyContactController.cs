using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using BL_DLL.SupplyChainRepo;
using ERP_BLL.Classes;
using MODELS_DLL.Models;
using static CoreAngular.Server.Controllers.GeneralController;
using static ERP_BLL.Classes.clsGeneralFunction;
using BL_DLL.General;

namespace CoreAngular.Server.Controllers.SupplyChainRepo
{
    [ApiController]
    [Route("Client/[controller]")]
    [EnableCors("AllowAngularDevOrigin")]
    public class PartyContactController : BaseController<PartyContactRepository>
    {
        private readonly PartyContactRepository repository;

        public PartyContactController(
            clsGeneralFunction general,
            IHttpContextAccessor httpContextAccessor,
            PartyContactRepository repo)
            : base(general, httpContextAccessor)
        {
            repository = repo;
        }

        #region ------------ Party Contact Setup ------------
        [Authorize]
        [HttpPost("getPartyContacts")]
        public async Task<IActionResult> GetPartyContacts([FromBody] PartyContactFilter filter)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.PartyContact), Convert.ToInt64(Activity.View), jwt.companyid))
                {
                    var result = await repository.GetPartyContacts(filter, jwt.companyid);

                    if (filter?.isCreatedLog != false)
                    {
                        objgeneral.InsertSystemLogs(null, null, null,
                            Convert.ToInt64(FeatureTable.PartyContact),
                            Convert.ToInt64(Activity.View),
                            jwt.userid, 0, _ipAddress,
                            "User View PartyContacts", LogActionType.UserLog, jwt.companyid);
                    }

                    return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Fetch);
                }

                return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status403Forbidden, null, "Unauthorized access.");
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace,
                    Convert.ToInt64(FeatureTable.PartyContact), Convert.ToInt64(Activity.View),
                    jwt.userid, 0, _ipAddress, "GetPartyContacts", "EX", jwt.companyid);

                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }


        [Authorize]
        [HttpGet("getPartyContact/{id}")]
        public async Task<IActionResult> GetPartyContactById(long id)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.PartyContact), Convert.ToInt64(Activity.View), jwt.roleid))
                {
                    var result = await repository.GetPartyContactByID(id);
                    return result != null
                        ? SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Fetch)
                        : SetApiResponse(AppMessages.NotFound, StatusCodes.Status404NotFound, null, AppMessages.NotFound);
                }

                return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status401Unauthorized, null, AppMessages.NoCreateRight);
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.PartyContact), Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "GetPartyContactById", "EX", jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpDelete("deletePartyContact")]
        public async Task<IActionResult> DeletePartyContact([FromBody] DeletePartyContactRequest req)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.PartyContact), Convert.ToInt64(Activity.Delete), jwt.roleid))
                {
                    string validation = objgeneral.CheckDeleteValidation("PartyContactID", req.PartyContactID, TableNameEnum.SC_tblPartyContact.ToString());
                    if (string.IsNullOrEmpty(validation))
                    {
                        int result = await repository.DeletePartyContact(req.PartyContactID);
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
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.PartyContact), Convert.ToInt64(Activity.Delete), jwt.userid, req.PartyContactID, _ipAddress, "DeletePartyContact", "EX", jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpPut("updatePartyContact")]
        public async Task<IActionResult> UpdatePartyContact([FromBody] SC_tblPartyContact request)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                request.CompanyID = jwt.companyid;
                request.ModifiedUserID = jwt.userid;

                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.PartyContact), Convert.ToInt64(Activity.Edit), jwt.roleid))
                {
                    int result = await repository.UpdatePartyContact(request);
                    return result > 0
                        ? SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Update)
                        : SetApiResponse(AppMessages.NotFound, StatusCodes.Status404NotFound, null, AppMessages.NotFound);
                }

                return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status403Forbidden, null, AppMessages.NoUpdateRight);
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.PartyContact), Convert.ToInt64(Activity.Edit), jwt.userid, request.PartyContactID, _ipAddress, "UpdatePartyContact", "EX", jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpPost("createPartyContact")]
        public async Task<IActionResult> CreatePartyContact([FromBody] SC_tblPartyContact request)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                request.CompanyID = jwt.companyid;
                request.CreatedUserID = jwt.userid;
                request.ModifiedUserID = jwt.userid;
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.PartyContact), Convert.ToInt64(Activity.Create), jwt.roleid))
                {
                    if (string.IsNullOrWhiteSpace(request.PartyContactName))
                    {
                        return SetApiResponse(AppMessages.Error, StatusCodes.Status400BadRequest, null, "Party Contact name cannot be empty.");
                    }

                    long result = await repository.CreatePartyContact(request);
                    return result > 0
                        ? SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Insert)
                        : SetApiResponse(AppMessages.NotFound, StatusCodes.Status404NotFound, null, AppMessages.NotFound);
                }

                return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status401Unauthorized, null, AppMessages.NoCreateRight);
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.PartyContact), Convert.ToInt64(Activity.Create), jwt.userid, request.PartyContactID, _ipAddress, "CreatePartyContact", "EX", jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }
        [Authorize]
        [HttpDelete("deleteMultiplePartyContacts")]
        public async Task<IActionResult> DeleteMultiplePartyContacts([FromBody] DeleteMultipleRequest req)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.PartyContact), Convert.ToInt64(Activity.Delete), jwt.roleid))
                {
                    int result = await repository.DeleteMultiplePartyContacts(req.Ids);
                    if (result > 0)
                    {
                        objgeneral.InsertSystemLogs(result, null, null,
                            Convert.ToInt64(FeatureTable.PartyContact), Convert.ToInt64(Activity.Delete),
                            jwt.userid, req.Ids.First(), _ipAddress, "User Delete PartyContact", LogActionType.UserLog, jwt.companyid);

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
                    Convert.ToInt64(FeatureTable.PartyContact), Convert.ToInt64(Activity.Delete),
                    jwt.userid, 0, _ipAddress, "Delete PartyContact", LogActionType.Exception, jwt.companyid);

                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        #endregion

    }
}
