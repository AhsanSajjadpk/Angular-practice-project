using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ERP_BLL.Classes;
using Microsoft.Extensions.Logging;
using MODELS_DLL.Models;
using BL_DLL.Controller;
using System.Configuration;
using Microsoft.Extensions.Configuration;
using System.Data;
using Microsoft.AspNetCore.Http;
using BL_DLL.Controller.Configuration;
using MODELS_DLL.Data;
using Microsoft.AspNetCore.Hosting;
using BL_DLL.Controller.GeneralLedger;
using System.Runtime.CompilerServices;
using BL_DLL.PurchaseRepo;
using BL_DLL.GeneralRepo;
using BL_DLL.UserRepo;
using BL_DLL.Controller.SupplyChain;


namespace BL_DLL.General
{
    public class ReportParameter
    {
        public int ParameterID { get; set; }
        public int PMID { get; set; }
        public string ParameterTitle { get; set; }
        public string ParameterType { get; set; }
        public string Text { get; set; }
        public string DefaultValue { get; set; }
    }

    public class clsReports
    {
        private readonly SqlConnection _con;

        public clsReports()
        {
            string connectionString = clsGeneralFunction.GetConnectionString();
            _con = new SqlConnection(connectionString);
        }

        public static Dictionary<string, string> LoadReportParametersAsync(List<CFG_tblFeatureReportParam> fRPList, pParamModel pParamModel)
        {
            var parameters = new Dictionary<string, string>();
            try
            {
                if (fRPList.Count() > 0)
                {
                    foreach (var frp in fRPList)
                    {
                        string paramName = frp.ReportParamName;
                        string paramType = frp.ReportParamType;
                        string tableName = frp.TableName;
                        string columnName = frp.ColumnName;
                        string whereClause = frp.ColumnName.Equals("CompanyName") ? $"CompanyID = '{pParamModel.pCompanyID}'" : frp.WhereClause;
                        string value = "";

                        if (paramType == "Text")
                            value = frp.ReportParamValue;
                        else if (paramType == "Global")
                            value = GetGlobalParameterValue(tableName, columnName, whereClause);
                        else if (paramType.StartsWith("Criteria"))
                            value = GetCriteriaValue(paramType, frp.FeatureID, frp.PMID, frp.ParameterID, pParamModel);

                        parameters[paramName] = value;
                    }
                }

            }
            catch (Exception)
            {
                parameters = new Dictionary<string, string>();
            }

            return parameters;
        }

        public static string GetGlobalParameterValue(string pTableName, string pColumnName, string pWhereClause)
        {
            string pValue = "";
            try
            {
                pValue = clsGeneralFunction.GetDefaultOneValue<string>(clsGeneralFunction.GetOneValue(pTableName, pColumnName, pWhereClause).ToString());
            }
            catch (Exception)
            {
            }

            return pValue;
        }

        public static string GetCriteriaValue(string strParamType, long pFeatureID, long pPMID, long pParameterID, pParamModel pParamModel, bool onlyValue = false)
        {
            string fragment = "";
            string clientFormat = clsGeneralFunction.GetDefaultOneValue<string>(clsGeneralFunction.GetOneValue("CFG_tblCompany", "DefaultDateFormat", $" Where CompanyID = {pParamModel.pCompanyID}"));
            clientFormat = string.IsNullOrWhiteSpace(clientFormat) ? "dd/MM/yyyy" : clientFormat;

            string sql = @"SELECT *
       FROM CFG_tblFeatureParam AS fpm
       JOIN CFG_tblFeatureParamMapping AS fpm2 ON fpm.ParameterID = fpm2.ParameterID
       JOIN CFG_tblFeatureReportParam AS frp ON fpm2.PMID = frp.PMID
       WHERE frp.FeatureID = @FeatureID AND frp.PMID = @PMID AND frp.ParameterID = @ParamID ";

            DataTable dt = clsGeneralFunction.LoadDataTableWithParams(sql, new Dictionary<string, object>
            {
                ["@FeatureID"] = pFeatureID,
                ["@PMID"] = pPMID,
                ["@ParamID"] = pParameterID
            });

            if (dt == null || dt.Rows.Count == 0)
                return string.Empty;

            foreach (DataRow dr in dt.Rows)
            {
                string name = dr.Field<string>("ReportParamName");
                string type = dr.Field<string>("ParameterType")?.ToLower();
                string op = dr.Field<string>("DefaultOperator")?.ToLower() ?? "=";
                string defValue = dr.Field<string>("DefaultValue");
                string paramID = dr.Field<long>("ParameterID").ToString();

                string val1 = "", val2 = "", strFrDate = "", strToDate = "";

                switch (paramID)
                {
                    case "1": // Date
                        if (DateTime.TryParse(pParamModel.BetweenFromDate, out DateTime dtFrDate))
                            val1 = dtFrDate.ToString(clientFormat);
                        else
                            val1 = "";

                        if (DateTime.TryParse(pParamModel.BetweenToDate, out DateTime dtToDate))
                            val2 = dtToDate.ToString(clientFormat);
                        else
                            val2 = "";

                        fragment = $"From {val1} To {val2}";
                        break;

                    case "2": // Chart Of Account
                        val1 = clsGeneralFunction.GetDefaultOneValue<string>(clsGeneralFunction.GetOneValue("GL_ChartOfAccount", "AccountName", $" Where AccountID = {pParamModel.ChartOfAccount_from}"));
                        val2 = clsGeneralFunction.GetDefaultOneValue<string>(clsGeneralFunction.GetOneValue("GL_ChartOfAccount", "AccountName", $" Where AccountID = {pParamModel.ChartOfAccount_to}"));
                        fragment = $"{val1} To {val2}";
                        break;

                    case "3": // Account Category
                        val1 = pParamModel.AccountsCategory.Count() == 0 ? "All" : clsGeneralFunction.GetDefaultOneValue<string>(clsGeneralFunction.GetOneValue("GL_AccountCategory", "STRING_AGG(AccountCategoryName, ', ')", $" Where AccountCategoryID IN ({string.Join(",", pParamModel.AccountsCategory)})"));
                        fragment = $"{val1}";
                        break;

                    case "4": // Cost Center
                        val1 = clsGeneralFunction.GetDefaultOneValue<string>(clsGeneralFunction.GetOneValue("GL_CostCenter", "CostCenterName", $" Where CostCenterID = {pParamModel.CostCenter_from}"));
                        val2 = clsGeneralFunction.GetDefaultOneValue<string>(clsGeneralFunction.GetOneValue("GL_CostCenter", "CostCenterName", $" Where CostCenterID = {pParamModel.CostCenter_to}"));
                        fragment = $"{val1} To {val2}";
                        break;

                    case "10": // Level
                        val1 = pParamModel.pLevel.ToString();
                        fragment = $"{val1}";
                        break;

                    case "11": // Status
                        val1 = pParamModel.pStatus;
                        fragment = $"{val1}";
                        break;

                    case "13": // Status
                        if (DateTime.TryParse(pParamModel.pTxtDate, out DateTime AsOnDate))
                            val1 = AsOnDate.ToString(clientFormat);
                        else
                            val1 = "";
                        fragment = $"{val1}";

                        break;
                    default:
                        val1 = defValue;
                        break;
                }

                //if (onlyValue)
                //{
                //    fragment = op == "between" ? $"{val1}|{val2}" : val1;
                //}
                //else
                //{
                //    fragment = op switch
                //    {
                //        "between" => $"{val1} To {val2}",
                //        "=" => $"{val1}",
                //        ">" => $"is greater than {val1}",
                //        "<" => $"is less than {val1}",
                //        ">=" => $"is greater than or equal to {val1}",
                //        "<=" => $"is less than or equal to {val1}",
                //        _ => $"{val1}"
                //    };
                //}
            }

            return fragment;
        }

        public static byte[] CreateImage(string strImageFilePath)
        {
            FileStream fs = null;
            BinaryReader br = null;

            if (File.Exists(strImageFilePath))
            {
                try
                {
                    fs = new FileStream(strImageFilePath, FileMode.Open);
                    br = new BinaryReader(fs);

                    byte[] byteArr = br.ReadBytes((int)br.BaseStream.Length);

                    return byteArr;
                }
                finally
                {
                    if (br != null) br.Close();
                    if (fs != null)
                    {
                        fs.Close();
                        fs.Dispose();
                    }
                }
            }
            else
            {
                return null;
            }
        }

    }

    public class clsReportsData
    {
        private readonly SqlConnection _con;
        private readonly clsEncryption clsEncryptDecrypt;
        private readonly ChartOfAccountRepository coaRepository;
        private readonly CostCenterRepository costCenterRepository;
        private readonly BranchRepository branchRepository;
        private readonly CurrencyRepository currencyRepository;
        private readonly ProjectRepository projectRepository;
        private readonly GeneralRepository generalRepository;
        private readonly IHttpContextAccessor httpContextAccessor;
        private readonly VoucherRepository voucherRepository;
        private readonly GLRepository glRepository;
        private readonly PartyRepository partyRepository;
        private readonly PurchaseInvoiceRepository purchaseInvoiceRepository;
        private readonly SalesInvoiceRepository salesInvoiceRepository;
        private readonly CompanyRepository companyRepository;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly ILogger<UserRepository> _logger;
        private readonly UserRepository userRepository;
        private readonly PartyCategoryRepository partyCategoryRepository;
        private readonly PaymentModeRepository paymentModeRepository;
        private readonly PaymentTermsRepository paymentTermsRepository;
        private readonly TaxRepository taxRepository;
        private readonly ItemRepository itemRepository;
        private readonly DocumentTypeRepository documentTypeRepository;

        public clsReportsData(IConfiguration _configuration, clsGeneralFunction _general, clsEncryption _clsEncryption, IWebHostEnvironment webHostEnvironment, ILogger<UserRepository> logger, Email email)
        {
            clsEncryptDecrypt = _clsEncryption;
            string connectionString = clsGeneralFunction.GetConnectionString();
            _con = new SqlConnection(connectionString);
            httpContextAccessor = new HttpContextAccessor();
            _webHostEnvironment = webHostEnvironment;
            _logger = logger;

            currencyRepository = new CurrencyRepository(_general);
            coaRepository = new ChartOfAccountRepository(_general, currencyRepository);
            costCenterRepository = new CostCenterRepository(_general);
            branchRepository = new BranchRepository(_general);
            projectRepository = new ProjectRepository(_general);
            generalRepository = new GeneralRepository(_configuration, _general, _clsEncryption, email);
            glRepository = new GLRepository(_general);
            voucherRepository = new VoucherRepository(_general, httpContextAccessor, branchRepository, currencyRepository, projectRepository, costCenterRepository, coaRepository, _clsEncryption, _configuration, email);
            partyCategoryRepository = new PartyCategoryRepository(_general);
            paymentModeRepository = new PaymentModeRepository(_general);
            paymentTermsRepository = new PaymentTermsRepository(_general);
            taxRepository = new TaxRepository(_general);
            partyRepository = new PartyRepository(_general, partyCategoryRepository, paymentModeRepository, paymentTermsRepository, taxRepository, coaRepository);
            companyRepository = new CompanyRepository(_clsEncryption);
            purchaseInvoiceRepository = new PurchaseInvoiceRepository(_general, currencyRepository, companyRepository,voucherRepository,partyRepository, itemRepository,paymentModeRepository,paymentTermsRepository,taxRepository,branchRepository,costCenterRepository,projectRepository,documentTypeRepository);
            salesInvoiceRepository = new SalesInvoiceRepository(_general, currencyRepository, companyRepository, voucherRepository, partyRepository, itemRepository,coaRepository,
                paymentModeRepository,paymentTermsRepository,taxRepository,branchRepository,costCenterRepository,projectRepository,documentTypeRepository);
            userRepository = new UserRepository(_general);
        }

        public Tuple<DataTable, DataSet, bool, string> GetReportData(pParamModel pParamModel, string pReportUrl = "")
        {
            DataTable dtReports = new DataTable();
            DataSet dsReport = new DataSet();
            bool isLogo = false;
            string reportPath = pReportUrl ?? _webHostEnvironment.WebRootPath;

            try
            {
                long pFrx = clsGeneralFunction.GetDefaultOneValue<long>(clsEncryptDecrypt.EncryptDecryptString(pParamModel.pFrx, "D"));
                int pFeatureID = clsGeneralFunction.GetDefaultOneValue<int>(clsEncryptDecrypt.EncryptDecryptString(pParamModel.pFeatureID, "D"));

                if ((ReportFRXValue)pFrx == ReportFRXValue.ChartOfAccountListReport)
                {
                    string pAccountCategory = string.Join(",", pParamModel.AccountsCategory);
                    List<GL_COAReport> pCOAReportList = coaRepository.GetChartOfAccountsByAccountCategoryAndCOA(pAccountCategory, pParamModel.ChartOfAccount_from.ToString(), pParamModel.ChartOfAccount_to.ToString());
                    dtReports = clsGeneralFunction.ToDataTable(pCOAReportList);
                    dtReports.TableName = "GL_COAReport";

                    reportPath = Path.Combine(pReportUrl, "Reports", "ReportTemplates", "GL_COA.frx");
                }
                else if ((ReportFRXValue)pFrx == ReportFRXValue.CostCenterListReport)
                {
                    List<GL_CCReport> pCCReportList = costCenterRepository.GetCostCenterByCC(pParamModel.CostCenter_from.ToString(), pParamModel.CostCenter_to.ToString());
                    dtReports = clsGeneralFunction.ToDataTable(pCCReportList);
                    dtReports.TableName = "Table";

                    reportPath = Path.Combine(pReportUrl, "Reports", "ReportTemplates", "GL_CostCenter.frx");
                }
                else if ((ReportFRXValue)pFrx == ReportFRXValue.LedgerReport)
                {
                    List<LedgerReport> pLedgerReportList = glRepository.GetLedger(pParamModel);
                    dtReports = clsGeneralFunction.ToDataTable(pLedgerReportList);
                    dtReports.TableName = "Table";

                    reportPath = Path.Combine(pReportUrl, "Reports", "ReportTemplates", "Ledger.frx");
                }
                else if ((ReportFRXValue)pFrx == ReportFRXValue.TrialBalanceReport)
                {
                    pFeatureID = clsGeneralFunction.GetDefaultOneValue<int>(clsGeneralFunction.GetOneValue("CFG_tblFeatureHead", "FeatureID", $"Where FeatureName = 'Chart of Account'"));
                    pParamModel.pNetOption = 1;
                    dtReports = glRepository.TrialBalance(pParamModel, pFeatureID, pParamModel.pCompanyID);
                    dtReports.TableName = "Table";

                    reportPath = Path.Combine(pReportUrl, "Reports", "ReportTemplates", "TrialBalance.frx");
                }
                else if ((ReportFRXValue)pFrx == ReportFRXValue.JVDocumentReport)
                {
                    List<JVDocumentReport> pJVDocumentReportList = voucherRepository.GetJournalVoucherDocument(pParamModel);
                    dtReports = clsGeneralFunction.ToDataTable(pJVDocumentReportList);
                    dtReports.TableName = "Table";

                    isLogo = true;
                    reportPath = Path.Combine(pReportUrl, "Reports", "ReportTemplates", "JVDocument.frx");
                }
                else if ((ReportFRXValue)pFrx == ReportFRXValue.YearlyProfitAndLossComparisonReport)
                {
                    dtReports = glRepository.GetYearlyProfitAndLossStatement(pParamModel, true);
                    dtReports.TableName = "Table";

                    reportPath = Path.Combine(pReportUrl, "Reports", "ReportTemplates", "YearlyProfitAndLossComparison.frx");
                }
                else if ((ReportFRXValue)pFrx == ReportFRXValue.MonthlyProfitAndLossReport)
                {
                    dtReports = glRepository.GetMonthlyProfitAndLossStatement(pParamModel);
                    dtReports.TableName = "Table";

                    reportPath = Path.Combine(pReportUrl, "Reports", "ReportTemplates", "MonthlyProfitAndLoss.frx");
                }
                else if ((ReportFRXValue)pFrx == ReportFRXValue.BalanceSheetComparativeReport)
                {
                    dtReports = glRepository.GetBalanceSheet(pParamModel, true);
                    dtReports.TableName = "Table";

                    reportPath = Path.Combine(pReportUrl, "Reports", "ReportTemplates", "BalanceSheetComparative.frx");
                }
                else if ((ReportFRXValue)pFrx == ReportFRXValue.PartyLedgerReport)
                {
                    List<PartyLedgerReport> pPartyLedgerReportList = partyRepository.GetPartyLedger(pParamModel);
                    dtReports = clsGeneralFunction.ToDataTable(pPartyLedgerReportList);
                    dtReports.TableName = "Table";

                    isLogo = true;
                    reportPath = Path.Combine(pReportUrl, "Reports", "ReportTemplates", "PartyLedger.frx");
                }
                else if ((ReportFRXValue)pFrx == ReportFRXValue.BalanceSheetReport)
                {
                    dtReports = glRepository.GetBalanceSheet(pParamModel);
                    dtReports.TableName = "Table";

                    reportPath = Path.Combine(pReportUrl, "Reports", "ReportTemplates", "BalanceSheet.frx");
                }
                else if ((ReportFRXValue)pFrx == ReportFRXValue.YearlyProfitAndLossReport)
                {
                    dtReports = glRepository.GetYearlyProfitAndLossStatement(pParamModel, false);
                    dtReports.TableName = "Table";

                    reportPath = Path.Combine(pReportUrl, "Reports", "ReportTemplates", "YearlyProfitAndLoss.frx");
                }
                else if ((ReportFRXValue)pFrx == ReportFRXValue.SaleInvoiceDocumentReport)
                {
                    List<SaleInvoiceDocumentReport> pSaleInvoiceDocumentReportList = salesInvoiceRepository.GetSaleInvoiceDocument(pParamModel);
                    dtReports = clsGeneralFunction.ToDataTable(pSaleInvoiceDocumentReportList);
                    dtReports.TableName = "Table";

                    isLogo = true;
                    reportPath = Path.Combine(pReportUrl, "Reports", "ReportTemplates", "SaleInvoice.frx");
                }
                else if ((ReportFRXValue)pFrx == ReportFRXValue.PurchaseInvoiceDocumentReport)
                {
                    List<PurchaseInvoiceDocumentReport> pPurchaseInvoiceDocumentReportList = purchaseInvoiceRepository.GetPurchaseInvoiceDocument(pParamModel);
                    dtReports = clsGeneralFunction.ToDataTable(pPurchaseInvoiceDocumentReportList);
                    dtReports.TableName = "Table";

                    reportPath = Path.Combine(pReportUrl, "Reports", "ReportTemplates", "PurchaseInvoice.frx");
                }
                else if ((ReportFRXValue)pFrx == ReportFRXValue.CashAndBankBookFlowReport)
                {
                    List<LedgerReport> pCashAndBankBookReportList = glRepository.GetLedger(pParamModel);
                    dtReports = clsGeneralFunction.ToDataTable(pCashAndBankBookReportList);
                    dtReports.TableName = "Table";

                    reportPath = Path.Combine(pReportUrl, "Reports", "ReportTemplates", "CashAndBankBook.frx");
                }
                else if ((ReportFRXValue)pFrx == ReportFRXValue.ReceiptDocumentReport || (ReportFRXValue)pFrx == ReportFRXValue.PaymentDocumentReport)
                {
                    dsReport = partyRepository.GetReceiptAndPaymentDocumentReport(pParamModel);
                    isLogo = true;
                    reportPath = Path.Combine(pReportUrl, "Reports", "ReportTemplates", "RecieptAndPaymentDocument.frx");
                }
                else if ((ReportFRXValue)pFrx == ReportFRXValue.DebitAndCreditNoteDocumentReport)
                {
                    List<DebitAndCreditNoteDocumentReport> pDrCrNoteDocumentReportList = partyRepository.GetDebitCreditNoteDocumentReport(pParamModel);
                    dtReports = clsGeneralFunction.ToDataTable(pDrCrNoteDocumentReportList);
                    dtReports.TableName = "Table";

                    reportPath = Path.Combine(pReportUrl, "Reports", "ReportTemplates", "DrCrNoteDocument.frx");
                }
            }
            catch (Exception ex)
            {
                dtReports = new DataTable();
                reportPath = "";
            }

            return Tuple.Create(dtReports, dsReport, isLogo, reportPath);
        }

        public List<T> GetGenericReportData<T>(pParamModel pParamModel)
        {
            try
            {
                long pFrx = clsGeneralFunction.GetDefaultOneValue<long>(
                    clsEncryptDecrypt.EncryptDecryptString(pParamModel.pFrx, "D"));

                int pFeatureID = clsGeneralFunction.GetDefaultOneValue<int>(
                    clsEncryptDecrypt.EncryptDecryptString(pParamModel.pFeatureID, "D"));

                object result = null;

                switch ((ReportFRXValue)pFrx)
                {
                    case ReportFRXValue.AuditTrailReport:
                        pFeatureID = clsGeneralFunction.GetDefaultOneValue<int>(
                            clsGeneralFunction.GetOneValue("CFG_tblFeatureHead", "FeatureID", "Where FeatureName = 'Chart of Account'"));
                        pParamModel.pNetOption = 1;
                        result = glRepository.GetAuditTrail(pParamModel);
                        break;
                    case ReportFRXValue.PartyOutstandingReport:
                        result = partyRepository.GetPartyOutStanding(pParamModel);
                        break;
                    case ReportFRXValue.CollectionDetailReport:
                        result = partyRepository.GetCollectionDetail(pParamModel);
                        break;
                    case ReportFRXValue.CollectionSummaryReport:
                        result = partyRepository.GetCollectionSummary(pParamModel);
                        break;
                    case ReportFRXValue.PaymentDetailReport:
                        result = partyRepository.GetPaymentDetail(pParamModel);
                        break;
                    case ReportFRXValue.PaymentSummaryReport:
                        result = partyRepository.GetPaymentSummary(pParamModel);
                        break;
                    case ReportFRXValue.DebitandCreditNoteDetailReport:
                        result = partyRepository.GetDebitAndCreditNoteDetail(pParamModel);
                        break;
                    case ReportFRXValue.DebitandCreditNoteSummaryReport:
                        result = partyRepository.GetDebitAndCreditNoteSummary(pParamModel);
                        break;
                    case ReportFRXValue.ListofInvoicesDetailReport:
                        result = salesInvoiceRepository.GetSaleInvoiceDetail(pParamModel);
                        break;
                    case ReportFRXValue.ListofInvoicesSummaryReport:
                        result = salesInvoiceRepository.GetSaleInvoiceSummary(pParamModel);
                        break;
                    case ReportFRXValue.ListofBillsDetailReport:
                        result = purchaseInvoiceRepository.GetPurchaseInvoiceDetail(pParamModel);
                        break;
                    case ReportFRXValue.ListofBillsSummaryReport:
                        result = purchaseInvoiceRepository.GetPurchaseInvoiceSummary(pParamModel);
                        break;
                    case ReportFRXValue.PartyAgingBillWiseReport:
                        result = clsGeneralFunction.DataTableToList<PartyAgingBillWiseReport>(partyRepository.PartyAging(pParamModel, pFeatureID, pParamModel.pCompanyID));
                        break;
                    case ReportFRXValue.PartyAgingSlabBasedReport:
                        result = clsGeneralFunction.DataTableToList<PartyAgingSlabWiseReport>(partyRepository.PartyAging(pParamModel, pFeatureID, pParamModel.pCompanyID));
                        break;
                    case ReportFRXValue.RightsMatrixUserWiseReport:
                        result = clsGeneralFunction.DataTableToList<RightsMatrixUserWiseReport>(userRepository.GetRightsMatrixUserWise(pParamModel));
                        break;
                    case ReportFRXValue.DashboardTopCustomers:
                        result = partyRepository.GetDashboardTopCustomer(pParamModel);
                        break;
                    case ReportFRXValue.DashboardTopInvoices:
                        result = salesInvoiceRepository.GetDashboardTopInvoices(pParamModel);
                        break;
                    case ReportFRXValue.DashboardTopExpenses:
                        result = glRepository.DashboardTopExpenses(pParamModel);
                        break;
                    case ReportFRXValue.DashboardBankPosition:
                        result = glRepository.GetDashboardBankPosition(pParamModel);
                        break;
                    case ReportFRXValue.DashboardCashPosition:
                        result = glRepository.GetDashboardCashPosition(pParamModel);
                        break;
                }

                if (result is IEnumerable<T> typedResult)
                    return typedResult.ToList();

                return new List<T>();
            }
            catch (Exception ex)
            {
                return new List<T>();
            }
        }

        public T GetGenericDashboardData<T>(pParamModel pParamModel) where T : new()
        {
            try
            {
                long pFrx = clsGeneralFunction.GetDefaultOneValue<long>(
                    clsEncryptDecrypt.EncryptDecryptString(pParamModel.pFrx, "D"));

                int pFeatureID = clsGeneralFunction.GetDefaultOneValue<int>(
                    clsEncryptDecrypt.EncryptDecryptString(pParamModel.pFeatureID, "D"));

                object result = null;

                switch ((ReportFRXValue)pFrx)
                {
                    case ReportFRXValue.DashboardSaleInvoice:
                        result = partyRepository.GetDashboardTotalSaleInvoice(pParamModel);
                        break;
                    case ReportFRXValue.DashboardOutstanding:
                        result = partyRepository.GetDashboardTotalOutstanding(pParamModel);
                        break;
                    case ReportFRXValue.DashboardOverDue:
                        result = partyRepository.GetDashboardTotalOverDue(pParamModel);
                        break;
                    case ReportFRXValue.DashboardCollection:
                        result = partyRepository.GetDashboardTotalCollection(pParamModel);
                        break;
                    case ReportFRXValue.DashboardPayment:
                        result = partyRepository.GetDashboardTotalPayment(pParamModel);
                        break;
                }

                if (result is T typedResult)
                    return typedResult;

                return new T();
            }
            catch (Exception ex)
            {
                return new T();
            }
        }

        public DataTable GetGenericReportData(pParamModel pParamModel)
        {
            try
            {
                long pFrx = clsGeneralFunction.GetDefaultOneValue<long>(
                    clsEncryptDecrypt.EncryptDecryptString(pParamModel.pFrx, "D"));

                int pFeatureID = clsGeneralFunction.GetDefaultOneValue<int>(
                    clsEncryptDecrypt.EncryptDecryptString(pParamModel.pFeatureID, "D"));

                DataTable result = new DataTable();

                switch ((ReportFRXValue)pFrx)
                {
                    case ReportFRXValue.PartyAgingBillWiseReport:
                    case ReportFRXValue.PartyAgingSlabBasedReport:
                        result = partyRepository.PartyAging(pParamModel, pFeatureID, pParamModel.pCompanyID);
                        break;
                    case ReportFRXValue.RightsMatrixUserWiseReport:
                        result = userRepository.GetRightsMatrixUserWise(pParamModel);
                        break;
                }

                if (result.Rows.Count > 0)
                    return result;

                return new DataTable();
            }
            catch (Exception ex)
            {
                return new DataTable();
            }
        }
    }

    public enum ReportFRXValue
    {
        ChartOfAccountListReport = 2,
        CostCenterListReport = 3,
        LedgerReport = 4,
        TrialBalanceReport = 5,
        AuditTrailReport = 6,
        JVDocumentReport = 7,
        YearlyProfitAndLossComparisonReport = 8,
        MonthlyProfitAndLossReport = 9,
        BalanceSheetComparativeReport = 10,
        PartyLedgerReport = 11,
        PartyOutstandingReport = 12,
        CollectionDetailReport = 13,
        CollectionSummaryReport = 14,
        PaymentDetailReport = 15,
        PaymentSummaryReport = 16,
        DebitandCreditNoteDetailReport = 17,
        DebitandCreditNoteSummaryReport = 18,
        BalanceSheetReport = 19,
        YearlyProfitAndLossReport = 20,
        ListofInvoicesDetailReport = 21,
        ListofInvoicesSummaryReport = 22,
        ListofBillsDetailReport = 23,
        ListofBillsSummaryReport = 24,
        PartyAgingBillWiseReport = 25,
        PartyAgingSlabBasedReport = 26,
        SaleInvoiceDocumentReport = 27,
        PurchaseInvoiceDocumentReport = 28,
        CashAndBankBookFlowReport = 29,
        RightsMatrixUserWiseReport = 30,
        ReceiptDocumentReport = 31,
        PaymentDocumentReport = 32,
        DebitAndCreditNoteDocumentReport = 33,
        DashboardSaleInvoice = 1001,
        DashboardOutstanding = 1002,
        DashboardOverDue = 1003,
        DashboardCollection = 1004,
        DashboardPayment = 1005,
        DashboardTopCustomers = 1006,
        DashboardTopInvoices = 1007,
        DashboardTopExpenses = 1008,
        DashboardBankPosition = 1009,
        DashboardCashPosition = 1010,
    }
}
