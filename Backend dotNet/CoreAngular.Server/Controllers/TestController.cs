using System.Collections;
using System.Drawing.Drawing2D;
using BL_DLL.Controller;
using BL_DLL.General;
using BL_DLL.UserRepo;
using ERP_BLL.Classes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.Logging;
using MODELS_DLL.Models;
using static BL_DLL.Controller.TestRepository;
using static CoreAngular.Server.Controllers.UserController;
using static ERP_BLL.Classes.clsGeneralFunction;

namespace CoreAngular.Server.Controllers
{
    [ApiController]
    [Route("[controller]")]
    [EnableCors("AllowAngularDevOrigin")]
    public class TestController : Controller
    {
        private readonly IConfiguration _configuration;
        private readonly TestRepository _testRepository;
        private readonly ILogger<TestController> _logger;
        private readonly clsEncryption _encryption;
        private readonly clsGeneralFunction _security;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private clsNetworkUtils _network;
        private readonly UserRoleRepository _userRoleRepository;
        private readonly clsExcelUtility _uploader;

        public TestController(ILogger<TestController> logger, IConfiguration configuration, clsEncryption encryption, IHttpContextAccessor httpContextAccessor, clsNetworkUtils network, clsGeneralFunction general, UserRoleRepository userRoleRepo, clsExcelUtility uploader)
        {
            //_httpClient = httpClient;
            //obj = new ERPCoreContextDataAnnotations();
            _logger = logger;
            _configuration = configuration;
            _encryption = encryption;
            _httpContextAccessor = httpContextAccessor;
            _network = network;
            _security = general;
            _userRoleRepository = userRoleRepo;
            //_testRepository = new TestRepository(configuration, httpContextAccessor, network, _security, userRoleRepo);
            _uploader = uploader;
            //jwt= new JwtSlidingExpirationMiddleware(context,configuration);
        }

        [HttpPost("CalculateTaxes")]
        public ActionResult<string> CalculateTaxes([FromBody] CalculateTax tax)
        {
            string result = _testRepository.CalculateTax(tax.TaxID, tax.pQty, tax.pRate, tax.Tax1, tax.Tax2, tax.Tax3, tax.Tax4, tax.Tax5, tax.pDis1, tax.pDis2, tax.pDis3, tax.pDis4, tax.pDis5);

          return result;
        }

        [HttpPost("GetSecurityDetails")]
        public ActionResult<SecurityMethods> GetSecurityDetails()
        {
            //_logger.LogInformation("GetSecurityDetails called");
            string macaddress = _network.GetMACAddress();
            string motherboardId = _network.GetMotherboardID();
            string processorID = _network.GetProcessorId();

            var securityInfo = new SecurityMethods
            {
                MACAddress = macaddress,
                MotherboardId = motherboardId,
                ProcessorID = processorID
            };
            _logger.LogInformation(securityInfo.MACAddress.ToString() + "/" + securityInfo.MotherboardId.ToString() + "/" + securityInfo.ProcessorID.ToString());
            return Ok(securityInfo);
        }

        [HttpGet("GenerateIdentification")]
        public ActionResult<string> GenerateIdentification()
        {
            string getlisenceKey = _network.GenerateIdentification();
            return getlisenceKey;
        }


        [HttpPost("GenerateLisence")]
        public ActionResult<string> GenerateLisence([FromBody] LicenseRequest identification)
        {
            string getlisenceKey = _network.GenerateLisence(identification.IdentificationID);
            return getlisenceKey;

            //JWTReturnResponse response = _security.GetJWTResponse(_httpContextAccessor.HttpContext);
            //CFG_tblUser user = _userRoleRepository.GetUserByUserId(response.userid);

            ////byte[] cipherBytes = Convert.FromBase64String(user.Password); // decode Base64 to byte[]
            ////string decryptedPassword = _encryption.DecryptPass(cipherBytes);

            //string getlisenceKey = _network.GenerateIdentificationID(user.UserName, "U5QUcjaycsfvnlfgfs4Hvw");
            //return getlisenceKey;
        }




        // byte[] file = _uploader.GenerateExcelWithSqlColumns(tablename, withdata);            

        //string fileName = tablename + ".xlsx";
        //string contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

        //return File(file, contentType, fileName);
        //return File(file, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);

        //public class GeneralRequest
        //{
        //    public int FeatureID { get; set; }
        //    public int CompanyID { get; set; }
        //    public DateTime Date { get; set; }
        //    public long? PRefID { get; set; }
        //}
        public class LicenseRequest
        {
            public string IdentificationID { get; set; }
        }

        public class CalculateTax
        {
            public string TaxID { get; set; }
            public string pQty { get; set; }
            public string pRate { get; set; }

            public string Tax1 { get; set; } = string.Empty;
            public string Tax2 { get; set; } = string.Empty;
            public string Tax3 { get; set; } = string.Empty;
            public string Tax4 { get; set; } = string.Empty;
            public string Tax5 { get; set; } = string.Empty;
            public string pDis1 { get; set; } = string.Empty;
            public string pDis2 { get; set; } = string.Empty;
            public string pDis3 { get; set; } = string.Empty;
            public string pDis4 { get; set; } = string.Empty;

            public string pDis5 { get; set; } = string.Empty;
        }

    }
}
