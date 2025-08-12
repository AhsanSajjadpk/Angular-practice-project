using System;
using System.Threading.Tasks;
using BL_DLL.General;
using BL_DLL.SupplyChainRepo;
using ERP_BLL.Classes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MODELS_DLL.Models;
using static ERP_BLL.Classes.clsGeneralFunction;

namespace CoreAngular.Server.Controllers
{
    [ApiController]
    [Route("Client/[controller]")]
    [EnableCors("AllowAngularDevOrigin")]
    public class TransporterController : BaseController<TransporterRepository>
    {
        private readonly TransporterRepository _transportRepository;

        public TransporterController(
            clsGeneralFunction general,
            IHttpContextAccessor httpContextAccessor,
            TransporterRepository transportRepository)
            : base(general, httpContextAccessor)
        {
            _transportRepository = transportRepository;
        }

        #region -------------- Transport Setup ---------------------
        [Authorize]
        [HttpPost("getTransporters")]
        public async Task<IActionResult> GetTransporters([FromBody] TransporterFilter filter)
        {
            var jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

            try
            {
                if (objgeneral.CheckFeatureHasActivity((long)FeatureTable.Transporter, (long)Activity.View, jwt.roleid))
                {
                    var result = await _transportRepository.GetTransporters(filter, jwt.companyid);

                    if (filter?.isCreatedLog != false)
                    {
                        objgeneral.InsertSystemLogs(null, null, null,
                            Convert.ToInt64(FeatureTable.Transporter),
                            Convert.ToInt64(Activity.View),
                            jwt.userid, 0, _ipAddress,
                            "User View Transporters", LogActionType.UserLog, jwt.companyid);
                    }

                    return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Fetch);
                }

                return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status403Forbidden, null, "Unauthorized access.");
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace,
                    Convert.ToInt64(FeatureTable.Transporter), Convert.ToInt64(Activity.View),
                    jwt.userid, 0, _ipAddress, "GetTransports", "EX", jwt.companyid);

                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }


        [Authorize]
        [HttpGet("getTransporter/{tranId}")]
        public async Task<IActionResult> GetTransporterById(long tranId)
        {
            var jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                if (objgeneral.CheckFeatureHasActivity((long)FeatureTable.Transporter, (long)Activity.View, jwt.roleid))
                {
                    var result = await _transportRepository.GetTransporterByID(tranId);
                    if (result != null)
                        return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Fetch);
                    else
                        return SetApiResponse(AppMessages.NotFound, StatusCodes.Status404NotFound, null, AppMessages.NotFound);
                }
                return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status401Unauthorized, null, AppMessages.NoCreateRight);
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, (long)FeatureTable.Transporter, (long)Activity.View, jwt.userid, tranId, _ipAddress, "GetTransportById", "EX", jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpDelete("deleteTransporter")]
        public async Task<IActionResult> DeleteTransporter([FromBody] DeleteTransportRequest request)
        {
            var jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                if (objgeneral.CheckFeatureHasActivity((long)FeatureTable.Transporter, (long)Activity.Delete, jwt.roleid))
                {
                    //string resultValidation = objgeneral.CheckDeleteValidation("TranID", request.TranID, TableNameEnum.SC_tblTransporter.ToString());
                   // if (string.IsNullOrEmpty(resultValidation))
                    //{
                        int result = await _transportRepository.DeleteTransporter(request.TranID);
                        if (result > 0)
                            return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Delete);
                        else
                            return SetApiResponse(AppMessages.NotFound, StatusCodes.Status404NotFound, null, AppMessages.NotFound);
                    //}
                   // else
                  // {
                        //return SetApiResponse(AppMessages.DeleteInUsed, StatusCodes.Status409Conflict, null, resultValidation);
                   // }
                }
                return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status401Unauthorized, null, AppMessages.NoDeleteRight);
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, (long)FeatureTable.Transporter, (long)Activity.Delete, jwt.userid, request.TranID, _ipAddress, "DeleteTransport", "EX", jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpPut("updateTransporter")]
        public async Task<IActionResult> UpdateTransporter([FromBody] SC_tblTransporter request)
        {
            var jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                request.CompanyID = jwt.companyid;
                request.ModifiedUserID = jwt.userid;

                if (objgeneral.CheckFeatureHasActivity((long)FeatureTable.Transporter, (long)Activity.Edit, jwt.roleid))
                {
                    int result = await _transportRepository.UpdateTransporter(request);
                    if (result > 0)
                        return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Update);
                    else
                        return SetApiResponse(AppMessages.NotFound, StatusCodes.Status404NotFound, null, AppMessages.NotFound);
                }
                return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status403Forbidden, null, AppMessages.NoUpdateRight);
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, (long)FeatureTable.Transporter, (long)Activity.Edit, jwt.userid, request.TranID, _ipAddress, "UpdateTransport", "EX", jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpPost("createTransporter")]
        public async Task<IActionResult> CreateTransporter([FromBody] SC_tblTransporter request)
        {
            var jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                request.CompanyID = jwt.companyid;
                request.CreatedUserID = jwt.userid;

                if (objgeneral.CheckFeatureHasActivity((long)FeatureTable.Transporter, (long)Activity.Create, jwt.roleid))
                {
                    if (string.IsNullOrWhiteSpace(request.TransporterName))
                        return SetApiResponse(AppMessages.Error, StatusCodes.Status400BadRequest, null, "Transporter Name is required.");

                    long result = await _transportRepository.CreateTransporter(request);
                    if (result > 0)
                        return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Insert);
                    else
                        return SetApiResponse(AppMessages.NotFound, StatusCodes.Status404NotFound, null, AppMessages.NotFound);
                }
                return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status401Unauthorized, null, AppMessages.NoCreateRight);
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, (long)FeatureTable.Transporter, (long)Activity.Create, jwt.userid, request.TranID, _ipAddress, "CreateTransport", "EX", jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }
        [Authorize]
        [HttpDelete("deleteMultipleTransporters")]
        public async Task<IActionResult> DeleteMultipleTransporters([FromBody] DeleteMultipleRequest req)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.Transporter), Convert.ToInt64(Activity.Delete), jwt.roleid))
                {
                    int result = await _transportRepository.DeleteMultipleTransporters(req.Ids);
                    if (result > 0)
                    {
                        objgeneral.InsertSystemLogs(result, null, null,
                            Convert.ToInt64(FeatureTable.Transporter), Convert.ToInt64(Activity.Delete),
                            jwt.userid, req.Ids.First(), _ipAddress, "User Delete Transporter", LogActionType.UserLog, jwt.companyid);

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
                    Convert.ToInt64(FeatureTable.Transporter), Convert.ToInt64(Activity.Delete),
                    jwt.userid, 0, _ipAddress, "Delete Transporter", LogActionType.Exception, jwt.companyid);

                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        #endregion


    }
}
