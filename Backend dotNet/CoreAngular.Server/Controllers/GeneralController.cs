using System.Data.SqlClient;
using System.Drawing;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using BL_DLL.Controller;
using BL_DLL.Controller.Configuration;
using BL_DLL.Controller.GeneralLedger;
using BL_DLL.Controller.SupplyChain;
using BL_DLL.General;
using BL_DLL.GeneralRepo;
using BL_DLL.PurchaseRepo;
using BL_DLL.UserRepo;
using ClosedXML.Excel;
using Dapper;
using DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle;
using DocumentFormat.OpenXml.Wordprocessing;
using ERP_BLL.Classes;
using ExcelDataReader;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using MODELS_DLL.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using static BL_DLL.GeneralRepo.GeneralRepository;

//using static CoreAngular.Server.Controllers.TestController;
using static ERP_BLL.Classes.clsGeneralFunction;

namespace CoreAngular.Server.Controllers
{
    [ApiController]
    [Route("Client/[controller]")]
    [EnableCors("AllowAngularDevOrigin")]
    public class GeneralController : BaseController<GeneralRepository>
    {
        private readonly GeneralRepository generalRepository;
        private readonly CostCenterRepository costRepository;
        private readonly ChartOfAccountRepository coaRepository;
        private readonly VoucherRepository voucherRepository;
        private readonly clsExcelUtility uploader;
        private readonly UserRoleRepository userRoleRepo;
        private readonly clsEncryption clsEncryption;
        private readonly PartyRepository partyRepo;
        private readonly SalesInvoiceRepository salRepo;
        private readonly PurchaseInvoiceRepository purRepo;
        private readonly DebitCreditNoteRepository drcrRepo;
        private readonly ReceiptPaymentRepository partyRecPayRepository;
        private readonly ItemRepository itemRepository;
        //private readonly BankRepository bankRepo;
        //private readonly BranchRepository branchRepository;
        //private readonly CurrencyRepository currencyRepository;
        private readonly CompanyRepository _companyRepository;
       // private readonly IConfiguration _configuration;

        private readonly SqlConnection _con;
        private string CompanyPin = "";
        private string CompanyWebsiteURL = "";
        private string SalesEmailAddess = "";
        private string MarketingEmailAddess = "";
        public string messageHtml = "";

        public GeneralController(
        clsGeneralFunction general,
        IHttpContextAccessor httpContextAccessor,
        GeneralRepository generalRepo, clsExcelUtility _uploader, CostCenterRepository _costRepository, UserRoleRepository _userRoleRepo,
            ChartOfAccountRepository _coaRepository, VoucherRepository _voucherRepository, clsEncryption _clsEncryption, PartyRepository _partyRepository, SalesInvoiceRepository _salRepo,
            PurchaseInvoiceRepository _purRepo, DebitCreditNoteRepository _debitCreditNoteRepository, ReceiptPaymentRepository _partyRecPayRepository,
            ItemRepository _itemRepository, BankRepository _bankRepo, BranchRepository _branchRepo, CurrencyRepository _currencyRepo, CompanyRepository companyRepository, IConfiguration configuration)
        : base(general, httpContextAccessor)
        {
            generalRepository = generalRepo;
            uploader = _uploader;
            costRepository = _costRepository;
            userRoleRepo = _userRoleRepo;
            coaRepository = _coaRepository;
            voucherRepository = _voucherRepository;
            partyRepo = _partyRepository;
            clsEncryption = _clsEncryption;
            string connectionString = GetConnectionString();
            _con = new SqlConnection(connectionString);
            salRepo = _salRepo;
            purRepo = _purRepo;
            drcrRepo = _debitCreditNoteRepository;
            partyRecPayRepository = _partyRecPayRepository;
            itemRepository = _itemRepository;
            //bankRepo = _bankRepo;
            //branchRepository = _branchRepo;
            //currencyRepository = _currencyRepo;
            _companyRepository = companyRepository;
            //_configuration = configuration;

            CompanyPin = configuration.GetValue<string>("AppSettings:CompanyPin") ?? "";
            CompanyWebsiteURL = configuration.GetValue<string>("AppSettings:CompanyWebsiteURL") ?? "";
            SalesEmailAddess = configuration.GetValue<string>("AppSettings:SalesEmailAddess") ?? "";
            MarketingEmailAddess = configuration.GetValue<string>("AppSettings:MarketingEmailAddess") ?? "";
            messageHtml = $@"<p>please contact our Sales & Marketing Department: <br> <b>Email:</b> <a href=""mailto:{SalesEmailAddess}"">{SalesEmailAddess}</a> - or - <a href=""mailto:{MarketingEmailAddess}"">{MarketingEmailAddess}</a><br>
                    <b>Website:</b> <a href=""{CompanyWebsiteURL}"">{CompanyWebsiteURL}</a></p>";
        }

        #region -------------------Fiscal Year----------------------------
        [Authorize]
        [HttpPost("getFiscalYear")]
        public async Task<IActionResult> GetFiscalYear([FromBody] FiscalYearFilter filter)
        {
            try
            {
                JWTReturnResponse response = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
                var list = await generalRepository.getFiscalYear(response.companyid, filter);
                return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, list, AppMessages.Success);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
            }
        }

        [Authorize]
        [HttpGet("getFiscalYear/{id}")]
        public async Task<ActionResult<CFG_tblFiscalYear>> GetFiscalYearById(long id)
        {
            try
            {
                var record = await generalRepository.GetCFG_tblFiscalYearById(id);

                if (record == null)
                    return NotFound();

                return Ok(record);

            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
            }
        }

        [Authorize]
        [HttpDelete("deleteFiscalYear")]
        public async Task<ActionResult<bool>> DeleteFiscalYear([FromBody] DeleteFiscalYearRequest req)
        {
            try
            {
                int result = await generalRepository.DeleteFiscalYear(req.fiscalId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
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
                    Convert.ToInt64(FeatureTable.FiscalYear),
                    Convert.ToInt64(Activity.Delete),
                    jwt.roleid))
                {
                    return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status401Unauthorized, null, AppMessages.NoDeleteRight);
                }

                foreach (var id in req.Ids)
                {
                    string validationMsg = objgeneral.CheckDeleteValidation("FiscalID", id, TableNameEnum.CFG_tblFiscalYear.ToString());
                    if (string.IsNullOrEmpty(validationMsg))
                    {
                        var result = await generalRepository.DeleteFiscalYear(id);
                        if (result > 0)
                        {
                            deletedIds.Add(id);
                            objgeneral.InsertSystemLogs(null, null, null, Convert.ToInt64(FeatureTable.FiscalYear),
                                Convert.ToInt64(Activity.Delete), jwt.userid, id, _ipAddress, "User Delete FiscalYear", LogActionType.UserLog, jwt.companyid);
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
                    Convert.ToInt64(FeatureTable.FiscalYear), Convert.ToInt64(Activity.Delete),
                    jwt.userid, req.Ids.FirstOrDefault(), _ipAddress, "DeleteMultipleFiscalYear",
                    LogActionType.Exception, jwt.companyid);

                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpPut("updateFiscalYear")]
        public async Task<ActionResult<bool>> UpdateFiscalYear([FromBody] CFG_tblFiscalYear request)
        {
            try
            {
                JWTReturnResponse response = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
                request.CompanyID = response.companyid;
                request.ModifiedUserID = response.userid;
                int output = await generalRepository.updateFiscalYear(request);
                return Ok(output != 0);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
            }
        }
        [Authorize]
        [HttpPost("createFiscalYear")]
        public async Task<ActionResult<bool>> CreateFiscalYear([FromBody] CFG_tblFiscalYear request)
        {
            try
            {
                JWTReturnResponse response = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
                request.CompanyID = response.companyid;
                request.CreatedUserID = response.userid;
                int output = await generalRepository.createFiscalYear(request);
                return Ok(output != 0);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
            }
        }

        #endregion
        [Authorize]
        [HttpPost("CreateID")]
        public ActionResult<string> CreateID([FromBody] GeneralRequest request)
        {
            if (request != null)
            {
                string result = "";
                var jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
                request.CompanyID = jwt.companyid;

                result = GenerateTransactionID(request.FeatureID, request.CompanyID, request.Date, request.PRefID, request.DocumentTypeId);

                return Ok(result);
            }
            return "";
        }

        [Authorize]
        [HttpPost("UploadDocument")]
        public async Task<IActionResult> UploadDocument([FromForm] UploadRequest request)
        {
            try
            {
                JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
                if (request.file != null && request.file.Length > 0)
                {

                    string folderName = Enum.GetName(typeof(FeatureTable), request.FeatureID) ?? "General";
                    string uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "Assets/Documents", folderName);
                    if (!Directory.Exists(uploadsFolder))
                        Directory.CreateDirectory(uploadsFolder);

                    string fileExtension = Path.GetExtension(request.file.FileName);
                    string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                    string uniqueFileName = request.TransactionID + "_" + timestamp + fileExtension;

                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        request.file.CopyTo(stream);
                    }

                    string relativePath = Path.Combine("Assets/Documents", folderName, uniqueFileName).Replace("\\", "/");

                    UploadDocument doc = new UploadDocument();
                    doc.file = relativePath;
                    doc.FeatureID = request.FeatureID.ToString();
                    doc.TransactionID = request.TransactionID;
                    doc.CreatedUserID = jwt.userid;
                    doc.CompanyId = jwt.companyid;
                    await generalRepository.UpdateDocument(doc);

                    return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, relativePath, AppMessages.Upload);
                }

            }
            catch (Exception ex)
            {
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, AppMessages.UploadError);
            }
            return SetApiResponse(AppMessages.Error, StatusCodes.Status400BadRequest, null, AppMessages.UploadError);
        }


        [Authorize]
        [HttpPost("GetDocuments")]
        public async Task<IActionResult> GetDocuments([FromBody] GetDocumentRequest request)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            UploadDocument doc = new UploadDocument();
            doc.FeatureID = request.FeatureID.ToString();
            doc.TransactionID = request.TransactionID;
            doc.CompanyId = jwt.companyid;
            List<UploadDocument> req = await generalRepository.GetDocuments(doc);
            if (req.Count > 0)
            {
                objgeneral.InsertSystemLogs(request, null, null, Convert.ToInt64(FeatureTable.VoucherHead),
                         Convert.ToInt64(Activity.Create), jwt.userid, 0, _ipAddress, "User Upload  document", "UL", jwt.companyid);

                return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, req, AppMessages.Upload);
            }

            return SetApiResponse(AppMessages.Error, StatusCodes.Status200OK, null, AppMessages.NotFound);
        }
        [Authorize]
        [HttpDelete("DeleteDocument")]
        public async Task<IActionResult> DeleteDocument([FromBody] DeleteDocumentRequest request)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

            int req = await generalRepository.DeleteDocument(request.DocumentId);
            if (req == 0)
            {
                objgeneral.InsertSystemLogs(request, null, null, Convert.ToInt64(FeatureTable.VoucherHead),
                         Convert.ToInt64(Activity.Create), jwt.userid, request.DocumentId, _ipAddress, "User delete document", "UL", jwt.companyid);

                return SetApiResponse(AppMessages.Delete, StatusCodes.Status200OK, req, AppMessages.Delete);
            }

            return SetApiResponse(AppMessages.Error, StatusCodes.Status400BadRequest, null, AppMessages.UploadError);
        }

        [Authorize]
        [HttpGet("GetChartDetails")]
        public ActionResult<ApiResponse> GetChartDetails()
        {
            ApiResponse apiResponse = new ApiResponse();
            var jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

            List<CFG_tblChartDetail> result = generalRepository.GetChartDetailData();
            if (result.Count == 0)
            {
                apiResponse = new ApiResponse() { Data = result, Message = AppMessages.Success, StatusCode = StatusCodes.Status200OK };
            }
            return Ok(result);
        }

        [HttpPost("createSystemLogs")]
        public async Task<IActionResult> CreateSystemLog([FromBody] CFG_tblSystemLog dto)
        {
            if (dto == null)
                return BadRequest("Invalid log data");

            int result = await generalRepository.CreateSystemLogs(dto);
            return Ok(result != 0);
        }

        [Authorize]
        [HttpPost("getSystemLogs")]
        public async Task<IActionResult> GetSystemLog([FromBody] SystemLogFilter filter)
        {
            var jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

            var result = await generalRepository.getSystemLogs(jwt.companyid, jwt.userid, filter);

            return SetApiResponse(AppMessages.Success, 200, result, "Get System logs");
        }


        [Authorize]
        [HttpGet("downloadTemplate/{featureId}/{withdata}")]
        public IActionResult DownloadTemplate(long featureId, bool withdata)
        {
            var jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            string fileName = "";
            byte[] excelData = null;

            if (featureId == Convert.ToInt64(FeatureTable.CostCenter))
            {
                List<CostCenter> list = generalRepository.GetCostCenterData();
                fileName = "CostCenterTemplate.xlsx";
                excelData = uploader.ExportToExcel(list, withdata);
            }
            else if (featureId == Convert.ToInt64(FeatureTable.ChartOfAccount))
            {
                List<ChartOfAccount> list = generalRepository.GetChartOfAccountData();
                fileName = "ChartOfAccountTemplete.xlsx";
                excelData = uploader.ExportToExcel(list, withdata);
            }
            else if (featureId == Convert.ToInt64(FeatureTable.Party))
            {
                List<PartyDownloadDTO> list = generalRepository.GetPartyData();
                fileName = "PartyTemplate.xlsx";
                excelData = uploader.ExportToExcel(list, withdata);
            }
            else if (featureId == Convert.ToInt64(FeatureTable.SalesInvoice))
            {
                System.Data.DataTable dt = generalRepository.GetSalesOrderDataTemplate();
                object silist = RemoveColumnFromData<CFG_tblFeatureColumn>(jwt.companyid, "Sale", false, true, dt);

                fileName = "SalesInvoiceTemplate.xlsx";
                excelData = uploader.ExportToExcel(dt, withdata);
            }
            else if (featureId == Convert.ToInt64(FeatureTable.PartyDebitCreditNote))
            {
                System.Data.DataTable dt = generalRepository.GetPartyDebitCreditNoteTemplate();
                object silist = RemoveColumnFromData<CFG_tblFeatureColumn>(jwt.companyid, "Sale", false, true, dt);

                fileName = "DebitCreditNoteTemplate.xlsx";
                excelData = uploader.ExportToExcel(dt, withdata);
            }
            else if (featureId == Convert.ToInt64(FeatureTable.PartyPayments))
            {
                System.Data.DataTable dt = generalRepository.GetPartyPaymentTemplate();
                object silist = RemoveColumnFromData<CFG_tblFeatureColumn>(jwt.companyid, "Payable", false, true, dt);

                fileName = "PartyPaymentTemplate.xlsx";
                excelData = uploader.ExportToExcel(dt, withdata);
            }
            else if (featureId == Convert.ToInt64(FeatureTable.PartyReceipts))
            {
                System.Data.DataTable dt = generalRepository.GetPartyReceiptTemplate();
                object silist = RemoveColumnFromData<CFG_tblFeatureColumn>(jwt.companyid, "Receivable", false, true, dt);

                fileName = "PartyReceiptTemplate.xlsx";
                excelData = uploader.ExportToExcel(dt, withdata);
            }
            else if (featureId == Convert.ToInt64(FeatureTable.Item))
            {
                System.Data.DataTable dt = itemRepository.GetItemTemplate();
                object silist = RemoveColumnFromData<CFG_tblFeatureColumn>(jwt.companyid, "Receivable", false, true, dt);

                fileName = "ItemTemplate.xlsx";
                excelData = uploader.ExportToExcel(dt, withdata);
            }
            else
            {
                return BadRequest("Invalid feature ID or no data to export.");
            }

            return File(
                fileContents: excelData,
                contentType: "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                fileDownloadName: fileName
            );
        }

        [Authorize]
        [HttpPost("UploadData/{featureId}")]
        public async Task<IActionResult> UploadData(IFormFile file, long featureId)
        {
            ApiResponse response = new ApiResponse();
            try
            {
                var jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
                if (file == null || file.Length == 0)
                {
                    return SetApiResponse(AppMessages.Error, StatusCodes.Status400BadRequest, null, AppMessages.NoFileUpload);
                }

                var allowedExtensions = new[] { ".xls", ".xlsx" };
                var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();

                if (!allowedExtensions.Contains(fileExtension))
                {
                    return SetApiResponse(AppMessages.Error, StatusCodes.Status400BadRequest, null, AppMessages.OnlyExcel);
                }

                var allowedMimeTypes = new[]
                {
                    "application/vnd.ms-excel",
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
                };

                if (!allowedMimeTypes.Contains(file.ContentType))
                {
                    return SetApiResponse(AppMessages.Error, StatusCodes.Status400BadRequest, null, AppMessages.InvalidMimeType);
                }

                var filePath = Path.Combine("Uploads", file.FileName);

                using (var stream1 = new FileStream(filePath, FileMode.Create))
                {
                    file.CopyTo(stream1);
                }

                using var stream = new MemoryStream();
                file.CopyTo(stream);
                stream.Position = 0;

                using var workbook = new XLWorkbook(stream);
                var worksheet = workbook.Worksheets.FirstOrDefault();

                if (worksheet == null)
                {
                    return SetApiResponse(AppMessages.Error, StatusCodes.Status400BadRequest, null, AppMessages.NoWorkSheetFound);
                }

                Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
                using var reader = ExcelReaderFactory.CreateReader(stream);
                var dataSet = reader.AsDataSet(new ExcelDataSetConfiguration
                {
                    ConfigureDataTable = _ => new ExcelDataTableConfiguration { UseHeaderRow = true }
                });
                var dataTable = dataSet.Tables[0];

                switch (featureId)
                {
                    #region --------------------Cost Center--------------
                    case (long)FeatureTable.CostCenter:
                        var existingCostCenters = await costRepository.GetCostCenters(jwt.companyid, null);

                        var (validCostCenters, msgCost, costCenters) = costRepository.ValidateAndPrepareCostCenters(
                            dataTable, jwt.companyid, jwt.userid, existingCostCenters.CostCenter);

                        if (!validCostCenters)
                        {
                            return SetApiResponse(AppMessages.Error, StatusCodes.Status400BadRequest, null, msgCost);
                        }

                        var costResponse = await costRepository.BatchCreateCostCenters(costCenters, jwt.companyid, dataTable);
                        return SetApiResponse(costResponse.MessageStatus, (int)costResponse.StatusCode, costResponse.Data, costResponse.Message);
                    #endregion
                    #region ----------------ChartOfAccount-----------------
                    case (long)FeatureTable.ChartOfAccount:
                        //var existingChartOfAccounts = await coaRepository.getChartOfAccounts(jwt.companyid, null);


                        var result = await coaRepository.getChartOfAccounts(jwt.companyid, null);
                        var centers = result.coalist;

                        if (centers.Count > 0)
                        {
                            var (validCOA, msgCOA, chartOfAccounts) = await coaRepository.ValidateAndPrepareCOA(
                                dataTable, jwt.companyid, jwt.userid, centers);

                            if (!validCOA)
                            {
                                return SetApiResponse(AppMessages.Error, StatusCodes.Status400BadRequest, null, msgCOA);
                            }
                        }

                        var coaResponse = await coaRepository.UploadChartOfAccountData(dataTable, jwt.companyid, jwt.userid);
                        return SetApiResponse(coaResponse.MessageStatus, (int)coaResponse.StatusCode, coaResponse.Data, coaResponse.Message);
                    #endregion

                    #region --------------Voucher Head --------------
                    case (long)FeatureTable.VoucherHead:
                        var voucherResponse = await voucherRepository.UploadVoucherData(dataTable, jwt.companyid, jwt.userid);
                        return SetApiResponse(voucherResponse.MessageStatus, (int)voucherResponse.StatusCode, voucherResponse.Data, voucherResponse.Message);
                    #endregion
                    #region ------------------Role -----------------------
                    case (long)FeatureTable.Role:
                        try
                        {
                            var roleResponse = await userRoleRepo.UploadRoleRightsData(dataTable, jwt.companyid, jwt.userid);
                            return SetApiResponse(roleResponse.MessageStatus, (int)roleResponse.StatusCode, roleResponse.Data, roleResponse.Message);
                        }
                        catch (Exception ex)
                        {
                            return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
                        }
                    #endregion
                    #region -----------------Party -------------------
                    case (long)FeatureTable.Party:
                        try
                        {
                            var partyResponse = await partyRepo.UploadPartyData(dataTable, jwt.companyid, jwt.userid);

                            return SetApiResponse(partyResponse.MessageStatus, (int)partyResponse.StatusCode, partyResponse.Data, partyResponse.Message);
                        }
                        catch (Exception ex)
                        {
                            return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
                        }
                    #endregion
                    #region ------------------Item--------------------
                    case (long)FeatureTable.Item:
                        try
                        {
                            var roleResponse = await itemRepository.UploadItemData(dataTable, jwt.companyid, jwt.userid);

                            return SetApiResponse(roleResponse.MessageStatus, (int)roleResponse.StatusCode, roleResponse.Data, roleResponse.Message);
                        }
                        catch (Exception ex)
                        {
                            return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
                        }
                    #endregion

                    #region -------------SalesInvoice-----------------
                    case (long)FeatureTable.SalesInvoice:
                        try
                        {
                            var roleResponse = await salRepo.UploadSaleInvoice(dataTable, jwt.companyid, jwt.userid);

                            return SetApiResponse(roleResponse.MessageStatus, (int)roleResponse.StatusCode, roleResponse.Data, roleResponse.Message);
                        }
                        catch (Exception ex)
                        {
                            return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
                        }
                    #endregion

                    #region --------------------Purchase Invoice-----------------
                    case (long)FeatureTable.PurchaseInvoice:
                        try
                        {
                            var roleResponse = await purRepo.UploadPurchaseInvoice(dataTable, jwt.companyid, jwt.userid);

                            return SetApiResponse(roleResponse.MessageStatus, (int)roleResponse.StatusCode, roleResponse.Data, roleResponse.Message);
                        }
                        catch (Exception ex)
                        {
                            return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
                        }
                    #endregion

                    #region --------------------Party Payments-----------------
                    case (long)FeatureTable.PartyPayments://40
                        try
                        {
                            var roleResponse = await partyRecPayRepository.UploadPartyPayments(dataTable, jwt.companyid, jwt.userid);

                            return SetApiResponse(roleResponse.MessageStatus, (int)roleResponse.StatusCode, roleResponse.Data, roleResponse.Message);
                        }
                        catch (Exception ex)
                        {
                            return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
                        }
                    #endregion
                    #region --------------------Party REceipt-----------------
                    case (long)FeatureTable.PartyReceipts://39
                        try
                        {
                            var roleResponse = await partyRecPayRepository.UploadPartyReceipts(dataTable, jwt.companyid, jwt.userid);

                            return SetApiResponse(roleResponse.MessageStatus, (int)roleResponse.StatusCode, roleResponse.Data, roleResponse.Message);
                        }
                        catch (Exception ex)
                        {
                            return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
                        }
                    #endregion
                    #region --------------------Debit Credit Note-----------------
                    case (long)FeatureTable.PartyDebitCreditNote://41
                        try
                        {
                            var roleResponse = await drcrRepo.UploadDebitCreditNote(dataTable, jwt.companyid, jwt.userid);

                            return SetApiResponse(roleResponse.MessageStatus, (int)roleResponse.StatusCode, roleResponse.Data, roleResponse.Message);
                        }
                        catch (Exception ex)
                        {
                            return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
                        }
                    #endregion

                    default:
                        return SetApiResponse(AppMessages.Error, StatusCodes.Status400BadRequest, null, "Unsupported feature ID.");
                }
            }
            catch (Exception ex)
            {
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }


        [Authorize]
        [HttpPost("getLevel")]
        public async Task<ActionResult<List<pLevelModel>>> GetFeatureParamByReport([FromBody] pParamModel pModel)
        {
            List<pLevelModel> list = new List<pLevelModel>();
            ApiResponse apiResponse = new ApiResponse();
            try
            {
                if (string.IsNullOrWhiteSpace(pModel.pFeatureID))
                    throw new Exception("Something went wrong!");

                int pFeatureID = GetDefaultOneValue<int>(clsEncryption.EncryptDecryptString(pModel.pFeatureID, "D"));
                JWTReturnResponse response = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

                if (response == null)
                    throw new Exception("Something Went Wrong");

                list = await generalRepository.GetLevelsByFeatureIDAndCompanyID(pFeatureID, response.companyid);

                if (list.Count() > 0)
                    apiResponse = new ApiResponse() { Data = list, Message = "Records Found Successfully!", MessageStatus = "Success", StatusCode = StatusCodes.Status200OK };
                else
                    apiResponse = new ApiResponse() { Data = list, Message = "No Record Found!", MessageStatus = "Error", StatusCode = StatusCodes.Status204NoContent };
            }
            catch (Exception ex)
            {
                apiResponse = new ApiResponse() { Data = list, Message = $"Error: {ex.Message}", MessageStatus = "Error", StatusCode = StatusCodes.Status500InternalServerError };
            }

            return Ok(apiResponse);
        }


        [Authorize]
        [HttpPost("GetAccountPosting")]
        public async Task<IActionResult> GetAccountPosting([FromBody] GetAccountPostingDTO req)
        {
            var jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                switch (req.featureId)
                {
                    case (long)FeatureTable.SalesInvoice:

                        var account = salRepo.GetAccountSalesPosting(req.featureId, req.tranid, jwt.companyid);

                        foreach (var item in account)
                        {
                            if (item.COAID == 0)
                            {
                                return SetApiResponse(AppMessages.Error, StatusCodes.Status400BadRequest, null, "Chart of Account not attached.");
                            }
                            if (item.CCID == 0)
                            {
                                return SetApiResponse(AppMessages.Error, StatusCodes.Status400BadRequest, null, "Cost Center not attached.");
                            }
                        }

                        return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, account, "Account Posted");

                    case (long)FeatureTable.PurchaseInvoice:
                        account = purRepo.GetPurchaseInvoicePosting(req.featureId, req.tranid, jwt.companyid);

                        foreach (var item in account)
                        {
                            if (item.COAID == 0)
                            {
                                return SetApiResponse(AppMessages.Error, StatusCodes.Status400BadRequest, null, "Chart of Account not attached.");
                            }
                            if (item.CCID == 0)
                            {
                                return SetApiResponse(AppMessages.Error, StatusCodes.Status400BadRequest, null, "Cost Center not attached.");
                            }
                        }

                        return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, account, "Account Posted");

                    case (long)FeatureTable.PartyDebitCreditNote:
                        account = drcrRepo.GetDebitCreditPosting(req.featureId, req.tranid, jwt.companyid);

                        foreach (var item in account)
                        {
                            if (item.COAID == 0)
                            {
                                return SetApiResponse(AppMessages.Error, StatusCodes.Status400BadRequest, null, "Chart of Account not attached.");
                            }
                            if (item.CCID == 0)
                            {
                                return SetApiResponse(AppMessages.Error, StatusCodes.Status400BadRequest, null, "Cost Center not attached.");
                            }
                        }
                        return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, account, "Account Posted");

                    case (long)FeatureTable.PartyReceipts:
                        account = partyRecPayRepository.GetPartyPosting(req.featureId, req.tranid, jwt.companyid);

                        foreach (var item in account)
                        {
                            if (item.COAID == 0)
                            {
                                return SetApiResponse(AppMessages.Error, StatusCodes.Status400BadRequest, null, "Chart of Account not attached.");
                            }
                            if (item.CCID == 0)
                            {
                                return SetApiResponse(AppMessages.Error, StatusCodes.Status400BadRequest, null, "Cost Center not attached.");
                            }
                        }
                        return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, account, "Account Posted");

                    case (long)FeatureTable.PartyPayments:
                        account = partyRecPayRepository.GetPartyPosting(req.featureId, req.tranid, jwt.companyid);

                        foreach (var item in account)
                        {
                            if (item.COAID == 0)
                            {
                                return SetApiResponse(AppMessages.Error, StatusCodes.Status400BadRequest, null, "Chart of Account not attached.");
                            }
                            if (item.CCID == 0)
                            {
                                return SetApiResponse(AppMessages.Error, StatusCodes.Status400BadRequest, null, "Cost Center not attached.");
                            }
                        }
                        return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, account, "Account Posted");
                    case (long)FeatureTable.PartyKnockoff:

                        account = partyRecPayRepository.GetPartyKnockPosting(req.featureId, req.tranid, jwt.companyid);

                        foreach (var item in account)
                        {
                            if (item.COAID == 0)
                            {
                                return SetApiResponse(AppMessages.Error, StatusCodes.Status400BadRequest, null, "Chart of Account not attached.");
                            }
                            if (item.CCID == 0)
                            {
                                return SetApiResponse(AppMessages.Error, StatusCodes.Status400BadRequest, null, "Cost Center not attached.");
                            }
                        }
                        return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, account, "Account Posted");

                    default:
                        return SetApiResponse(AppMessages.Error, StatusCodes.Status400BadRequest, null, "Unsupported feature ID.");

                }
            }
            catch (Exception ex)
            {
                return SetApiResponse(AppMessages.Error, StatusCodes.Status400BadRequest, null, "Error occured.");
            }

        }

        [Authorize]
        [HttpPost("InvoicePosting")]
        public async Task<IActionResult> InvoicePosting([FromBody] PostingDTO req)
        {
            string rows = "";
            try
            {
                var jwt = base.objgeneral.GetJWTResponse(base._httpContextAccessor.HttpContext);

                switch (req.FeatureID)
                {
                    case (long)FeatureTable.SalesInvoice:
                        if (req.PostedTag == true)
                        {

                            rows = await salRepo.SavePosting(req.req, jwt.userid, req.PostedTag, jwt.companyid);
                        }
                        else
                        {
                            rows = await salRepo.SaveUnPosting(req.req, jwt.userid, req.PostedTag, jwt.companyid);
                        }
                        return rows != ""
                                   ? SetApiResponse(AppMessages.Success, 200, rows, "Sales Invoice posted.")
                                   : SetApiResponse(AppMessages.NotFound, 404, null, AppMessages.NotFound);
                    case (long)FeatureTable.PurchaseInvoice:
                        if (req.PostedTag == true)
                        {
                            rows = await purRepo.SavePosting(req.req, jwt.userid, req.PostedTag, jwt.companyid);
                        }
                        else
                        {
                            rows = await purRepo.SaveUnPosting(req.req, jwt.userid, req.PostedTag, jwt.companyid);
                        }
                        return rows != ""
                                   ? SetApiResponse(AppMessages.Success, 200, rows, "Purchase Invoice posted.")
                                   : SetApiResponse(AppMessages.NotFound, 404, null, AppMessages.NotFound);
                    case (long)FeatureTable.PartyReceipts:
                    case (long)FeatureTable.PartyPayments:
                        if (req.PostedTag == true)
                        {
                            rows = await partyRecPayRepository.SavePosting(req.FeatureID, req.req, jwt.userid, req.PostedTag, jwt.companyid);
                        }
                        else
                        {
                            rows = await partyRecPayRepository.SaveUnPosting(req.FeatureID, req.req, jwt.userid, req.PostedTag, jwt.companyid);
                        }
                        return rows != ""
                                   ? SetApiResponse(AppMessages.Success, 200, rows, "Purchase Invoice posted.")
                                   : SetApiResponse(AppMessages.NotFound, 404, null, AppMessages.NotFound);
                    case (long)FeatureTable.PartyDebitCreditNote:
                        if (req.PostedTag == true)
                        {

                            rows = await drcrRepo.SavePosting(req.req, jwt.userid, req.PostedTag, jwt.companyid);
                        }
                        else
                        {
                            rows = await drcrRepo.SaveUnPosting(req.req, jwt.userid, req.PostedTag);
                        }
                        return rows != ""
                                   ? SetApiResponse(AppMessages.Success, 200, rows, "Purchase Invoice posted.")
                                   : SetApiResponse(AppMessages.NotFound, 404, null, AppMessages.NotFound);

                    //case (long)FeatureTable.PartyKnockoff:
                    //    if (req.PostedTag == true)
                    //    {
                    //        rows = await partyRecPayRepository.SavePosting(req.req, jwt.userid, req.PostedTag, jwt.companyid);
                    //    }
                    //    else
                    //    {
                    //        rows = await partyRecPayRepository.SaveUnPosting(req.req, jwt.userid, req.PostedTag);
                    //    }
                    //    return rows != ""
                    //               ? SetApiResponse(AppMessages.Success, 200, rows, "Invoice posted.")
                    //               : SetApiResponse(AppMessages.NotFound, 404, null, AppMessages.NotFound);

                    default:
                        return SetApiResponse(AppMessages.Error, StatusCodes.Status400BadRequest, null, "Unsupported feature ID.");

                }
            }
            catch (Exception ex)
            {
                return SetApiResponse(AppMessages.Error, 500, null, ex.Message);
            }
        }

        
        [HttpGet("CheckCCExpiry")]
        [HttpGet("CheckCCExpiry/{companyPin}")]
        public ActionResult CheckCompanyContractCExpiry(string? companyPin)
        {
            CFG_tblCompanyContract compContract = new CFG_tblCompanyContract();
            ApiResponse apiResponse = new ApiResponse();
            try
            {
                if (string.IsNullOrWhiteSpace(companyPin))
                    companyPin = !CompanyPin.ToLower().Equals("none") || !CompanyPin.ToLower().Equals("-1") ? CompanyPin : "";

                if (string.IsNullOrWhiteSpace(companyPin))
                    throw new Exception("CompanyPin is Required!");

                int CompanyID = GetDefaultOneValue<int>(GetOneValue("CFG_tblCompany With (NOLOCK)", "CompanyID", $"Where CompanyPin = '{companyPin}'"));
                if (CompanyID == 0)
                    throw new Exception("CompanyID is Required!");

                bool result = false;
                bool fullyExpired = false;
                string message = "";
                string icon = "";

                compContract = _companyRepository.GetCompanyContractByCompanyID(CompanyID);
                if (compContract != null && DateTime.TryParse(compContract.ContractEndDate, out DateTime endDate))
                {
                    var today = DateTime.Now.Date;
                    var oneMonthAfterToday = today.AddMonths(1);
                    bool gracePeriod = compContract.IsGraceTimeAllowed;
                    if (today >= endDate && !gracePeriod)
                    {
                        result = true;
                        fullyExpired = true;
                        message = $@"<p>To continue using the application,</p> {messageHtml}";
                        icon = "error";
                    }
                    else if (today >= endDate && gracePeriod && compContract.GraceTime > 0)
                    {
                        var gracePeriodEnd = endDate.AddDays(compContract.GraceTime);

                        if (today <= gracePeriodEnd)
                        {
                            result = true;
                            message = $@"<p>⚠️ Contract expired on <b>{endDate:dd-MM-yyyy}</b>,
                    but you're within the {compContract.GraceTime}-day grace period. Please renew immediately.</p> {messageHtml}";
                            icon = "warning";
                        }
                        else
                        {
                            result = true;
                            fullyExpired = true;
                            message = $@"<p>⚠️ Contract expired on <b>{endDate:dd-MM-yyyy}</b>.
                    Grace period also ended on <b>{gracePeriodEnd:dd-MM-yyyy}</b>. To continue using the application,</p> {messageHtml}";
                            icon = "info";
                        }
                    }
                    else if (today < endDate && endDate <= oneMonthAfterToday)
                    {
                        result = true;
                        message = $@"<p>⚠️ Contract will expire on <b>{endDate:dd-MM-yyyy}</b>. Please renew soon.</p> {messageHtml}";
                        icon = "info";

                    }
                }
                else
                {
                    result = false;
                    message = "Invalid or missing contract end date.";
                }

                if (result)
                    apiResponse = new ApiResponse() { Data = new { Result = result, Message = message, Icon = icon, FullyExpired = fullyExpired }, Message = "Record Found SuccessFully!", MessageStatus = "Success", StatusCode = StatusCodes.Status200OK };
                else
                    apiResponse = new ApiResponse() { Data = new { Result = result, Message = message, Icon = icon, FullyExpired = fullyExpired }, Message = "Record not Found!", MessageStatus = "Error", StatusCode = StatusCodes.Status204NoContent };
            }
            catch (Exception ex)
            {
                apiResponse = new ApiResponse() { Data = "", Message = $"Error: {ex.Message}", MessageStatus = "Error", StatusCode = StatusCodes.Status500InternalServerError };
            }

            return Ok(apiResponse);
        }

        [Authorize]
        [HttpGet("CheckIsShowWF")]
        public ActionResult CheckIsShowWorkFlowDropDown()
        {
            ApiResponse apiResponse = new ApiResponse();
            try
            {
                long companyID = 0;
                var jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

                if (jwt != null)
                    companyID = jwt.companyid;

                if (companyID == 0)
                    throw new Exception("Company is Required!");

                bool isShowWorkFlow = GetDefaultOneValue<bool>(GetOneValue("CFG_tblCompanyConfig With (NOLOCK)", "ConfigValue", $"Where CompanyID = {companyID} AND ConfigName = 'IsShowWorkFlow'"));
                
                if (isShowWorkFlow)
                    apiResponse = new ApiResponse() { Data = new { IsShowWorkFlow = isShowWorkFlow}, Message = "Record Found SuccessFully!", MessageStatus = "Success", StatusCode = StatusCodes.Status200OK };
                else
                    apiResponse = new ApiResponse() { Data = new { IsShowWorkFlow = isShowWorkFlow }, Message = "Record not Found!", MessageStatus = "Error", StatusCode = StatusCodes.Status204NoContent };
            }
            catch (Exception ex)
            {
                apiResponse = new ApiResponse() { Data = "", Message = $"Error: {ex.Message}", MessageStatus = "Error", StatusCode = StatusCodes.Status500InternalServerError };
            }

            return Ok(apiResponse);
        }
    }
}
