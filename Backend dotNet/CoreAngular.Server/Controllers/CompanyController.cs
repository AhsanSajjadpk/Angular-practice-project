using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Authorization;
using ERP_BLL.Classes;
using static ERP_BLL.Classes.clsGeneralFunction;
using MODELS_DLL.Data;
using System.Threading.Tasks;
using BL_DLL.GeneralRepo;
using BL_DLL.General;
using BL_DLL.AdminRepository;
using MODELS_DLL.Models;
using MODELS_DLL.Models.Company;

namespace CoreAngular.Server.Controllers
{
    [ApiController]
    [Route("[controller]")]
    [EnableCors("AllowAngularDevOrigin")]
    public class CompanyController : Controller
    {
        private readonly ILogger<CompanyController> _logger;
        private readonly CompanyRepository companyRepository;
        private readonly clsGeneralFunction objgeneral;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly string _ipAddress;
        private readonly clsEncryption clsEncryption;
        private readonly AdminRepository adminRepository;
        private readonly CurrencyRepository _currencyRepository;
        private readonly BranchRepository _branchRepo;

        public CompanyController(ILogger<CompanyController> logger, clsGeneralFunction general, IHttpContextAccessor httpContextAccessor,
            clsEncryption _clsEncryption, AdminRepository _adminRepository, CurrencyRepository currencyRepository, BranchRepository branchRepo)
        {
            _logger = logger;
            objgeneral = general;
            companyRepository = new CompanyRepository(_clsEncryption);
            _httpContextAccessor = httpContextAccessor;
            _ipAddress = httpContextAccessor.HttpContext?.Connection?.RemoteIpAddress?.ToString();
            clsEncryption = _clsEncryption;
            adminRepository = _adminRepository;
            _currencyRepository = currencyRepository;
            _branchRepo = branchRepo;
        }

        [Authorize]
        [HttpGet("getCompanies")]
        public async Task<ActionResult<List<CFG_tblCompany>>> GetCompanies()
        {
            try
            {
                CompanyFilter filter = new CompanyFilter();

                var list = await companyRepository.getCompanies(filter);
                return Ok(list);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while fetching companies.");
                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
            }
        }
        [Authorize]

        [HttpPost("getCompanies")]
        public async Task<ActionResult<List<CFG_tblCompany>>> GetCompanies([FromBody] CompanyFilter filter)
        {
            var jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.Company), Convert.ToInt64(Activity.View), jwt.roleid))
                {
                    var list = await companyRepository.getCompanies(filter);

                    if (filter?.Active == true)
                    {
                        adminRepository.InsertAdminLogs(null, null, null, Convert.ToInt64(FeatureTable.Company),
                            Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "User View Companies", LogActionType.UserLog, jwt.companyid);
                    }

                    return Ok(list);
                }
                else
                {
                    return StatusCode(StatusCodes.Status401Unauthorized, "Access denied.");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while fetching companies.");
                adminRepository.InsertAdminLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.Company),
                    Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "Get Companies", LogActionType.Exception, jwt.companyid);
                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
            }
        }

        [Authorize]
        [HttpGet("getCompany/{id}")]
        public async Task<ActionResult<CFG_tblCompany>> GetCompany(long id)
        {
            var jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.Bank), Convert.ToInt64(Activity.View), jwt.roleid))
                {
                    var company = await companyRepository.GetCompany(id);
                    adminRepository.InsertAdminLogs(company, null, null, Convert.ToInt64(FeatureTable.Company),
                            Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "User View Company", LogActionType.UserLog, jwt.companyid);
                    if (company == null)
                        return NotFound();

                    return Ok(company);

                }

                else
                {
                    return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
                }
            }
            catch (Exception ex)
            {

                _logger.LogError(ex, "Error while fetching companies.");
                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
            }
        }

        [Authorize]
        [HttpGet("getCompanyFeatures/{companyID}")]
        public async Task<ActionResult<List<CompanyFeaturesResponse>>> getCompanyFeatures(long companyID)
        {
            try
            {
                var company = await companyRepository.GetCompanyFeaturesByCompanyId(companyID);


                if (company == null)
                    return NotFound();

                return Ok(company);

            }
            catch (Exception ex)
            {

                _logger.LogError(ex, "Error while fetching Company Features.");
                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
            }
        }
        [Authorize]
        [HttpGet("getCompanyFeatures")]
        public async Task<ActionResult<List<CompanyFeaturesResponse>>> getCompanyFeatures()
        {
            try
            {
                var company = await companyRepository.GetAllCompanyFeatures();


                if (company == null)
                    return NotFound();

                return Ok(company);

            }
            catch (Exception ex)
            {

                _logger.LogError(ex, "Error while fetching Company Features.");
                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
            }
        }
        [Authorize]
        [HttpPost("addCompanyFeature")]
        public async Task<ActionResult<bool>> AddCompanyFeature([FromBody] CompanyFeatureRequest request)
        {
            try
            {
                var result = await companyRepository.AddCompanyToFeature(request.FeatureID, request.CompanyID);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while adding company feature.");
                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
            }
        }
        [Authorize]
        [HttpPost("removeCompanyFeature")]
        public async Task<ActionResult<bool>> RemoveCompanyFeature([FromBody] CompanyFeatureRequest request)
        {
            try
            {
                var result = await companyRepository.RemoveCompanyFromFeature(request.FeatureID, request.CompanyID);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while removing company feature.");
                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
            }
        }


        [Authorize]
        [HttpDelete("deleteCompany")]
        public async Task<ActionResult<bool>> DeleteCompany([FromBody] CompanyRequest com)
        {
            var jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                bool result = await companyRepository.DeleteCompany(com.CompanyID);

                if (result)
                {
                    adminRepository.InsertAdminLogs(result, null, null, Convert.ToInt64(FeatureTable.Company), Convert.ToInt64(Activity.Delete), jwt.userid, com.CompanyID, _ipAddress, "User deleted company", LogActionType.UserLog, jwt.companyid);

                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while deleting company.");
                adminRepository.InsertAdminLogs(null, null, ex, Convert.ToInt64(FeatureTable.Company), Convert.ToInt64(Activity.Delete), jwt.userid, com.CompanyID, _ipAddress, "Error while deleting company", LogActionType.Exception, jwt.companyid);
                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
            }
        }
        [Authorize]
        [HttpPost("deleteCompanies")]
        public async Task<ActionResult<bool>> DeleteCompanies([FromBody] List<long> companyIds)
        {
            var jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

            try
            {
                bool result = await companyRepository.DeleteCompanies(companyIds);

                if (result)
                {
                    foreach (var compamy in companyIds)
                    {
                        adminRepository.InsertAdminLogs(result, null, null, Convert.ToInt64(FeatureTable.Company), Convert.ToInt64(Activity.Delete), jwt.userid, compamy, _ipAddress, "User deleted multiple companies", LogActionType.UserLog, jwt.companyid);
                    }

                    return Ok(result);
                }
                else
                {
                    return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while deleting companies.");
                adminRepository.InsertAdminLogs(null, null, ex, Convert.ToInt64(FeatureTable.Company), Convert.ToInt64(Activity.Delete), jwt.userid, 0, _ipAddress, "Error while deleting multiple companies", LogActionType.Exception, jwt.companyid);
                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
            }
        }


        [Authorize]
        [HttpPut("updateCompany")]
        public async Task<ActionResult<bool>> UpdateCompany([FromForm] CFG_tblCompany request)
        {
            var jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

            try
            {
                int result = await companyRepository.updateCompany(request);

                if (result > 0)
                {
                    adminRepository.InsertAdminLogs(request, null, null, Convert.ToInt64(FeatureTable.Company), Convert.ToInt64(Activity.Edit), jwt.userid, request.CompanyID, _ipAddress, "User updated company", LogActionType.UserLog, jwt.companyid);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while updating company.");
                adminRepository.InsertAdminLogs(null, null, ex, Convert.ToInt64(FeatureTable.Company), Convert.ToInt64(Activity.Edit), jwt.userid, request.CompanyID, _ipAddress, "Error while updating company", LogActionType.Exception, jwt.companyid);
                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
            }
        }
        [Authorize]
        [HttpPost("createCompany")]
        public async Task<ActionResult<bool>> CreateCompany([FromForm] CFG_tblCompany request)
        {
            JWTReturnResponse response = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

            try
            {
                int output = await companyRepository.createCompany(request);

                if (output > 0)
                {
                    adminRepository.InsertAdminLogs(
                        request,
                        null,
                        null,
                        Convert.ToInt64(FeatureTable.Company),
                        Convert.ToInt64(Activity.Create),
                        response.userid,
                        request.CompanyID,
                        _ipAddress,
                        "User created company",
                        LogActionType.UserLog,
                        response.companyid
                    );
                }

                return Ok(output);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while creating company.");

                adminRepository.InsertAdminLogs(
                    null,
                    null,
                    ex,
                    Convert.ToInt64(FeatureTable.Company),
                    Convert.ToInt64(Activity.Create),
                    response.userid,
                    request.CompanyID,
                    _ipAddress,
                    "Error while creating company",
                    LogActionType.Exception,
                    response.companyid
                );

                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
            }
        }


        #region ----------Company Contract -----------

        [Authorize]
        [HttpGet("getCompanyContracts")]
        public async Task<ActionResult<List<CFG_tblCompanyContract>>> GetCompanyContracts()
        {
            var jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                var list = await companyRepository.getCompanyContract();

                adminRepository.InsertAdminLogs(null, null, null, Convert.ToInt64(FeatureTable.Company), Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "User View Company Contracts", LogActionType.UserLog, jwt.companyid);

                return Ok(list);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while fetching company contracts.");

                adminRepository.InsertAdminLogs(null, null, ex, Convert.ToInt64(FeatureTable.Company), Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "Error while fetching company contracts", LogActionType.Exception, jwt.companyid);

                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
            }
        }

        [Authorize]
        [HttpGet("getCompanyContract/{id}")]
        public async Task<ActionResult<CFG_tblCompanyContract>> GetCompanyContract(long id)
        {
            var jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

            try
            {
                var company = await companyRepository.GetCompanyContractByID(id);

                if (company == null)
                    return NotFound();

                adminRepository.InsertAdminLogs(company, null, null, Convert.ToInt64(FeatureTable.Company), Convert.ToInt64(Activity.View), jwt.userid, id, _ipAddress, "User viewed company contract", LogActionType.UserLog, jwt.companyid);

                return Ok(company);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while fetching company contract.");

                adminRepository.InsertAdminLogs(null, null, ex, Convert.ToInt64(FeatureTable.Company), Convert.ToInt64(Activity.View), jwt.userid, id, _ipAddress, "Error while viewing company contract", LogActionType.Exception, jwt.companyid);

                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
            }
        }

        [Authorize]
        [HttpPost("createCompanyContract")]
        public async Task<ActionResult<bool>> CreateCompanyContract([FromBody] CFG_tblCompanyContract request)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

            try
            {
                bool output = await companyRepository.CreateCompanyContract(request, jwt.userid);

                if (output)
                    adminRepository.InsertAdminLogs(request, null, null, Convert.ToInt64(FeatureTable.Company), Convert.ToInt64(Activity.Create), jwt.userid, request.CompanyID, _ipAddress, "User created company contract", LogActionType.UserLog, jwt.companyid);

                return Ok(output);
            }
            catch (Exception ex)
            {
                adminRepository.InsertAdminLogs(null, null, ex, Convert.ToInt64(FeatureTable.Company), Convert.ToInt64(Activity.Create), jwt.userid, request.CompanyID, _ipAddress, "Error while creating company contract", LogActionType.Exception, jwt.companyid);

                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
            }
        }
        [Authorize]
        [HttpPost("updateCompanyContract")]
        public async Task<ActionResult<bool>> UpdateCompanyContract([FromBody] CFG_tblCompanyContract request)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

            try
            {
                bool output = await companyRepository.UpdateCompanyContract(request, jwt.userid);

                if (output)
                    adminRepository.InsertAdminLogs(request, null, null, Convert.ToInt64(FeatureTable.Company), Convert.ToInt64(Activity.Edit), jwt.userid, request.CompanyID, _ipAddress, "User updated company contract", LogActionType.UserLog, jwt.companyid);

                return Ok(output);
            }
            catch (Exception ex)
            {
                adminRepository.InsertAdminLogs(null, null, ex, Convert.ToInt64(FeatureTable.Company), Convert.ToInt64(Activity.Edit), jwt.userid, request.CompanyID, _ipAddress, "Error while updating company contract", LogActionType.Exception, jwt.companyid);

                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
            }
        }

        [Authorize]
        [HttpDelete("deleteCompanyContract")]
        public async Task<ActionResult<bool>> DeleteCompanyContract([FromBody] CompanyContractRequest com)
        {
            var jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

            try
            {
                bool result = await companyRepository.DeleteCompanyContract(com.TranID);

                if (result)
                    adminRepository.InsertAdminLogs(result, null, null, Convert.ToInt64(FeatureTable.Company), Convert.ToInt64(Activity.Delete), jwt.userid, com.TranID, _ipAddress, "User deleted company contract", LogActionType.UserLog, jwt.companyid);

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while deleting company contract.");

                adminRepository.InsertAdminLogs(null, null, ex, Convert.ToInt64(FeatureTable.Company), Convert.ToInt64(Activity.Delete), jwt.userid, com.TranID, _ipAddress, "Error while deleting company contract", LogActionType.Exception, jwt.companyid);

                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
            }
        }

        #endregion

        #region -------------------Company Config----------------------------
        [Authorize]
        [HttpGet("getCompanyConfig")]
        public async Task<ActionResult<List<CFG_tblCompanyConfig>>> getCompanyConfig()
        {
            var jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

            try
            {
                var list = await companyRepository.getCompanyConfig();

                adminRepository.InsertAdminLogs(null, null, null, Convert.ToInt64(FeatureTable.Company), Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "User viewed company config list", LogActionType.UserLog, jwt.companyid);

                return Ok(list);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while fetching companyconfig list.");

                adminRepository.InsertAdminLogs(null, null, ex, Convert.ToInt64(FeatureTable.Company), Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "Error while fetching company config list", LogActionType.Exception, jwt.companyid);

                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
            }
        }

        [Authorize]
        [HttpGet("getCompanyConfig/{id}")]
        public async Task<ActionResult<CFG_tblCompanyConfig>> GetCompanyConfigById(long id)
        {
            var jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

            try
            {
                var config = await companyRepository.GetCompanyConfigById(id);

                if (config == null)
                    return NotFound();

                adminRepository.InsertAdminLogs(config, null, null, Convert.ToInt64(FeatureTable.Company), Convert.ToInt64(Activity.View), jwt.userid, id, _ipAddress, "User viewed company config by ID", LogActionType.UserLog, jwt.companyid);

                return Ok(config);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while fetching CompanyConfig.");

                adminRepository.InsertAdminLogs(null, null, ex, Convert.ToInt64(FeatureTable.Company), Convert.ToInt64(Activity.View), jwt.userid, id, _ipAddress, "Error while fetching company config by ID", LogActionType.Exception, jwt.companyid);

                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
            }
        }
        [Authorize]
        [HttpDelete("deleteCompanyConfig")]
        public async Task<ActionResult<bool>> DeleteCompanyConfig([FromBody] DeleteCompanyConfigRequest req)
        {
            var jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

            try
            {
                bool result = await companyRepository.DeleteCompanyConfig(req.ConfigID);

                if (result)
                    adminRepository.InsertAdminLogs(result, null, null, Convert.ToInt64(FeatureTable.Company), Convert.ToInt64(Activity.Delete), jwt.userid, req.ConfigID, _ipAddress, "User deleted company config", LogActionType.UserLog, jwt.companyid);

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while deleting Custom List.");

                adminRepository.InsertAdminLogs(null, null, ex, Convert.ToInt64(FeatureTable.Company), Convert.ToInt64(Activity.Delete), jwt.userid, req.ConfigID, _ipAddress, "Error while deleting company config", LogActionType.Exception, jwt.companyid);

                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
            }
        }

        [Authorize]
        [HttpPut("updateCompanyConfig")]
        public async Task<ActionResult<bool>> UpdateCompanyConfig([FromBody] CFG_tblCompanyConfig request)
        {
            var jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

            try
            {
                int output = await companyRepository.updateCompanyConfig(request);

                if (output > 0)
                    adminRepository.InsertAdminLogs(request, null, null, Convert.ToInt64(FeatureTable.Company), Convert.ToInt64(Activity.Edit), jwt.userid, request.ConfigID, _ipAddress, "User updated company config", LogActionType.UserLog, jwt.companyid);

                return Ok(output);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while updating CompanyConfig.");

                adminRepository.InsertAdminLogs(null, null, ex, Convert.ToInt64(FeatureTable.Company), Convert.ToInt64(Activity.Edit), jwt.userid, request.ConfigID, _ipAddress, "Error while updating company config", LogActionType.Exception, jwt.companyid);

                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
            }
        }

        [Authorize]
        [HttpPost("createCompanyConfig")]
        public async Task<ActionResult<bool>> CreateCompanyConfig([FromBody] CFG_tblCompanyConfig request)
        {
            var jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

            try
            {
                int output = await companyRepository.createCompanyConfig(request);

                if (output > 0)
                    adminRepository.InsertAdminLogs(request, null, null, Convert.ToInt64(FeatureTable.Company), Convert.ToInt64(Activity.Create), jwt.userid, request.ConfigID, _ipAddress, "User created company config", LogActionType.UserLog, jwt.companyid);

                return Ok(output);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while creating Custom List.");

                adminRepository.InsertAdminLogs(null, null, ex, Convert.ToInt64(FeatureTable.Company), Convert.ToInt64(Activity.Create), jwt.userid, request.ConfigID, _ipAddress, "Error while creating company config", LogActionType.Exception, jwt.companyid);

                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
            }
        }
        #endregion

        #region ----------------------Create Company----------------------
        [Authorize]
        [HttpPost("CreateDemoCompany")]
        public async Task<ApiResponse> CreateDemoCompany([FromBody] cls_CreateCompany company)
        {
            int companyID = 0;
            int CurrencyID = 0;

            var jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            if (company?.currency != null)
            {
                GEN_tblCurrency objcurrency = new GEN_tblCurrency();
                objcurrency.CurrencyName = company.currency.CurrencyName;
                objcurrency.CurrencySymbol = company.currency.CurrencySymbol;
                objcurrency.ExchangeRate = company.currency.ExchangeRate;
                objcurrency.Active = true;
                objcurrency.CreatedUserID = jwt.userid;
                objcurrency.CreatedDate = DateTime.Now;
                CurrencyID = await _currencyRepository.createCurrency(objcurrency);
            }
            if (company?.company != null)
            {
                CFG_tblCompany objcompany = new CFG_tblCompany();
                objcompany.CompanyName = company.company.CompanyName;
                objcompany.CompanyPin = company.company.CompanyPin;
                objcompany.Address = company.company.Address;
                objcompany.Telephone = company.company.Telephone;
                objcompany.NTN = company.company.NTN;
                objcompany.STRN = company.company.STRN;
                objcompany.Email = company.company.Email;
                objcompany.POBox = company.company.POBOX;
                objcompany.Website = company.company.Website;
                objcompany.Fax = company.company.Fax;
                objcompany.CreatedUserID = jwt.userid;
                objcompany.CreatedDate = DateTime.Now;
                objcompany.LogoURL = "";
                objcompany.Active = true;
                objcompany.CurrencyID = CurrencyID;
                companyID = await companyRepository.createCompany(objcompany);
            }
            if (company?.branch != null)
            {
                CFG_tblBranch objBranch = new CFG_tblBranch();
                objBranch.BranchPrefix = company.branch.BranchPrefix;
                objBranch.BranchCode = company.branch.BranchCode;
                objBranch.BranchName = company.branch.BranchName;
                objBranch.Address = company.branch.Address;
                objBranch.Telephone = company.branch.Telephone;
                objBranch.Email = company.branch.Email;
                objBranch.STRN = company.branch.STRN;
                objBranch.NTN = company.branch.NTN;
                objBranch.Fax = company.branch.FAX;
                objBranch.POBOX = company.branch.POBox;
                objBranch.CreatedUserID = jwt.userid;
                objBranch.CreatedDate = DateTime.Now;
                objBranch.LogoURL = "";
                objBranch.Active = true;
                objBranch.CompanyID = companyID;
                long result = await _branchRepo.createBranch(objBranch);
            }
            if (company?.contract != null)
            {
                CFG_tblCompanyContract objcontract = new CFG_tblCompanyContract();
                objcontract.ContractStartDate = ConvertToFormattedDate(DateTime.Now.ToString());
                objcontract.ContractEndDate = ConvertToFormattedDate(DateTime.Now.AddDays(30).ToString());
                objcontract.CreatedUserID = jwt.userid;
                objcontract.CreatedDate = DateTime.Now;
                objcontract.CompanyID = companyID;
                bool result = await companyRepository.CreateCompanyContract(objcontract, jwt.userid);
            }

            ApiResponse rep = new ApiResponse();
            rep.Data = company;
            rep.MessageStatus = "Success";
            rep.StatusCode = StatusCodes.Status201Created;
            return rep;
        }

        #endregion
    }
}