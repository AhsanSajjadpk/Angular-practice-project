using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.Intrinsics.Arm;
using BL_DLL.Controller.Configuration;
using BL_DLL.Controller.SupplyChain;
using BL_DLL.General;
using ClosedXML.Excel;
using Dapper;
using DocumentFormat.OpenXml.Spreadsheet;
using ERP_BLL.Classes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using MODELS_DLL.Models;
using static System.Net.WebRequestMethods;
using static CoreAngular.Server.Controllers.GeneralController;
using static ERP_BLL.Classes.clsGeneralFunction;

namespace CoreAngular.Server.Controllers.SupplyChain
{
    [ApiController]
    [Route("Client/[controller]")]
    [EnableCors("AllowAngularDevOrigin")]
    public class PartyController : BaseController<PartyRepository>
    {
        private readonly clsGeneralFunction objgeneral;

        private readonly PartyRepository _partyRepository;
        public PartyController(
            clsGeneralFunction general,
            IHttpContextAccessor http,
            PartyRepository repo)
            : base(general, http)
        {
            _partyRepository = repo;
        }
        [Authorize]
        [HttpPost("getParties")]
        public IActionResult GetParties([FromBody] PartyFilter filter)
        {
            var jwt = base.objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                if (!base.objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.Party), Convert.ToInt64(Activity.View), jwt.roleid))
                    return SetApiResponse(AppMessages.NotAccess, 200, null, AppMessages.NoFetchRight);

                var list = _partyRepository.GetParties(jwt.companyid, filter);

                if (filter?.isCreateLog != false)
                {
                    base.objgeneral.InsertSystemLogs(null, null, null, Convert.ToInt64(FeatureTable.Party),
                        Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "User View Party", LogActionType.UserLog, jwt.companyid);
                }

                return SetApiResponse(AppMessages.Success, 200, list, AppMessages.Fetch);
            }
            catch (Exception ex)
            {
                LogException(Convert.ToInt64(FeatureTable.Party), Convert.ToInt64(Activity.View), jwt.userid, 0, "GetParties", ex, jwt.companyid);
                return SetApiResponse(AppMessages.Error, 500, null, ex.Message);
            }
        }

        [Authorize]
        [HttpGet("getPartyById/{id}")]
        public IActionResult getPartyById(long id)
        {
            var jwt = base.objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                if (!base.objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.Party), Convert.ToInt64(Activity.View), jwt.roleid))
                    return SetApiResponse(AppMessages.NotAccess, 200, null, AppMessages.NoFetchRight);

                var record = _partyRepository.GetPartyById(id);

                base.objgeneral.InsertSystemLogs(record, null, null, Convert.ToInt64(FeatureTable.Party),
                            Convert.ToInt64(Activity.View), jwt.userid, record.PartyID, _ipAddress, "User View Party", LogActionType.UserLog, jwt.companyid);

                return SetApiResponse(AppMessages.Success, 200, record, AppMessages.Fetch);
            }
            catch (Exception ex)
            {
                LogException(Convert.ToInt64(FeatureTable.Party), Convert.ToInt64(Activity.View), jwt.userid, 0, "Get Parties", ex, jwt.companyid);
                return SetApiResponse(AppMessages.Error, 500, null, ex.Message);
            }
        }
        [Authorize]
        [HttpPost("createParty")]
        public async Task<IActionResult> CreateParty([FromBody] SC_tblParty request)
        {
            var jwt = base.objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            if (!base.objgeneral.CheckFeatureHasActivity((long)FeatureTable.Party, (long)Activity.Create, jwt.roleid))
                return SetApiResponse(AppMessages.NotAccess, 200, null, AppMessages.NoCreateRight);

            try
            {
                if (string.IsNullOrWhiteSpace(request.PartyName))
                {
                    return SetApiResponse(AppMessages.Error, StatusCodes.Status400BadRequest, null, "Party name cannot be empty.");
                }
                request.CreatedUserID = jwt.userid;
                request.CompanyID = jwt.companyid;
                int rows = await _partyRepository.CreateParty(request);

                base.objgeneral.InsertSystemLogs(request, null, "", Convert.ToInt64(FeatureTable.Party),
                Convert.ToInt64(Activity.Create), jwt.userid, request.PartyID,
                   _ipAddress, "User created the Party", LogActionType.UserLog, jwt.companyid);


                return rows > 0 ? SetApiResponse(AppMessages.Success, 200, rows, "Party created.")
                                : SetApiResponse(AppMessages.NotFound, 404, null, AppMessages.NotFound);
            }
            catch (Exception ex)
            {
                LogException((long)FeatureTable.Party, (long)Activity.Create, jwt.userid, 0, "Create Party", ex, jwt.companyid);
                return SetApiResponse(AppMessages.Error, 500, null, ex.Message);
            }
        }

        [Authorize]
        [HttpPut("updateParty")]
        public async Task<IActionResult> UpdateParty([FromBody] SC_tblParty req)
        {
            var jwt = base.objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

            if (!base.objgeneral.CheckFeatureHasActivity((long)FeatureTable.Party, (long)Activity.Edit, jwt.roleid))
                return SetApiResponse(AppMessages.NotAccess, 200, null, AppMessages.NoUpdateRight);

            try
            {
                req.ModifiedUserID = jwt.userid;
                req.CompanyID = jwt.companyid;
                int rows = await _partyRepository.UpdateParty(req);

                base.objgeneral.InsertSystemLogs(req, null, "", Convert.ToInt64(FeatureTable.Party),
                Convert.ToInt64(Activity.Edit), jwt.userid, req.PartyID,
                   _ipAddress, "User update the Party", LogActionType.UserLog, jwt.companyid);


                return rows > 0
                    ? SetApiResponse(AppMessages.Success, 200, rows, AppMessages.Update)
                    : SetApiResponse(AppMessages.NotFound, 404, null, AppMessages.NotFound);
            }
            catch (Exception ex)
            {
                LogException((long)FeatureTable.Party, (long)Activity.Edit, jwt.userid, req.PartyID, "Update Party", ex, jwt.companyid);
                return SetApiResponse(AppMessages.Error, 500, null, ex.Message);
            }
        }


        [Authorize]
        [HttpDelete("deleteParty")]
        public async Task<IActionResult> DeleteParty([FromBody] DeletePartyRequest req)
        {
            var jwt = base.objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            if (base.objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.Party), Convert.ToInt64(Activity.Delete), jwt.roleid))
            {
                string res = base.objgeneral.CheckDeleteValidation("PartyID", req.PartyID, TableNameEnum.SC_tblParty.ToString());
                if (res == "")
                {
                    int result = await _partyRepository.DeleteParty(req.PartyID);
                    if (result > 0)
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
        [Authorize]
        [HttpDelete("deleteMultiple")]
        public async Task<IActionResult> DeleteMultiple([FromBody] DeleteMultipleRequest req)
        {
            JWTReturnResponse jwt = base.objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                if (base.objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.Party), Convert.ToInt64(Activity.Delete), jwt.roleid))
                {
                    int result = await _partyRepository.DeleteMultipleParty(req.Ids);
                    if (result > 0)
                    {
                        foreach (var id in req.Ids)
                        {
                            base.objgeneral.InsertSystemLogs(null, null, null, Convert.ToInt64(FeatureTable.Item),
                        Convert.ToInt64(Activity.Delete), jwt.userid, id, _ipAddress, "User Delete Party", LogActionType.UserLog, jwt.companyid);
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

                base.objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.Party), Convert.ToInt64(Activity.Delete), jwt.userid, req.Ids.First(), _ipAddress, "Delete Party", LogActionType.Exception, jwt.companyid);

                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }


        private void LogException(long feature, long action, long userId, long refId, string info, Exception ex, long companyId)
        {
            base.objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, feature, action, userId, refId, _ipAddress, info, LogActionType.Exception, companyId);
        }



    }
}
