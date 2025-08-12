using System.Threading.Tasks;
using BL_DLL.Controller.Configuration;
using BL_DLL.General;
using BL_DLL.GeneralRepo;
using ERP_BLL.Classes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using MODELS_DLL.Models;
using static CoreAngular.Server.Controllers.GeneralController;
using static ERP_BLL.Classes.clsGeneralFunction;

namespace CoreAngular.Server.Controllers.Configuration
{
    [ApiController]
    [Route("Client/[controller]")]
    [EnableCors("AllowAngularDevOrigin")]
    public class PaymentModeController : BaseController<PaymentModeRepository>
    {
        private readonly PaymentModeRepository paymentModeRepository;
        public PaymentModeController(
        clsGeneralFunction general,
        IHttpContextAccessor httpContextAccessor,
        PaymentModeRepository _paymentModeRepository)
        : base(general, httpContextAccessor)
        {
            paymentModeRepository = _paymentModeRepository;
        }

        #region -------------------Payment Mode----------------------------
        [Authorize]
        [HttpPost("getPaymentModes")]
        public async Task<IActionResult> GetPaymentModes([FromBody] PaymentModeFilter filter)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.PaymentMode), Convert.ToInt64(Activity.View), jwt.roleid))
                {
                    var result = await paymentModeRepository.getPaymentModes(jwt.companyid, filter);
                    if (filter?.isCreateLog != false)
                    {
                        base.objgeneral.InsertSystemLogs(null, null, null, Convert.ToInt64(FeatureTable.PaymentMode),
                        Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "User Get Payment Modes", LogActionType.UserLog, jwt.companyid);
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
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.PaymentMode), Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "Get Payment Modes", LogActionType.Exception, jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }


        [Authorize]
        [HttpGet("getPaymentMode/{id}")]
        public async Task<IActionResult> GetPaymentModeById(long id)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.PaymentMode), Convert.ToInt64(Activity.View), jwt.roleid))
                {
                    var result = await paymentModeRepository.GetPaymentModeById(id);
                    if (result != null)
                    {
                        base.objgeneral.InsertSystemLogs(null, null, null, Convert.ToInt64(FeatureTable.PaymentMode),
                            Convert.ToInt64(Activity.View), jwt.userid, id, _ipAddress, "User view Payment Mode", LogActionType.UserLog, jwt.companyid);
                        return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Fetch);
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
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.PaymentMode), Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "GetPaymentModeById", "EX", jwt.companyid);

                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpDelete("deletePaymentMode")]
        public async Task<IActionResult> DeletePaymentMode([FromBody] DeletePaymentModeRequest req)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.PaymentMode), Convert.ToInt64(Activity.Delete), jwt.roleid))
                {
                    string res = objgeneral.CheckDeleteValidation("PaymentModeID", req.paymentModeId, TableNameEnum.GEN_tblPaymentMode.ToString());
                    if (res == "")
                    {
                        int result = await paymentModeRepository.DeletePaymentMode(req.paymentModeId);
                        if (result > 0)
                        {
                            base.objgeneral.InsertSystemLogs(null, null, null, Convert.ToInt64(FeatureTable.PaymentMode),
                            Convert.ToInt64(Activity.Delete), jwt.userid, 0, _ipAddress, "User delete Payment Mode", LogActionType.UserLog, jwt.companyid);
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
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.PaymentMode), Convert.ToInt64(Activity.Delete), jwt.userid, 0, _ipAddress, "DeletePaymentMode", "EX", jwt.companyid);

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
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.PaymentMode), Convert.ToInt64(Activity.Delete), jwt.roleid))
                {
                    int result = await paymentModeRepository.DeleteMultiplePaymentMode(req.Ids);
                    if (result > 0)
                    {
                        foreach (var id in req.Ids)
                        {
                            base.objgeneral.InsertSystemLogs(null, null, null, Convert.ToInt64(FeatureTable.PaymentMode),
                        Convert.ToInt64(Activity.Delete), jwt.userid, id, _ipAddress, "User delete Payment Mode", LogActionType.UserLog, jwt.companyid);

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
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.PaymentMode), Convert.ToInt64(Activity.Delete), jwt.userid, 0, _ipAddress, "Delete PaymentMode", LogActionType.Exception, jwt.companyid);

                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpPut("updatePaymentMode")]
        public async Task<IActionResult> UpdatePaymentMode([FromBody] GEN_tblPaymentMode request)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                request.CompanyID = jwt.companyid;
                request.ModifiedUserID = jwt.userid;

                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.PaymentMode), Convert.ToInt64(Activity.Edit), jwt.roleid))
                {
                    int result = await paymentModeRepository.updatePaymentMode(request);
                    if (result > 0)
                    {
                        base.objgeneral.InsertSystemLogs(request, null, null, Convert.ToInt64(FeatureTable.PaymentMode),
                            Convert.ToInt64(Activity.Edit), jwt.userid, request.PaymentModeID, _ipAddress, "User update Payment Mode", LogActionType.UserLog, jwt.companyid);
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
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.PaymentMode), Convert.ToInt64(Activity.Edit), jwt.userid, request.PaymentModeID, _ipAddress, "UpdatePaymentMode", LogActionType.Exception, jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }
        [Authorize]
        [HttpPost("createPaymentMode")]
        public async Task<IActionResult> CreatePaymentMode([FromBody] GEN_tblPaymentMode request)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                request.CompanyID = jwt.companyid;
                request.ModifiedUserID = jwt.userid;

                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.PaymentMode), Convert.ToInt64(Activity.Create), jwt.roleid))
                {
                    if (string.IsNullOrWhiteSpace(request.PaymentModeName))
                    {
                        return SetApiResponse(AppMessages.Error, StatusCodes.Status400BadRequest, null, "Payment Mode name cannot be empty.");
                    }
                    long result = await paymentModeRepository.createPaymentMode(request);
                    if (result > 0)
                    {
                        base.objgeneral.InsertSystemLogs(request, null, null, Convert.ToInt64(FeatureTable.PaymentMode),
                            Convert.ToInt64(Activity.Create), jwt.userid, 0, _ipAddress, "User create Payment Mode", LogActionType.UserLog, jwt.companyid);
                        return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Insert);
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
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.PaymentMode), Convert.ToInt64(Activity.Create), jwt.userid, request.PaymentModeID, _ipAddress, "CreatePaymentMode", LogActionType.Exception, jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        #endregion

    }
}
