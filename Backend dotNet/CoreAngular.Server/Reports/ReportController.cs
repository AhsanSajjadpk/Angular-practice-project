using FastReport.Data;
using FastReport.Web;
using System.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Cors;
using MODELS_DLL.Models;
using ERP_BLL.Classes;
using BL_DLL.General;
using System.Collections.Generic;
using System.Configuration;
using FastReport;
using Microsoft.AspNetCore.Authorization;
using static ERP_BLL.Classes.clsGeneralFunction;
using FastReport.Export.PdfSimple;
using Newtonsoft.Json;
using Microsoft.AspNetCore.Hosting;
using System.Globalization;
using DocumentFormat.OpenXml.Bibliography;
using System.Threading.Tasks;
using BL_DLL.AdminRepo.Features;

namespace CoreAngular.Server.Reports
{
    [ApiController]
    [Route("Client/[controller]")]
    [EnableCors("AllowAngularDevOrigin")]
    public class ReportController : Controller
    {
        #region

        private readonly FeatureParamRepository _fPRepository;
        private readonly clsReportsData _clsReportsData;
        private readonly clsEncryption _clsEncryptDecrypt;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly clsGeneralFunction _clsGeneralFunction;
        private readonly IWebHostEnvironment _webHostEnvironment;

        string ReportUrl = "";
        #endregion

        public ReportController(IConfiguration configuration, clsReportsData clsReportsData, clsEncryption clsEncryptDecrypt,
            clsGeneralFunction clsGeneralFunction, IHttpContextAccessor httpContextAccessor, IWebHostEnvironment webHostEnvironment)
        {
            _fPRepository = new FeatureParamRepository(clsGeneralFunction);
            _clsReportsData = clsReportsData;
            _clsEncryptDecrypt = clsEncryptDecrypt;
            _clsGeneralFunction = clsGeneralFunction;
            _httpContextAccessor = httpContextAccessor;

            ReportUrl = configuration.GetValue<string>("AppSettings:ReportsUrl") ?? "";
            _webHostEnvironment = webHostEnvironment;
        }

        [Authorize]
        [HttpPost("ReportQueue")]
        public IActionResult SetReportQueue([FromBody] pParamModel pModel)
        {
            ApiResponse apiResponse = new ApiResponse();
            try
            {
                JWTReturnResponse response = _clsGeneralFunction.GetJWTResponse(_httpContextAccessor.HttpContext);
                pModel.pCompanyID = response.companyid > 0 ? response.companyid : 1;

                if (string.IsNullOrWhiteSpace(pModel.pFeatureID))
                    throw new Exception("Invalid Feature ID");

                if (string.IsNullOrWhiteSpace(pModel.pFrx))
                    throw new Exception("Invalid Frx Value");

                pModel.BetweenFromDate = ConvertToFormattedDate(pModel.BetweenFromDate, "yyyy-MM-dd");
                pModel.BetweenToDate = ConvertToFormattedDate(pModel.BetweenToDate, "yyyy-MM-dd");
                pModel.pTxtDate = ConvertToFormattedDate(pModel.pTxtDate, "yyyy-MM-dd");

                long pFeatureID = GetDefaultOneValue<long>(_clsEncryptDecrypt.EncryptDecryptString(pModel.pFeatureID, "D"));
                long pfrx = GetDefaultOneValue<long>(_clsEncryptDecrypt.EncryptDecryptString(pModel.pFrx, "D"));
                var frx = (ReportFRXValue)pfrx;

                bool isTabularReport = frx switch
                {
                    ReportFRXValue.AuditTrailReport or
                    ReportFRXValue.PartyOutstandingReport or
                    ReportFRXValue.CollectionDetailReport or
                    ReportFRXValue.CollectionSummaryReport or
                    ReportFRXValue.PaymentDetailReport or
                    ReportFRXValue.PaymentSummaryReport or
                    ReportFRXValue.ListofInvoicesDetailReport or
                    ReportFRXValue.ListofInvoicesSummaryReport or
                    ReportFRXValue.ListofBillsDetailReport or
                    ReportFRXValue.ListofBillsSummaryReport or
                    ReportFRXValue.PartyAgingBillWiseReport or
                    ReportFRXValue.PartyAgingSlabBasedReport or
                    ReportFRXValue.DebitandCreditNoteDetailReport or
                    ReportFRXValue.DebitandCreditNoteSummaryReport or
                    ReportFRXValue.RightsMatrixUserWiseReport or
                    ReportFRXValue.DashboardTopInvoices => true,
                    _ => false
                };

                object result = null;
                Tuple<DataTable, DataSet, bool, string> tupleResult = new(new DataTable(), new DataSet(), false, "");

                if (isTabularReport)
                {
                    result = frx switch
                    {
                        ReportFRXValue.AuditTrailReport => _clsReportsData.GetGenericReportData<AuditTrialReport>(pModel),
                        ReportFRXValue.PartyOutstandingReport => _clsReportsData.GetGenericReportData<PartyOutstandingReport>(pModel),
                        ReportFRXValue.CollectionDetailReport => _clsReportsData.GetGenericReportData<CollectionDetailReport>(pModel),
                        ReportFRXValue.CollectionSummaryReport => _clsReportsData.GetGenericReportData<CollectionSummaryReport>(pModel),
                        ReportFRXValue.PaymentDetailReport => _clsReportsData.GetGenericReportData<PaymentDetailReport>(pModel),
                        ReportFRXValue.PaymentSummaryReport => _clsReportsData.GetGenericReportData<PaymentSummaryReport>(pModel),
                        ReportFRXValue.ListofInvoicesDetailReport or ReportFRXValue.DashboardTopInvoices => _clsReportsData.GetGenericReportData<SaleInvoiceDetailReport>(pModel),
                        ReportFRXValue.ListofInvoicesSummaryReport => _clsReportsData.GetGenericReportData<SaleInvoiceSummaryReport>(pModel),
                        ReportFRXValue.ListofBillsDetailReport => _clsReportsData.GetGenericReportData<PurchaseInvoiceDetailReport>(pModel),
                        ReportFRXValue.ListofBillsSummaryReport => _clsReportsData.GetGenericReportData<PurchaseInvoiceSummaryReport>(pModel),
                        ReportFRXValue.DebitandCreditNoteDetailReport => _clsReportsData.GetGenericReportData<DebitAndCreditNoteDetailReport>(pModel),
                        ReportFRXValue.DebitandCreditNoteSummaryReport => _clsReportsData.GetGenericReportData<DebitAndCreditNoteSummaryReport>(pModel),
                        ReportFRXValue.PartyAgingBillWiseReport => _clsReportsData.GetGenericReportData<PartyAgingBillWiseReport>(pModel),
                        ReportFRXValue.PartyAgingSlabBasedReport => _clsReportsData.GetGenericReportData<PartyAgingSlabWiseReport>(pModel),
                        ReportFRXValue.RightsMatrixUserWiseReport => _clsReportsData.GetGenericReportData<RightsMatrixUserWiseReport>(pModel),
                        _ => null
                    };
                }
                else
                {
                    tupleResult = _clsReportsData.GetReportData(pModel, ReportUrl);
                }

                bool hasData = tupleResult.Item1.Rows.Count > 0 || tupleResult.Item2.Tables.Count > 0;

                apiResponse = new ApiResponse
                {
                    Data = isTabularReport ? (result != null && result is IEnumerable<object> list && list.Any() ? true : null) : (hasData ? false : null),
                    Message = hasData || isTabularReport ? "Response Success!" : "Record Not Found!",
                    MessageStatus = hasData || isTabularReport ? "Success" : "NotFound",
                    StatusCode = hasData || isTabularReport ? StatusCodes.Status200OK : StatusCodes.Status404NotFound
                };
            }
            catch (Exception ex)
            {
                apiResponse = new ApiResponse() { Data = ex.Message, Message = "Response Error!", MessageStatus = "Internal Server Error", StatusCode = StatusCodes.Status500InternalServerError };
            }
            return Ok(apiResponse);
        }

        //[Authorize]
        [HttpGet("[action]")]
        public async Task<IActionResult> ReportViewer([FromQuery] pParamModel pModel)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(pModel.pFeatureID))
                    throw new Exception("Something went wrong!");

                long pFeatureID = clsGeneralFunction.GetDefaultOneValue<long>(_clsEncryptDecrypt.EncryptDecryptString(pModel.pFeatureID, "D"));
                List<CFG_tblFeatureReportParam> featureReportParamList = await _fPRepository.GetReportParamListByFeatureID(pFeatureID);
                Dictionary<string, string> keyValuePairs = new Dictionary<string, string>();
                DataTable dtReport = new DataTable();
                DataTable dtCompanyLogo = new DataTable();
                bool isLogoRequired = false;
                DataSet dataSet = new DataSet();
                var webReport = new WebReport();
                string reportPath = "";
                //_httpContextAccessor.HttpContext.Request.Headers["Authorization"] = "Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJ1bmlxdWVfbmFtZSI6Ik11emFtbWlsIiwiQ29tcGFueUlEIjoiMSIsIlVzZXJJRCI6IjEiLCJSb2xlSUQiOiIxIiwibmJmIjoxNzQ5Nzk0ODkyLCJleHAiOjE3NDk4ODEyOTIsImlhdCI6MTc0OTc5NDg5MiwiaXNzIjoieW91cmFwcC5jb20iLCJhdWQiOiJ5b3VyYXBwLmNvbSJ9.ABS81FyG_iR-Lezd4B1QjSBZ3mquL0lbGK5kBVwzd0A";

                JWTReturnResponse response = _clsGeneralFunction.GetJWTResponse(_httpContextAccessor.HttpContext);

                if (response == null)
                    throw new Exception("Something Went Wrong");

                pModel.pCompanyID = response.companyid > 0 ? response.companyid : 1;
                pModel.BetweenFromDate = ConvertToFormattedDate(pModel.BetweenFromDate);
                pModel.BetweenToDate = ConvertToFormattedDate(pModel.BetweenToDate);
                pModel.pTxtDate = ConvertToFormattedDate(pModel.pTxtDate);

                if (featureReportParamList.Count() > 0)
                    keyValuePairs = clsReports.LoadReportParametersAsync(featureReportParamList, pModel);

                Tuple<DataTable, DataSet, bool, string> tupleResult = _clsReportsData.GetReportData(pModel, ReportUrl);
                if (tupleResult.Item1.Rows.Count > 0 && !string.IsNullOrWhiteSpace(tupleResult.Item4))
                {
                    dtReport = tupleResult.Item1;
                    isLogoRequired = tupleResult.Item3;
                    reportPath = tupleResult.Item4;

                    dataSet.Tables.Add(dtReport);
                }
                else if (tupleResult.Item2.Tables.Count > 0 && !string.IsNullOrWhiteSpace(tupleResult.Item4))
                {
                    dataSet = tupleResult.Item2;
                    isLogoRequired = tupleResult.Item3;
                    reportPath = tupleResult.Item4;
                }

                if (isLogoRequired)
                {
                    string strLogoPath;
                    string strLogoFileName;

                    bool isBranchLogo = GetDefaultOneValue<bool>(GetOneValue("CFG_tblCompanyConfig", "ConfigValue", $"WHERE CompanyID = {pModel.pCompanyID} AND ConfigName = 'Branch Logo' "));

                    // Initiate Logo DataTable
                    dtCompanyLogo = new DataTable("CompanyLogo");
                    dtCompanyLogo.Columns.Add("CompanyLogo", typeof(byte[])).DefaultValue = null;
                    dtCompanyLogo.Columns.Add("BranchName", typeof(string)).DefaultValue = null;

                    if (isBranchLogo)
                    {
                        if (dtReport.Rows.Count > 0)
                        {
                            foreach (DataRow row in dtReport.Rows)
                            {
                                string branchName = row["BranchName"]?.ToString().Replace("'", "''")?.ToLower();

                                strLogoFileName = GetDefaultOneValue<string>(
                                    GetOneValue("CFG_tblBranch", "LogoURL",
                                        $"WHERE CompanyID = {pModel.pCompanyID} AND LOWER(BranchName) = '{branchName}'")
                                );

                                if (!string.IsNullOrEmpty(strLogoFileName))
                                {
                                    strLogoFileName = strLogoFileName.TrimStart(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
                                    strLogoPath = Path.Combine(_webHostEnvironment.ContentRootPath, strLogoFileName);

                                    DataRow newRow = dtCompanyLogo.NewRow();
                                    newRow["CompanyLogo"] = clsReports.CreateImage(strLogoPath);
                                    newRow["BranchName"] = row["BranchName"];
                                    dtCompanyLogo.Rows.Add(newRow);
                                }
                            }
                        }
                    }
                    else
                    {
                        strLogoFileName = GetDefaultOneValue<string>(GetOneValue("CFG_tblCompany", "LogoURL", $"WHERE CompanyID = {pModel.pCompanyID} "));

                        if (!string.IsNullOrEmpty(strLogoFileName))
                        {
                            strLogoFileName = strLogoFileName.TrimStart(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
                            strLogoPath = Path.Combine(_webHostEnvironment.ContentRootPath, strLogoFileName);

                            DataRow newRow = dtCompanyLogo.NewRow();
                            newRow["CompanyLogo"] = clsReports.CreateImage(strLogoPath);
                            newRow["BranchName"] = "";
                            dtCompanyLogo.Rows.Add(newRow);
                        }
                    }

                    dataSet.Tables.Add(dtCompanyLogo);
                }

                reportPath = ReportUrl + reportPath ?? "" + reportPath;
                if (!System.IO.File.Exists(reportPath))
                    throw new FileNotFoundException("Report template not found.", reportPath);

                //dataSet.WriteXmlSchema("D:\\XML Files/ReceiptPaymentDocumnet.xsd");
                //dataSet.WriteXml("D:\\XML Files/ReceiptPaymentDocumnet.xml");
                //dataSet.Tables[1].WriteXmlSchema("D:\\XML Files/CompanyLogo.xsd");
                //dataSet.Tables[1].WriteXml("D:\\XML Files/CompanyLogo.xml");

                webReport.Report.Load(reportPath);
                SetParameters(webReport.Report, keyValuePairs, pModel);

                webReport.Report.RegisterData(dataSet, "Data", true);

                var ds = webReport.Report.GetDataSource(dtReport.TableName) as TableDataSource;
                if (ds != null) ds.Enabled = true;

                webReport.Width = "100%";
                webReport.Height = "800px";
                webReport.Toolbar.Show = true;

                //webReport.Toolbar.Exports.EnableSettings = true;
                //webReport.Toolbar.Exports.Show = true;
                //webReport.Toolbar.Exports = new ExportMenuSettings()
                //{
                //    Show = true,
                //    EnableSettings = true,
                //    ExportTypes = Exports.Pdf | Exports.HTML
                //};
                webReport.Toolbar.Exports = new FastReport.Web.ExportMenuSettings
                {
                    Show = true,
                    ExportTypes = Exports.Pdf | Exports.Excel97 | Exports.Excel2007 | Exports.Word2007 | Exports.Csv
                        | Exports.Rtf | Exports.Json | Exports.Xps
                };
                webReport.Toolbar.Exports.EnableSettings = true;
                //webReport.Report.Prepare();

                ViewBag.WebReport = tupleResult.Item1.Rows.Count > 0 || tupleResult.Item2.Tables.Count > 0 ? webReport : new WebReport();
                return View();
            }
            catch (Exception ex)
            {
                ViewBag.WebReport = new WebReport();
                return StatusCode(500, new
                {
                    message = ex.Message,
                    inner = ex.InnerException?.Message,
                    stackTrace = ex.StackTrace
                });
            }
        }

        [Authorize]
        [HttpPost("TabularReportViewer")]
        public IActionResult GetTabularReportViewer([FromBody] pParamModel pModel)
        {
            ApiResponse apiResponse = new ApiResponse();
            try
            {
                JWTReturnResponse response = _clsGeneralFunction.GetJWTResponse(_httpContextAccessor.HttpContext);

                if (string.IsNullOrWhiteSpace(pModel.pFeatureID))
                    throw new Exception("FeatureID is Required!");

                if (string.IsNullOrWhiteSpace(pModel.pFeatureID))
                    throw new Exception("Frx is Required!");

                if (response == null)
                    throw new Exception("Something Went Wrong");

                if (response.companyid == 0)
                    throw new Exception("CompanyID is Required!");

                pModel.pCompanyID = response.companyid > 0 ? response.companyid : 1;

                pModel.BetweenFromDate = ConvertToFormattedDate(pModel.BetweenFromDate, "yyyy-MM-dd");
                pModel.BetweenToDate = ConvertToFormattedDate(pModel.BetweenToDate, "yyyy-MM-dd");
                pModel.pTxtDate = ConvertToFormattedDate(pModel.pTxtDate, "yyyy-MM-dd");

                long pFeatureID = GetDefaultOneValue<long>(_clsEncryptDecrypt.EncryptDecryptString(pModel.pFeatureID, "D"));
                long pfrx = GetDefaultOneValue<long>(_clsEncryptDecrypt.EncryptDecryptString(pModel.pFrx, "D"));
                var frx = (ReportFRXValue)pfrx;

                object result = frx switch
                {
                    ReportFRXValue.AuditTrailReport => _clsReportsData.GetGenericReportData<AuditTrialReport>(pModel),
                    ReportFRXValue.PartyOutstandingReport => _clsReportsData.GetGenericReportData<PartyOutstandingReport>(pModel),
                    ReportFRXValue.CollectionDetailReport => _clsReportsData.GetGenericReportData<CollectionDetailReport>(pModel),
                    ReportFRXValue.CollectionSummaryReport => _clsReportsData.GetGenericReportData<CollectionSummaryReport>(pModel),
                    ReportFRXValue.PaymentDetailReport => _clsReportsData.GetGenericReportData<PaymentDetailReport>(pModel),
                    ReportFRXValue.PaymentSummaryReport => _clsReportsData.GetGenericReportData<PaymentSummaryReport>(pModel),
                    ReportFRXValue.DebitandCreditNoteDetailReport => _clsReportsData.GetGenericReportData<DebitAndCreditNoteDetailReport>(pModel),
                    ReportFRXValue.DebitandCreditNoteSummaryReport => _clsReportsData.GetGenericReportData<DebitAndCreditNoteSummaryReport>(pModel),
                    ReportFRXValue.ListofInvoicesDetailReport => _clsReportsData.GetGenericReportData<SaleInvoiceDetailReport>(pModel),
                    ReportFRXValue.ListofInvoicesSummaryReport => _clsReportsData.GetGenericReportData<SaleInvoiceSummaryReport>(pModel),
                    ReportFRXValue.ListofBillsDetailReport => _clsReportsData.GetGenericReportData<PurchaseInvoiceDetailReport>(pModel),
                    ReportFRXValue.ListofBillsSummaryReport => _clsReportsData.GetGenericReportData<PurchaseInvoiceSummaryReport>(pModel),
                    ReportFRXValue.PartyAgingBillWiseReport => _clsReportsData.GetGenericReportData<PartyAgingBillWiseReport>(pModel),
                    ReportFRXValue.PartyAgingSlabBasedReport => _clsReportsData.GetGenericReportData<PartyAgingSlabWiseReport>(pModel),
                    ReportFRXValue.RightsMatrixUserWiseReport => _clsReportsData.GetGenericReportData<RightsMatrixUserWiseReport>(pModel),
                    ReportFRXValue.DashboardTopInvoices => _clsReportsData.GetGenericReportData<SaleInvoiceDetailReport>(pModel),
                    _ => null
                };

                var formSourceMap = new Dictionary<ReportFRXValue, string> { { ReportFRXValue.ListofInvoicesDetailReport, "Sale" }, 
                    { ReportFRXValue.ListofInvoicesSummaryReport, "Sale" },
                    { ReportFRXValue.ListofBillsDetailReport, "Payment" },
                    { ReportFRXValue.ListofBillsSummaryReport, "Payment" },
                };

                string pFromForm = formSourceMap.TryGetValue(frx, out var formValue) ? formValue : "";

                var pFeatureColumns = RemoveColumnFromData<CFG_tblFeatureColumn>(pModel.pCompanyID, pFromForm, true, pList: _fPRepository.GetFeatureColumnByFeatureID(pFeatureID));
                if (result != null && result is IEnumerable<object> list && list.Any() && pFeatureColumns != null)
                    apiResponse = new ApiResponse { Data = new { DataTable = result, Columns = pFeatureColumns }, Message = "Records Found Successfully!", MessageStatus = "Success", StatusCode = StatusCodes.Status200OK };
                else
                    apiResponse = new ApiResponse { Data = null, Message = "No Record Found!", MessageStatus = "Not Found", StatusCode = StatusCodes.Status404NotFound };

            }
            catch (Exception ex)
            {
                apiResponse = new ApiResponse { Data = null, Message = ex.Message, MessageStatus = "Error", StatusCode = StatusCodes.Status500InternalServerError };
            }
            return Ok(apiResponse);
        }

        [Authorize]
        [HttpGet("[action]")]
        public IActionResult ExportReport(string format)
        {
            var report = new Report();
            var reportPath = Path.Combine(Directory.GetCurrentDirectory(), "Reports/ReportTemplates/GL_COA.frx");

            if (!System.IO.File.Exists(reportPath))
                return NotFound("Report not found");

            // Load report
            report.Load(reportPath);

            // Example data (replace with your real data logic)
            List<GL_COAReport> reportData = new List<GL_COAReport>();// _clsReportsData.GetReportData<GL_COAReport>(new pParamModel { pFeatureID = "25" });
            var dt = clsGeneralFunction.ToDataTable(reportData);
            dt.TableName = "GL_COAReport";
            var ds = new DataSet();
            ds.Tables.Add(dt);
            report.RegisterData(ds, "Data");

            using var stream = new MemoryStream();

            string mime = "application/octet-stream";
            string fileExtension = "frx";

            switch (format?.ToLower())
            {
                case "pdf":
                    var pdfExport = new PDFSimpleExport();
                    report.Prepare();
                    report.Export(pdfExport, stream);
                    mime = "application/pdf";
                    fileExtension = "pdf";
                    break;

                //case "excel":
                //    var excelExport = new Excel2007Export();
                //    report.Prepare();
                //    report.Export(excelExport, stream);
                //    mime = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                //    fileExtension = "xlsx";
                //    break;

                //case "csv":
                //    var csvExport = new CSVExport();
                //    report.Prepare();
                //    report.Export(csvExport, stream);
                //    mime = "text/csv";
                //    fileExtension = "csv";
                //    break;

                default:
                    return BadRequest("Invalid export format");
            }

            stream.Position = 0;
            return File(stream, mime, $"Report.{fileExtension}");
        }

        #region Utilities
        private void SetParameters(Report report, Dictionary<string, string> parameters, pParamModel pParamModel)
        {
            if (report == null)
                throw new ArgumentNullException(nameof(report));

            if (parameters == null || !parameters.Any())
                return;

            long pFeatureID = GetDefaultOneValue<long>(_clsEncryptDecrypt.EncryptDecryptString(pParamModel.pFeatureID, "D"));
            long pfrx = GetDefaultOneValue<long>(_clsEncryptDecrypt.EncryptDecryptString(pParamModel.pFrx, "D"));

            foreach (var param in parameters)
            {
                try
                {
                    string strFrDate, strToDate;
                    DateTime dtFrDate, dtToDate;

                    if (param.Key.Equals("D1"))
                    {
                        strFrDate = pParamModel.BetweenFromDate;

                        if (DateTime.TryParse(strFrDate, out dtFrDate))
                        {
                            strFrDate = (ReportFRXValue)pfrx == ReportFRXValue.YearlyProfitAndLossReport
                                ? DateTime.TryParse(LoadFiscalYear(pParamModel.pCompanyID, dtFrDate, "FSD"), out var fiscalDate)
                                    ? fiscalDate.ToString("dd/MM/yyyy")
                                    : ""
                                : dtFrDate.ToString("dd/MM/yyyy");
                        }
                        else
                        {
                            strFrDate = "";
                        }

                        report.SetParameterValue(param.Key, strFrDate);
                    }
                    else if (param.Key.Equals("D2"))
                    {
                        strToDate = pParamModel.BetweenToDate;

                        if (DateTime.TryParse(strToDate, out dtToDate))
                        {
                            strToDate = (ReportFRXValue)pfrx == ReportFRXValue.YearlyProfitAndLossReport
                                ? DateTime.TryParse(pParamModel.pTxtDate, out var customDate)
                                    ? customDate.ToString("dd/MM/yyyy")
                                    : ""
                                : dtToDate.ToString("dd/MM/yyyy");
                        }
                        else
                        {
                            strToDate = "";
                        }

                        report.SetParameterValue(param.Key, strToDate);
                    }
                    else
                    {
                        report.SetParameterValue(param.Key, param.Value);
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception($"Error setting report parameter '{param.Key}': {ex.Message}", ex);
                }
            }
        }

        //public static void SetParameters(Report report, Dictionary<string, string> parameters, pParamModel pParamModel)
        //{
        //    if (report == null)
        //        throw new ArgumentNullException(nameof(report));

        //    if (parameters == null || !parameters.Any())
        //        return;

        //    long pFeatureID = GetDefaultOneValue<long>(_clsEncryptDecrypt.EncryptDecryptString(pParamModel.pFeatureID, "D"));
        //    long pfrx = GetDefaultOneValue<long>(_clsEncryptDecrypt.EncryptDecryptString(pParamModel.pFrx, "D"));

        //    foreach (var param in parameters)
        //    {
        //        try
        //        {
        //            string strFrDate , strToDate;
        //            DateTime dtFrDate, dtToDate;

        //            if (param.Key.Equals("D1"))
        //            {
        //                strFrDate = pParamModel.BetweenFromDate;

        //                if (DateTime.TryParse(strFrDate, out dtFrDate))
        //                    strFrDate = (ReportFRXValue)pfrx == ReportFRXValue.YearlyProfitAndLossComparisonReport ? ParseDate( _clsGeneralFunction.LoadFiscalYear(pParamModel.pCompanyID, dtFrDate, "FSD") : dtFrDate.ToString("dd/MM/yyyy");
        //                else
        //                    strFrDate = "";

        //                report.SetParameterValue(param.Key, strFrDate);

        //            }
        //            else if (param.Key.Equals("D2"))
        //            {
        //                strToDate = pParamModel.BetweenToDate;

        //                if (DateTime.TryParse(strToDate, out dtToDate))
        //                    strToDate = (ReportFRXValue)pfrx == ReportFRXValue.YearlyProfitAndLossComparisonReport ? pParamModel.pTxtDate : dtToDate.ToString("dd/MM/yyyy");
        //                else
        //                    strToDate = "";

        //                report.SetParameterValue(param.Key, strToDate);
        //            }
        //            else
        //            {
        //                report.SetParameterValue(param.Key, param.Value);
        //            }
        //        }
        //        catch (Exception ex)
        //        {
        //            throw new Exception($"Error setting report parameter '{param.Key}': {ex.Message}", ex);
        //        }
        //    }
        //}

        #endregion
    }
}
