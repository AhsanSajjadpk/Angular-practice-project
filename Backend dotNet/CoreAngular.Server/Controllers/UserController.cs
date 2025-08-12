using System.Configuration;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using BL_DLL.AdminRepository;
using BL_DLL.Controller;
using BL_DLL.General;
using BL_DLL.GeneralRepo;
using BL_DLL.UserRepo;
using CoreAngular.Server.SignalRHub;
using ERP_BLL.Classes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using MODELS_DLL.Models;
using OtpNet;
using static CoreAngular.Server.AdminController.AdminController;
using static CoreAngular.Server.Controllers.Configuration.BranchController;
using static CoreAngular.Server.Controllers.GeneralController;
using static ERP_BLL.Classes.clsGeneralFunction;

namespace CoreAngular.Server.Controllers
{
    [ApiController]
    [Route("Client/[controller]")]
    [EnableCors("AllowAngularDevOrigin")]
    public class UserController : BaseController<UserRoleRepository>
    {
        private readonly IConfiguration _configuration;
        private readonly UserRoleRepository userRepository;
        private readonly CurrencyRepository currencyRepository;
        private readonly GeneralRepository generalRepository;
        public readonly AdminRepository adminRepository;
        //private readonly ILogger<UserRepository> _logger;
        private readonly clsGeneralFunction objgeneral;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private clsNetworkUtils _network;
        private readonly Email objemail;
        private readonly string _ipAddress;
        private readonly UserRepository _repository;
        private readonly LicenseValidator _license;
        private readonly clsEncryption _clsEncryption;
        private string CompanyPin = "";

        public UserController(clsGeneralFunction general, IHttpContextAccessor httpContextAccessor, clsNetworkUtils network, Email email, LicenseValidator license, clsEncryption encryption
            , CurrencyRepository _currencyRepository, GeneralRepository _generalRepository, AdminRepository _adminRepo, IConfiguration configuration, clsEncryption clsEncryption)
        : base(general, httpContextAccessor)
        { 
            _httpContextAccessor = httpContextAccessor;
            _network = network;
            objemail = email;
            objgeneral = general;
            userRepository = new UserRoleRepository(network, objgeneral, email, encryption, new FeatureHeadRepository(general, encryption));
            //_ipAddress = httpContextAccessor.HttpContext?.Connection?.RemoteIpAddress?.ToString();
            _repository = new UserRepository(general);
            _configuration = configuration;
            _license = license;
            currencyRepository = _currencyRepository;
            generalRepository = _generalRepository;
            adminRepository = _adminRepo;
            _clsEncryption = clsEncryption;

            CompanyPin = _configuration.GetValue<string>("AppSettings:CompanyPin") ?? "";
        }

        #region  -------------------User -----------------------
        [Authorize]
        [HttpPost("GetUsers")]
        public async Task<IActionResult> GetUsers([FromBody] UserFilter filter)
        {
            try
            {
                var response = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
                var userlist = await userRepository.GetUsers(response.companyid, filter);
                return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, userlist, AppMessages.Success);
            }
            catch (Exception ex)
            {
                //_logger.LogError(ex, "Error while fetching users.");
                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
            }
        }


        [Authorize]
        [HttpGet("GetUserProfile")]
        public async Task<ActionResult<ApiResponse>> GetUserProfile()
        {
            try
            {
                UserProfile userlist;
                JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
                userlist = await userRepository.GetUserByUserProfile(jwt.userid);

                ApiResponse response = new ApiResponse();
                response.MessageStatus = "Success";
                response.StatusCode = StatusCodes.Status200OK;
                response.Data = userlist;
                response.Message = "Success";
                return response;
            }
            catch (Exception ex)
            {
                //_logger.LogError(ex, "Error while creating role.");
                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
            }
        }

        [Authorize]
        [HttpPost("createUser")]
        public async Task<ActionResult<bool>> CreateUser([FromBody] CFG_tblUser request)
        {
            try
            {
                JWTReturnResponse response = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

                int output = await userRepository.createUser(request, response.companyid);

                //_logger.LogInformation("User " + request.Email + " created Sucessfully", DateTime.Now);
                return Ok(output != 0);

            }
            catch (Exception ex)
            {
                //_logger.LogError(ex, "Error while creating user.");
                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
            }
        }

        [HttpPost("UserLogin")]
        public async Task<ActionResult<List<CFG_tblUser>>> UserLogin(UserLoginRequest req)
        {
            if (string.IsNullOrWhiteSpace(req.CompanyPin))
                req.CompanyPin = !CompanyPin.ToLower().Equals("none") || !CompanyPin.ToLower().Equals("-1") ? CompanyPin : "";

            if (string.IsNullOrWhiteSpace(req.CompanyPin))
                return Ok(new { error = "Company Pin is Required!" });


            var users = await userRepository.GetUser(req);


            try
            {
                var tokenHandler = new JwtSecurityTokenHandler();
                var key = Encoding.ASCII.GetBytes(_configuration["Jwt:Key"]!); // Secret key from appsettings.json

                if (users != null)
                {
                    if (users.ExpiryDate <= DateOnly.FromDateTime(DateTime.Now))
                        return BadRequest(new { error = "User account has expired." });

                    var clientDateFormat = GetDefaultOneValue<string>(GetOneValue("CFG_tblCompany", "DefaultDateFormat", $"CompanyID = {users.CompanyID} AND CompanyPin = '{req.CompanyPin}'"));
                    if (string.IsNullOrWhiteSpace(clientDateFormat))
                        clientDateFormat = ClientDateFormat;

                    var tokenDescriptor = new SecurityTokenDescriptor
                    {
                        Subject = new ClaimsIdentity(new[]
                        {
                        new Claim(ClaimTypes.Name, req.UserName),
                        new Claim("CompanyID", users.CompanyID.ToString()),
                        new Claim("UserID", users.UserID.ToString()),
                        new Claim("RoleID", users.RoleID.ToString())
                        }),
                        Expires = DateTime.UtcNow.AddDays(1), // token expiration
                        SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature),
                        Issuer = _configuration["Jwt:Issuer"],
                        Audience = _configuration["Jwt:Audience"]
                    };

                    var token = tokenHandler.CreateToken(tokenDescriptor);
                    string jwtToken = tokenHandler.WriteToken(token);

                    objgeneral.InsertSystemLogs(users, null, "", Convert.ToInt64(FeatureTable.User), Convert.ToInt64(Activity.View), users.UserID, users.UserID, _ipAddress, "User Login", "UL", users.CompanyID);

                    string IdentificationID = _license.ValidateID();

                    if (IdentificationID == "Verified")
                    {
                        //Update user lastlogin date
                        string ret = await userRepository.UpdateUserLastLogin(users.UserID);
                        return Ok(new
                        {
                            //identificationID = IdentificationID,
                            userName = users.UserName,
                            token = jwtToken,
                            dateFormat = clientDateFormat?.ToUpper(),
                            userID = _clsEncryption.EncryptDecryptString(users.UserID.ToString(), "E"),
                            companyID = _clsEncryption.EncryptDecryptString(users.CompanyID.ToString(), "E"),
                        });
                    }
                    else if (IdentificationID == "Invalid License key")
                    {
                        return BadRequest(new
                        {
                            error = "Invalid License key"
                        });
                    }
                    else
                    {
                        return Ok(new
                        {
                            identificationID = IdentificationID,
                        });
                    }

                }
                else
                {


                    //_logger.LogError("User or Password doesn't match ,User = " + req.UserName + " Password = " + req.Password);
                    objgeneral.InsertSystemLogs("", null, "User or Password doesn't match ,User = " + req.UserName, Convert.ToInt64(FeatureTable.User), Convert.ToInt64(Activity.View), 0, 0, _ipAddress, "User Login", "EX", 0);

                    return StatusCode(StatusCodes.Status401Unauthorized, "Invalid username or password.");
                }
            }
            catch (Exception ex)
            {
                //_logger.LogError(ex, "Error while fetching Users.");
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.User), Convert.ToInt64(Activity.View), 0, 0, _ipAddress, "User Login", "EX", 0);

                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
            }
        }

        [HttpPost("logout/{userID}")]
        public IActionResult Logout(string userID)
        {
            if (UserSessionHub.ActiveConnections.ContainsKey(userID))
                UserSessionHub.ActiveConnections.Remove(userID);

            if (ChatHub.ActiveConnections.ContainsKey(userID))
                ChatHub.ActiveConnections.Remove(userID);

            return Ok();
        }

        [Authorize]
        [HttpPut("updateUser")]
        public async Task<ActionResult<bool>> updateUser([FromBody] CFG_tblUser request)
        {
            try
            {
                JWTReturnResponse response = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
                request.CompanyID = response.companyid;
                request.ModifiedUserID = response.userid;
                int output = await userRepository.updateUser(request);
                return Ok(output != 0);
            }
            catch (Exception ex)
            {
                //_logger.LogError(ex, "Error while updating user.");
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.User), Convert.ToInt64(Activity.View), request.UserID, request.UserID, _ipAddress, "User Update the User", "EX", request.CompanyID);

                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
            }
        }

        [Authorize]
        [HttpDelete("deleteUser")]
        public async Task<IActionResult> deleteUser([FromBody] DeleteUser user)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.User), Convert.ToInt64(Activity.Delete), jwt.roleid))
                {
                    int output = await userRepository.deleteUser(user.userId, jwt.companyid);
                    return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, output, AppMessages.Success);
                }
                else
                {
                    return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status401Unauthorized, null, AppMessages.NoDeleteRight);
                }
            }
            catch (Exception ex)
            {
                //_logger.LogError(ex, "Error while deleting user.");
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.User), Convert.ToInt64(Activity.View), user.userId, user.userId, _ipAddress, "User DeleteUSer", LogActionType.Exception, jwt.companyid);
                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
            }
        }

        [Authorize]
        [HttpDelete("deleteMultipleUser")]
        public async Task<IActionResult> DeleteMultipleUser([FromBody] DeleteMultipleRequest request)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

            try
            {
                int output = await userRepository.DeleteMultipleUser(request.Ids, jwt.companyid);
                return SetApiResponse(AppMessages.Delete, StatusCodes.Status200OK, output, AppMessages.Delete);
            }
            catch (Exception ex)
            {
                //_logger.LogError(ex, "Error while deleting User.");
                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
            }
        }

        [Authorize]
        [HttpPost("UserChangePassword")]
        public async Task<IActionResult> UserChangePassword(UserChangePasswordRequest request)
        {
            JWTReturnResponse response = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

            string output = await userRepository.UserChangePassword(response.userid, request.Password, response.companyid);
            if (output == "")
            {
                return SetApiResponse(AppMessages.PasswordChanged, StatusCodes.Status200OK, null, AppMessages.PasswordChanged);
            }
            else
            {
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, AppMessages.Error); ;
            }
        }


        [Authorize]
        [HttpPost("updateUserPicture")]
        public async Task<IActionResult> updateUserPicture([FromForm] UserPictureRequest request)
        {
            ApiResponse response = new ApiResponse();
            var user = await userRepository.GetUserByUserId(request.UserID);

            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

            if (request.file != null && request.file.Length > 0)
            {
                string uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "Assets/UserPicture/");
                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);

                string fileExtension = Path.GetExtension(request.file.FileName);
                string uniqueFileName = user.UserID + "_" + user.UserName.Replace(" ", "") + fileExtension;
                string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    request.file.CopyTo(stream);
                }
                filePath = "Assets/UserPicture/" + uniqueFileName;
                user.UserPicture = filePath;

                await userRepository.updateUserPicture(user);
                objgeneral.InsertSystemLogs(user, null, null, Convert.ToInt64(FeatureTable.User),
                         Convert.ToInt64(Activity.Create), jwt.userid, request.UserID, _ipAddress, "User Upload Picture", LogActionType.UserLog, jwt.companyid);

                return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, filePath, AppMessages.Upload);
            }

            return SetApiResponse(AppMessages.Error, StatusCodes.Status400BadRequest, null, AppMessages.UploadError);
        }
        #endregion


        #region -----------------Password Policy-----------
        [Authorize]
        [HttpGet("GetPwdPolicies")]
        public async Task<IActionResult> GetPwdPolicies()
        {
            try
            {
                JWTReturnResponse response = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
                var policyList = await userRepository.GetPwdPolicyByCompanyId(response.companyid);
                return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, policyList, AppMessages.Success);
            }
            catch (Exception ex)
            {
                //_logger.LogError(ex, "Error while fetching password policies.");
                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
            }
        }
        [Authorize]
        [HttpPost("CreatePwdPolicy")]
        public async Task<ActionResult<bool>> CreatePwdPolicy([FromBody] CFG_tblPwdPolicy request)
        {
            try
            {
                JWTReturnResponse response = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
                request.CompanyID = response.companyid;
                request.CreatedDate = DateTime.Now;
                request.CreatedUserID = response.userid;

                int result = await userRepository.CreatePwdPolicy(request);
                return Ok(result > 0);
            }
            catch (Exception ex)
            {
                //_logger.LogError(ex, "Error while creating password policy.");
                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
            }
        }
        [Authorize]
        [HttpPost("UpdatePwdPolicy")]
        public async Task<ActionResult<bool>> UpdatePwdPolicy([FromBody] CFG_tblPwdPolicy request)
        {
            try
            {
                JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
                request.CompanyID = jwt.companyid;
                request.ModifiedUserID = jwt.userid;
                request.ModifiedDate = DateTime.Now;

                int output = await userRepository.UpdatePwdPolicy(request);
                return Ok(output != 0);
            }
            catch (Exception ex)
            {
                //_logger.LogError(ex, "Error while updating password policy.");
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.PasswordPolicy), Convert.ToInt64(Activity.Edit), request.TranID, request.CreatedUserID, _ipAddress, "Update Password Policy", "EX", request.CompanyID);

                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
            }
        }
        public class DeletePolicyRequest
        {
            public int TranID { get; set; }
        }

        [Authorize]
        [HttpDelete("DeletePwdPolicy")]
        public async Task<ActionResult<bool>> DeletePwdPolicy([FromBody] DeletePolicyRequest request)
        {
            JWTReturnResponse response = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                int output = await userRepository.DeletePwdPolicy(request.TranID);
                return Ok(output != 0);
            }
            catch (Exception ex)
            {
                //_logger.LogError(ex, "Error while deleting password policy.");
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.PasswordPolicy), Convert.ToInt64(Activity.Delete), request.TranID, response.userid, _ipAddress, "Delete Password Policy", "EX", response.companyid);

                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
            }
        }
        #endregion
        #region ------------User favourites---------------
        [Authorize]
        [HttpPost("addUserFavourites")]
        public async Task<ApiResponse> AddUserFavourites([FromBody] CFG_tblUserFavourite request)
        {
            try
            {
                JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
                int output = await userRepository.createUserFavourities(request, jwt.userid);

                if (output > 0)
                {
                    ApiResponse response = new ApiResponse();
                    response.MessageStatus = "Success";
                    response.StatusCode = StatusCodes.Status201Created;
                    response.Data = output;
                    response.Message = "Successfully Add to Favourites";
                    return response;
                }
                else
                {
                    ApiResponse response = new ApiResponse();
                    response.MessageStatus = "Error";
                    response.StatusCode = StatusCodes.Status500InternalServerError;
                    response.Data = "";
                    response.Message = "An error occured while Add to Favourites";
                    return response;
                }
            }
            catch (Exception ex)
            {
                ApiResponse response = new ApiResponse();
                response.MessageStatus = "Error";
                response.StatusCode = StatusCodes.Status500InternalServerError;
                response.Data = ex.Message;
                response.Message = "An error occured while Add to Favourites";
                return response;
            }
        }
        [Authorize]
        [HttpPost("removeUserFavourites")]
        public async Task<ApiResponse> RemoveUserFavourites([FromBody] CFG_tblUserFavourite request)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

            try
            {
                int output = await userRepository.removeUserFavourities(request, jwt.userid);

                ApiResponse response = new ApiResponse();
                response.MessageStatus = "Success";
                response.StatusCode = StatusCodes.Status201Created;
                response.Data = output;
                response.Message = "Successfully Removed from Favourites";
                return response;
            }
            catch (Exception ex)
            {
                ApiResponse response = new ApiResponse();
                response.MessageStatus = "Error";
                response.StatusCode = StatusCodes.Status500InternalServerError;
                response.Data = ex.Message;
                response.Message = "An error occured while Add to Favourites";
                return response;
            }
        }

        [Authorize]
        [HttpGet("getUserFavourites")]
        public async Task<ApiResponse> getUserFavourites()
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

            try
            {
                var output = await userRepository.getUserFavourites(jwt.userid);

                ApiResponse response = new ApiResponse();
                response.MessageStatus = "Success";
                response.StatusCode = StatusCodes.Status200OK;
                response.Data = output;
                response.Message = "Successfully get Favourites";
                return response;
            }
            catch (Exception ex)
            {
                ApiResponse response = new ApiResponse();
                response.MessageStatus = "Error";
                response.StatusCode = StatusCodes.Status500InternalServerError;
                response.Data = ex.Message;
                response.Message = "An error occured while get  Favourites";
                return response;
            }
        }

        #endregion

        #region  -------------------User Period Setting -----------------------

        [Authorize]
        [HttpGet("GetUserPeriodSettings/{userID}")]
        public async Task<ActionResult<List<CFG_tblUserPeriodSetting>>> GetUsersPeriodSettings(long userID)
        {
            JWTReturnResponse response = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                List<CFG_tblUserPeriodSetting> userlist = await userRepository.getUserPeriodSettings(userID, response.companyid);
                return userlist;
            }
            catch (Exception ex)
            {
                //_logger.LogError(ex, "Error while creating UserPeriod Setting.");
                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
            }
        }

        [Authorize]
        [HttpPost("getUserPeriodSettingsByFeatureId")]
        public async Task<ActionResult<CFG_tblUserPeriodSetting>> getUserPeriodSettingsByFeatureId([FromBody] UserPeriodFeatureRequest req)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                CFG_tblUserPeriodSetting userlist = await userRepository.getUserPeriodSettingsByFeatureId(req.BranchId, req.FeatureId, jwt.companyid, jwt.userid);
                return userlist;
            }
            catch (Exception ex)
            {
                //_logger.LogError(ex, "Error while creating UserPeriod Setting.");
                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
            }
        }
        [Authorize]
        [HttpPost("createUserPeriodSetting")]
        public async Task<ActionResult<bool>> createUserPeriodSetting([FromBody] List<CFG_tblUserPeriodSetting> request)
        {
            try
            {
                JWTReturnResponse response = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

                int output = await userRepository.createUserPeriodSetting(request, response.companyid);

                return Ok(output != 0);
            }
            catch (Exception ex)
            {
                //_logger.LogError(ex, "Error while creating user.");
                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
            }
        }

        [Authorize]
        [HttpPut("updateUserPeriodSetting")]
        public async Task<ActionResult<bool>> updateUserPeriodSetting([FromBody] List<CFG_tblUserPeriodSetting> request)
        {
            try
            {
                JWTReturnResponse response = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
                //request.CompanyID = response.companyid;

                int output = await userRepository.updateUserPeriodSetting(request, response.companyid);
                return Ok(output != 0);
            }
            catch (Exception ex)
            {
                //_logger.LogError(ex, "Error while updating user.");
                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
            }
        }

        #endregion

        #region --------------------Role Setup-------------------
        [Authorize]
        [HttpPost("createRole")]
        public async Task<ActionResult<bool>> CreateRole([FromBody] CFG_tblRole request)
        {
            try
            {
                JWTReturnResponse response = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
                request.CompanyID = response.companyid;
                int output = await userRepository.createRole(request);
                return Ok(output != 0);
            }
            catch (Exception ex)
            {
                //_logger.LogError(ex, "Error while creating role.");
                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
            }
        }

        [Authorize]
        [HttpPut("updateRole")]
        public async Task<ActionResult<bool>> updateRole([FromBody] CFG_tblRole request)
        {
            try
            {
                JWTReturnResponse response = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
                request.CompanyID = response.companyid;


                int output = await userRepository.updateRole(request);
                return Ok(output != 0);
            }
            catch (Exception ex)
            {
                //_logger.LogError(ex, "Error while updating user.");
                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
            }
        }
        [Authorize]
        [HttpPost("GetRoles")]
        public async Task<IActionResult> GetRoles([FromBody] RoleFilter filter)
        {
            try
            {
                JWTReturnResponse response = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

                var rolelist = await userRepository.GetRoles(response.companyid, filter);

                return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, rolelist, AppMessages.Success);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
            }
        }

        [Authorize]
        [HttpDelete("deleteRole")]
        public async Task<ActionResult<bool>> deleteRole([FromBody] DeleteRole role)
        {
            try
            {
                //JWTReturnResponse response = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

                int output = await userRepository.deleteRole(role.roleId);
                return Ok(output != 0);
            }
            catch (Exception ex)
            {
                //_logger.LogError(ex, "Error while updating user.");
                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
            }
        }
        [Authorize]
        [HttpDelete("deleteMultipleRoles")]
        public async Task<IActionResult> DeleteMultipleRoles([FromBody] DeleteMultipleRequest req)
        {
            var deletedIds = new List<long>();
            var failedDeletions = new Dictionary<long, string>();

            try
            {
                foreach (var id in req.Ids)
                {
                    try
                    {
                        int result = await userRepository.deleteRole(id);
                        if (result > 0)
                        {
                            deletedIds.Add(id);
                        }
                        else
                        {
                            failedDeletions.Add(id, "Role not found or already deleted.");
                        }
                    }
                    catch (Exception exInner)
                    {
                        failedDeletions.Add(id, $"Error: {exInner.Message}");
                    }
                }

                var responseData = new
                {
                    Deleted = deletedIds,
                    Failed = failedDeletions
                };

                if (deletedIds.Count > 0 && failedDeletions.Count == 0)
                {
                    return Ok(new { status = true, message = "All roles deleted successfully.", data = responseData });
                }
                else if (deletedIds.Count > 0 && failedDeletions.Count > 0)
                {
                    return StatusCode(StatusCodes.Status207MultiStatus, new { status = false, message = "Some roles deleted, some failed.", data = responseData });
                }
                else
                {
                    return StatusCode(StatusCodes.Status409Conflict, new { status = false, message = "No roles deleted.", data = responseData });
                }
            }
            catch (Exception ex)
            {
                //_logger.LogError(ex, "Error while deleting multiple roles.");
                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
            }
        }

        #endregion

        #region ------------------RoleRights---------------------

        [Authorize]
        [HttpPost("createUserRoleRights")]
        public async Task<ActionResult<bool>> createUserRoleRights([FromBody] List<CFG_tblRoleRight> request)
        {
            try
            {
                int output = await userRepository.createUserRoleRights(request);
                return Ok(output != 0);
            }
            catch (Exception ex)
            {
                //_logger.LogError(ex, "Error while creating user.");
                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
            }
        }

        [Authorize]
        [HttpPut("updateRoleRights")]
        public async Task<ActionResult<bool>> updateRoleRights([FromBody] List<CFG_tblRoleRight> request)
        {
            try
            {
                int output = await userRepository.UpdateRoleRights(request);
                return Ok(output != 0);
            }
            catch (Exception ex)
            {
                //_logger.LogError(ex, "Error while updating role rights.");
                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
            }
        }


        [Authorize]
        [HttpPost("GetRoleRights")]
        public async Task<IActionResult> GetRoleRights([FromBody] GetRoleIDRequest rol)
        {
            try
            {

                List<CFG_tblRoleRight> rolelist = await userRepository.GetRoleRights(rol.roleId);
                return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, rolelist, AppMessages.Success);

            }
            catch (Exception ex)
            {
                //_logger.LogError(ex, "Error while fetching Company Features.");
                return SetApiResponse(AppMessages.NotFound, StatusCodes.Status500InternalServerError,null,AppMessages.NotFound);
            }
        }

        #endregion

        #region -------------------Password Policy-------------------
        [Authorize]
        [HttpPost("GetPasswordPolicy")]
        public async Task<ActionResult<CFG_tblPwdPolicy>> GetPasswordPolicy()
        {
            try
            {
                JWTReturnResponse response = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

                CFG_tblPwdPolicy rolelist = await userRepository.getPasswordPolicy(response.companyid);
                return Ok(new
                {
                    policy = rolelist
                    //token = jwtToken
                });

            }
            catch (Exception ex)
            {
                //_logger.LogError(ex, "Error while fetching Company Features.");
                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
            }
        }
        #endregion

        #region -----------Forget and Change Password --------------
        [HttpPost("ForgetPassword")]
        public async Task<ActionResult<string>> ForgetPassword(ForgetPasswordRequest request)
        {
            try
            {   //one time key generatin
                //var secretKey = KeyGeneration.GenerateRandomKey(20);
                //// Encode in Base32 for use with authenticator apps
                //var base32Secret = Base32Encoding.ToString(secretKey);

                var base32Secret = "ZPM5AMZJNQPDAEXDTYZKVEVXFOBUEGR";

                // Convert Base32 to byte array
                byte[] secretBytes = Base32Encoding.ToBytes(base32Secret);

                //Create a TOTP instance
                var totp = new Totp(secretBytes);

                // Get the current TOTP code
                string code = totp.ComputeTotp();

                CFG_tblForgetPassword policy = new CFG_tblForgetPassword();
                policy._2FA = code;
                policy.Email = request.Email;
                string output = await userRepository.ForgetPassword(policy);

                return Ok();//new
                            //{
                            //    policy = rolelist
                            //    //token = jwtToken
                            //});

            }
            catch (Exception ex)
            {
                //_logger.LogError(ex, "Error while fetching Company Features.");
                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
            }
        }
        [HttpPost("ChangePassword")]
        public async Task<ActionResult<string>> ChangePassword(ChangePasswordRequest request)
        {
            bool output = await userRepository.ChangePassword(request.Code, request.Email, request.Password);
            if (output == true)
            {
                return Ok();
            }
            return "Code Mismatch";
        }

        #endregion

        #region -------------------CustomList----------------------------
        [Authorize]
        [HttpPost("getCustomList")]
        public async Task<ActionResult<List<CFG_tblCustomList>>> getCustomList()
        {
            try
            {
                var list = await adminRepository.getCustomList();
                return Ok(list);
            }
            catch (Exception ex)
            {
                //_logger.LogError(ex, "Error while fetching custom list.");
                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
            }
        }
        [Authorize]
        [HttpGet("getCustomList/{id}")]
        public async Task<ActionResult<CFG_tblCustomList>> GetCustomListById(long id)
        {
            try
            {
                var bank = await adminRepository.GetCustomListById(id);

                if (bank == null)
                    return NotFound();

                return Ok(bank);

            }
            catch (Exception ex)
            {

                //_logger.LogError(ex, "Error while fetching CustomList.");
                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
            }
        }

        [Authorize]
        [HttpDelete("deleteCustomList")]
        public async Task<ActionResult<bool>> DeleteCustomList([FromBody] DeleteCustomListRequest req)
        {
            try
            {
                bool result = await adminRepository.DeleteCustomList(req.customlistId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                //_logger.LogError(ex, "Error while deleting Custom List.");
                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
            }
        }

        [Authorize]
        [HttpPut("updateCustomList")]
        public async Task<ActionResult<bool>> UpdateCustomList([FromBody] CFG_tblCustomList request)
        {
            try
            {
                int output = await adminRepository.updateCustomList(request);
                return Ok(output != 0);
            }
            catch (Exception ex)
            {
                //_logger.LogError(ex, "Error while updating CustomList.");
                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
            }
        }
        [Authorize]
        [HttpPost("createCustomList")]
        public async Task<ActionResult<bool>> CreateCustomList([FromBody] CFG_tblCustomList request)
        {
            try
            {
                int output = await adminRepository.createCustomList(request);
                return Ok(output != 0);
            }
            catch (Exception ex)
            {
                //_logger.LogError(ex, "Error while creating Custom List.");
                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
            }
        }

        #endregion

        #region ------------------Currency----------------
        [Authorize]
        [HttpGet("getCurrencies/{active?}")]
        public async Task<ActionResult<List<GEN_tblCurrency>>> getCurrencies(bool? active)
        {
            try
            {
                JWTReturnResponse response = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

                CurrencyFilter filter = new CurrencyFilter();
                filter.Active = true;
                var list = await currencyRepository.getCurrencies(response.companyid, filter);
                return Ok(list);
            }
            catch (Exception ex)
            {
                //_logger.LogError(ex, "Error while fetching currencies.");
                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
            }
        }
        [Authorize]
        [HttpGet("getCurrency/{id}")]
        public async Task<ActionResult<GEN_tblCurrency>> getCurrency(long id)
        {
            try
            {
                var currency = await currencyRepository.GetCurrency(id);


                if (currency == null)
                    return NotFound();

                return Ok(currency);

            }
            catch (Exception ex)
            {

                //_logger.LogError(ex, "Error while fetching Currency.");
                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
            }
        }

        [Authorize]
        [HttpDelete("deleteCurrency")]
        public async Task<ActionResult<bool>> DeleteCurrency([FromBody] GEN_tblCurrency request)
        {
            try
            {
                int output = await currencyRepository.deleteCurrency(request);
                return Ok(output != 0);
            }
            catch (Exception ex)
            {
                //_logger.LogError(ex, "Error while deleting Currency.");
                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
            }
        }
        [Authorize]
        [HttpDelete("deleteMultipleCurrency")]
        public async Task<IActionResult> DeleteMultiple([FromBody] DeleteMultipleRequest request)
        {
            try
            {
                int output = await currencyRepository.DeleteMultipleCurrency(request.Ids);
                return SetApiResponse(AppMessages.Delete, StatusCodes.Status200OK, output, AppMessages.Delete);
            }
            catch (Exception ex)
            {
                //_logger.LogError(ex, "Error while deleting Currency.");
                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
            }
        }
        [Authorize]
        [HttpPut("updateCurrency")]
        public async Task<ActionResult<bool>> updateCurrency([FromBody] GEN_tblCurrency request)
        {
            try
            {
                JWTReturnResponse response = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
                request.CompanyID = response.companyid;
                request.ModifiedUserID = response.userid;
                int output = await currencyRepository.updateCurrency(request);
                return Ok(output != 0);
            }
            catch (Exception ex)
            {
                //_logger.LogError(ex, "Error while updating Currency.");
                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
            }
        }
        [Authorize]
        [HttpPost("createCurrency")]
        public async Task<ActionResult<bool>> CreateCurrency([FromBody] GEN_tblCurrency request)
        {
            try
            {
                JWTReturnResponse response = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
                request.CompanyID = response.companyid;
                request.CreatedUserID = response.userid;

                int output = await currencyRepository.createCurrency(request);
                if (output != 0)
                {
                    return Ok();
                }
                else
                {
                    return BadRequest("Currency is not created.");
                }
            }
            catch (Exception ex)
            {
                //_logger.LogError(ex, "Error while creating Currency.");
                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
            }
        }

        #endregion

        #region User Mapping APIs

        [Authorize]
        [HttpGet("GetUserMappings")]
        public async Task<IActionResult> GetUserMappings([FromBody] UserMappingRequest req)
        {
            JWTReturnResponse response = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                var result = await _repository.GetUserMappings(req.UserID, response.companyid);
                if (result == null || !result.Any())
                    return Ok();

                return Ok(result);
            }
            catch (Exception ex)
            {
                //_logger.LogError(ex, "Error in GetUserMappings endpoint for CompanyId {CompanyId}", response.companyid);
                return StatusCode(500, "An error occurred while processing your request.");
            }
        }


        [Authorize]
        [HttpGet("GetUserMapping/{id}")]

        public async Task<ActionResult<List<CFG_tblUserMapping>>> GetUserMapping(long id)
        {
            try
            {
                List<CFG_tblUserMapping> result = await _repository.GetUserMappingById(id);
                // if (result == null)
                // return NotFound($"User mapping with ID {id} not found.");

                return Ok(result);
            }
            catch (Exception ex)
            {
                //_logger.LogError(ex, "Error in GetUserMapping endpoint for ID {TranId}", id);
                return StatusCode(500, "An error occurred while processing your request.");
            }
        }

        [Authorize]
        [HttpPost("CreateUserMapping")]

        public IActionResult CreateUserMapping([FromBody] CFG_tblUserMapping entity)
        {
            try
            {
                if (entity == null)
                    return BadRequest("User mapping data is required.");

                if (entity.CompanyID <= 0)
                    return BadRequest("Valid CompanyID is required.");

                if (entity.UserID <= 0)
                    return BadRequest("Valid UserID is required.");

                string ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "0.0.0.0";
                var result = _repository.CreateUserMapping(entity, ipAddress);

                return Ok(new
                {
                    tranId = result
                });
            }
            catch (Exception ex)
            {
                //_logger.LogError(ex, "Error in CreateUserMapping endpoint");
                return StatusCode(500, "An error occurred while processing your request.");
            }
        }


        [Authorize]
        [HttpPut("UpdateUserMapping")]
        public IActionResult UpdateUserMapping([FromBody] CFG_tblUserMapping entity)
        {
            try
            {
                if (entity == null)
                    return BadRequest("User mapping data is required.");

                if (entity.TranID <= 0)
                    return BadRequest("Valid TranID is required.");

                if (entity.CompanyID <= 0)
                    return BadRequest("Valid CompanyID is required.");

                if (entity.UserID <= 0)
                    return BadRequest("Valid UserID is required.");

                string ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "0.0.0.0";

                var result = _repository.UpdateUserMapping(entity, ipAddress);
                return Ok();
            }
            catch (Exception ex)
            {
                //_logger.LogError(ex, "Error in UpdateUserMapping endpoint for ID {TranId}", entity.TranID);
                return StatusCode(500, "An error occurred while processing your request.");
            }
        }


        [Authorize]
        [HttpDelete("DeleteUserMapping/{id}")]
        public async Task<IActionResult> DeleteUserMapping(long id)
        {
            try
            {
                if (id <= 0)
                    return BadRequest("Valid ID is required.");

                string ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "0.0.0.0";
                var result = await _repository.DeleteUserMapping(id, ipAddress);
                if (!result)
                    return NotFound($"User mapping with ID {id} not found.");

                return Ok(result);
            }
            catch (Exception ex)
            {
                //_logger.LogError(ex, "Error in DeleteUserMapping endpoint for ID {TranId}", id);
                return StatusCode(500, "An error occurred while processing your request.");
            }
        }
        [Authorize]
        [HttpDelete("deleteMultipleUserMapping")]
        public async Task<IActionResult> DeleteMultipleUserMapping([FromBody] DeleteMultipleRequest req)
        {
            var deletedIds = new List<long>();
            var failedDeletions = new Dictionary<long, string>();
            string ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "0.0.0.0";

            try
            {
                foreach (var id in req.Ids)
                {
                    try
                    {
                        if (id <= 0)
                        {
                            failedDeletions.Add(id, "Invalid ID.");
                            continue;
                        }

                        bool result = await _repository.DeleteUserMapping(id, ipAddress);
                        if (result)
                        {
                            deletedIds.Add(id);
                        }
                        else
                        {
                            failedDeletions.Add(id, $"User mapping with ID {id} not found.");
                        }
                    }
                    catch (Exception exInner)
                    {
                        failedDeletions.Add(id, $"Error: {exInner.Message}");
                    }
                }

                var response = new
                {
                    Deleted = deletedIds,
                    Failed = failedDeletions
                };

                if (deletedIds.Count > 0 && failedDeletions.Count == 0)
                {
                    return Ok(new { status = true, message = "All mappings deleted successfully.", data = response });
                }
                else if (deletedIds.Count > 0 && failedDeletions.Count > 0)
                {
                    return StatusCode(StatusCodes.Status207MultiStatus, new { status = false, message = "Some mappings deleted, some failed.", data = response });
                }
                else
                {
                    return StatusCode(StatusCodes.Status409Conflict, new { status = false, message = "No mappings were deleted.", data = response });
                }
            }
            catch (Exception ex)
            {
                //_logger.LogError(ex, "Error in DeleteMultipleUserMapping endpoint.");
                return StatusCode(500, "An error occurred while processing your request.");
            }
        }

        #endregion

        #region Check CompanyPin Text Box Visible in Login Page

        [HttpPost("IsCompanyPinVisible")]
        public async Task<IActionResult> GetShouldShowCompanyPin()
        {
            ApiResponse apiResponse = new ApiResponse();
            try
            {
                string companyPin = (CompanyPin.Equals("none", StringComparison.OrdinalIgnoreCase) ||
                                     CompanyPin.Equals("-1", StringComparison.OrdinalIgnoreCase))
                                    ? ""
                                    : CompanyPin;

                if (!string.IsNullOrWhiteSpace(companyPin))
                    apiResponse = new ApiResponse() { Data = false, Message = "Company Pin will Not Show!", MessageStatus = "Success", StatusCode = StatusCodes.Status200OK };
                else
                    apiResponse = new ApiResponse() { Data = true, Message = "Should Show Company Pin!", MessageStatus = "NotFound", StatusCode = StatusCodes.Status404NotFound };

            }
            catch (Exception ex)
            {
                //_logger.LogError(ex, "Error while fetching custom list.");
                apiResponse = new ApiResponse() { Data = true, Message = $"Internal server error! {ex.Message}", MessageStatus = "Error", StatusCode = StatusCodes.Status500InternalServerError };
            }
            return Ok(apiResponse);
        }

        #endregion

      
    }
    public class ForgetPasswordRequest
    {
        public string Email { get; set; }
    }
    public class ChangePasswordRequest
    {
        public string Code { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }

    }
    public class UserChangePasswordRequest
    {
        public string Password { get; set; }
    }

    public class SecurityMethods
    {
        public string MACAddress { get; set; }
        public string MotherboardId { get; set; }
        public string ProcessorID { get; set; }
    }

    public class DeleteUser
    {
        public long userId { get; set; }
    }
    public class DeleteRole
    {
        public long roleId { get; set; }
    }

    public class GetRoleIDRequest
    {
        public int roleId { get; set; }
    }
    public class DeleteUserPeriod
    {
        public long tranId { get; set; }
    }
    public class UserMappingRequest
    {
        public long UserID { get; set; }
    }
    public class UserPeriodRequest
    {
        public long UserID { get; set; }
    }

    public class UserPeriodFeatureRequest
    {
        public long BranchId { get; set; }
        public long FeatureId { get; set; }
    }

    public class UserPictureRequest
    {
        public long UserID { get; set; }
        public IFormFile file { get; set; }
    }
}
