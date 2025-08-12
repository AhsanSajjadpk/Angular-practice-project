using System.Text;
using BL_DLL.Controller;
using BL_DLL.General;
using ERP_BLL.Classes;
using ExcelDataReader;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using MODELS_DLL.Models;
using static CoreAngular.Server.Controllers.GeneralController;
using static ERP_BLL.Classes.clsGeneralFunction;

namespace CoreAngular.Server.Controllers
{
    [Authorize]
    [ApiController]
    [Route("Client/[controller]")]
    [EnableCors("AllowAngularDevOrigin")]
    public class CostCenterController : BaseController<CostCenterRepository>
    {
        private readonly CostCenterRepository costCenterRepository;
        public CostCenterController(
        clsGeneralFunction general,
        IHttpContextAccessor httpContextAccessor,
        CostCenterRepository _costCenterRepository)
        : base(general, httpContextAccessor)
        {
            costCenterRepository = _costCenterRepository;
        }

        [Authorize]
        [HttpPost("getCostCenterByType")]
        public async Task<IActionResult> getCostCenterByType([FromBody] CostCenterRequest req)
        {
            JWTReturnResponse response = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.CostCenter), Convert.ToInt64(Activity.View), response.roleid))
                {
                    var result = await costCenterRepository.GetCostCenterByType(response.companyid, req.CostCenterType);
                    return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Fetch);
                }
                else
                {
                    return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status401Unauthorized, null, AppMessages.NoFetchRight);
                }
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.CostCenter), Convert.ToInt64(Activity.View), response.userid, 0, _ipAddress, "getCostCenterByType", "EX", response.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }
        [Authorize]
        [HttpPost("get")]
        public async Task<IActionResult> GetCostCenters([FromBody] CostCenterFilter filter)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.CostCenter), Convert.ToInt64(Activity.View), jwt.roleid))
                {
                    var result = await costCenterRepository.GetCostCenters(jwt.companyid, filter);

                    if (filter?.isCreateLog != false)
                    {
                        objgeneral.InsertSystemLogs(null, null, null, Convert.ToInt64(FeatureTable.CostCenter),
                        Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "User Get Beneficiary", LogActionType.UserLog, jwt.companyid);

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
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.CostCenter), Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "GetCostCenters", "EX", jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }


        [HttpPost("create")]
        public async Task<IActionResult> CreateCostCenter([FromBody] GL_CostCenter request)
        {
            JWTReturnResponse response = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                request.CompanyID = response.companyid;
                request.CreatedUserID = response.userid;
                request.ModifiedUserID = response.userid;

                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.CostCenter), Convert.ToInt64(Activity.Create), response.roleid))
                {
                    if (request.IsDefault == true)
                    {
                        int val = objgeneral.SetIsDefaultFalse(request.CompanyID, "CostCenter");
                    }
                    var result = await costCenterRepository.CreateCostCenter(request);
                    if (result != null)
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
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.CostCenter), Convert.ToInt64(Activity.Create), response.userid, request.CostCenterID, _ipAddress, "CreateCostCenter", "EX", response.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [HttpPut("update")]
        public async Task<IActionResult> UpdateCostCenter([FromBody] GL_CostCenter request)
        {
            JWTReturnResponse response = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                request.CompanyID = response.companyid;
                request.ModifiedUserID = response.userid;

                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.CostCenter), Convert.ToInt64(Activity.Edit), response.roleid))
                {
                    if (request.IsDefault == true)
                    {
                        int val = objgeneral.SetIsDefaultFalse(request.CompanyID, "CostCenter");
                    }
                    int result = await costCenterRepository.UpdateCostCenter(request);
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
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.CostCenter), Convert.ToInt64(Activity.Edit), response.userid, request.CostCenterID, _ipAddress, "UpdateCostCenter", "EX", response.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [HttpDelete("delete/{id:long}")]
        public async Task<IActionResult> DeleteCostCenter(long id)
        {
            JWTReturnResponse response = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.CostCenter), Convert.ToInt64(Activity.Delete), response.roleid))
                {
                    string res = objgeneral.CheckDeleteValidation("CostCenterID", id, TableNameEnum.GL_CostCenter.ToString());
                    if (res == "")
                    {
                        int result = await costCenterRepository.DeleteCostCenter(id);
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
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.CostCenter), Convert.ToInt64(Activity.Delete), response.userid, 0, _ipAddress, "DeleteCostCenter", "EX", response.companyid);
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
                    Convert.ToInt64(FeatureTable.CostCenter),
                    Convert.ToInt64(Activity.Delete),
                    jwt.roleid))
                {
                    return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status401Unauthorized, null, AppMessages.NoDeleteRight);
                }

                foreach (var id in req.Ids)
                {
                    string validationMsg = objgeneral.CheckDeleteValidation("CostCenterID", id, TableNameEnum.GL_CostCenter.ToString());
                    if (string.IsNullOrEmpty(validationMsg))
                    {
                        var result = await costCenterRepository.DeleteCostCenter(id);
                        if (result > 0)
                        {
                            deletedIds.Add(id);
                            objgeneral.InsertSystemLogs(null, null, null, Convert.ToInt64(FeatureTable.CostCenter),
                                Convert.ToInt64(Activity.Delete), jwt.userid, id, _ipAddress, "User Delete CostCenter", LogActionType.UserLog, jwt.companyid);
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
                    Convert.ToInt64(FeatureTable.CostCenter), Convert.ToInt64(Activity.Delete),
                    jwt.userid, req.Ids.FirstOrDefault(), _ipAddress, "DeleteMultipleCostCenter",
                    LogActionType.Exception, jwt.companyid);

                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }


        [HttpGet("generate-cost-center-code")]
        public async Task<IActionResult> GenerateCostCenterCode([FromQuery] long parentCostCenterId)
        {
            JWTReturnResponse response = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.CostCenter), Convert.ToInt64(Activity.Create), response.roleid))
                {
                    var result = await costCenterRepository.GenerateCostCenterCode(parentCostCenterId, response.companyid);
                    if (result != null)
                    {
                        return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Generate);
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
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.CostCenter), Convert.ToInt64(Activity.Create), response.userid, 0, _ipAddress, "GenerateCostCenterCode", "EX", response.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }


        [HttpPost("UploadCostCenterData")]

        public async Task<IActionResult> UploadCostCenterData(IFormFile file)
        {
            try
            {
                if (file == null || file.Length == 0)
                    return SetApiResponse(AppMessages.Error, StatusCodes.Status400BadRequest, null, AppMessages.UploadError);

                var jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
                var existingCostCenters = await costCenterRepository.GetCostCenters(jwt.companyid, null);

                // Register encoding provider for Excel reading
                Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

                using var stream = new MemoryStream();
                await file.CopyToAsync(stream);
                stream.Position = 0;

                using var reader = ExcelReaderFactory.CreateReader(stream);
                var dataSet = reader.AsDataSet(new ExcelDataSetConfiguration
                {
                    ConfigureDataTable = _ => new ExcelDataTableConfiguration
                    {
                        UseHeaderRow = true
                    }
                });

                var dataTable = dataSet.Tables[0];

                // Validate and prepare cost centers
                var (validationSuccess, validationMessage, costCenters) = costCenterRepository.ValidateAndPrepareCostCenters(
                    dataTable,
                    jwt.companyid,
                    jwt.userid,
                    existingCostCenters.CostCenter
                );

                if (!validationSuccess)
                    return SetApiResponse(AppMessages.Error, StatusCodes.Status400BadRequest, null, validationMessage);



                // Batch create cost centers with transaction
                var response = await costCenterRepository.BatchCreateCostCenters(
                    costCenters,
                    jwt.companyid,
                    dataTable
                );

                if (response.StatusCode != StatusCodes.Status200OK)
                    return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, response, AppMessages.Upload);

                response.MessageStatus = response.MessageStatus;
                response.StatusCode = response.StatusCode;
                response.Data = response.Data;
                response.Message = response.Message;

                return SetApiResponse(response.MessageStatus, (Int32)response.StatusCode, response.Data, response.Message);

            }
            catch (Exception ex)
            {
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        public class CostCenterRequest
        {
            public string CostCenterType { get; set; }
        }
    }
}