using System.Threading.Tasks;
using BL_DLL.Controller;
using BL_DLL.Controller.Configuration;
using BL_DLL.Controller.GeneralLedger;
using BL_DLL.General;
using ERP_BLL.Classes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using MODELS_DLL.Data;
using MODELS_DLL.Models;
using Org.BouncyCastle.Ocsp;
using static CoreAngular.Server.Controllers.GeneralController;
using static ERP_BLL.Classes.clsGeneralFunction;


namespace CoreAngular.Server.Controllers
{
    [Authorize]
    [ApiController]
    [Route("Client/[controller]")]
    [EnableCors("AllowAngularDevOrigin")]
    public class ChartOfAccountController : BaseController<ChartOfAccountRepository>
    {
        private readonly ChartOfAccountRepository coaRepository;
        public ChartOfAccountController(
        clsGeneralFunction general,
        IHttpContextAccessor httpContextAccessor,
        ChartOfAccountRepository _taxRepository)
        : base(general, httpContextAccessor)
        {
            coaRepository = _taxRepository;
        }

        [Authorize]
        [HttpPost("getCOAByAccountType")]
        public async Task<IActionResult> getCOAByAccountType([FromBody] COARequest req)
        {
            JWTReturnResponse response = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.ChartOfAccount), Convert.ToInt64(Activity.View), response.roleid))
                {
                    var result = await coaRepository.GetCOAByType(response.companyid, req.AccountType, req.AccountNature);
                    return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Fetch);
                }
                else
                {
                    return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status401Unauthorized, null, AppMessages.NoFetchRight);
                }
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.ChartOfAccount), Convert.ToInt64(Activity.View), response.userid, 0, _ipAddress, "getCOAByAccountType", "EX", response.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpPost("getChartOfAccounts")]
        public async Task<IActionResult> GetChartOfAccounts([FromBody] ChartOfAccountFilter filter)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.ChartOfAccount), Convert.ToInt64(Activity.View), jwt.roleid))
                {
                    var result = await coaRepository.getChartOfAccounts(jwt.companyid, filter);
                    if (filter?.isCreateLog != false)
                    {
                        objgeneral.InsertSystemLogs(null, null, null, Convert.ToInt64(FeatureTable.ChartOfAccount),
                        Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "User Get ChartOfAccount", LogActionType.UserLog, jwt.companyid);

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
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.ChartOfAccount), Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "GetChartOfAccounts", "EX", jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }


        [HttpGet("get-by-category")]
        public async Task<IActionResult> GetChartOfAccountsByCategory([FromQuery] long accountCategoryId)
        {
            JWTReturnResponse response = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.ChartOfAccount), Convert.ToInt64(Activity.View), response.roleid))
                {

                    var result = await Task.Run(() =>
                    coaRepository.GetChartOfAccountsByCategory(accountCategoryId, response.companyid)
                    );
                    return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Fetch);
                }
                else
                {
                    return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status401Unauthorized, null, AppMessages.NoFetchRight);
                }
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.ChartOfAccount), Convert.ToInt64(Activity.View), response.userid, 0, _ipAddress, "GetChartOfAccountsByCategory", "EX", response.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }


        [HttpPost("create")]
        public async Task<IActionResult> CreateChartOfAccount([FromBody] GL_ChartOfAccount request)
        {
            JWTReturnResponse response = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                request.CompanyID = response.companyid;
                request.CreatedUserID = response.userid;
                request.ModifiedUserID = response.userid;

                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.ChartOfAccount), Convert.ToInt64(Activity.Create), response.roleid))
                {
                    long result = await coaRepository.CreateChartOfAccount(request);
                    if (result == 0)
                    {
                        return SetApiResponse(AppMessages.Duplicate, StatusCodes.Status400BadRequest, null, AppMessages.DuplicateFound);
                    }
                    else
                    if (result == 1)
                    {
                        return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Insert);
                    }
                    else
                    {
                        return SetApiResponse(AppMessages.NotFound, StatusCodes.Status400BadRequest, null, AppMessages.NotFound);
                    }
                }
                else
                {
                    return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status401Unauthorized, null, AppMessages.NoCreateRight);
                }
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.ChartOfAccount), Convert.ToInt64(Activity.Create), response.userid, request.AccountID, _ipAddress, "CreateChartOfAccount", "EX", response.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [HttpPut("update")]
        public async Task<IActionResult> UpdateChartOfAccount([FromBody] GL_ChartOfAccount request)
        {
            JWTReturnResponse response = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                request.CompanyID = response.companyid;
                request.ModifiedUserID = response.userid;

                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.ChartOfAccount), Convert.ToInt64(Activity.Edit), response.roleid))
                {
                    int result = await coaRepository.UpdateChartOfAccount(request);
                    if (result == -1)
                    {
                        return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Update);
                    }
                    else
                    {
                        return SetApiResponse(AppMessages.Error, StatusCodes.Status400BadRequest, null, AppMessages.Error);
                    }
                }
                else
                {
                    return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status401Unauthorized, null, AppMessages.NoUpdateRight);
                }
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.ChartOfAccount), Convert.ToInt64(Activity.Edit), response.userid, request.AccountID, _ipAddress, "UpdateChartOfAccount", "EX", response.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [HttpDelete("delete/{id:long}")]
        public async Task<IActionResult> DeleteChartOfAccount(long id)
        {
            JWTReturnResponse response = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.ChartOfAccount), Convert.ToInt64(Activity.Delete), response.roleid))
                {
                    string res = objgeneral.CheckDeleteValidation("AccountID", id, TableNameEnum.GL_ChartOfAccount.ToString());
                    if (res == "")
                    {
                        int result = await coaRepository.DeleteChartOfAccount(id);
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
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.ChartOfAccount), Convert.ToInt64(Activity.Delete), response.userid, 0, _ipAddress, "DeleteChartOfAccount", "EX", response.companyid);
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
                    Convert.ToInt64(FeatureTable.ChartOfAccount),
                    Convert.ToInt64(Activity.Delete),
                    jwt.roleid))
                {
                    return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status401Unauthorized, null, AppMessages.NoDeleteRight);
                }

                foreach (var id in req.Ids)
                {
                    string validationMsg = objgeneral.CheckDeleteValidation("AccountID", id, TableNameEnum.GL_ChartOfAccount.ToString());
                    if (string.IsNullOrEmpty(validationMsg))
                    {
                        var result = await coaRepository.DeleteChartOfAccount(id);
                        if (result > 0)
                        {
                            deletedIds.Add(id);
                            objgeneral.InsertSystemLogs(null, null, null, Convert.ToInt64(FeatureTable.ChartOfAccount),
                                Convert.ToInt64(Activity.Delete), jwt.userid, id, _ipAddress, "User Delete ChartOfAccount", LogActionType.UserLog, jwt.companyid);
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
                    Convert.ToInt64(FeatureTable.ChartOfAccount), Convert.ToInt64(Activity.Delete),
                    jwt.userid, req.Ids.FirstOrDefault(), _ipAddress, "DeleteMultipleChartOfAccount",
                    LogActionType.Exception, jwt.companyid);

                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpGet("generate-account-code")]
        public IActionResult GenerateAccountCode([FromQuery] long parentAccountId)
        {
            JWTReturnResponse response = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.Projects), Convert.ToInt64(Activity.Create), response.roleid))
                {
                    var result = coaRepository.GenerateAccountCode(parentAccountId, response.companyid);
                    if (result != null)
                    {
                        return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result.Result, AppMessages.Generate);
                    }
                    else
                    {
                        return SetApiResponse(AppMessages.NotFound, StatusCodes.Status404NotFound, null, AppMessages.NotFound);
                    }
                }
                else
                {
                    return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status401Unauthorized, null, AppMessages.NoGenerateRight);
                }
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.ChartOfAccount), Convert.ToInt64(Activity.Create), response.userid, 0, _ipAddress, "GenerateAccountCode", "EX", response.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        public class COARequest
        {
            public string AccountType { get; set; }
            public string AccountNature { get; set; }
        }

        public class ChartOfAccount
        {
            public string AccountCode { get; set; }
            public string AccountName { get; set; }
            public string AccountType { get; set; }
            public string ParentAccount { get; set; }
            public string ChartOfAccountId { get; set; }
        }
    }
}
