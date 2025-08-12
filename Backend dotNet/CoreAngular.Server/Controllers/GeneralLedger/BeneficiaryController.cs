using System.Threading.Tasks;
using BL_DLL.Controller.Configuration;
using BL_DLL.Controller.GeneralLedger;
using BL_DLL.General;
using ERP_BLL.Classes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using MODELS_DLL.Models;
using static CoreAngular.Server.Controllers.GeneralController;
using static ERP_BLL.Classes.clsGeneralFunction;

namespace CoreAngular.Server.Controllers.GeneralLedger
{

    [ApiController]
    [Route("Client/[controller]")]
    [EnableCors("AllowAngularDevOrigin")]
    public class BeneficiaryController : BaseController<BeneficiaryRepository>
    {
        private readonly BeneficiaryRepository beneficiaryRepository;
        public BeneficiaryController(
        ILogger<BeneficiaryRepository> logger,
        IConfiguration configuration,
        clsGeneralFunction general,
        IHttpContextAccessor httpContextAccessor,
        BeneficiaryRepository _beneficiaryRepository)
        : base(general, httpContextAccessor)
        {
            beneficiaryRepository = _beneficiaryRepository;
        }

        #region -------------------Beneficiary Setup---------------------------------
        [Authorize]
        [HttpPost("getBeneficiaries")]
        public async Task<IActionResult> GetBeneficiaries([FromBody] BeneficiaryFilter filter)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.Beneficiary), Convert.ToInt64(Activity.View), jwt.roleid))
                {
                    var result = await beneficiaryRepository.GetBeneficiaries(jwt.companyid, filter);
                    if (filter?.isCreateLog != false)
                    {
                        objgeneral.InsertSystemLogs(null, null, null, Convert.ToInt64(FeatureTable.Beneficiary),
                        Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "User Get Beneficiary",LogActionType.UserLog, jwt.companyid);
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
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.Beneficiary),
                    Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "GetBeneficiary", "EX", jwt.companyid);
                return SetApiResponse("Error", StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpGet("getGetBeneficiary/{id}")]
        public async Task<IActionResult> GetGetBeneficiaryById(long id)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.Beneficiary), Convert.ToInt64(Activity.View), jwt.roleid))
                {
                    var result = await Task.Run(() => beneficiaryRepository.GetBeneficiaryById(id));
                    if (result != null)
                    {
                        objgeneral.InsertSystemLogs(result, null, null, Convert.ToInt64(FeatureTable.Beneficiary),
                        Convert.ToInt64(Activity.View), jwt.userid, result.BeneficiaryID, _ipAddress, "User View Beneficiary", "UL", jwt.companyid);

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
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.Beneficiary), Convert.ToInt64(Activity.View), jwt.userid, id, _ipAddress, "GetBeneficiaryById", "EX", jwt.companyid);
                return SetApiResponse("Error", StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpDelete("deleteBeneficiary")]
        public async Task<IActionResult> DeleteBeneficiary([FromBody] DeleteBeneficiaryRequest req)
        {
            JWTReturnResponse response = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.Beneficiary), Convert.ToInt64(Activity.Delete), response.roleid))
                {
                    string res = objgeneral.CheckDeleteValidation("BeneficiaryID", req.BeneficiaryId, TableNameEnum.GL_tblBeneficiary.ToString());
                    if (res == "")
                    {
                        var result = await beneficiaryRepository.DeleteBeneficiary(req.BeneficiaryId);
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
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.Beneficiary), Convert.ToInt64(Activity.Delete), response.userid, req.BeneficiaryId, _ipAddress, "DeleteBeneficiary", "EX", response.companyid);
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
                    Convert.ToInt64(FeatureTable.Beneficiary),
                    Convert.ToInt64(Activity.Delete),
                    jwt.roleid))
                {
                    return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status401Unauthorized, null, AppMessages.NoDeleteRight);
                }

                foreach (var id in req.Ids)
                {
                    string validationMsg = objgeneral.CheckDeleteValidation("BeneficiaryID", id, TableNameEnum.GL_tblBeneficiary.ToString());
                    if (string.IsNullOrEmpty(validationMsg))
                    {
                        var result = await beneficiaryRepository.DeleteBeneficiary(id);
                        if (result > 0)
                        {
                            deletedIds.Add(id);
                            objgeneral.InsertSystemLogs(null, null, null, Convert.ToInt64(FeatureTable.Beneficiary),
                                Convert.ToInt64(Activity.Delete), jwt.userid, id, _ipAddress, "User Delete Beneficiary", LogActionType.UserLog, jwt.companyid);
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
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.Beneficiary), Convert.ToInt64(Activity.Delete), jwt.userid, req.Ids.FirstOrDefault(), _ipAddress, "DeleteBeneficiary", LogActionType.Exception, jwt.companyid);

                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }


        [Authorize]
        [HttpPut("updateBeneficiary")]
        public async Task<IActionResult> UpdateBeneficiary([FromBody] GL_tblBeneficiary request)
        {
            JWTReturnResponse response = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                request.CompanyID = response.companyid;

                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.Beneficiary), Convert.ToInt64(Activity.Edit), response.roleid))
                {
                    int result = await beneficiaryRepository.updateBeneficiary(request);
                    if (result > 0)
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
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.Beneficiary), Convert.ToInt64(Activity.Edit), response.userid, request.BeneficiaryID, _ipAddress, "UpdateBeneficiary", "EX", response.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }
        [Authorize]
        [HttpPost("createBeneficiary")]
        public async Task<IActionResult> createBeneficiary([FromBody] GL_tblBeneficiary request)
        {
            JWTReturnResponse response = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                request.CompanyID = response.companyid;


                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.Beneficiary), Convert.ToInt64(Activity.Create), response.roleid))
                {
                    long result = await beneficiaryRepository.createBeneficiary(request);
                    if (result > 0)
                    {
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
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.Beneficiary), Convert.ToInt64(Activity.Create), response.userid, 0, _ipAddress, "createBeneficiary", "EX", response.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        #endregion
    }
    public class DeleteBeneficiaryRequest
    {
        public long BeneficiaryId { get; set; }
    }
}
