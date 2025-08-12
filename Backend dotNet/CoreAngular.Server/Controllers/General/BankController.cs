using System.Management;
using System.Threading.Tasks;
using BL_DLL.Controller.Configuration;
using BL_DLL.General;
using BL_DLL.GeneralRepo;
using DocumentFormat.OpenXml.Wordprocessing;
using ERP_BLL.Classes;
using FastReport.Utils;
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
    public class BankController : BaseController<BankRepository>
    {
        private readonly BankRepository bankRepository;

        public BankController(
        clsGeneralFunction general,
        IHttpContextAccessor httpContextAccessor,
        BankRepository _bankRepository)
        : base(general, httpContextAccessor)
        {
            bankRepository = _bankRepository;
        }
        

        #region -------------------Bank Setup---------------------------------
        [Authorize]
        [HttpPost("getBanks")]
        public async Task<IActionResult> GetBanks([FromBody] BankFilter filter)
        {
            var jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.Bank), Convert.ToInt64(Activity.View), jwt.roleid))
                {
                    var result = await bankRepository.GetBanks(jwt.companyid, filter);
                    if (filter?.isCreateLog != false)
                    {
                        objgeneral.InsertSystemLogs(null, null, null, Convert.ToInt64(FeatureTable.Bank),
                            Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "User View Banks", LogActionType.UserLog, jwt.companyid);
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
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.Bank),
                    Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "Get Banks", LogActionType.Exception, jwt.companyid);

                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }


        [Authorize]
        [HttpGet("getBank/{id}")]
        public async Task<IActionResult> GetBankById(long id)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.Bank), Convert.ToInt64(Activity.View), jwt.roleid))
                {
                    var result = await bankRepository.GetBankById(id);
                    objgeneral.InsertSystemLogs(result, null, null, Convert.ToInt64(FeatureTable.Bank), Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "User view the Bank", LogActionType.UserLog, jwt.companyid);

                    if (result != null)
                    {
                        return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Fetch);
                    }
                    else
                    {
                        return SetApiResponse(AppMessages.NotFound, StatusCodes.Status404NotFound, null, AppMessages.NotFound);
                    }
                }
                else
                {
                    return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status401Unauthorized, null, AppMessages.NoFetchRight);
                }
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.Bank), Convert.ToInt64(Activity.View), jwt.userid, id, _ipAddress, "User Get Bank By Id", LogActionType.Exception, jwt.companyid);
                return SetApiResponse("Error", StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpDelete("deleteBank")]
        public async Task<IActionResult> DeleteBank([FromBody] DeleteBankRequest req)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.Bank), Convert.ToInt64(Activity.Delete), jwt.roleid))
                {
                    string res = objgeneral.CheckDeleteValidation("BankId", req.bankId, TableNameEnum.GEN_tblBank.ToString());
                    if (res == "")
                    {
                        var bankId = req.bankId;
                        int result = await bankRepository.DeleteBank(req.bankId);
                        if (result > 0)
                        {
                            objgeneral.InsertSystemLogs(null, null, null, Convert.ToInt64(FeatureTable.Bank),
                            Convert.ToInt64(Activity.Delete), jwt.userid, bankId, _ipAddress, "User Delete Banks", LogActionType.UserLog, jwt.companyid);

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
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.Bank), Convert.ToInt64(Activity.Delete), jwt.userid, req.bankId, _ipAddress, "Delete Bank", LogActionType.Exception, jwt.companyid);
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
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.Bank), Convert.ToInt64(Activity.Delete), jwt.roleid))
                {
                    //string res = objgeneral.CheckDeleteValidation("BankId", req.bankId, TableNameEnum.GEN_tblBank.ToString());

                    //if (res == "")
                    //{
                    int result = await bankRepository.DeleteMultipleBank(req.Ids);
                    if (result > 0)
                    {
                        foreach (var bank in req.Ids)
                        {
                            objgeneral.InsertSystemLogs(null, null, null, Convert.ToInt64(FeatureTable.Bank),
                        Convert.ToInt64(Activity.Delete), jwt.userid, bank, _ipAddress, "User Delete Banks", LogActionType.UserLog, jwt.companyid);
                        }
                        return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Delete);
                    }
                    else
                    {
                        return SetApiResponse(AppMessages.NotFound, StatusCodes.Status404NotFound, null, AppMessages.NotFound);
                    }
                    //}
                    //else
                    //{

                    //}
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

                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.Bank), Convert.ToInt64(Activity.Delete), jwt.userid, req.Ids.First(), _ipAddress, "Delete Bank", LogActionType.Exception, jwt.companyid);

                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpPut("updateBank")]
        public async Task<IActionResult> UpdateBank([FromBody] GEN_tblBank request)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                request.CompanyID = jwt.companyid;
                request.ModifiedUserID = jwt.userid;

                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.Bank), Convert.ToInt64(Activity.Edit), jwt.roleid))
                {
                    int result = await bankRepository.updateBank(request);
                    if (result > 0)
                    {
                        objgeneral.InsertSystemLogs(request, null, null, Convert.ToInt64(FeatureTable.Bank),
                            Convert.ToInt64(Activity.Edit), jwt.userid, request.BankID, _ipAddress, "User Update Banks", LogActionType.UserLog, jwt.companyid);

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
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.Bank), Convert.ToInt64(Activity.Edit), jwt.userid, request.BankID, _ipAddress, "User Update the Bank", LogActionType.Exception, jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }
        [Authorize]
        [HttpPost("createBank")]
        public async Task<IActionResult> CreateBank([FromBody] GEN_tblBank request)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                request.CompanyID = jwt.companyid;
                request.CreatedUserID = jwt.userid;

                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.Bank), Convert.ToInt64(Activity.Create), jwt.roleid))
                {
                    if (string.IsNullOrWhiteSpace(request.BankName))
                    {
                        return SetApiResponse(AppMessages.Error, StatusCodes.Status400BadRequest, null, "Bank name cannot be empty.");
                    }
                    long result = await bankRepository.createBank(request);
                    if (result > 0)
                    {
                        objgeneral.InsertSystemLogs(request, null, null, Convert.ToInt64(FeatureTable.Bank),
                            Convert.ToInt64(Activity.Create), jwt.userid, 0, _ipAddress, "User Create Banks", LogActionType.UserLog, jwt.companyid);

                        return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, "bank created.");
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
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.Bank), Convert.ToInt64(Activity.Create), jwt.userid, 0, _ipAddress, "User Create a Bank", LogActionType.Exception, jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        #endregion
    }
}
