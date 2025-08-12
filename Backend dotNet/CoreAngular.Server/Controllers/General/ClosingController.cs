using BL_DLL.General;
using BL_DLL.GeneralRepo;
using ERP_BLL.Classes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using MODELS_DLL.Models;
using static CoreAngular.Server.Controllers.GeneralController;
using static ERP_BLL.Classes.clsGeneralFunction;

namespace CoreAngular.Server.Controllers.General
{
    [ApiController]
    [Route("Client/[controller]")]
    [EnableCors("AllowAngularDevOrigin")]
    public class ClosingController : BaseController<ClosingRepository>
    {
        private readonly ClosingRepository closingRepository;

        public ClosingController(
        clsGeneralFunction general,
        IHttpContextAccessor httpContextAccessor,
        ClosingRepository _closingRepository)
        : base(general, httpContextAccessor)
        {
            closingRepository = _closingRepository;
        }
        

        #region -------------------Month Closing Setup---------------------------------
        [Authorize]
        [HttpPost("getClosings")]
        public async Task<IActionResult> GetClosings([FromBody] ClosingFilter filter)
        {
            var jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.MonthClosing), Convert.ToInt64(Activity.View), jwt.roleid))
                {
                    var result = await closingRepository.GetClosing(jwt.companyid, filter);
                    if (filter?.isCreateLog != false)
                    {
                        objgeneral.InsertSystemLogs(null, null, null, Convert.ToInt64(FeatureTable.MonthClosing),
                        Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "User View month closing", LogActionType.UserLog, jwt.companyid);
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
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.MonthClosing),
                    Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "getClosings", LogActionType.Exception, jwt.companyid);

                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }


        [Authorize]
        [HttpGet("getLastClosing")]
        public async Task<IActionResult> GetLastClosing()
        {
            var jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.MonthClosing), Convert.ToInt64(Activity.View), jwt.roleid))
                {
                    var result = await closingRepository.GetLastClosing(jwt.companyid);

                    objgeneral.InsertSystemLogs(null, null, null, Convert.ToInt64(FeatureTable.MonthClosing),
                        Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "User View month closing", LogActionType.UserLog, jwt.companyid);

                    return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Fetch);
                }
                else
                {
                    return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status401Unauthorized, null, AppMessages.NoFetchRight);
                }
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.MonthClosing),
                    Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "getClosings", LogActionType.Exception, jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpGet("getClosingById/{id}")]
        public async Task<IActionResult> GetLastClosingById(long id)
        {
            var jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.MonthClosing), Convert.ToInt64(Activity.View), jwt.roleid))
                {
                    var result = await closingRepository.GetClosingById(id);

                    objgeneral.InsertSystemLogs(null, null, null, Convert.ToInt64(FeatureTable.MonthClosing),
                        Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "User View month closing", LogActionType.UserLog, jwt.companyid);

                    return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Fetch);
                }
                else
                {
                    return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status401Unauthorized, null, AppMessages.NoFetchRight);
                }
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.MonthClosing),
                    Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "get Closings", LogActionType.Exception, jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpPost("createClosing")]
        public async Task<IActionResult> CreateClosing([FromBody] CFG_tblClosing request)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.MonthClosing), Convert.ToInt64(Activity.Create), jwt.roleid))
                {
                    if (string.IsNullOrWhiteSpace(request.ClosingType))
                    {
                        return SetApiResponse(AppMessages.Error, StatusCodes.Status400BadRequest, null, "closing type cannot be empty.");
                    }
                    else if (request.ClosingMonth == 0)
                    {
                        return SetApiResponse(AppMessages.Error, StatusCodes.Status400BadRequest, null, "closing month cannot be empty.");
                    }
                    else if (request.ClosingYear == 0)
                    {
                        return SetApiResponse(AppMessages.Error, StatusCodes.Status400BadRequest, null, "closing year cannot be empty.");
                    }
                    request.CompanyID = jwt.companyid;
                    request.ClosingDate = DateTime.Now;
                    request.CreatedDate = DateTime.Now;
                    request.CreatedUserID = jwt.userid;

                    long result = await closingRepository.CreateClosing(request);
                    if (result == 0)
                    {
                        return SetApiResponse(AppMessages.Duplicate, StatusCodes.Status409Conflict, result, AppMessages.Duplicate);
                    }
                    else if (result > 0)
                    {
                        base.objgeneral.InsertSystemLogs(null, null, null, Convert.ToInt64(FeatureTable.MonthClosing), Convert.ToInt64(Activity.Create), jwt.userid, request.TranID, _ipAddress, "User create month closing.", LogActionType.UserLog, jwt.companyid);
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
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.MonthClosing), Convert.ToInt64(Activity.Create), jwt.userid, 0, _ipAddress, "User Create month closing", LogActionType.Exception, jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpPut("updateClosing")]
        public async Task<IActionResult> UpdateClosing([FromBody] CFG_tblClosing request)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.MonthClosing), Convert.ToInt64(Activity.Edit), jwt.roleid))
                {
                    if (string.IsNullOrWhiteSpace(request.ClosingType))
                    {
                        return SetApiResponse(AppMessages.Error, StatusCodes.Status400BadRequest, null, "closing type cannot be empty.");
                    }
                    request.ModifiedDate = DateTime.Now;
                    request.ModifiedUserID = jwt.userid;

                    bool result = await closingRepository.UpdateClosing(request);
                    if (!result)
                    {
                        return SetApiResponse(AppMessages.Duplicate, StatusCodes.Status409Conflict, result, AppMessages.Duplicate);
                    }
                    else
                    {
                        base.objgeneral.InsertSystemLogs(null, null, null, Convert.ToInt64(FeatureTable.MonthClosing), Convert.ToInt64(Activity.Edit), jwt.userid, request.TranID, _ipAddress, "User create month closing.", LogActionType.UserLog, jwt.companyid);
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
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.MonthClosing), Convert.ToInt64(Activity.Create), jwt.userid, 0, _ipAddress, "User update month closing", LogActionType.Exception, jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpDelete("deleteClosing")]
        public async Task<IActionResult> DeleteClosing([FromBody] long id)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.MonthClosing), Convert.ToInt64(Activity.Delete), jwt.roleid))
                {

                    long result = await closingRepository.DeleteClosing(id);
                    if (result > 0)
                    {
                        base.objgeneral.InsertSystemLogs(null, null, null, Convert.ToInt64(FeatureTable.MonthClosing), Convert.ToInt64(Activity.Delete), jwt.userid, id, _ipAddress, "User delete month closing.", LogActionType.UserLog, jwt.companyid);
                        return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Delete);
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
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.MonthClosing), Convert.ToInt64(Activity.Delete), jwt.userid, 0, _ipAddress, "User deleted month closing", LogActionType.Exception, jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        #endregion

        #region -------------------Year Closing Setup---------------------------------
        [Authorize]
        [HttpGet("getYearClosings")]
        public async Task<IActionResult> GetYearClosings()
        {
            var jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.YearClosing), Convert.ToInt64(Activity.View), jwt.roleid))
                {
                    YearClosingFilter filter = new YearClosingFilter();
                    filter.Active = true;
                    filter.PageSize = 1;
                    filter.PageNumber = 10;
                    var result = await closingRepository.GetYearClosings(jwt.companyid, filter);
                    if (filter?.isCreateLog != false)
                    {
                        objgeneral.InsertSystemLogs(null, null, null, Convert.ToInt64(FeatureTable.YearClosing),
                        Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "User View year closing", LogActionType.UserLog, jwt.companyid);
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
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.YearClosing),
                    Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "get Year Closings", LogActionType.Exception, jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }
        [Authorize]
        [HttpPost("getYearClosings")]
        public async Task<IActionResult> GetYearClosings([FromBody] YearClosingFilter filter)
        {
            var jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.YearClosing), Convert.ToInt64(Activity.View), jwt.roleid))
                {
                    var result = await closingRepository.GetYearClosings(jwt.companyid, filter);

                    objgeneral.InsertSystemLogs(null, null, null, Convert.ToInt64(FeatureTable.YearClosing),
                        Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "User View year closing", LogActionType.UserLog, jwt.companyid);

                    return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Fetch);
                }
                else
                {
                    return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status401Unauthorized, null, AppMessages.NoFetchRight);
                }
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.YearClosing),
                    Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "get Year Closings", LogActionType.Exception, jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }


        [Authorize]
        [HttpGet("getYearClosingById/{id}")]
        public async Task<IActionResult> GetYearClosings(long id)
        {
            var jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.YearClosing), Convert.ToInt64(Activity.View), jwt.roleid))
                {
                    var result = await closingRepository.GetYearClosingById(id);

                    objgeneral.InsertSystemLogs(null, null, null, Convert.ToInt64(FeatureTable.YearClosing),
                        Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "User View year closing", LogActionType.UserLog, jwt.companyid);

                    return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Fetch);
                }
                else
                {
                    return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status401Unauthorized, null, AppMessages.NoFetchRight);
                }
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.YearClosing),
                    Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "get Year Closings", LogActionType.Exception, jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpPost("createYearClosing")]
        public async Task<IActionResult> CreateYearClosing([FromBody] YearClosingRequest request)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.YearClosing), Convert.ToInt64(Activity.Create), jwt.roleid))
                {
                    var result = await closingRepository.CreateYearClosing(request, jwt.companyid, jwt.userid);
                    if (result == "")
                    {
                        return SetApiResponse(AppMessages.Success, StatusCodes.Status400BadRequest, result, AppMessages.NoVoucherForClosing);
                    }
                    else if (result == AppMessages.NoVoucherForClosing)
                    {
                        return SetApiResponse(AppMessages.Success, StatusCodes.Status400BadRequest, result, AppMessages.NoVoucherForClosing);
                    }
                    else if (result != null)
                    {
                        base.objgeneral.InsertSystemLogs(null, null, null, Convert.ToInt64(FeatureTable.YearClosing), Convert.ToInt64(Activity.Create), jwt.userid, request.TranID, _ipAddress, "User create year closing.", LogActionType.UserLog, jwt.companyid);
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
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.YearClosing), Convert.ToInt64(Activity.Create), jwt.userid, 0, _ipAddress, "User Create year closing", LogActionType.Exception, jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpDelete("deleteYearClosing")]
        public async Task<IActionResult> DeleteYearClosing([FromBody] long id)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.YearClosing), Convert.ToInt64(Activity.Delete), jwt.roleid))
                {
                    long result = await closingRepository.DeleteYearClosing(id);
                    if (result == -2)
                    {
                        base.objgeneral.InsertSystemLogs(null, null, null, Convert.ToInt64(FeatureTable.YearClosing), Convert.ToInt64(Activity.Delete), jwt.userid, id, _ipAddress, AppMessages.ClosingLastYear, LogActionType.UserLog, jwt.companyid);
                        return SetApiResponse(AppMessages.ClosingLastYear, StatusCodes.Status400BadRequest, result, AppMessages.ClosingLastYear);
                    }
                    else if (result > 0)
                    {
                        base.objgeneral.InsertSystemLogs(null, null, null, Convert.ToInt64(FeatureTable.YearClosing), Convert.ToInt64(Activity.Delete), jwt.userid, id, _ipAddress, "User delete year closing.", LogActionType.UserLog, jwt.companyid);
                        return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Delete);
                    }
                    else
                    {
                        return SetApiResponse(AppMessages.NotComplete, StatusCodes.Status400BadRequest, result, AppMessages.NotComplete);
                    }

                }
                else
                {
                    return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status401Unauthorized, null, AppMessages.NoCreateRight);
                }
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.YearClosing), Convert.ToInt64(Activity.Delete), jwt.userid, 0, _ipAddress, "User deleted year closing", LogActionType.Exception, jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }
        [Authorize]
        [HttpDelete("deleteMultiple")]
        public async Task<IActionResult> DeleteMultiple([FromBody] DeleteMultipleRequest req)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            var deletedIds = new List<long>();
            var failedDeletions = new Dictionary<long, string>();

            try
            {
                if (!objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.YearClosing), Convert.ToInt64(Activity.Delete), jwt.roleid))
                {
                    return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status401Unauthorized, null, AppMessages.NoDeleteRight);
                }

                foreach (var id in req.Ids)
                {
                    try
                    {
                        long result = await closingRepository.DeleteYearClosing(id);

                        if (result == -2)
                        {
                            objgeneral.InsertSystemLogs(null, null, null, Convert.ToInt64(FeatureTable.YearClosing),
                                Convert.ToInt64(Activity.Delete), jwt.userid, id, _ipAddress,
                                AppMessages.ClosingLastYear, LogActionType.UserLog, jwt.companyid);

                            failedDeletions.Add(id, AppMessages.ClosingLastYear);
                        }
                        else if (result > 0)
                        {
                            deletedIds.Add(id);
                            objgeneral.InsertSystemLogs(null, null, null, Convert.ToInt64(FeatureTable.YearClosing),
                                Convert.ToInt64(Activity.Delete), jwt.userid, id, _ipAddress,
                                "User deleted year closing", LogActionType.UserLog, jwt.companyid);
                        }
                        else
                        {
                            failedDeletions.Add(id, AppMessages.NotComplete);
                        }
                    }
                    catch (Exception innerEx)
                    {
                        objgeneral.InsertSystemLogs("", null, innerEx + innerEx.StackTrace,
                            Convert.ToInt64(FeatureTable.YearClosing), Convert.ToInt64(Activity.Delete),
                            jwt.userid, id, _ipAddress, "DeleteYearClosing", LogActionType.Exception, jwt.companyid);

                        failedDeletions.Add(id, "Exception occurred while deleting.");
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
                    Convert.ToInt64(FeatureTable.YearClosing), Convert.ToInt64(Activity.Delete),
                    jwt.userid, req.Ids.FirstOrDefault(), _ipAddress, "DeleteMultipleYearClosing",
                    LogActionType.Exception, jwt.companyid);

                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        #endregion

    }


}
