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
    public class PaymentTermsController : BaseController<PaymentModeRepository>
    {
        private readonly PaymentTermsRepository paymentTermsRepository;

        public PaymentTermsController(
        clsGeneralFunction general,
        IHttpContextAccessor httpContextAccessor,
        PaymentTermsRepository _paymentTermsRepository)
        : base(general, httpContextAccessor)
        {
            paymentTermsRepository = _paymentTermsRepository;
        }

        #region -------------------Payment Terms----------------------------
        [Authorize]
        [HttpPost("getPaymentTerms")]
        public async Task<IActionResult> GetPaymentTerms([FromBody] PaymentTermFilter filter)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.PaymentTerm), Convert.ToInt64(Activity.View), jwt.roleid))
                {
                    var result = await paymentTermsRepository.getPaymentTerms(jwt.companyid, filter);
                    if (filter?.isCreateLog != false)
                    {
                        base.objgeneral.InsertSystemLogs(null, null, null, Convert.ToInt64(FeatureTable.PaymentTerm),
                            Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "User Get Payment Terms", LogActionType.UserLog, jwt.companyid);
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
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.PaymentTerm), Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "Get Payment Terms", LogActionType.Exception, jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }


        [Authorize]
        [HttpGet("getPaymentTerm/{id}")]
        public async Task<IActionResult> GetPaymentTermById(long id)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.PaymentTerm), Convert.ToInt64(Activity.View), jwt.roleid))
                {
                    var result = await paymentTermsRepository.GetPaymentTermById(id);
                    if (result != null)
                    {
                        base.objgeneral.InsertSystemLogs(result, null, null, Convert.ToInt64(FeatureTable.Projects),
                            Convert.ToInt64(Activity.View), jwt.userid, id, _ipAddress, "User Get Payment Terms", LogActionType.UserLog, jwt.companyid);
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
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.PaymentTerm), Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "GetPaymentTermById", LogActionType.Exception, jwt.companyid);

                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpDelete("deletePaymentTerm")]
        public async Task<IActionResult> DeletePaymentTerm([FromBody] DeletePaymentTermRequest req)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.PaymentTerm), Convert.ToInt64(Activity.Delete), jwt.roleid))
                {
                    string res = objgeneral.CheckDeleteValidation("PaymentTermID", req.paymentTermId, TableNameEnum.GEN_tblPaymentTerm.ToString());
                    if (res == "")
                    {
                        int result = await paymentTermsRepository.DeletePaymentTerm(req.paymentTermId);
                        if (result > 0)
                        {
                            base.objgeneral.InsertSystemLogs(null, null, null, Convert.ToInt64(FeatureTable.PaymentTerm),
                            Convert.ToInt64(Activity.Delete), jwt.userid, req.paymentTermId, _ipAddress, "User Delete Payment Terms", LogActionType.UserLog, jwt.companyid);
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
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.PaymentTerm), Convert.ToInt64(Activity.Delete), jwt.userid, 0, _ipAddress, "Delete Payment Term", LogActionType.Exception, jwt.companyid);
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
                    int result = await paymentTermsRepository.DeleteMultiplePaymentTerm(req.Ids);
                    if (result > 0)
                    {
                        foreach (var id in req.Ids)
                        {
                            base.objgeneral.InsertSystemLogs(null, null, null, Convert.ToInt64(FeatureTable.PaymentTerm),
                        Convert.ToInt64(Activity.Delete), jwt.userid, id, _ipAddress, "User delete Payment Term", LogActionType.UserLog, jwt.companyid);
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
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.PaymentTerm), Convert.ToInt64(Activity.Delete), jwt.userid, 0, _ipAddress, "Delete PaymentMode", LogActionType.Exception, jwt.companyid);

                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }


        [Authorize]
        [HttpPut("updatePaymentTerm")]
        public async Task<IActionResult> UpdatePaymentTerm([FromBody] GEN_tblPaymentTerm request)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {

                request.CompanyID = jwt.companyid;
                request.ModifiedUserID = jwt.userid;

                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.PaymentTerm), Convert.ToInt64(Activity.Edit), jwt.roleid))
                {
                    int result = await paymentTermsRepository.updatePaymentTerm(request);
                    if (result > 0)
                    {
                        base.objgeneral.InsertSystemLogs(request, null, null, Convert.ToInt64(FeatureTable.PaymentTerm),
                            Convert.ToInt64(Activity.Edit), jwt.userid, 0, _ipAddress, "User update Payment Terms", LogActionType.UserLog, jwt.companyid);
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
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.PaymentTerm), Convert.ToInt64(Activity.Edit), jwt.userid, request.PaymentTermID, _ipAddress, "UpdatePaymentTerm", LogActionType.Exception, jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpPost("createPaymentTerm")]
        public async Task<IActionResult> CreatePaymentTerm([FromBody] GEN_tblPaymentTerm request)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                request.CompanyID = jwt.companyid;
                request.CreatedUserID = jwt.userid;

                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.PaymentTerm), Convert.ToInt64(Activity.Create), jwt.roleid))
                {
                    if (string.IsNullOrWhiteSpace(request.PaymentTermName))
                    {
                        return SetApiResponse(AppMessages.Error, StatusCodes.Status400BadRequest, null, "Payment Term name cannot be empty.");
                    }
                    long result = await paymentTermsRepository.createPaymentTerm(request);
                    if (result > 0)
                    {
                        base.objgeneral.InsertSystemLogs(request, null, null, Convert.ToInt64(FeatureTable.PaymentTerm),
                            Convert.ToInt64(Activity.Create), jwt.userid, 0, _ipAddress, "User create Payment Terms", LogActionType.UserLog, jwt.companyid);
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
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.PaymentTerm), Convert.ToInt64(Activity.Create), jwt.userid, request.PaymentTermID, _ipAddress, "Create Payment Term", LogActionType.Exception, jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        #endregion
    }
}
