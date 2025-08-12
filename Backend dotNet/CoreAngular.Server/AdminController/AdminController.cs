using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MODELS_DLL.Models;
using Microsoft.AspNetCore.Cors;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using static CoreAngular.Server.Controllers.GeneralController;
using ERP_BLL.Classes;
using MODELS_DLL.Data;
using System.Threading.Tasks;
using BL_DLL.AdminRepository;
using BL_DLL.General;
using System.Data;
using System.Data.SqlClient;
using DocumentFormat.OpenXml.Office2010.Excel;
using Dapper;
using System.Reflection;
using static ERP_BLL.Classes.clsGeneralFunction;
using System.ComponentModel.DataAnnotations;

namespace CoreAngular.Server.AdminController
{
    [ApiController]
    [Route("[controller]")]
    [EnableCors("AllowAngularDevOrigin")]
    public class AdminController : ControllerBase
    {
        private readonly ILogger<AdminRepository> _logger;
        private readonly IConfiguration _configuration;
        private readonly AdminRepository adminRepository;
        private readonly clsGeneralFunction _objgeneral;
        private readonly clsEncryption _clsEncryption;
        private readonly clsNetworkUtils _network;
        private readonly string _ipAddress;
        private readonly IHttpContextAccessor _httpContextAccessor;
      

        public AdminController(ILogger<AdminRepository> logger, IConfiguration configuration, clsGeneralFunction objgeneral, clsNetworkUtils network, IHttpContextAccessor httpContextAccessor, clsEncryption clsEncryption)
        {
            _logger = logger;
            _configuration = configuration;
            _objgeneral = objgeneral;
            _network = network;
            _clsEncryption = clsEncryption;
            adminRepository = new AdminRepository(configuration, objgeneral, _clsEncryption);
            _ipAddress = httpContextAccessor.HttpContext?.Connection?.RemoteIpAddress?.ToString();
            _httpContextAccessor = httpContextAccessor;
           
        }



        [HttpPost("LoginAdmin")]
        public ActionResult LoginAdmin([FromBody] CFG_Admin request)
        {
            try
            {
                bool result = adminRepository.LoginAdmin(request);
                if (!result)
                {
                    return Unauthorized(new { success = false, message = "Invalid credentials" });
                }

                // Generate JWT token
                var tokenHandler = new JwtSecurityTokenHandler();
                var key = Encoding.ASCII.GetBytes(_configuration["Jwt:Key"]!); // Secret key from appsettings.json
                var tokenDescriptor = new SecurityTokenDescriptor
                {
                    Subject = new ClaimsIdentity(new[]
                    {
                new Claim(ClaimTypes.Name, request.UserName),
                new Claim(ClaimTypes.Role, "Admin")
                    }),
                    Expires = DateTime.UtcNow.AddDays(1), // token expiration
                    SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature),
                    Issuer = _configuration["Jwt:Issuer"],
                    Audience = _configuration["Jwt:Audience"]
                };

                var token = tokenHandler.CreateToken(tokenDescriptor);
                string jwtToken = tokenHandler.WriteToken(token);

                return Ok(new
                {
                    success = true,
                    token = jwtToken
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while trying to log in admin.");
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    success = false,
                    message = "An internal server error occurred. Please try again later."
                });
            }
        }

        #region -------------------CustomList----------------------------
        [Authorize]
        [HttpGet("getCustomList")]
        [HttpPost("getCustomList")]
        public async Task<ActionResult<List<CFG_tblCustomList>>> getCustomList()
        {
            var jwt = _objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

            try
            {
                var list = await adminRepository.getCustomList();

                adminRepository.InsertAdminLogs(null, null, null, Convert.ToInt64(FeatureTable.CustomList), Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "User viewed custom list", LogActionType.UserLog, jwt.companyid);

                return Ok(list);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while fetching custom list.");

                adminRepository.InsertAdminLogs(null, null, ex, Convert.ToInt64(FeatureTable.CustomList), Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "Error while fetching custom list", LogActionType.Exception, jwt.companyid);

                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
            }
        }

        [Authorize]
        [HttpGet("getCustomList/{id}")]
        public async Task<ActionResult<CFG_tblCustomList>> GetCustomListById(long id)
        {
            var jwt = _objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

            try
            {
                var bank = await adminRepository.GetCustomListById(id);

                if (bank == null)
                    return NotFound();

                adminRepository.InsertAdminLogs(bank, null, null, Convert.ToInt64(FeatureTable.CustomList), Convert.ToInt64(Activity.View), jwt.userid, id, _ipAddress, "User viewed custom list by ID", LogActionType.UserLog, jwt.companyid);

                return Ok(bank);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while fetching CustomList.");

                adminRepository.InsertAdminLogs(null, null, ex, Convert.ToInt64(FeatureTable.CustomList), Convert.ToInt64(Activity.View), jwt.userid, id, _ipAddress, "Error while fetching CustomList by ID", LogActionType.Exception, jwt.companyid);

                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
            }
        }
        [Authorize]
        [HttpDelete("deleteCustomList")]
        public async Task<ActionResult<bool>> DeleteCustomList([FromBody] DeleteCustomListRequest req)
        {
            var jwt = _objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

            try
            {
                bool result = await adminRepository.DeleteCustomList(req.customlistId);

                if (result)
                    adminRepository.InsertAdminLogs(result, null, null, Convert.ToInt64(FeatureTable.CustomList), Convert.ToInt64(Activity.Delete), jwt.userid, req.customlistId, _ipAddress, "User deleted custom list", LogActionType.UserLog, jwt.companyid);

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while deleting Custom List.");

                adminRepository.InsertAdminLogs(null, null, ex, Convert.ToInt64(FeatureTable.CustomList), Convert.ToInt64(Activity.Delete), jwt.userid, req.customlistId, _ipAddress, "Error while deleting custom list", LogActionType.Exception, jwt.companyid);

                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
            }
        }

        [Authorize]
        [HttpPut("updateCustomList")]
        public async Task<ActionResult<bool>> UpdateCustomList([FromBody] CFG_tblCustomList request)
        {
            var jwt = _objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

            try
            {
                int output = await adminRepository.updateCustomList(request);

                if (output != 0)
                    adminRepository.InsertAdminLogs(request, null, null, Convert.ToInt64(FeatureTable.CustomList), Convert.ToInt64(Activity.Edit), jwt.userid, request.CustomListID, _ipAddress, "User updated custom list", LogActionType.UserLog, jwt.companyid);

                return Ok(output != 0);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while updating CustomList.");

                adminRepository.InsertAdminLogs(null, null, ex, Convert.ToInt64(FeatureTable.CustomList), Convert.ToInt64(Activity.Edit), jwt.userid, request.CustomListID, _ipAddress, "Error while updating custom list", LogActionType.Exception, jwt.companyid);

                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
            }
        }
        [Authorize]
        [HttpPost("createCustomList")]
        public async Task<ActionResult<bool>> CreateCustomList([FromBody] CFG_tblCustomList request)
        {
            var jwt = _objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

            try
            {
                int output = await adminRepository.createCustomList(request);

                if (output != 0)
                    adminRepository.InsertAdminLogs(request, null, null, Convert.ToInt64(FeatureTable.CustomList), Convert.ToInt64(Activity.Create), jwt.userid, request.CustomListID, _ipAddress, "User created custom list", LogActionType.UserLog, jwt.companyid);

                return Ok(output != 0);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while creating Custom List.");

                adminRepository.InsertAdminLogs(null, null, ex, Convert.ToInt64(FeatureTable.CustomList), Convert.ToInt64(Activity.Create), jwt.userid, 0, _ipAddress, "Error while creating custom list", LogActionType.Exception, jwt.companyid);

                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
            }
        }


        #endregion

        #region -------------------CFG_tblTranFormat----------------------------
        [Authorize]
        [HttpGet("getTranFormat")]
        public async Task<ActionResult<List<CFG_tblTranFormat>>> getTranFormat()
        {
            var jwt = _objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

            try
            {
                var list = await adminRepository.getTranFormat();

                adminRepository.InsertAdminLogs(null, null, null, Convert.ToInt64(FeatureTable.TranFormat), Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "User viewed transaction formats", LogActionType.UserLog, jwt.companyid);

                return Ok(list);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while fetching transaction format list.");

                adminRepository.InsertAdminLogs(null, null, ex, Convert.ToInt64(FeatureTable.TranFormat), Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "Error while fetching transaction formats", LogActionType.Exception, jwt.companyid);

                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
            }
        }

        [Authorize]
        [HttpGet("getTranFormat/{id}")]
        public async Task<ActionResult<CFG_tblCustomList>> GetTranFormatById(long id)
        {
            var jwt = _objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

            try
            {
                var bank = await adminRepository.GetTranFormatById(id);

                if (bank == null)
                    return NotFound();

                adminRepository.InsertAdminLogs(bank, null, null, Convert.ToInt64(FeatureTable.TranFormat), Convert.ToInt64(Activity.View), jwt.userid, id, _ipAddress, "User viewed transaction format by ID", LogActionType.UserLog, jwt.companyid);

                return Ok(bank);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while fetching CustomList.");

                adminRepository.InsertAdminLogs(null, null, ex, Convert.ToInt64(FeatureTable.TranFormat), Convert.ToInt64(Activity.View), jwt.userid, id, _ipAddress, "Error while fetching transaction format by ID", LogActionType.Exception, jwt.companyid);

                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
            }
        }

        [Authorize]
        [HttpGet("getTranFormatByFeature")]
        public async Task<ActionResult<List<CFG_tblCustomList>>> GetTranFormatByFeature([FromBody] CFG_tblCustomListRequest request)
        {
            try
            {
                var bank = await adminRepository.getTranFormatByFeature(request.featureID,request.companyId);

                if (bank == null)
                    return NotFound();

                return Ok(bank);

            }
            catch (Exception ex)
            {

                _logger.LogError(ex, "Error while fetching CustomList.");
                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
            }
        }

        [Authorize]
        [HttpDelete("deleteTranFormat")]
        public async Task<ActionResult<bool>> DeleteTranFormat([FromBody] DeleteTranFormatRequest req)
        {
            var jwt = _objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

            try
            {
                bool result = await adminRepository.DeleteTranFormat(req.FeatureId, req.CompanyId);

                if (result)
                    adminRepository.InsertAdminLogs(result, null, null, Convert.ToInt64(FeatureTable.TranFormat), Convert.ToInt64(Activity.Delete), jwt.userid, req.FeatureId, _ipAddress, "User deleted transaction format", LogActionType.UserLog, jwt.companyid);

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while deleting TranFormat.");

                adminRepository.InsertAdminLogs(null, null, ex, Convert.ToInt64(FeatureTable.TranFormat), Convert.ToInt64(Activity.Delete), jwt.userid, req.FeatureId, _ipAddress, "Error while deleting transaction format", LogActionType.Exception, jwt.companyid);

                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
            }
        }

        [Authorize]
        [HttpPut("updateTranFormat")]
        public async Task<ActionResult<bool>> UpdateTranFormat([FromBody] List<CFG_tblTranFormat> request)
        {
            var jwt = _objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

            try
            {
                int output = await adminRepository.updateTranFormat(request);

                if (output != 0)
                    adminRepository.InsertAdminLogs(null, request.Cast<object>().ToList(), null, Convert.ToInt64(FeatureTable.TranFormat), Convert.ToInt64(Activity.Edit), jwt.userid, 0, _ipAddress, "User updated transaction format(s)", LogActionType.UserLog, jwt.companyid);

                return Ok(output != 0);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while updating TranFormat.");

                adminRepository.InsertAdminLogs(null, request.Cast<object>().ToList(), ex, Convert.ToInt64(FeatureTable.TranFormat), Convert.ToInt64(Activity.Edit), jwt.userid, 0, _ipAddress, "Error while updating transaction format(s)", LogActionType.Exception, jwt.companyid);

                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
            }
        }

        [Authorize]
        [HttpPost("createTranFormat")]
        public async Task<ActionResult<bool>> CreateTranFormat([FromBody] List<CFG_tblTranFormat> request)
        {
            var jwt = _objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

            try
            {
                int output = await adminRepository.createTranFormat(request);

                if (output != 0)
                    adminRepository.InsertAdminLogs(null, request.Cast<object>().ToList(), null, Convert.ToInt64(FeatureTable.TranFormat), Convert.ToInt64(Activity.Create), jwt.userid, 0, _ipAddress, "User created transaction format(s)", LogActionType.UserLog, jwt.companyid);

                return Ok(output != 0);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while creating TranFormat.");

                adminRepository.InsertAdminLogs(null, request.Cast<object>().ToList(), ex, Convert.ToInt64(FeatureTable.TranFormat), Convert.ToInt64(Activity.Create), jwt.userid, 0, _ipAddress, "Error while creating transaction format(s)", LogActionType.Exception, jwt.companyid);

                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
            }
        }


        #endregion

        #region -------Chart Details---------
        [Authorize]
        [HttpGet("getChartDetails")]
        public async Task<IActionResult> GetChartDetails()
        {
            try
            {
                var list = await adminRepository.getChartDetail();
                return SetApiResponse("Success", StatusCodes.Status200OK, list, "Success");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while fetching custom list.");
                return SetApiResponse("Error", StatusCodes.Status500InternalServerError, null, "Error");
            }
        }
        [Authorize]
        [HttpGet("getChartDetailById/{featureId}")]
        public async Task<IActionResult?> getChartDetailById(long featureId)
        {
            try
            {
                var chart = await adminRepository.getChartDetailById(featureId);

                if (chart == null)
                    return SetApiResponse("NotFound", StatusCodes.Status404NotFound, null, "NotFound");

                return SetApiResponse("Success", StatusCodes.Status200OK, chart, "Success");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while fetching ChartDetail.");
                return SetApiResponse("Error", StatusCodes.Status500InternalServerError, null, "Error");
            }
        }
        [Authorize]
        [HttpPost("createChartDetail")]
        public async Task<IActionResult> createChartDetail([FromBody] CFG_tblChartDetail request)
        {
            try
            {
                
                int output = await adminRepository.InsertChartDetailAsync(request);
                if (output == 1)
                {
                    return SetApiResponse("Success", StatusCodes.Status200OK, output, "Success");
                }
                else
                {
                    return SetApiResponse("Error", StatusCodes.Status500InternalServerError, output, "Error");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while creating ChartDetail.");
                return SetApiResponse("Error", StatusCodes.Status500InternalServerError, null, "Error");
            }
        }
        [Authorize]
        [HttpPut("updateChartDetail")]
        public async Task<IActionResult> updateChartDetail([FromBody] CFG_tblChartDetail request)
        {
            try
            {
                int output = await adminRepository.UpdateChartDetailAsync(request);
                return SetApiResponse("Success", StatusCodes.Status200OK, output, "Success");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while updating ChartDetail.");
                return SetApiResponse("Error", StatusCodes.Status500InternalServerError, null, "Error");
            }
        }
        [Authorize]
        [HttpDelete("deleteChartDetail/{featureId}")]
        public async Task<IActionResult> DeleteChartDetail(long featureId)
        {
            try
            {
                bool output = await adminRepository.DeleteChartDetailAsync(featureId);
                if (output == true)
                {
                    return SetApiResponse("Success", StatusCodes.Status200OK, output, "Success");
                }
                else
                {
                    return SetApiResponse("Error", StatusCodes.Status500InternalServerError, output, "Error");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while updating ChartDetail.");
                return SetApiResponse("Error", StatusCodes.Status500InternalServerError, null, "Error");
            }
        }

        #endregion

        public class DeleteTranFormatRequest
        {
            public int FeatureId { get; set; }
            public int CompanyId { get; set; }
        }
        public class DeleteCustomListRequest
        {
            public long customlistId { get; set; }
        }

        public class CFG_tblCustomListRequest
        {
            public long featureID { get; set; }
            public long companyId { get; set; }
        }
        public class ChartDetailRequest
        {
            public long featurId { get; set; }
        }

        [HttpPost("SetApiResponse")]
        public IActionResult SetApiResponse(string msgStatus, int code, Object data, string msg)
        {
            ApiResponse response = new ApiResponse();
            response.MessageStatus = msgStatus;
            response.StatusCode = code;
            response.Data = data;
            response.Message = msg;

            return code switch
            {
                StatusCodes.Status200OK => Ok(response),
                StatusCodes.Status201Created => StatusCode(201, response),
                StatusCodes.Status204NoContent => NoContent(),
                StatusCodes.Status400BadRequest => BadRequest(response),
                StatusCodes.Status404NotFound => NotFound(response),
                StatusCodes.Status401Unauthorized => Unauthorized(response),
                StatusCodes.Status500InternalServerError => StatusCode(500, response),
                _ => StatusCode(code, response)
            };
        }
    }
}
