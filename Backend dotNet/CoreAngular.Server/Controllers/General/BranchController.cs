using BL_DLL.Controller;
using BL_DLL.Controller.Configuration;
using ERP_BLL.Classes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using static CoreAngular.Server.Controllers.GeneralController;
using static ERP_BLL.Classes.clsGeneralFunction;
using MODELS_DLL.Data;
using BL_DLL.General;
using static System.Runtime.InteropServices.JavaScript.JSType;
using Dapper;
using DocumentFormat.OpenXml.Office2010.Excel;
using System.Data;
using System.Threading.Tasks;
using BL_DLL.GeneralRepo;
using DocumentFormat.OpenXml.Wordprocessing;
using MODELS_DLL.Models;
namespace CoreAngular.Server.Controllers.Configuration
{
    [ApiController]
    [Route("Client/[controller]")]
    [EnableCors("AllowAngularDevOrigin")]
    public class BranchController : BaseController<BranchRepository>
    {
        private readonly BranchRepository branchRepository;
        private readonly IWebHostEnvironment _environment;

        public BranchController(
        clsGeneralFunction general,
        IHttpContextAccessor httpContextAccessor,
        BranchRepository _branchRepository)
        : base(general, httpContextAccessor)
        {
            branchRepository = _branchRepository;
        }


        #region -------------------Branches---------------------------------
        [Authorize]
        [HttpPost("getBranches")]
        public async Task<IActionResult> GetBranches([FromBody] BranchFilter filter)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.Branch), Convert.ToInt64(Activity.View), jwt.roleid))
                {
                    var result = await branchRepository.getBranches(jwt.companyid, jwt.userid, filter);
                    if (filter?.isCreateLog != false)
                    {
                        objgeneral.InsertSystemLogs(null, null, null, Convert.ToInt64(FeatureTable.Branch),
                        Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "User View Branches", LogActionType.UserLog, jwt.companyid);
                    }

                    return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Fetch);
                }
                else
                {
                    return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status401Unauthorized, null, AppMessages.NoCreateRight);
                }
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.Branch), Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "Get Branches", LogActionType.Exception, jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }       

        [Authorize]
        [HttpGet("getBranch/{id}")]
        public async Task<IActionResult> GetBranch(long id)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.Branch), Convert.ToInt64(Activity.View), jwt.roleid))
                {
                    var result = await branchRepository.GetBranchById(id);
                    if (result != null)
                    {
                        objgeneral.InsertSystemLogs(result, null, null, Convert.ToInt64(FeatureTable.Branch),
                         Convert.ToInt64(Activity.View), jwt.userid, result.BranchID, _ipAddress, "User View Branch", LogActionType.UserLog, jwt.companyid);

                        return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Fetch);
                    }
                    else
                    {
                        return SetApiResponse(AppMessages.NotFound, StatusCodes.Status404NotFound, null, AppMessages.NotFound);
                    }
                }
                else
                {
                    return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status401Unauthorized, null, AppMessages.Fetch);
                }
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.Branch), Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "Get Branches", LogActionType.Exception, jwt.companyid);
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
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.Branch), Convert.ToInt64(Activity.Delete), jwt.roleid))
                {
                    int result = await branchRepository.DeleteMultipleBranch(req.Ids);
                    if (result > 0)
                    {
                        objgeneral.InsertSystemLogs(result, null, null, Convert.ToInt64(FeatureTable.Branch),
                        Convert.ToInt64(Activity.Delete), jwt.userid, req.Ids.First(), _ipAddress, "User Delete Branch", LogActionType.UserLog, jwt.companyid);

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
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.Branch), Convert.ToInt64(Activity.Delete), jwt.userid, 0, _ipAddress, "Delete Branch", LogActionType.Exception, jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpDelete("deleteBranch")]
        public async Task<IActionResult> DeleteBranch([FromBody] DeleteBranchRequest branch)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.Branch), Convert.ToInt64(Activity.Delete), jwt.roleid))
                {
                    string res = objgeneral.CheckDeleteValidation("BranchID", branch.branchId, TableNameEnum.CFG_tblBranch.ToString());
                    if (res == "")
                    {
                        int result = await branchRepository.DeleteBranch(branch.branchId);
                        if (result > 0)
                        {
                            objgeneral.InsertSystemLogs(result, null, null, Convert.ToInt64(FeatureTable.Branch),
                         Convert.ToInt64(Activity.Delete), jwt.userid, branch.branchId, _ipAddress, "User Delete Branch", LogActionType.UserLog, jwt.companyid);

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
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.Branch), Convert.ToInt64(Activity.Delete), jwt.userid, branch.branchId, _ipAddress, "Delete Branch", LogActionType.Exception, jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }
        [Authorize]
        [HttpPost("updateBranchLogo")]
        public async Task<IActionResult> UpdateBranchLogo([FromForm] BranchLogoRequest request)
        {
            ApiResponse response = new ApiResponse();
            var branch = await branchRepository.GetBranchById(request.BranchID);

            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            branch.ModifiedUserID = jwt.userid;

            if (request.Logo != null && request.Logo.Length > 0)
            {
                string uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "Assets/BranchLogo/");
                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);

                string fileExtension = Path.GetExtension(request.Logo.FileName);
                string uniqueFileName = branch.BranchID + "_" + branch.BranchName.Replace(" ", "") + fileExtension;
                string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    request.Logo.CopyTo(stream);
                }
                filePath = "Assets/BranchLogo/" + uniqueFileName;
                branch.LogoURL = filePath;

                await branchRepository.UpdateBranchLogo(branch);
                objgeneral.InsertSystemLogs(branch, null, null, Convert.ToInt64(FeatureTable.Branch),
                         Convert.ToInt64(Activity.Create), jwt.userid, request.BranchID, _ipAddress, "User Upload Branch Logo", LogActionType.UserLog, jwt.companyid);

                return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, filePath, AppMessages.Upload);
            }

            return SetApiResponse(AppMessages.Error, StatusCodes.Status400BadRequest, null, AppMessages.UploadError);
        }

        [Authorize]
        [HttpPut("updateBranch")]
        public async Task<IActionResult> UpdateBranch([FromForm] CFG_tblBranch request)
        {
            // var branch = obj.CFG_tblBranches.FirstOrDefault(b => b.BranchID == request.BranchID);
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                if (request == null) return SetApiResponse(AppMessages.NotFound, StatusCodes.Status404NotFound, null, AppMessages.NotFound);
                request.CompanyID = jwt.companyid;
                request.ModifiedUserID = jwt.userid;
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.Branch), Convert.ToInt64(Activity.Edit), jwt.roleid))
                {
                    if (request.IsDefault == true)
                    {
                        int val = objgeneral.SetIsDefaultFalse(request.CompanyID, "Branch");
                    }
                    int result = await branchRepository.UpdateBranch(request);
                    if (result > 0)
                    {
                        objgeneral.InsertSystemLogs(request, null, null, Convert.ToInt64(FeatureTable.Branch),
                         Convert.ToInt64(Activity.Edit), jwt.userid, request.BranchID, _ipAddress, "User update Branch", LogActionType.UserLog, jwt.companyid);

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
                objgeneral.InsertSystemLogs("", null, ex.Message, Convert.ToInt64(FeatureTable.Branch), Convert.ToInt64(Activity.Edit), request.CreatedUserID, request.BranchID, _ipAddress, "User Update the Branch", LogActionType.Exception, request.CompanyID);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpPost("createBranch")]
        public async Task<IActionResult> CreateBranch([FromForm] CFG_tblBranch request)
        {
            try
            {
                // JWT handling
                JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
                request.CompanyID = jwt.companyid;
                request.CreatedUserID = jwt.userid;
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.Branch), Convert.ToInt64(Activity.Create), jwt.roleid))
                {
                    if (string.IsNullOrWhiteSpace(request.BranchName))
                    {
                        return SetApiResponse(AppMessages.Error, StatusCodes.Status400BadRequest, null, "Branch name cannot be empty.");
                    }

                    if (request.IsDefault == true)
                    {
                        int val = objgeneral.SetIsDefaultFalse(request.CompanyID, "Branch");
                    }

                    long result = await branchRepository.createBranch(request);
                    if (result > 0)
                    {
                        objgeneral.InsertSystemLogs(request, null, null, Convert.ToInt64(FeatureTable.Branch),
                         Convert.ToInt64(Activity.Delete), jwt.userid, request.BranchID, _ipAddress, "User delete Branch", LogActionType.UserLog, jwt.companyid);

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
                objgeneral.InsertSystemLogs("", null, ex.Message, Convert.ToInt64(FeatureTable.Branch), Convert.ToInt64(Activity.Create), request.CreatedUserID, request.BranchID, _ipAddress, "User Create Branch", LogActionType.Exception, request.CompanyID);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);

            }
        }

        #endregion

        public class BranchLogoRequest
        {
            public long BranchID { get; set; }
            public IFormFile Logo { get; set; }
        }
    }
}
