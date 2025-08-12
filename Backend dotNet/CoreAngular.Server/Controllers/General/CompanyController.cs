using System.Threading.Tasks;
using BL_DLL.Controller.Configuration;
using BL_DLL.General;
using BL_DLL.GeneralRepo;
using ERP_BLL.Classes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using MODELS_DLL.Models;
using static ERP_BLL.Classes.clsGeneralFunction;

namespace CoreAngular.Server.Controllers.Configuration
{

    [ApiController]
    [Route("Client/[controller]")]
    [EnableCors("AllowAngularDevOrigin")]
    public class CompanyController : BaseController<CompanyRepository>
    {
        private readonly CompanyRepository companyRepository;

        public CompanyController(
        clsGeneralFunction general,
        IHttpContextAccessor httpContextAccessor,
        CompanyRepository _companyRepository)
        : base(general, httpContextAccessor)
        {
            companyRepository = _companyRepository;
        }
        
        [Authorize]
        [HttpGet("getCompany")]
        public async Task<IActionResult> GetCompany()
        {
            JWTReturnResponse response = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                long CompanyID = response.companyid;
                

                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.Company), Convert.ToInt64(Activity.View), response.roleid))
                {
                    var result = await companyRepository.GetCompany(CompanyID);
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
                    return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status401Unauthorized, null, AppMessages.NoCreateRight);
                }
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.Company), Convert.ToInt64(Activity.View), response.userid, 0, _ipAddress, "GetCompany", LogActionType.Exception, response.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }
        [Authorize]
        [HttpPost("updateCompanyLogo")]
        public async Task<IActionResult> UpdateCompanyLogo([FromForm] CompanyLogoRequest request)
        {
            ApiResponse response = new ApiResponse();
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            var company = await companyRepository.GetCompany(request.CompanyId);
                
            if (request.Logo != null && request.Logo.Length > 0)
            {
                string uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "Assets/CompanyLogo/");
                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);

                string fileExtension = Path.GetExtension(request.Logo.FileName);
                string uniqueFileName = company.CompanyID + "_" + company.CompanyName.Replace(" ", "") + fileExtension;
                string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    request.Logo.CopyTo(stream);
                }
                company.LogoURL = "Assets/CompanyLogo/" + uniqueFileName;
                await companyRepository.UpdateCompanyLogo(company);
                
                return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, filePath, AppMessages.Upload);
            }

            return SetApiResponse(AppMessages.Error, StatusCodes.Status400BadRequest, null, AppMessages.UploadError);   
        }

        [Authorize]
        [HttpPut("updateCompany")]
        public async Task<IActionResult> UpdateCompany([FromForm] CFG_tblCompany request)
        {
            JWTReturnResponse response = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {                
                request.CompanyID = response.companyid;
                
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.Company), Convert.ToInt64(Activity.Edit), response.roleid))
                {
                    int result = await companyRepository.updateCompanyClient(request);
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
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.Company), Convert.ToInt64(Activity.Edit), response.userid, 0, _ipAddress, "User Update the Company",  LogActionType.Exception, response.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }
        [HttpPost("getCompanyConfig")]
        public async Task<ActionResult<List<CFG_tblCompanyConfig>>> getCompanyConfigByType([FromBody] ConfigRequest req)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                var list = await companyRepository.getCompanyConfigByType(req.Module, req.Type,jwt.companyid );
                return Ok(list);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
            }
        }
       
    }
}