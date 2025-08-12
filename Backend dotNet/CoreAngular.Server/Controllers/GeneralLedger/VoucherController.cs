using BL_DLL.Controller.GeneralLedger;
using BL_DLL.General;
using BL_DLL.GeneralRepo;
using ERP_BLL.Classes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using static ERP_BLL.Classes.clsGeneralFunction;
using static CoreAngular.Server.Controllers.GeneralController;
using MODELS_DLL.Models;

namespace CoreAngular.Server.Controllers.GeneralLedger
{
    [ApiController]
    [Route("Client/[controller]")]
    [EnableCors("AllowAngularDevOrigin")]
    public class VoucherController : BaseController<VoucherRepository>
    {
        private readonly VoucherRepository voucherRepository;
        private readonly ClosingRepository closingRepository;
        public VoucherController(
        clsGeneralFunction general,
        IHttpContextAccessor httpContextAccessor,
        VoucherRepository _voucherRepository,
        ClosingRepository _closingRepository)
        : base(general, httpContextAccessor)
        {
            voucherRepository = _voucherRepository;
            closingRepository = _closingRepository;
        }

        #region -------------------------- VoucherType--------------------
        [Authorize]
        [HttpPost("getVoucherTypes")]
        public async Task<IActionResult> GetVoucherTypes([FromBody] VoucherTypeFilter filter)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.VoucherType), Convert.ToInt64(Activity.View), jwt.roleid))
                {
                    var result = await voucherRepository.GetVoucherTypes(jwt.companyid, jwt.userid, filter);
                    if (filter?.isCreateLog != false)
                    {
                        base.objgeneral.InsertSystemLogs(result, null, null, Convert.ToInt64(FeatureTable.VoucherType),
                        Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "User View Voucher Type", LogActionType.UserLog, jwt.companyid);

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
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.VoucherType), Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "GetVoucherTypes", "EX", jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        //[Authorize]
        //[HttpGet("getAllVoucherTypes/{active?}/{PageNumber?}/{RecordCount?}/{log?}")]
      //  public async Task<IActionResult> GetAllVoucherTypes(bool? active, int? PageNumber, int? RecordCount, bool? log)
     //   {
           // JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
          //  try
         //   {
            //    if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.VoucherType), Convert.ToInt64(Activity.View), jwt.roleid))
            //    {
               ///     var result = await voucherRepository.GetVoucherTypes(jwt.companyid, 0, active, PageNumber, RecordCount);
                //    return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Fetch);
              //  }
              //  else
              //  {
              //      return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status401Unauthorized, null, AppMessages.NoFetchRight);
              //  }
          //  }
          //  catch (Exception ex)
           // {
           //     objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.VoucherType), Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "GetVoucherTypes", "EX", jwt.companyid);
            //    return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
           // }
        //}

        [Authorize]
        [HttpGet("getVoucherTypesByUserID")]
        public async Task<IActionResult> getVoucherTypesByUserID()
        {
            JWTReturnResponse response = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.VoucherType), Convert.ToInt64(Activity.View), response.roleid))
                {
                    var result = await voucherRepository.getVoucherTypesByUserID(response.userid, response.companyid);
                    return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Fetch);
                }
                else
                {
                    return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status401Unauthorized, null, AppMessages.NoFetchRight);
                }
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.VoucherType), Convert.ToInt64(Activity.View), response.userid, 0, _ipAddress, "getVoucherTypesByUserID",  "EX", response.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpGet("getVoucherType/{id}")]
        public async Task<IActionResult> GetVoucherType(long id)
        {
            JWTReturnResponse response = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.VoucherType), Convert.ToInt64(Activity.View), response.roleid))
                {
                    var result = await voucherRepository.GetVoucherTypeById(id);
                    return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Fetch);
                }
                else
                {
                    return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status401Unauthorized, null, AppMessages.NoFetchRight);
                }
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.VoucherType), Convert.ToInt64(Activity.View), response.userid, 0, _ipAddress, "getVoucherType",  "EX", response.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpGet("getVoucherTypeByUserMapping")]
        public async Task<IActionResult> getVoucherTypeByUserMapping()
        {
            JWTReturnResponse response = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.VoucherType), Convert.ToInt64(Activity.View), response.roleid))
                {
                    var result = await voucherRepository.getVoucherTypeByUserMapping(response.companyid, response.userid);
                    return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Fetch);
                }
                else
                {
                    return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status401Unauthorized, null, AppMessages.NoFetchRight);
                }
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.VoucherType), Convert.ToInt64(Activity.View), response.userid, 0, _ipAddress, "getVoucherTypeByUserMapping",  "EX", response.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpDelete("deleteVoucherType")]
        public async Task<IActionResult> DeleteVoucherType([FromBody] VoucherTypeRequest req)
        {
            JWTReturnResponse response = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.VoucherType), Convert.ToInt64(Activity.Delete), response.roleid))
                {
                    bool isInUse = false;
                    bool results = await objgeneral.CheckIsInUse("VoucherTypeID", req.VoucherTypeID, TableNameEnum.GL_VoucherType.ToString());
                    if (results == true)
                    {
                        isInUse = true;
                    }
                    else
                    {
                        isInUse = false;
                    }
                    if (isInUse == true)
                    {
                        return SetApiResponse(AppMessages.AlreadyInUse, StatusCodes.Status400BadRequest, null, AppMessages.AlreadyInUse);
                    }
                    string res = objgeneral.CheckDeleteValidation("VoucherTypeID", req.VoucherTypeID, TableNameEnum.GL_VoucherType.ToString());
                    if (res == "")
                    {
                        bool result = await voucherRepository.DeleteVoucherType(req.VoucherTypeID);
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
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.VoucherType), Convert.ToInt64(Activity.Delete), response.userid, 0, _ipAddress, "DeleteVoucherType",  "EX", response.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }
        [Authorize]
        [HttpDelete("deleteMultipleVoucherType")]
        public async Task<IActionResult> DeleteMultipleVoucherType([FromBody] DeleteMultipleRequest req)
        {
            var jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            var deletedIds = new List<long>();
            var failedDeletions = new Dictionary<long, string>();

            try
            {
                if (!objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.VoucherType), Convert.ToInt64(Activity.Delete), jwt.roleid))
                {
                    return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status401Unauthorized, null, AppMessages.NoDeleteRight);
                }

                foreach (var id in req.Ids)
                {
                    // Check if record is already in use
                    bool isInUse = await objgeneral.CheckIsInUse("VoucherTypeID", id, TableNameEnum.GL_VoucherType.ToString());
                    if (isInUse)
                    {
                        failedDeletions.Add(id, AppMessages.AlreadyInUse);
                        continue;
                    }

                    // Check validation before delete
                    string validationMsg = objgeneral.CheckDeleteValidation("VoucherTypeID", id, TableNameEnum.GL_VoucherType.ToString());
                    if (string.IsNullOrEmpty(validationMsg))
                    {
                        bool result = await voucherRepository.DeleteVoucherType(id);
                        if (result)
                        {
                            deletedIds.Add(id);
                            objgeneral.InsertSystemLogs(null, null, null, Convert.ToInt64(FeatureTable.VoucherType),
                                Convert.ToInt64(Activity.Delete), jwt.userid, id, _ipAddress, "User Delete VoucherType", LogActionType.UserLog, jwt.companyid);
                        }
                        else
                        {
                            failedDeletions.Add(id, "Not found or failed to delete.");
                        }
                    }
                    else
                    {
                        failedDeletions.Add(id, validationMsg);
                    }
                }

                var responseData = new
                {
                    Deleted = deletedIds,
                    Failed = failedDeletions
                };

                if (deletedIds.Count > 0 && failedDeletions.Count == 0)
                {
                    return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, responseData, AppMessages.Delete);
                }
                else if (deletedIds.Count > 0 && failedDeletions.Count > 0)
                {
                    return SetApiResponse(AppMessages.PartialSuccess, StatusCodes.Status207MultiStatus, responseData, "Some records couldn't be deleted.");
                }
                else
                {
                    return SetApiResponse(AppMessages.NotFound, StatusCodes.Status409Conflict, responseData, "No records deleted.");
                }
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace,
                    Convert.ToInt64(FeatureTable.VoucherType), Convert.ToInt64(Activity.Delete),
                    jwt.userid, req.Ids.FirstOrDefault(), _ipAddress, "DeleteMultipleVoucherType",
                    LogActionType.Exception, jwt.companyid);

                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpPut("updateVoucherType")]
        public async Task<IActionResult> UpdateVoucherType([FromBody] GL_VoucherType request)
        {
            JWTReturnResponse response = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                request.CompanyID = response.companyid;
                request.ModifiedUserID = response.userid;

                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.VoucherType), Convert.ToInt64(Activity.Edit), response.roleid))
                {
                    bool isInUse = false;
                    bool results = await objgeneral.CheckIsInUse("VoucherTypeID", request.VoucherTypeID, TableNameEnum.GL_VoucherType.ToString());
                    if (results == true)
                    {
                        isInUse = true;
                    }
                    else
                    {
                        isInUse = false;
                    }
                    if (isInUse == true)
                    {
                        return SetApiResponse(AppMessages.AlreadyInUse, StatusCodes.Status400BadRequest, null, AppMessages.AlreadyInUse);
                    }
                    string result = await voucherRepository.updateVoucherType(request);
                    if (result == AppMessages.DuplicateVoucherName || result == AppMessages.DuplicateVoucherPrefix)
                    {
                        return SetApiResponse(AppMessages.DuplicateFound, StatusCodes.Status409Conflict, null, result);
                    }
                    else
                    {
                        return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Update);
                    }
                }
                else
                {
                    return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status401Unauthorized, null, AppMessages.NoUpdateRight);
                }
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.VoucherType), Convert.ToInt64(Activity.Edit), response.userid, request.VoucherTypeID, _ipAddress, "UpdateVoucherType",  "EX", response.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpPost("createVoucherType")]
        public async Task<IActionResult> CreateVoucherType([FromBody] GL_VoucherType request)
        {
            JWTReturnResponse response = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                request.CompanyID = response.companyid;
                request.CreatedUserID = response.userid;

                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.VoucherType), Convert.ToInt64(Activity.Create), response.roleid))
                {
                    var result = await voucherRepository.createVoucherType(request);
                    if (result == AppMessages.DuplicateVoucherName || result == AppMessages.DuplicateVoucherPrefix)
                    {
                        return SetApiResponse(AppMessages.DuplicateFound, StatusCodes.Status409Conflict, null, result);
                    }
                    else
                    {
                        return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Update);
                    }
                }
                else
                {
                    return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status401Unauthorized, null, AppMessages.NoCreateRight);
                }
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.VoucherType), Convert.ToInt64(Activity.Create), response.userid, request.VoucherTypeID, _ipAddress, "createVoucherType", "EX", response.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        #endregion

        #region -----------------------Voucher Setup-------------------
        [Authorize]
        [HttpPost("getVouchers")]
        public async Task<IActionResult> GetVouchers([FromBody] VoucherHeadFilter filter)
        {
            JWTReturnResponse response = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.VoucherType), Convert.ToInt64(Activity.View), response.roleid))
                {
                    var result = await voucherRepository.getVouchers(filter, response.companyid);
                    return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Fetch);
                }
                else
                {
                    return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status401Unauthorized, null, AppMessages.NoFetchRight);
                }
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.VoucherType), Convert.ToInt64(Activity.View), response.userid, 0, _ipAddress, "getVoucherTypeByUserMapping", "EX", response.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }


        [HttpPost("getVouchersByVoucherTypeId")]
        public async Task<IActionResult> GetVouchersByVoucherTypeId([FromBody] VoucherTypeRequest req)
        {
            JWTReturnResponse response = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.VoucherType), Convert.ToInt64(Activity.View), response.roleid))
                {
                    var result = await voucherRepository.getVouchersByVoucherTypeId(req.VoucherTypeID, response.companyid, response.userid);
                    return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Fetch);
                }
                else
                {
                    return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status401Unauthorized, null, AppMessages.NoFetchRight);
                }
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.VoucherType), Convert.ToInt64(Activity.View), response.userid, 0, _ipAddress, "getVoucherTypeByUserMapping", "EX", response.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpPost("CreateVoucher")]
        public async Task<IActionResult> CreateVoucher([FromBody] GL_tblVoucherHead request)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                long featureId;
                if(request.VoucherTypeID == 1)//Journel Voucher
                {
                    featureId = Convert.ToInt64(FeatureTable.VoucherHead);
                }
                else if(request.VoucherTypeID == 2 || request.VoucherTypeID == 3)// Payment / Receipt Voucher
                {
                    featureId = Convert.ToInt64(FeatureTable.PaymentRecieptVoucher);
                }

                //Check user has valid User Period Setting
                if (!base.objgeneral.ValidateUserPeriod(jwt.companyid, Convert.ToInt64(FeatureTable.PaymentRecieptVoucher), jwt.userid,request.BranchID, request.VoucherDate))
                {
                    return SetApiResponse(AppMessages.PeriodNotAllowed, StatusCodes.Status422UnprocessableEntity, null, AppMessages.PeriodNotAllowed);
                }

                GL_VoucherType type = await voucherRepository.GetVoucherTypeById(request.VoucherTypeID);
                if (type.VoucherCategory == "47" || type.VoucherCategory == "48")
                {
                    foreach (var item in request.GL_tblVoucherDetails)
                    {
                        if (string.IsNullOrEmpty(item.ChequeNo))
                        {
                            return SetApiResponse(AppMessages.ChequeNoMandatory, StatusCodes.Status400BadRequest, null, AppMessages.ChequeNoMandatory);
                        }
                        if (item.ChequeDate == null)
                        {
                            return SetApiResponse(AppMessages.ChequeDateMandatory, StatusCodes.Status400BadRequest, null, AppMessages.ChequeDateMandatory);
                        }
                    }                    
                }
                request.CompanyID = jwt.companyid;
                request.CreatedUserID = jwt.userid;

                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.VoucherHead), Convert.ToInt64(Activity.Create), jwt.roleid))
                {

                    bool isClosed = await closingRepository.ExistsClosingForTransactionDate(request.VoucherDate, jwt.companyid);

                    if (isClosed)
                    {
                        return SetApiResponse(AppMessages.CloseMonth, StatusCodes.Status409Conflict, null, AppMessages.CloseMonth);
                    }
                    var result = voucherRepository.CreateVoucherEntryWithDetails(request);
                    if (result != null)
                    {
                        return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result.Result, AppMessages.Insert);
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
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.VoucherHead), Convert.ToInt64(Activity.Create), jwt.userid, request.TranID, _ipAddress, "CreateVoucher",  "EX", jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpPut("UpdateVoucher")]
        public async Task<IActionResult> UpdateVoucher([FromBody] GL_tblVoucherHead request)
        {
            JWTReturnResponse response = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                request.CompanyID = response.companyid;
                request.ModifiedUserID = response.userid;

                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.VoucherHead), Convert.ToInt64(Activity.Edit), response.roleid))
                {
                    bool isClosed = await closingRepository.ExistsClosingForTransactionDate(request.VoucherDate, response.companyid);

                    if (isClosed)
                    {
                        return SetApiResponse(AppMessages.CloseMonth, StatusCodes.Status409Conflict, null, AppMessages.CloseMonth);
                    }
                    var result = await voucherRepository.UpdateVoucherWithDetails(request);
                    if (result != null)
                    {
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
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.VoucherHead), Convert.ToInt64(Activity.Edit), response.userid, request.TranID, _ipAddress, "UpdateVoucher", "EX", response.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpDelete("deleteVoucher")]
        public async Task<IActionResult> DeleteVoucher([FromBody] VoucherRequest req)
        {
            JWTReturnResponse response = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.VoucherHead), Convert.ToInt64(Activity.Delete), response.roleid))
                {
                    string res = objgeneral.CheckDeleteValidation("TranID", req.TranID, TableNameEnum.GL_tblVoucherHead.ToString(), TableNameEnum.GL_tblVoucherDetail.ToString());
                    if (res == "")
                    {

                        var record = voucherRepository.getVoucherByVoucherId(req.TranID);
                        bool isClosed = await closingRepository.ExistsClosingForTransactionDate(record.Result.VoucherDate, response.companyid);

                        if (isClosed)
                        {
                            return SetApiResponse(AppMessages.CloseMonth, StatusCodes.Status409Conflict, null, AppMessages.CloseMonth);
                        }
                        bool result = await voucherRepository.DeleteVoucher(req.TranID);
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
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.VoucherHead), Convert.ToInt64(Activity.Delete), response.userid, 0, _ipAddress, "DeleteVoucher",  "EX", response.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }
        [Authorize]
        [HttpDelete("deleteMultiple")]
        public async Task<IActionResult> DeleteMultiple([FromBody] DeleteMultipleRequest req)
        {
            var jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            var deletedIds = new List<long>();
            var failedDeletions = new Dictionary<long, string>();

            try
            {
                if (!objgeneral.CheckFeatureHasActivity(
                    Convert.ToInt64(FeatureTable.VoucherHead),
                    Convert.ToInt64(Activity.Delete),
                    jwt.roleid))
                {
                    return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status401Unauthorized, null, AppMessages.NoDeleteRight);
                }

                foreach (var id in req.Ids)
                {
                    string validationMsg = objgeneral.CheckDeleteValidation("TranID", id, TableNameEnum.GL_tblVoucherHead.ToString(), TableNameEnum.GL_tblVoucherDetail.ToString());
                    if (string.IsNullOrEmpty(validationMsg))
                    {
                        var record = await voucherRepository.getVoucherByVoucherId(id);
                        if (record == null)
                        {
                            failedDeletions.Add(id, "Voucher not found.");
                            continue;
                        }

                        bool isClosed = await closingRepository.ExistsClosingForTransactionDate(record.VoucherDate, jwt.companyid);
                        if (isClosed)
                        {
                            failedDeletions.Add(id, AppMessages.CloseMonth);
                            continue;
                        }

                        bool result = await voucherRepository.DeleteVoucher(id);
                        if (result)
                        {
                            deletedIds.Add(id);
                            objgeneral.InsertSystemLogs(null, null, null,
                                Convert.ToInt64(FeatureTable.VoucherHead),
                                Convert.ToInt64(Activity.Delete), jwt.userid, id,
                                _ipAddress, "User Delete Voucher", LogActionType.UserLog, jwt.companyid);
                        }
                        else
                        {
                            failedDeletions.Add(id, "Not found or failed to delete.");
                        }
                    }
                    else
                    {
                        failedDeletions.Add(id, validationMsg);
                    }
                }

                var responseData = new
                {
                    Deleted = deletedIds,
                    Failed = failedDeletions
                };

                if (deletedIds.Count > 0 && failedDeletions.Count == 0)
                {
                    return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, responseData, AppMessages.Delete);
                }
                else if (deletedIds.Count > 0 && failedDeletions.Count > 0)
                {
                    return SetApiResponse(AppMessages.PartialSuccess, StatusCodes.Status207MultiStatus, responseData, "Some records couldn't be deleted.");
                }
                else
                {
                    return SetApiResponse(AppMessages.NotFound, StatusCodes.Status409Conflict, responseData, "No records deleted.");
                }
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace,
                    Convert.ToInt64(FeatureTable.VoucherHead), Convert.ToInt64(Activity.Delete),
                    jwt.userid, req.Ids.FirstOrDefault(), _ipAddress, "DeleteMultipleVoucher",
                    LogActionType.Exception, jwt.companyid);

                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpDelete("deleteVoucherDetail")]
        public async Task<IActionResult> DeleteVoucherDetail([FromBody] VoucherDetailRequest req)
        {
            JWTReturnResponse response = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.VoucherDetail), Convert.ToInt64(Activity.Delete), response.roleid))
                {
                    string res = objgeneral.CheckDeleteValidation("TranDtlID", req.TranDtlID, TableNameEnum.GL_tblVoucherDetail.ToString());
                    if (res == "")
                    {
                        bool result = await voucherRepository.DeleteVoucherDetail(req.TranDtlID);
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
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.VoucherDetail), Convert.ToInt64(Activity.Delete), response.userid, 0, _ipAddress, "DeleteVoucherDetail",  "EX", response.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpGet("getVoucherNo")]
        public async Task<IActionResult> GetVoucherNumbers()
        {
            ApiResponse apiResponse = new ApiResponse();
            VoucherParamModel voucherParamModel = new VoucherParamModel();
            JWTReturnResponse response = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                bool checkRights = objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.VoucherType), Convert.ToInt64(Activity.View), response.roleid);
                if (checkRights)
                {
                    List<GL_VoucherType> voucherTypes = await voucherRepository.getVoucherTypeByUserMapping(response.companyid, response.roleid);
                    if (voucherTypes.Count() == 0)
                        return Ok(new ApiResponse() { Data = "", Message = "Voucher Types Not Found!", MessageStatus = "NotFound", StatusCode = StatusCodes.Status404NotFound });

                    List<long> voucherTypeIDs = voucherTypes.Select(x => x.VoucherTypeID).ToList();
                    voucherParamModel.pCompanyID = response.companyid;
                    voucherParamModel.pVoucherTypeID = voucherTypeIDs;

                    List<GL_tblVoucherHead> voucherIDs = voucherRepository.GetVoucherIDsByVoucherTypeID(voucherParamModel);

                    if (voucherIDs.Count() > 0)
                        apiResponse = new ApiResponse() { Data = voucherIDs, Message = "Records Found Successfully!", MessageStatus = "Success", StatusCode = StatusCodes.Status200OK };
                    else
                        apiResponse = new ApiResponse() { Data = "", Message = "No Record Found!", MessageStatus = "NotFound", StatusCode = StatusCodes.Status404NotFound };

                }
                else
                {
                    apiResponse = new ApiResponse() { Data = "", Message = "UnAuthoriazed! Contact to Administrator.", MessageStatus = AppMessages.NotAccess, StatusCode = StatusCodes.Status401Unauthorized };
                }
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.VoucherType), Convert.ToInt64(Activity.View), response.userid, 0, _ipAddress, "getVoucherTypeByUserMapping", "EX", response.companyid);
                apiResponse = new ApiResponse() { Data = ex.Message, Message = "Internal Server Error.", MessageStatus = AppMessages.Error, StatusCode = StatusCodes.Status500InternalServerError };
            }

            return Ok(apiResponse);
        }

        #endregion

    }
}
