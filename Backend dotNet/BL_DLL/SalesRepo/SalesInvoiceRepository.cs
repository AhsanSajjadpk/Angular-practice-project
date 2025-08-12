using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using System.Transactions;
using Azure;
using BL_DLL.Controller.GeneralLedger;
using BL_DLL.Controller.SupplyChain;
using BL_DLL.General;
using BL_DLL.GeneralRepo;
using Dapper;
using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.Drawing;
using DocumentFormat.OpenXml.Drawing.Diagrams;
using DocumentFormat.OpenXml.Office.CustomUI;
using DocumentFormat.OpenXml.Office2010.ExcelAc;
using DocumentFormat.OpenXml.Wordprocessing;
using ERP_BLL.Classes;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.VisualBasic;
using MODELS_DLL.Models;
using static ERP_BLL.Classes.clsGeneralFunction;

namespace BL_DLL.Controller.Configuration
{
    public class SalesInvoiceRepository
    {
        private readonly SqlConnection _con;
        private readonly IConfiguration _configuration;
        private readonly clsGeneralFunction objgeneral;
        private readonly string _connectionString;
        private readonly CurrencyRepository _currRepo;
        private readonly CompanyRepository _compRepo;
        private readonly VoucherRepository _voucherRepo;
        private readonly PartyRepository _partyRepo;
        private readonly ItemRepository _itemRepo;
        private readonly ChartOfAccountRepository _chartOfAccountRepo;
        private readonly PaymentModeRepository _paymentMode;
        private readonly PaymentTermsRepository _paymentTerm;
        private readonly TaxRepository _taxRepo;
        private readonly BranchRepository _branchRepo;
        private readonly CostCenterRepository _costCenterRepo;
        private readonly ProjectRepository _projectRepository;
        private readonly DocumentTypeRepository _documentTypeRepository;

        public SalesInvoiceRepository(clsGeneralFunction general, CurrencyRepository currRepo, CompanyRepository compRepo,
            VoucherRepository voucherRepo, PartyRepository partyRepo, ItemRepository itemRepository, ChartOfAccountRepository chartOfAccountRepository
            , PaymentModeRepository paymentModeRepository, PaymentTermsRepository paymentTermsRepository, TaxRepository taxRepository
            , BranchRepository branchRepository, CostCenterRepository costCenterRepository, ProjectRepository projectRepository,
            DocumentTypeRepository documentTypeRepository)
        {
            objgeneral = general;
            _connectionString = GetConnectionString();
            _currRepo = currRepo;
            _compRepo = compRepo;

            string connectionString = GetConnectionString();
            _con = new SqlConnection(connectionString);
            _voucherRepo = voucherRepo;
            _partyRepo = partyRepo;
            _itemRepo = itemRepository;
            _chartOfAccountRepo = chartOfAccountRepository;
            _paymentTerm = paymentTermsRepository;
            _paymentMode = paymentModeRepository;
            _taxRepo = taxRepository;
            _branchRepo = branchRepository;
            _costCenterRepo = costCenterRepository;
            _projectRepository = projectRepository;
            _documentTypeRepository = documentTypeRepository;
        }

        #region ---------------Account Posting------------------------
        public async Task<string> SavePosting(List<AccountPostingDTO> list, long userID, bool PostedTag, long CompanyId)
        {
            float totalDebit = 0f;
            float totalCredit = 0f;

            long AccountId = 0;
            var result = "";
            if (list == null || list.Count == 0)
                return "No data provided.";
            GL_tblVoucherHead head;
            var uniqueTranIds = list.Select(x => x.TranID).Distinct().ToList();

            foreach (var tranId in uniqueTranIds)
            {
                //long tranId = group.Key;
                List<long> tranidList = new List<long> { tranId };
                //List<AccountPostingDTO> entries = group.TranID; // All items with the same TranID
                var account = GetAccountSalesPosting(Convert.ToInt64(FeatureTable.SalesInvoice), tranidList, CompanyId);

                SAL_tblSaleInvoiceHead si = GetSaleInvoiceHeadById(tranId);
                List<SAL_tblSaleInvoiceDetail> sidetail = si.SAL_tblSaleInvoiceDetails.ToList();
                if (si.PostedTag == true)
                    continue;
                foreach (var item in sidetail)
                {
                    if (item.ItemID > 0)
                    {
                        SC_tblItem i = _itemRepo.GetItemById(item.ItemID);
                        if (i == null)
                        {
                            throw new Exception("Item Account not mapped");
                        }
                        else if (i.SalesAccountID == 0)
                        {
                            throw new Exception("Item Account not mapped");
                        }
                    }
                }

                foreach (var i in account)
                {
                    if (i.COAID == 0)
                    {
                        throw new Exception("Chart of account not mapped.");
                    }
                    totalDebit += i.Debit ?? 0f;
                    totalCredit += i.Credit ?? 0f;
                }

                // Round both to 2 decimal places before comparing
                totalDebit = (float)Math.Round(totalDebit, 2, MidpointRounding.AwayFromZero);
                totalCredit = (float)Math.Round(totalCredit, 2, MidpointRounding.AwayFromZero);

                if (totalDebit != totalCredit)
                {
                    throw new Exception("The total credit and debit amounts must be equal.");
                }

                if (si.VoucherTranID > 0)//already exists master voucher then only insert detail and update existing head
                {
                    head = await _voucherRepo.getVoucherByVoucherId(si.VoucherTranID);
                    //GL_tblVoucherHead head = new GL_tblVoucherHead();
                    head.TranID = head.TranID;
                    head.BranchID = si.BranchID;
                    head.DivisionID = 0;
                    head.VoucherTypeID = 1;
                    head.VoucherID = head.VoucherID;
                    head.VoucherDate = si.TransactionDate;

                    head.EntryType = "VE";
                    head.ApprovalStatus = "Submitted";
                    head.CurrencyID = si.CurrencyID;
                    head.TotalDebit = head.TotalDebit;
                    head.TotalCredit = head.TotalCredit;
                    head.TotalBaseDebit = head.TotalBaseDebit;
                    head.TotalBaseCredit = head.TotalBaseCredit;
                    head.Remarks = si.Remarks;
                    head.ReferenceNo = si.TransactionID;
                    head.ReferenceDate = si.TransactionDate;
                    head.CreatedDate = DateTime.Now;
                    head.CreatedUserID = userID;
                    head.ModifiedDate = DateTime.Now;
                    head.ModifiedUserID = userID;
                    head.Source = "SI";
                    head.CompanyID = si.CompanyID;
                    head.ExchangeRate = si.ExchangeRate;

                    int index = 0;
                    foreach (var t in account)
                    {

                        GL_tblVoucherDetail detail = new GL_tblVoucherDetail();
                        detail.TranID = head.TranID;

                        detail.BranchID = si.BranchID;
                        detail.AccountID = t.COAID ?? 0;
                        detail.CostCenterID = sidetail[0].CostCenterID;
                        detail.ProjectID = sidetail[0].ProjectID;
                        detail.BeneficiaryID = 0;
                        detail.Debit = t.Debit ?? 0;
                        detail.Credit = t.Credit ?? 0;
                        detail.BaseDebitAmount = t.Debit * si.ExchangeRate ?? 0;
                        detail.BaseCreditAmount = t.Credit * si.ExchangeRate ?? 0;
                        detail.ChequeNo = "0";
                        detail.ChequeDate = null;
                        detail.BankStatus = "P";
                        detail.Narration = "";
                        detail.HeaderRow = false;
                        detail.SortIndex = index + 1;
                        detail.CompanyID = si.CompanyID;
                        head.GL_tblVoucherDetails.Add(detail);
                    }
                    result = await _voucherRepo.UpdateVoucherWithDetails(head);
                }
                else
                {
                    int tranid = GetMaxID(TableNames.VoucherHead.TableName, TableNames.VoucherHead.PrimaryKey);

                    var newVoucherID = GenerateTransactionID(
                        Convert.ToInt64(FeatureTable.VoucherHead), list[0].CompanyId ?? 0,
                        Convert.ToDateTime(DateTime.Now),
                        list[0].VoucherTypeID,
                        0
                    );

                    head = new GL_tblVoucherHead();
                    head.TranID = tranid;
                    head.BranchID = si.BranchID;
                    head.DivisionID = AccountId;
                    head.VoucherTypeID = 1;
                    head.VoucherID = newVoucherID;
                    head.VoucherDate = si.TransactionDate;

                    head.EntryType = "VE";
                    head.ApprovalStatus = "Submitted";
                    head.CurrencyID = si.CurrencyID;
                    head.TotalDebit = totalDebit;
                    head.TotalCredit = totalCredit;
                    head.TotalBaseDebit = totalDebit * si.ExchangeRate;
                    head.TotalBaseCredit = totalCredit * si.ExchangeRate;
                    head.Remarks = si.Remarks;
                    head.ReferenceNo = si.TransactionID;
                    head.ReferenceDate = si.TransactionDate;
                    head.CreatedDate = DateTime.Now;
                    head.CreatedUserID = userID;
                    head.ModifiedDate = DateTime.Now;
                    head.ModifiedUserID = userID;
                    head.Source = "SI";
                    head.CompanyID = si.CompanyID;
                    head.ExchangeRate = si.ExchangeRate;

                    int index = 0;
                    foreach (var t in account)
                    {
                        GL_tblVoucherDetail detail = new GL_tblVoucherDetail();
                        detail.TranID = tranid;

                        detail.BranchID = si.BranchID;
                        detail.AccountID = t.COAID ?? 0;
                        detail.CostCenterID = t.CCID ?? 0;
                        detail.ProjectID = 0;
                        detail.BeneficiaryID = 0;
                        detail.Debit = t.Debit ?? 0;
                        detail.Credit = t.Credit ?? 0;
                        detail.BaseDebitAmount = t.Debit * si.ExchangeRate ?? 0;
                        detail.BaseCreditAmount = t.Credit * si.ExchangeRate ?? 0;
                        detail.ChequeNo = "0";
                        detail.ChequeDate = null;
                        detail.BankStatus = "P";
                        detail.Narration = "";
                        detail.HeaderRow = false;
                        detail.SortIndex = index + 1;
                        detail.CompanyID = si.CompanyID;
                        head.GL_tblVoucherDetails.Add(detail);
                    }
                    result = await _voucherRepo.CreateVoucherEntryWithDetails(head);
                }

                var db = new SqlConnection(GetConnectionString());

                DynamicParameters p = new DynamicParameters();
                p.Add("@TranID", tranidList[0]);
                p.Add("@VoucherTranID", head.TranID);
                p.Add("@PostedTag", PostedTag);
                p.Add("@TransactionType", "sales");
                db.Execute("sp_updateInvoicePosting", p, commandType: CommandType.StoredProcedure);

            }
            return result;
        }

        public async Task<string> SaveUnPosting(List<AccountPostingDTO> list, long userID, bool PostedTag, long CompanyId)
        {
            var result = "";
            if (list == null || list.Count == 0)
                return "No data provided.";

            var groupedTranIds = list
                .GroupBy(x => x.TranID)
                .ToList();

            foreach (var group in groupedTranIds)
            {
                long tranId = group.Key;
                List<long> tranidList = new List<long> { tranId };
                //List<AccountPostingDTO> entries = group.ToList(); // All items with the same TranID
                //var account = GetAccountSalesPosting(Convert.ToInt64(FeatureTable.SalesInvoice), tranidList, CompanyId);

                //foreach (var item in account)
                //{
                SAL_tblSaleInvoiceHead si = GetSaleInvoiceHeadById(tranId);

                GL_tblVoucherHead vhead = await _voucherRepo.getVoucherByVoucherId(si.VoucherTranID);
                if (vhead != null)
                {
                    foreach (var i in vhead.GL_tblVoucherDetails)
                    {
                        await _voucherRepo.DeleteVoucherDetail(i.TranDtlID); // assuming method takes the ID
                    }
                }
                var db = new SqlConnection(GetConnectionString());
                DynamicParameters p = new DynamicParameters();
                p.Add("@TranID", tranId);

                p.Add("@PostedTag", false);
                p.Add("@TransactionType", "sales");
                result = db.Execute("sp_updateInvoicePosting", p, commandType: CommandType.StoredProcedure).ToString();
                // }
            }

            return result;
        }
        public List<AccountPostingDTO> GetAccountSalesPosting(long featureId, List<long> tranid, long companyid)
        {
            List<AccountPostingDTO> list = new List<AccountPostingDTO>();
            using var db = new SqlConnection(GetConnectionString());
            foreach (var tran in tranid)
            {
                string query = @$"SELECT tblAcc.BranchID,tblAcc.BranchName,
                        tblAcc.TranID,  
						vt.VoucherTypeName,vt.VoucherPrefix,vt.EntryType,vt.VoucherTypeID,
                          tblAcc.TransactionID,    ISNULL(CONVERT(VARCHAR, transactionDate, 103), '') AS TransactionDate,   tblAcc.Source,    SourceID,
                        tblAcc.COAID,    ISNULL(g.AccountName, '') AS AccountTitle, tblAcc.CCID, ISNULL(tblAcc.CostCenter, '') AS CostCenter,    Debit,    Credit,    SEQ,    LEFT(tblAcc.Remarks, 250) AS Remarks,
                        LEFT(Details, 250) AS PartyName, tblacc.DocumentTypeID, vt.VoucherTypeID
	
                    FROM
                    (
                        SELECT distinct s.BranchID,b.BranchName,
                            s.TranID, s.TransactionID, s.TransactionDate,'Party' AS Source,   p.PartyID AS SourceID, p.ReceivableAccountID AS COAID,
                            sd.CostCenterID AS CCID, ISNULL(cc.CostCenterName, '') as CostCenter, TotalGrossAmount AS Debit, 0 AS Credit, '1' AS SEQ, s.Remarks, PartyName AS Details -- costcenter,
		                    ,DocumentTypeID
                        FROM SAL_tblSaleInvoiceHead s
	                    inner join SAL_tblSaleInvoiceDetail sd on sd.TranID = s.TranID
	                    inner join GL_CostCenter cc on cc.CostCenterID = sd.CostCenterID
                        INNER JOIN SC_tblParty p ON s.PartyID = p.PartyID
						inner join CFG_tblBranch b on b.BranchID = s.BranchID

                        UNION ALL

                        SELECT s.BranchID,b.BranchName,
                            s.TranID, s.TransactionID, s.TransactionDate, 'Tax Rule' AS Source,  d.TaxID AS SourceID, t.COAID,
                            d.CostCenterID AS CCID,ISNULL(cc.CostCenterName, '') as CostCenter,  0 AS Debit, d.Tax1 AS Credit,  '2' AS SEQ,  s.Remarks,  'Tax1' AS Details --add charges
		                    ,DocumentTypeID
                        FROM SAL_tblSaleInvoiceHead s
                        INNER JOIN SAL_tblSaleInvoiceDetail d ON s.TranID = d.TranID
	                    inner join GL_CostCenter cc on cc.CostCenterID = d.CostCenterID
                        INNER JOIN GEN_tblTaxDetail t 
                            ON d.TaxID = t.TaxID 
                           AND t.ApplyOn = 'T1' 
                           AND d.Tax1 > 0
						   inner join CFG_tblBranch b on b.BranchID = s.BranchID
	                       union all 

	                       SELECT s.BranchID,b.BranchName,
                            s.TranID, s.TransactionID, s.TransactionDate, 'Tax Rule' AS Source,  d.TaxID AS SourceID, t.COAID,
                            d.CostCenterID AS CCID, ISNULL(cc.CostCenterName, '') as CostCenter, 0 AS Debit, d.Tax2 AS Credit,  '3' AS SEQ,  s.Remarks,  'Tax2' AS Details --add charges
		                    ,DocumentTypeID
                        FROM SAL_tblSaleInvoiceHead s
                        INNER JOIN SAL_tblSaleInvoiceDetail d ON s.TranID = d.TranID
	                    inner join GL_CostCenter cc on cc.CostCenterID = d.CostCenterID
                        INNER JOIN GEN_tblTaxDetail t 
                            ON d.TaxID = t.TaxID 
                           AND t.ApplyOn = 'T2' 
                           AND d.Tax2 > 0
						   inner join CFG_tblBranch b on b.BranchID = s.BranchID
	                       union all
	                        SELECT s.BranchID,b.BranchName,
                            s.TranID, s.TransactionID, s.TransactionDate, 'Tax Rule' AS Source,  d.TaxID AS SourceID, t.COAID,
                            d.CostCenterID AS CCID, ISNULL(cc.CostCenterName, '') as CostCenter, 0 AS Debit, d.Tax3 AS Credit,  '3' AS SEQ,  s.Remarks,  'Tax3' AS Details --add charges
		                    ,DocumentTypeID
                        FROM SAL_tblSaleInvoiceHead s
                        INNER JOIN SAL_tblSaleInvoiceDetail d ON s.TranID = d.TranID
	                    inner join GL_CostCenter cc on cc.CostCenterID = d.CostCenterID
                        INNER JOIN GEN_tblTaxDetail t 
                            ON d.TaxID = t.TaxID 
                           AND t.ApplyOn = 'T3' 
                           AND d.Tax3 > 0
						   inner join CFG_tblBranch b on b.BranchID = s.BranchID
	                       union all 

	                       SELECT s.BranchID,b.BranchName,
                            s.TranID, s.TransactionID, s.TransactionDate , 'Tax Rule' AS Source,  d.TaxID AS SourceID, t.COAID,
                            d.CostCenterID AS CCID, ISNULL(cc.CostCenterName, '') as CostCenter, 0 AS Debit, d.Tax4 AS Credit,  '3' AS SEQ,  s.Remarks,  'Tax4' AS Details --add charges
		                    ,DocumentTypeID
                        FROM SAL_tblSaleInvoiceHead s
                        INNER JOIN SAL_tblSaleInvoiceDetail d ON s.TranID = d.TranID
	                    inner join GL_CostCenter cc on cc.CostCenterID = d.CostCenterID
                        INNER JOIN GEN_tblTaxDetail t 
                            ON d.TaxID = t.TaxID 
                           AND t.ApplyOn = 'T4' 
                           AND d.Tax4 > 0
						   inner join CFG_tblBranch b on b.BranchID = s.BranchID
						   union all 
	                       SELECT s.BranchID,b.BranchName,
                            s.TranID, s.TransactionID, s.TransactionDate , 'Tax Rule' AS Source,  d.TaxID AS SourceID, t.COAID,
                            d.CostCenterID AS CCID, ISNULL(cc.CostCenterName, '') as CostCenter, 0 AS Debit, d.Tax5 AS Credit,  '3' AS SEQ,  s.Remarks,  'Tax5' AS Details --add charges
		                    ,DocumentTypeID
                        FROM SAL_tblSaleInvoiceHead s
                        INNER JOIN SAL_tblSaleInvoiceDetail d ON s.TranID = d.TranID
	                    inner join GL_CostCenter cc on cc.CostCenterID = d.CostCenterID
                        INNER JOIN GEN_tblTaxDetail t 
                            ON d.TaxID = t.TaxID 
                           AND t.ApplyOn = 'T5' 
                           AND d.Tax5 > 0
						   inner join CFG_tblBranch b on b.BranchID = s.BranchID
	                       union all -- Discount 1

						   
						   SELECT s.BranchID, b.BranchName,s.TranID,s.TransactionID,s.TransactionDate As TranDate,'Discount' As Source,
                     sd.ItemID As SourceID, i.SalesDiscount1AccountID As COAID,sd.CostCenterID As CCID,cc.CostCenterName,
                    sd.Discount1 As Debit, 
                      0  as  Credit,
                    '4' as SEQ,s.Remarks,'Sales' As Details 
                    ,dt.DocumentTypeID
                    FROM SAL_tblSaleInvoiceHead s
                    INNER JOIN SAL_tblSaleInvoiceDetail sd ON s.TranID=sd.TranID 
                    INNER JOIN SC_tblItem  i ON sd.ItemID=i.ItemID
                    inner join GL_CostCenter cc on cc.CostCenterID = sd.CostCenterID
                    inner join GEN_tblDocumentType dt on dt.DocumentTypeID = s.DocumentTypeID
					inner join CFG_tblBranch b on b.BranchID = s.BranchID
					and DiscountRate1 > 0

					union all 
					SELECT s.BranchID, b.BranchName,s.TranID,s.TransactionID,s.TransactionDate As TranDate,'Discount' As Source,
                     sd.ItemID As SourceID, i.SalesDiscount2AccountID As COAID,sd.CostCenterID As CCID,cc.CostCenterName,
                    sd.Discount2 As Debit, 
                     0 as  Credit,
                    '4' as SEQ,s.Remarks,'Sales' As Details 
                    ,dt.DocumentTypeID
                    FROM SAL_tblSaleInvoiceHead s
                    INNER JOIN SAL_tblSaleInvoiceDetail sd ON s.TranID=sd.TranID 
                    INNER JOIN SC_tblItem  i ON sd.ItemID=i.ItemID
                    inner join GL_CostCenter cc on cc.CostCenterID = sd.CostCenterID
                    inner join GEN_tblDocumentType dt on dt.DocumentTypeID = s.DocumentTypeID
					inner join CFG_tblBranch b on b.BranchID = s.BranchID
					and DiscountRate2 > 0

					union all 
					SELECT s.BranchID, b.BranchName,s.TranID,s.TransactionID,s.TransactionDate As TranDate,'Discount' As Source,
                     sd.ItemID As SourceID, i.SalesDiscount3AccountID As COAID,sd.CostCenterID As CCID,cc.CostCenterName,
                     sd.Discount3  As Debit, 
                     0 as  Credit,
                    '4' as SEQ,s.Remarks,'Sales' As Details 
                    ,dt.DocumentTypeID
                    FROM SAL_tblSaleInvoiceHead s
                    INNER JOIN SAL_tblSaleInvoiceDetail sd ON s.TranID=sd.TranID 
                    INNER JOIN SC_tblItem  i ON sd.ItemID=i.ItemID
                    inner join GL_CostCenter cc on cc.CostCenterID = sd.CostCenterID
                    inner join GEN_tblDocumentType dt on dt.DocumentTypeID = s.DocumentTypeID
					inner join CFG_tblBranch b on b.BranchID = s.BranchID
					and DiscountRate3 > 0

					union all 
					SELECT s.BranchID, b.BranchName,s.TranID,s.TransactionID,s.TransactionDate As TranDate,'Discount' As Source,
                     sd.ItemID As SourceID, i.SalesDiscount4AccountID As COAID,sd.CostCenterID As CCID,cc.CostCenterName,
                     sd.Discount4 As Debit, 
                     0 as  Credit,
                    '4' as SEQ,s.Remarks,'Sales' As Details 
                    ,dt.DocumentTypeID
                    FROM SAL_tblSaleInvoiceHead s
                    INNER JOIN SAL_tblSaleInvoiceDetail sd ON s.TranID=sd.TranID 
                    INNER JOIN SC_tblItem  i ON sd.ItemID=i.ItemID
                    inner join GL_CostCenter cc on cc.CostCenterID = sd.CostCenterID
                    inner join GEN_tblDocumentType dt on dt.DocumentTypeID = s.DocumentTypeID
					inner join CFG_tblBranch b on b.BranchID = s.BranchID
					and DiscountRate4 > 0
					union all 
					SELECT s.BranchID, b.BranchName,s.TranID,s.TransactionID,s.TransactionDate As TranDate,'Discount' As Source,
                     sd.ItemID As SourceID, i.SalesDiscount5AccountID As COAID,sd.CostCenterID As CCID,cc.CostCenterName,
                     sd.Discount5 As Debit, 
                     0 as  Credit,
                    '4' as SEQ,s.Remarks,'Sales' As Details 
                    ,dt.DocumentTypeID
                    FROM SAL_tblSaleInvoiceHead s
                    INNER JOIN SAL_tblSaleInvoiceDetail sd ON s.TranID=sd.TranID 
                    INNER JOIN SC_tblItem  i ON sd.ItemID=i.ItemID
                    inner join GL_CostCenter cc on cc.CostCenterID = sd.CostCenterID
                    inner join GEN_tblDocumentType dt on dt.DocumentTypeID = s.DocumentTypeID
					inner join CFG_tblBranch b on b.BranchID = s.BranchID
					and DiscountRate5 > 0
						   union all 

	                       SELECT s.BranchID, b.BranchName,s.TranID,s.TransactionID,s.TransactionDate As TranDate,'Item' As Source,
                     sd.ItemID As SourceID, i.SalesAccountID As COAID,sd.CostCenterID As CCID,cc.CostCenterName,
                     0 As Debit,sd.Amount 
                     As Credit,
                    '4' as SEQ,s.Remarks,'Sales' As Details 
                    ,dt.DocumentTypeID
                    FROM SAL_tblSaleInvoiceHead s
                    INNER JOIN SAL_tblSaleInvoiceDetail sd ON s.TranID=sd.TranID 
                    INNER JOIN SC_tblItem  i ON sd.ItemID=i.ItemID
                    inner join GL_CostCenter cc on cc.CostCenterID = sd.CostCenterID
                    inner join GEN_tblDocumentType dt on dt.DocumentTypeID = s.DocumentTypeID
					inner join CFG_tblBranch b on b.BranchID = s.BranchID
                    ) AS tblAcc

                    inner JOIN GL_ChartOfAccount g ON tblAcc.COAID = g.AccountID
					 inner join GEN_tblDocumentType dt on dt.documenttypeid = tblAcc.documenttypeid
  					  inner join GL_VoucherType vt on vt.VoucherTypeID = dt.VoucherTypeID  
					  
                    WHERE tblAcc.TranID in({tran})
                    ORDER BY TransactionID, SEQ; ";
                list = db.Query<AccountPostingDTO>(query).ToList();
            }

            return list;
        }

        #endregion

        #region ------------Upload Sales Invoice---------------
        public ApiResponse ValidateData(DataTable dataTable)
        {
            ApiResponse response = new ApiResponse();

            response.StatusCode = 200;
            response.MessageStatus = "Success";
            response.Message = "Success";
            response.Data = "";            

            // 1. Get required columns from DTO
            var requiredColumns = typeof(SalesOrderDTO)
             .GetProperties(BindingFlags.Public | BindingFlags.Instance)
             .Where(p => p.GetCustomAttribute<RequiredAttribute>() != null)
             .Select(p => p.Name)
             .ToList();

            var fileColumns = dataTable.Columns.Cast<DataColumn>().Select(c => c.ColumnName).ToList();

            var missingCols = requiredColumns.Except(fileColumns, StringComparer.OrdinalIgnoreCase).ToList();

            if (missingCols.Any())
            {
                response.StatusCode = 400;
                response.MessageStatus = "Error";
                response.Message = $"Missing required columns: {string.Join(", ", missingCols)}";
                response.Data = missingCols;
                return response;
            }
            // 2. Check for empty values in required columns
            var rowsWithMissingValues = new List<string>();

            for (int i = 0; i < dataTable.Rows.Count; i++)
            {
                foreach (var col in requiredColumns)
                {
                    var actualCol = fileColumns.FirstOrDefault(f => string.Equals(f, col, StringComparison.OrdinalIgnoreCase));
                    if (actualCol != null)
                    {
                        var value = dataTable.Rows[i][actualCol]?.ToString();
                        if (actualCol == "Quantity" || actualCol == "Rate" || actualCol == "Amount")
                        {
                            if (string.IsNullOrWhiteSpace(value) || (value == "0"))
                            {
                                rowsWithMissingValues.Add($"Row {i + 1}, Column '{actualCol}' can't be ZERO");
                            }
                        }
                        if (string.IsNullOrWhiteSpace(value))
                        {
                            rowsWithMissingValues.Add($"Row {i + 1}, Column '{actualCol}' is empty");
                        }
                    }
                }
            }

            if (rowsWithMissingValues.Any())
            {
                response.StatusCode = 400;
                response.MessageStatus = "Error";
                response.Message = "Required fields can not contain empty or zero values.";
                response.Data = rowsWithMissingValues;
                return response;
            }

            var NameIDCheck = new List<string>();
            int lineNumber = 0;
            long TaxID = 0;
            //Check ID Columns exists
            foreach (DataRow row in dataTable.Rows)
            {
                lineNumber++;
                var DocumentType = row["DocumentType"]?.ToString()?.Trim();
                var BranchName = row["BranchName"]?.ToString()?.Trim();
                var PartyName = row["PartyName"]?.ToString()?.Trim();
                var PaymentTerm = row["PaymentTerm"]?.ToString()?.Trim();
                var PaymentMode = row["PaymentMode"]?.ToString()?.Trim();
                var CurrencyName = row["CurrencyName"]?.ToString()?.Trim();
                var ItemName = row["ItemName"]?.ToString()?.Trim();
                var CostCenter = row["CostCenter"]?.ToString()?.Trim();
                var ProjectName = row["ProjectName"]?.ToString()?.Trim();
                var TaxName = row["TaxName"]?.ToString()?.Trim();
                try
                {
                    long DocumentTypeID = GetIdSafe(dataTable, row, "DocumentType", lineNumber, NameIDCheck);

                    long BranchId = GetIdSafe(dataTable, row, "BranchName", lineNumber, NameIDCheck);

                    long PartyId = GetIdSafe(dataTable, row, "PartyName", lineNumber, NameIDCheck);

                    long PaymentTermId = GetIdSafe(dataTable, row, "PaymentTerm", lineNumber, NameIDCheck);

                    long PaymentModeId = GetIdSafe(dataTable, row, "PaymentMode", lineNumber, NameIDCheck);

                    long CurrencyId = GetIdSafe(dataTable, row, "CurrencyName", lineNumber, NameIDCheck);

                    long ItemId = GetIdSafe(dataTable, row, "ItemName", lineNumber, NameIDCheck);

                    long CostCenterId = GetIdSafe(dataTable, row, "CostCenter", lineNumber, NameIDCheck);

                    long ProjectId = GetIdSafe(dataTable, row, "ProjectName", lineNumber, NameIDCheck);

                    TaxID = GetIdSafe(dataTable, row, "TaxName", lineNumber, NameIDCheck);

                    // Use accountId as needed
                }
                catch (Exception ex)
                {
                    NameIDCheck.Add(ex.Message);
                    Console.WriteLine($"Error at line {lineNumber}: {ex.Message}");
                }
            }

            if (NameIDCheck.Any())
            {
                response.StatusCode = 400;
                response.MessageStatus = "Error";
                response.Message = $"Data not exist for: {string.Join(", ", NameIDCheck.Distinct())}";
                response.Data = NameIDCheck.Distinct().ToList();
                return response;
            }
            return response;
        }
        public async Task<ApiResponse> UploadSaleInvoice(DataTable dataTable, int companyId, int userid)
        {
            bool result = false;
            ApiResponse response = new ApiResponse();

            try
            {
                var validationResults = new List<string>();
                bool isValid = false;

                response  = ValidateData(dataTable);
                if (response != null)
                {
                    if(response.StatusCode != StatusCodes.Status200OK)
                    {
                        return response;
                    }                   
                }
               
                //Insert in table
                var uniqueRows = dataTable.AsEnumerable()
                .GroupBy(row => Convert.ToInt32(row["Sno"]))
                .Select(group => group.First());

                DataTable uniqueSnoTable = uniqueRows.Any() ? uniqueRows.CopyToDataTable() : dataTable.Clone();

                long DocumentType1 = _documentTypeRepository.GetDocumentTypeNameFromId("Sales Invoice");

                long tranid = 0;
                string transactionId = "";
                SAL_tblSaleInvoiceHead head = new SAL_tblSaleInvoiceHead();
                int id = 1;
                string TransactionDate = "";
                
                foreach (DataRow row in uniqueSnoTable.Rows)
                {
                    tranid = GetMaxID(TableNames.SalesInvoice.TableName, TableNames.SalesInvoice.PrimaryKey) + id;

                    id++;

                    long DocumentTypeID = _documentTypeRepository.GetDocumentTypeNameFromId(row["DocumentType"]?.ToString()?.Trim());
                    long BranchID = _branchRepo.GetBranchByName(row["BranchName"]?.ToString()?.Trim());
                    long PartyID = _partyRepo.GetPartyIdFromName(row["PartyName"]?.ToString()?.Trim());
                    long PaymentTermID = _paymentTerm.GetPaymentTermByName(row["PaymentTerm"]?.ToString()?.Trim());
                    long PaymentModeID = _paymentMode.GetPaymentModeByName(row["PaymentMode"]?.ToString()?.Trim());
                    long CurrencyID = _currRepo.GetCurrencyByName(row["CurrencyName"]?.ToString()?.Trim());
                    long TaxID = _taxRepo.getTaxByName(row["TaxName"]?.ToString()?.Trim(), "SI");

                    string ExchangeRate = row["ExchangeRate"]?.ToString()?.Trim();

                    TransactionDate = row["TransactionDate"]?.ToString()?.Trim();
                    string dueDate = string.IsNullOrWhiteSpace(row["DueDate"]?.ToString()) ? DateTime.Now.ToString("yyyy-MM-dd") : row["DueDate"].ToString().Trim();

                    string DueDate = dueDate;
                    
                    string RefDate = row["RefDate"]?.ToString()?.Trim();
                    string Remarks = row["remarks"]?.ToString()?.Trim();

                    string TotalAmount = row["TotalAmount"]?.ToString()?.Trim();
                    string GrossAmount = row["TotalGrossAmount"]?.ToString()?.Trim();
                    string DeliveryDate = row["DeliveryDate"]?.ToString()?.Trim();

                    head.TranID = tranid;
                    head.PartyID = PartyID;
                    head.PaymentTermID = PaymentTermID;
                    head.DocumentTypeID = DocumentTypeID.ToString();
                    head.DueDate = Convert.ToDateTime(ParseBrowserDateString(DueDate));
                    head.PaymentModeID = PaymentModeID;
                    head.CurrencyID = CurrencyID;

                    if (!System.String.IsNullOrEmpty(ExchangeRate) || ExchangeRate == "0")
                    { head.ExchangeRate = _currRepo.GetCurrency(CurrencyID).Result.ExchangeRate; }
                    else
                    {
                        head.ExchangeRate = Convert.ToDouble(ExchangeRate);
                    }
                    head.TransactionDate = Convert.ToDateTime(ParseBrowserDateString(TransactionDate));

                    head.RefNo = row["RefNo"]?.ToString()?.Trim(); 
                    //head.RefDate = Convert.ToDateTime(ParseBrowserDateString(RefDate));
                    head.Remarks = Remarks;
                    head.BranchID = BranchID;

                    DataRow[] filteredRows = dataTable.Select("Sno = " + row["Sno"]);

                    //Detail rows
                    foreach (DataRow detailrow in filteredRows)
                    {
                        SAL_tblSaleInvoiceDetail detail = new SAL_tblSaleInvoiceDetail();

                        double discount = 0;
                        double.TryParse(detailrow["Discount"]?.ToString()?.Trim(), out discount);
                        double discount2 = 0;

                        if (detailrow.Table.Columns.Contains("Discount2") &&
                            detailrow["Discount2"] != DBNull.Value &&
                            !string.IsNullOrWhiteSpace(detailrow["Discount2"].ToString()))
                        {
                            discount2 = Convert.ToDouble(detailrow["Discount2"]);
                        }

                        double discount3 = 0;

                        if (detailrow.Table.Columns.Contains("Discount3") &&
                            detailrow["Discount3"] != DBNull.Value &&
                            !string.IsNullOrWhiteSpace(detailrow["Discount3"].ToString()))
                        {
                            discount3 = Convert.ToDouble(detailrow["Discount3"]);
                        }

                        double discount4 = 0;

                        if (detailrow.Table.Columns.Contains("Discount4") &&
                            detailrow["Discount4"] != DBNull.Value &&
                            !string.IsNullOrWhiteSpace(detailrow["Discount4"].ToString()))
                        {
                            discount4 = Convert.ToDouble(detailrow["Discount4"]);
                        }

                        double discount5 = 0;

                        if (detailrow.Table.Columns.Contains("Discount5") &&
                            detailrow["Discount5"] != DBNull.Value &&
                            !string.IsNullOrWhiteSpace(detailrow["Discount5"].ToString()))
                        {
                            discount5 = Convert.ToDouble(detailrow["Discount5"]);
                        }
                        double DiscountRate = Convert.ToDouble(detailrow["Discount Rate"]?.ToString()?.Trim());

                        double Charges = 0;// Convert.ToDouble(row["Charges"]?.ToString()?.Trim());

                        double Charges2 = 0;

                        if (detailrow.Table.Columns.Contains("Charges2") &&
                            detailrow["Charges2"] != DBNull.Value &&
                            !string.IsNullOrWhiteSpace(detailrow["Charges2"].ToString()))
                        {
                            Charges2 = Convert.ToDouble(detailrow["Charges2"]);
                        }
                        double Charges3 = 0;

                        if (detailrow.Table.Columns.Contains("Charges3") &&
                            detailrow["Charges3"] != DBNull.Value &&
                            !string.IsNullOrWhiteSpace(detailrow["Charges3"].ToString()))
                        {
                            Charges3 = Convert.ToDouble(detailrow["Charges3"]);
                        }
                        double Charges4 = 0;

                        if (detailrow.Table.Columns.Contains("Charges4") &&
                            detailrow["Charges4"] != DBNull.Value &&
                            !string.IsNullOrWhiteSpace(detailrow["Charges4"].ToString()))
                        {
                            Charges4 = Convert.ToDouble(detailrow["Charges4"]);
                        }
                        double Charges5 = 0;

                        if (detailrow.Table.Columns.Contains("Charges5") &&
                            detailrow["Charges5"] != DBNull.Value &&
                            !string.IsNullOrWhiteSpace(detailrow["Charges5"].ToString()))
                        {
                            Charges5 = Convert.ToDouble(detailrow["Charges5"]);
                        }

                        long ItemID = _itemRepo.GetItemIDFromName(detailrow["ItemName"]?.ToString()?.Trim());
                        string Description = detailrow["Description"]?.ToString()?.Trim();

                        long CostCenterID = _costCenterRepo.GetCostCenterByName(detailrow["CostCenter"]?.ToString()?.Trim());
                        long ProjectID = _projectRepository.GetProjectByName(detailrow["ProjectName"]?.ToString()?.Trim());

                        double Quantity = Convert.ToDouble(detailrow["Quantity"]?.ToString()?.Trim());
                        double Rate = Convert.ToDouble(detailrow["Rate"]?.ToString()?.Trim());
                        double Amount = Quantity * Rate;

                        head.TotalBaseAmount = Amount;
                        head.TotalAmount = Amount;

                        head.TotalGrossAmount = Amount;
                        head.RemainingAmount = 0;

                        head.VoucherTranID = 0;
                        head.PostedTag = false;

                        head.CompanyID = companyId;
                        head.CreatedDate = DateTime.Now;
                        head.CreatedUserID = userid;
                        head.ModifiedDate = DateTime.Now;
                        head.ModifiedUserID = userid;

                        detail.GrossAmount = Amount;
                        detail.TranID = tranid;
                        detail.TransactionID = head.TransactionID;
                        detail.TransactionDate = Convert.ToDateTime(ParseBrowserDateString(TransactionDate));
                        detail.DeliveryDate = Convert.ToDateTime(ParseBrowserDateString(TransactionDate));
                        detail.CostCenterID = CostCenterID;
                        detail.ProjectID = ProjectID;
                        detail.ItemID = ItemID;
                        detail.Description = Description;
                        detail.Quantity = Quantity;
                        detail.Rate = Rate;
                        detail.Amount = Quantity * Rate;
                        detail.BaseAmount = 0;

                        detail.Discount1 = discount;
                        detail.DiscountRate1 = (detail.Discount1 / detail.Amount) * 100;

                        detail.Discount2 = discount2;
                        detail.DiscountRate2 = (detail.Discount2 / detail.Amount) * 100;

                        detail.Discount3 = discount3;
                        detail.DiscountRate3 = (detail.Discount3 / detail.Amount) * 100;

                        detail.Discount4 = discount4;
                        detail.DiscountRate4 = (detail.Discount4 / detail.Amount) * 100;

                        detail.Discount5 = discount5;
                        detail.DiscountRate5 = (detail.Discount5 / detail.Amount) * 100;

                        detail.DiscountedAmount = discount + discount2 + discount3 + discount4 + discount5;

                        detail.TaxID = TaxID;

                        List<GEN_tblTaxDetail> taxdetail;
                        using (var db = new SqlConnection(GetConnectionString()))
                        {
                            string query = @"SELECT * FROM GEN_tblTaxDetail WHERE TaxID = @TaxID ";

                            var parameters = new
                            {
                                TaxID = Convert.ToInt32(TaxID)
                            };

                            taxdetail = db.Query<GEN_tblTaxDetail>(query, parameters).ToList();
                        }
                        int i = 0;
                        foreach (var item in taxdetail)
                        {
                            switch (i)
                            {
                                case 0: detail.TaxRate1 = item.TaxRate; break;
                                case 1: detail.TaxRate2 = item.TaxRate; break;
                                case 2: detail.TaxRate3 = item.TaxRate; break;
                                case 3: detail.TaxRate4 = item.TaxRate; break;
                                case 4: detail.TaxRate5 = item.TaxRate; break;
                            }
                            i++;
                        }

                        detail.InclTaxAmount = 0;

                        if (Charges > 0)
                        {
                            detail.Charges1 = detail.Charges1;
                            detail.ChargesRate1 = (detail.Charges1 / detail.Amount) * 100;
                        }
                        else
                        {
                            detail.Charges1 = (detail.Amount * detail.ChargesRate1) / 100;
                            detail.ChargesRate1 = detail.ChargesRate1;
                        }
                        if (Charges2 > 0)
                        {
                            detail.Charges2 = detail.Charges2;
                            detail.ChargesRate2 = (detail.Charges2 / detail.Amount) * 100;
                        }
                        else
                        {
                            detail.Charges2 = (detail.Amount * detail.ChargesRate2) / 100;
                            detail.ChargesRate2 = detail.ChargesRate2;
                        }
                        if (Charges3 > 0)
                        {
                            detail.Charges3 = detail.Charges3;
                            detail.ChargesRate3 = (detail.Charges3 / detail.Amount) * 100;
                        }
                        else
                        {
                            detail.Charges3 = (detail.Amount * detail.ChargesRate3) / 100;
                            detail.ChargesRate3 = detail.ChargesRate3;
                        }
                        if (Charges4 > 0)
                        {
                            detail.Charges4 = detail.Charges4;
                            detail.ChargesRate4 = (detail.Charges4 / detail.Amount) * 100;
                        }
                        else
                        {
                            detail.Charges4 = (detail.Amount * detail.ChargesRate4) / 100;
                            detail.ChargesRate4 = detail.ChargesRate4;
                        }

                        if (Charges5 > 0)
                        {
                            detail.Charges5 = detail.Charges5;
                            detail.ChargesRate5 = (detail.Charges5 / detail.Amount) * 100;
                        }
                        else
                        {
                            detail.Charges5 = (detail.Amount * detail.ChargesRate5) / 100;
                            detail.ChargesRate5 = detail.ChargesRate5;
                        }


                        string tax = objgeneral.CalculateTax(detail.TaxID, detail.Quantity, detail.Rate, 0, detail.Tax1, detail.Tax2, detail.Tax3, detail.Tax4, detail.Tax5, detail.Discount1, detail.Discount2, detail.Discount3, detail.Discount4, detail.Discount5, companyId);
                        var valueList = tax.Split(',')
                          .Select(v => Convert.ToDecimal(v.Trim()))
                        .ToList();
                        try
                        {
                            detail.Tax1 = Convert.ToDouble(valueList[0]);
                            detail.Tax2 = Convert.ToDouble(valueList[1]);
                            detail.Tax3 = Convert.ToDouble(valueList[2]);
                            detail.Tax4 = Convert.ToDouble(valueList[3]);
                            detail.Tax5 = Convert.ToDouble(valueList[4]);
                            
                            detail.TaxRate1 = Convert.ToDouble(valueList[5]);
                            detail.TaxRate2 = Convert.ToDouble(valueList[6]);
                            detail.TaxRate3 = Convert.ToDouble(valueList[7]);
                            detail.TaxRate4 = Convert.ToDouble(valueList[8]);
                            detail.TaxRate5 = Convert.ToDouble(valueList[9]);
                        }
                        catch (Exception ex)
                        {

                        }
                        head.TotalDiscount1 += discount;
                        head.TotalDiscount2 += discount2;
                        head.TotalDiscount3 += discount3;
                        head.TotalDiscount4 += discount4;
                        head.TotalDiscount5 += discount5;

                        head.TotalTax1 += detail.Tax1;
                        head.TotalTax2 += detail.Tax2;
                        head.TotalTax3 += detail.Tax3;
                        head.TotalTax4 += detail.Tax4;
                        head.TotalTax5 += detail.Tax5;

                        head.TotalCharges1 += Charges;
                        head.TotalCharges2 += Charges2;
                        head.TotalCharges3 += Charges3;
                        head.TotalCharges4 += Charges4;
                        head.TotalCharges5 += Charges5;

                        head.SAL_tblSaleInvoiceDetails.Add(detail);
                    }
                }
                using (var connection = new SqlConnection(_connectionString))
                {
                    connection.Open();

                    transactionId = GenerateTransactionID(Convert.ToInt64(FeatureTable.SalesInvoice), companyId, DateTime.Now, 0, DocumentType1);
                    head.TransactionID = transactionId;
                    var parameters = PrepareParams(head);
                    parameters.Add("@CreatedUserID", head.CreatedUserID);
                    connection.Execute("sp_SAL_InsertSaleInvoice", parameters, commandType: CommandType.StoredProcedure);

                    long newTranID = head.TranID;
                    var filteredRows = head.SAL_tblSaleInvoiceDetails.AsEnumerable().Where(row => row.TranID == head.TranID).ToArray();
                    // 2. Insert Detail Records
                    foreach (var det in filteredRows)
                    {
                        det.TranID = head.TranID;
                        det.CompanyID = companyId;
                        det.BranchID = head.BranchID;
                        det.TransactionID = head.TransactionID;
                        var detailParams = PrepareDetailParams(det, newTranID);

                        connection.Execute("sp_SAL_InsertSaleInvoiceDetail", detailParams, commandType: CommandType.StoredProcedure);
                    }
                }
                if (validationResults.Count > 0)
                {
                    response.MessageStatus = "Error";
                    response.StatusCode = 400;
                    response.Data = null;
                    response.Message = string.Join(", ", validationResults);
                    objgeneral.InsertSystemLogs(null, null, validationResults, Convert.ToInt64(FeatureTable.SalesInvoice), Convert.ToInt64(Activity.Import),
                        userid, 0, "", "User import Sales invoice", "EX", companyId);

                    return response;
                }
                else
                {
                    response.MessageStatus = "Success";
                    response.StatusCode = 200;
                    response.Data = "Sales Invoices successfully imported.";
                    response.Message = "Sales Invoices successfully imported.";
                    return response;
                }

            }
            catch (Exception ex)
            {
                response.MessageStatus = "Error";
                response.StatusCode = 500;
                response.Data = null;
                response.Message = ex.Message;
                return response;
            }
        }
        private long GetIdSafe(DataTable table, DataRow row, string columnName, int lineNumber, List<string> errorList)
        {
            try
            {
                string name = row[columnName]?.ToString()?.Trim();
                int columnNumber = table.Columns.IndexOf(columnName) + 1; // +1 for 1-based index

                if (string.IsNullOrEmpty(name) || name == "0")
                    return 0;
                if (columnName.Contains("DocumentType"))
                {
                    var account = _documentTypeRepository.GetDocumentTypeNameFromId(name);

                    if (account == null)
                        throw new Exception("Document Type not found");

                    return account;
                }
                else if (columnName.Contains("BranchName"))
                {
                    var account = _branchRepo.GetBranchByName(name);

                    if (account == null)
                        throw new Exception("Branch not found");

                    return account;
                }
                else if (columnName.Contains("PartyName"))
                {
                    var account = _partyRepo.GetPartyIdFromName(name);

                    if (account == null)
                        throw new Exception("Party Name not found");

                    return account;
                }
                else if (columnName.Contains("PaymentTerm"))
                {
                    long account = _paymentTerm.GetPaymentTermByName(name);

                    if (account == 0)
                        throw new Exception("Payment Term not found");

                    return account;
                }
                else if (columnName.Contains("PaymentMode"))
                {
                    long account = _paymentMode.GetPaymentModeByName(name);

                    if (account == 0)
                        throw new Exception("Payment Mode not found");

                    return account;
                }
                else if (columnName.Contains("CurrencyName"))
                {
                    var account = _currRepo.GetCurrencyByName(name);

                    if (account == null)
                        throw new Exception("CurrencyName not found");

                    return account;
                }
                else if (columnName.Contains("ItemName"))
                {
                    var account = _itemRepo.GetItemIDFromName(name);

                    if (account == null)
                        throw new Exception("Item Name not found");

                    return account;
                }
                else if (columnName.Contains("CostCenter"))
                {
                    var account = _costCenterRepo.GetCostCenterByName(name);

                    if (account == null)
                        throw new Exception("Cost Center not found");

                    return account;
                }
                else if (columnName.Contains("ProjectName"))
                {
                    var account = _projectRepository.GetProjectByName(name);

                    if (account == null)
                        throw new Exception("Project Name not found");

                    return account;
                }
                else
                {
                    long taxId = _taxRepo.getTaxByName(name,"SI");
                    if (taxId == 0)
                        throw new Exception("Tax not found");

                    return taxId;
                }
            }
            catch (Exception ex)
            {
                string rawValue = row[columnName]?.ToString() ?? "NULL";
                int columnNumber = table.Columns.IndexOf(columnName) + 1;

                string errorMsg = $"[Row {lineNumber}, Col {columnNumber}] Column: '{columnName}', Value: '{rawValue}' → {ex.Message}";

                errorList.Add(errorMsg);
                Console.WriteLine(errorMsg);

                return 0;
            }
        }

        #endregion

        #region ------------------------Sales Invoice-------------------

        public SalesInvoiceResult GetSaleInvoices(int companyId, SaleInvoiceFilter filter)
        {
            using var connection = new SqlConnection(GetConnectionString());

            var parameters = new DynamicParameters();
            parameters.Add("@CompanyID", companyId);
            parameters.Add("@TransactionID", filter.TransactionID);
            parameters.Add("@FromDate", filter.FromDate);
            parameters.Add("@ToDate", filter.ToDate);
            parameters.Add("@PartyID", filter.PartyID == 0 ? null : filter.PartyID);
            parameters.Add("@TotalAmount", filter.TotalAmount == 0 ? null : filter.TotalAmount);
            parameters.Add("@PostedTag", filter.PostedTag);
            parameters.Add("@PageNumber", filter.PageNumber);
            parameters.Add("@PageSize", filter.PageSize);
            parameters.Add("@TotalCount", dbType: DbType.Int32, direction: ParameterDirection.Output);

            using var multi = connection.QueryMultiple("sp_SAL_GetSaleInvoices", parameters, commandType: CommandType.StoredProcedure);
            var heads = multi.Read<SAL_tblSaleInvoiceHead>().ToList();
            var details = multi.Read<SAL_tblSaleInvoiceDetail>().ToList();

            foreach (var head in heads)
            {
                head.SAL_tblSaleInvoiceDetails = details.Where(d => d.TranID == head.TranID).ToList();
            }

            int totalCount = parameters.Get<int>("@TotalCount");

            return new SalesInvoiceResult
            {
                SaleInvoices = heads,
                TotalCount = totalCount
            };
        }
        public class SalesInvoiceResult
        {
            public List<SAL_tblSaleInvoiceHead> SaleInvoices { get; set; }
            public int TotalCount { get; set; }
        }

        public SAL_tblSaleInvoiceHead GetSaleInvoiceHeadById(long tranId)
        {
            using var connection = new SqlConnection(GetConnectionString());
            var parameters = new DynamicParameters();
            parameters.Add("@TranID", tranId);

            using var multi = connection.QueryMultiple("sp_SAL_GetSaleInvoiceById", parameters, commandType: CommandType.StoredProcedure);

            var head = multi.ReadFirstOrDefault<SAL_tblSaleInvoiceHead>();
            if (head != null)
            {
                head.SAL_tblSaleInvoiceDetails = multi.Read<SAL_tblSaleInvoiceDetail>().ToList();
            }

            return head;
        }


        public async Task<bool> InsertSaleInvoice(SAL_tblSaleInvoiceHead head, int companyId)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();

                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        GEN_tblCurrency currency = await _currRepo.GetCurrency(head.CurrencyID);
                        head.ExchangeRate = currency.ExchangeRate;
                        var parameters = PrepareParams(head);
                        parameters.Add("@CreatedUserID", head.CreatedUserID);
                        connection.Execute("sp_SAL_InsertSaleInvoice", parameters, transaction, commandType: CommandType.StoredProcedure);

                        long newTranID = head.TranID;

                        // 2. Insert Detail Records
                        foreach (var detail in head.SAL_tblSaleInvoiceDetails)
                        {
                            List<CFG_tblCompanyConfig> config = await _compRepo.getCompanyConfigByType(null, "Tax", head.CompanyID);
                            string tax = objgeneral.CalculateTax(detail.TaxID, detail.Quantity, detail.Rate, 0, detail.Tax1, detail.Tax2, detail.Tax3, detail.Tax4, detail.Tax5, detail.Discount1, detail.Discount2, detail.Discount3, detail.Discount4, detail.Discount5, companyId);
                            var valueList = tax.Split(',')
                              .Select(v => Convert.ToDecimal(v.Trim()))
                            .ToList();
                            try
                            {
                                detail.Tax1 = Convert.ToDouble(valueList[0]);
                                detail.Tax2 = Convert.ToDouble(valueList[1]);
                                detail.Tax3 = Convert.ToDouble(valueList[2]);
                                detail.Tax4 = Convert.ToDouble(valueList[3]);
                                detail.Tax5 = Convert.ToDouble(valueList[4]);
                            }
                            catch (Exception ex)
                            {

                            }
                            detail.CompanyID = companyId;
                            detail.BranchID = head.BranchID;
                            detail.TransactionID = head.TransactionID;
                            var detailParams = PrepareDetailParams(detail, newTranID);

                            connection.Execute("sp_SAL_InsertSaleInvoiceDetail", detailParams, transaction, commandType: CommandType.StoredProcedure);
                        }

                        transaction.Commit();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        // log error here
                        return false;
                    }
                }
            }
        }


        public async Task<bool> UpdateSaleInvoice(SAL_tblSaleInvoiceHead head, string ipAddress, int CompanyId)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        // 1. Insert Master Record (Head)
                        var parameters = PrepareParams(head);
                        parameters.Add("@ModifiedUserID", head.ModifiedUserID);
                        //headParams.Add("@TranID", dbType: DbType.Int64, direction: ParameterDirection.Output);

                        connection.Execute("sp_SAL_UpdateSaleInvoice", parameters, transaction, commandType: CommandType.StoredProcedure);

                        long newTranID = head.TranID;

                        // 2. Insert Detail Records
                        foreach (var detail in head.SAL_tblSaleInvoiceDetails)
                        {
                            string tax = objgeneral.CalculateTax(detail.TaxID, detail.Quantity, detail.Rate, 0, detail.Tax1, detail.Tax2, detail.Tax3, detail.Tax4, detail.Tax5, detail.Discount1, detail.Discount2, detail.Discount3, detail.Discount4, detail.Discount5, CompanyId);
                            var valueList = tax.Split(',')
                              .Select(v => Convert.ToDecimal(v.Trim()))
                            .ToList();
                            try
                            {
                                detail.Tax1 = Convert.ToDouble(valueList[0]);
                                detail.Tax2 = Convert.ToDouble(valueList[1]);
                                detail.Tax3 = Convert.ToDouble(valueList[2]);
                                detail.Tax4 = Convert.ToDouble(valueList[3]);
                                detail.Tax5 = Convert.ToDouble(valueList[4]);
                            }
                            catch (Exception ex)
                            {

                            }
                            detail.CompanyID = head.CompanyID;
                            detail.BranchID = head.BranchID;
                            detail.TransactionID = head.TransactionID;

                            var detailParams = PrepareDetailParams(detail, newTranID);

                            if (detail.TranDtlID > 0)
                            {
                                detailParams.Add("@TranDtlID", detail.TranDtlID);

                                connection.Execute("sp_SAL_UpdateSaleInvoiceDetail", detailParams, transaction, commandType: CommandType.StoredProcedure);
                            }
                            else
                            {
                                detailParams.Add("@TranID", detail.TranID);
                                connection.Execute("sp_SAL_InsertSaleInvoiceDetail", detailParams, transaction, commandType: CommandType.StoredProcedure);

                            }
                        }

                        transaction.Commit();
                        List<object> objectList = head.SAL_tblSaleInvoiceDetails.Cast<object>().ToList();

                        objgeneral.InsertSystemLogs(
                          head, objectList, "",
                          Convert.ToInt64(FeatureTable.SalesInvoice), Convert.ToInt64(Activity.Edit),
                          head.ModifiedUserID, head.TranID, ipAddress, "User updated the sale invoice", "UL", head.CompanyID);

                        return true;
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        // log error here
                        return false;
                    }
                }
            }

        }

        public int DeleteSaleInvoice(long tranId, string ipAddress)
        {
            using var connection = new SqlConnection(GetConnectionString());

            var p = new DynamicParameters();
            p.Add("@TranID", tranId);
            p.Add("@RetVal", dbType: DbType.Int32,
                             direction: ParameterDirection.ReturnValue);

            connection.Execute("dbo.sp_SAL_DeleteSalesInvoice", p, commandType: CommandType.StoredProcedure);

            int result = p.Get<int>("@RetVal");

            try
            {
                // Assuming you want to log deletion with minimal info
                objgeneral.InsertSystemLogs(
                    null, null, "",
                    Convert.ToInt64(FeatureTable.SalesInvoice), Convert.ToInt64(Activity.Delete),
                    0, tranId, ipAddress, "User deleted the sale invoice", LogActionType.UserLog, 0);
            }
            catch { }

            return result;
        }

        public async Task<int> DeleteMultiSaleInvoice(List<long> ids)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                db.Open();
                using (var transaction = db.BeginTransaction())
                {
                    try
                    {
                        int totalRowsAffected = 0;

                        foreach (var id in ids)
                        {
                            string res = objgeneral.CheckDeleteValidation("TranId", id, TableNameEnum.SAL_tblSaleInvoiceHead.ToString());
                            if (res == "")
                            {
                                var parameters = new DynamicParameters();
                                parameters.Add("@TranID", id); // SP should accept a single BankID
                                parameters.Add("@RetVal", dbType: DbType.Int32,
                             direction: ParameterDirection.ReturnValue);

                                int rowsAffected = await db.ExecuteAsync(
                                    "sp_SAL_DeleteSalesInvoice",
                                    parameters,
                                    transaction: transaction,
                                    commandType: CommandType.StoredProcedure);

                                totalRowsAffected += rowsAffected;
                            }
                            else
                            {
                                throw new Exception("Delete conflict");
                            }
                        }

                        transaction.Commit();
                        return totalRowsAffected;
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }
        #endregion

        #region ------------------Helper Methods-----------
        private DynamicParameters PrepareDetailParams(SAL_tblSaleInvoiceDetail entity, long newTranID)
        {
            var detailParams = new DynamicParameters();
            detailParams.Add("@TranID", newTranID);
            detailParams.Add("@TransactionID", entity.TransactionID);
            detailParams.Add("@TransactionDate", entity.TransactionDate);
            detailParams.Add("@DeliveryDate", entity.DeliveryDate);
            detailParams.Add("@CostCenterID", entity.CostCenterID);
            detailParams.Add("@ProjectID", entity.ProjectID);
            detailParams.Add("@ItemID", entity.ItemID);
            detailParams.Add("@Description", entity.Description);
            detailParams.Add("@Quantity", entity.Quantity);
            detailParams.Add("@Rate", entity.Rate);
            detailParams.Add("@Amount", entity.Quantity * entity.Rate); //entity.Amount);
            detailParams.Add("@BaseAmount", entity.BaseAmount);
            detailParams.Add("@DiscountRate1", entity.DiscountRate1);
            detailParams.Add("@Discount1", entity.Discount1);
            detailParams.Add("@DiscountRate2", entity.DiscountRate2);
            detailParams.Add("@Discount2", entity.Discount2);
            detailParams.Add("@DiscountRate3", entity.DiscountRate3);
            detailParams.Add("@Discount3", entity.Discount3);
            detailParams.Add("@DiscountRate4", entity.DiscountRate4);
            detailParams.Add("@Discount4", entity.Discount4);
            detailParams.Add("@DiscountRate5", entity.DiscountRate5);
            detailParams.Add("@Discount5", entity.Discount5);
            detailParams.Add("@DiscountedAmount", entity.DiscountedAmount);
            detailParams.Add("@TaxID", entity.TaxID);
            detailParams.Add("@TaxRate1", entity.TaxRate1);
            detailParams.Add("@Tax1", entity.Tax1);
            detailParams.Add("@TaxRate2", entity.TaxRate2);
            detailParams.Add("@Tax2", entity.Tax2);
            detailParams.Add("@TaxRate3", entity.TaxRate3);
            detailParams.Add("@Tax3", entity.Tax3);
            detailParams.Add("@TaxRate4", entity.TaxRate4);
            detailParams.Add("@Tax4", entity.Tax4);
            detailParams.Add("@TaxRate5", entity.TaxRate5);
            detailParams.Add("@Tax5", entity.Tax5);
            detailParams.Add("@InclTaxAmount", entity.InclTaxAmount);
            detailParams.Add("@ChargesRate1", entity.ChargesRate1);
            detailParams.Add("@Charges1", entity.Charges1);
            detailParams.Add("@ChargesRate2", entity.ChargesRate2);
            detailParams.Add("@Charges2", entity.Charges2);
            detailParams.Add("@ChargesRate3", entity.ChargesRate3);
            detailParams.Add("@Charges3", entity.Charges3);
            detailParams.Add("@ChargesRate4", entity.ChargesRate4);
            detailParams.Add("@Charges4", entity.Charges4);
            detailParams.Add("@ChargesRate5", entity.ChargesRate5);
            detailParams.Add("@Charges5", entity.Charges5);
            detailParams.Add("@GrossAmount", entity.GrossAmount);
            detailParams.Add("@BranchID", entity.BranchID);
            detailParams.Add("@CompanyID", entity.CompanyID);
            return detailParams;
        }

        private DynamicParameters PrepareParams(SAL_tblSaleInvoiceHead p)
        {
            var d = new DynamicParameters();
            d.Add("@TranID", p.TranID);
            d.Add("@DocumentTypeID", p.DocumentTypeID);
            d.Add("@TransactionID", p.TransactionID);
            d.Add("@TransactionDate", p.TransactionDate);
            d.Add("@PartyID", p.PartyID);
            d.Add("@PaymentTermID", p.PaymentTermID);
            d.Add("@DueDate", p.DueDate);
            d.Add("@PaymentModeID", p.PaymentModeID);
            d.Add("@CurrencyID", p.CurrencyID);
            d.Add("@ExchangeRate", p.ExchangeRate);
            d.Add("@RefNo", p.RefNo);
            d.Add("@RefDate", p.RefDate);
            d.Add("@Remarks", p.Remarks);
            d.Add("@TotalBaseAmount", p.TotalBaseAmount);
            d.Add("@TotalAmount", p.TotalAmount);
            d.Add("@TotalDiscount1", p.TotalDiscount1);
            d.Add("@TotalDiscount2", p.TotalDiscount2);
            d.Add("@TotalDiscount3", p.TotalDiscount3);
            d.Add("@TotalDiscount4", p.TotalDiscount4);
            d.Add("@TotalDiscount5", p.TotalDiscount5);
            d.Add("@TotalTax1", p.TotalTax1);
            d.Add("@TotalTax2", p.TotalTax2);
            d.Add("@TotalTax3", p.TotalTax3);
            d.Add("@TotalTax4", p.TotalTax4);
            d.Add("@TotalTax5", p.TotalTax5);
            d.Add("@TotalCharges1", p.TotalCharges1);
            d.Add("@TotalCharges2", p.TotalCharges2);
            d.Add("@TotalCharges3", p.TotalCharges3);
            d.Add("@TotalCharges4", p.TotalCharges4);
            d.Add("@TotalCharges5", p.TotalCharges5);
            d.Add("@TotalGrossAmount", p.TotalGrossAmount);
            d.Add("@VoucherTranID", p.VoucherTranID);
            d.Add("@PostedTag", p.PostedTag);
            d.Add("@BranchID", p.BranchID);
            d.Add("@CompanyID", p.CompanyID);
            // Dates and UserIDs handled separately on create/update methods

            return d;
        }

        #endregion

        #region Use Dapper 
        public List<SaleInvoiceDetailReport> GetSaleInvoiceDetail(pParamModel pParamModel)
        {
            List<SaleInvoiceDetailReport> dt_SaleInvoiceDetailReport = new List<SaleInvoiceDetailReport>();
            try
            {
                string strQuery = "", pWhereClause = "";
                var parameters = new Dictionary<string, object>();

                if (_con.State == System.Data.ConnectionState.Closed)
                    _con.Open();

                if (!string.IsNullOrWhiteSpace(pParamModel.BetweenFromDate) && !string.IsNullOrWhiteSpace(pParamModel.BetweenToDate))
                    pWhereClause = " AND TransactionDate Between @FromDate AND @ToDate ";

                if (pParamModel.Party.Count() > 0)
                    pWhereClause = " AND PartyID IN @PartyID ";

                if (pParamModel.pDocumentTypeList.Count() > 0)
                    pWhereClause += " AND DocumentTypeID IN @DocumentTypeID ";

                if (pParamModel.pItemList.Count() > 0)
                    pWhereClause += " AND ItemID IN @ItemID ";

                strQuery = @$"SELECT TransactionID AS InvoiceNo, ISNULL(CONVERT(VARCHAR, TransactionDate, 103), '') As InvoiceDate, DocumentType AS InvoiceType,
                    PartyName, ItemName AS ProductName, Quantity, Rate, ISNULL(CONVERT(VARCHAR, TransactionDate, 103), '') As DueDate, '' AS [Status],
                    CurrencyName, Amount AS AmountBeforeTax, Tax1,Tax2,Tax3,Tax4,Tax5,GrossAmount, CostCenterName, ProjectName, BranchName, Remarks
                    FROM [vw_SC_CustomerBills] WHERE CompanyID = @CompanyID {pWhereClause} ";

                if (!string.IsNullOrWhiteSpace(pParamModel.BetweenFromDate) && !string.IsNullOrWhiteSpace(pParamModel.BetweenToDate))
                {
                    parameters.Add("@FromDate", pParamModel.BetweenFromDate);
                    parameters.Add("@ToDate", pParamModel.BetweenToDate);
                }

                if (pParamModel.Party.Count() > 0)
                    parameters.Add("@PartyID", pParamModel.Party);

                if (pParamModel.pDocumentTypeList.Count() > 0)
                    parameters.Add("@DocumentTypeID", pParamModel.pDocumentTypeList);

                if (pParamModel.pItemList.Count() > 0)
                    parameters.Add("@ItemID", pParamModel.pItemList);

                parameters.Add("@CompanyID", pParamModel.pCompanyID);

                dt_SaleInvoiceDetailReport = _con.Query<SaleInvoiceDetailReport>(strQuery, parameters).ToList();

                _con.Close();

            }
            catch (Exception)
            {
                _con.Close();
                dt_SaleInvoiceDetailReport = new List<SaleInvoiceDetailReport>();
            }

            return dt_SaleInvoiceDetailReport;
        }
        public List<SaleInvoiceSummaryReport> GetSaleInvoiceSummary(pParamModel pParamModel)
        {
            List<SaleInvoiceSummaryReport> dt_SaleInvoiceSummaryReport = new List<SaleInvoiceSummaryReport>();
            try
            {
                string strQuery = "", pWhereClause = "";
                var parameters = new Dictionary<string, object>();

                if (_con.State == System.Data.ConnectionState.Closed)
                    _con.Open();


                if (!string.IsNullOrWhiteSpace(pParamModel.BetweenFromDate) && !string.IsNullOrWhiteSpace(pParamModel.BetweenToDate))
                    pWhereClause = " AND TransactionDate Between @FromDate AND @ToDate ";

                if (pParamModel.Party.Count() > 0)
                    pWhereClause = " AND PartyID IN @PartyID ";

                if (pParamModel.pDocumentTypeList.Count() > 0)
                    pWhereClause += " AND DocumentTypeID IN @DocumentTypeID ";

                strQuery = @$"SELECT TransactionID AS InvoiceNo, ISNULL(CONVERT(VARCHAR, TransactionDate, 103), '') As InvoiceDate, DocumentType AS InvoiceType,  ISNULL(CONVERT(VARCHAR, DueDate, 103), '') AS DueDate,
                    PartyName, '' AS [Status],  CurrencyName, TotalAmount - (TotalDiscount1 + TotalDiscount2 + TotalDiscount3 + TotalDiscount4 + TotalDiscount5) AS AmountBeforeTax,
                    TotalTax1 AS Tax1, TotalTax2 AS Tax2,TotalTax3 AS Tax3,TotalTax4 AS Tax4,TotalTax5 AS Tax5, TotalGrossAmount AS TotalAmount, 
                    AmountReceived As AmountPaid, AmountDue, '' As PaymentStatus , RefNo AS ReferenceBillNo, BranchName, Remarks
                    FROM [vw_SC_CustomerBillsSummary] Where CompanyID = @CompanyID {pWhereClause} ";

                parameters = new Dictionary<string, object>();

                if (!string.IsNullOrWhiteSpace(pParamModel.BetweenFromDate) && !string.IsNullOrWhiteSpace(pParamModel.BetweenToDate))
                {
                    parameters.Add("@FromDate", pParamModel.BetweenFromDate);
                    parameters.Add("@ToDate", pParamModel.BetweenToDate);
                }

                if (pParamModel.Party.Count() > 0)
                    parameters.Add("@PartyID", pParamModel.Party);

                if (pParamModel.pDocumentTypeList.Count() > 0)
                    parameters.Add("@DocumentTypeID", pParamModel.pDocumentTypeList);

                parameters.Add("@CompanyID", pParamModel.pCompanyID);
                dt_SaleInvoiceSummaryReport = _con.Query<SaleInvoiceSummaryReport>(strQuery, parameters).ToList();

                _con.Close();

            }
            catch (Exception)
            {
                _con.Close();
                dt_SaleInvoiceSummaryReport = new List<SaleInvoiceSummaryReport>();
            }

            return dt_SaleInvoiceSummaryReport;
        }

        public List<SaleInvoiceDocumentReport> GetSaleInvoiceDocument(pParamModel pParamModel)
        {
            List<SaleInvoiceDocumentReport> dt_SaleInvoiceDocumentReport = new List<SaleInvoiceDocumentReport>();
            string strWhere = "", strQuery = "";
            try
            {

                if (_con.State == System.Data.ConnectionState.Closed)
                    _con.Open();

                if (!pParamModel.BetweenFromDate.Equals("1900-01-01") && DateTime.TryParse(pParamModel.BetweenFromDate, out DateTime dtFrDate))
                    pParamModel.BetweenFromDate = dtFrDate.ToString(ServerDateFormat);
                else
                    pParamModel.BetweenFromDate = "";

                if (!pParamModel.BetweenToDate.Equals("1900-01-01") && DateTime.TryParse(pParamModel.BetweenToDate, out DateTime dtToDate))
                    pParamModel.BetweenToDate = dtToDate.ToString(ServerDateFormat);
                else
                    pParamModel.BetweenToDate = "";

                if (!string.IsNullOrWhiteSpace(pParamModel.BetweenFromDate) && !string.IsNullOrWhiteSpace(pParamModel.BetweenToDate))
                    strWhere = " AND [vw_SC_CustomerBills].TransactionDate BETWEEN @FromDate AND @ToDate ";

                if (pParamModel.pTransactioNo.Count() > 0)
                    strWhere += " AND [vw_SC_CustomerBills].TransactionID IN @TransactionID ";

                strQuery = @$"SELECT TransactionID, TransactionDate, PartyName, Telephone,BillingAddress,Remarks, ItemCode, ItemName, SC_tblUOM.UOMCode, SC_tblUOM.UOMName,
                    Quantity, Rate, Amount, TotalAmount, 0 AS TotalDiscountedAmount,0 AS TotalExclTaxAmount,0 AS TotalTaxAmount,TotalGrossAmount,Address, Address AS Address1,
                    DiscountRate1, Discount1,DiscountRate2, Discount2,DiscountRate3, Discount3,DiscountRate4, Discount4,DiscountRate5, Discount5,TaxRate1, Tax1,
                    TaxRate2, Tax2, TaxRate3, Tax3, TaxRate4, Tax4, TaxRate5, Tax5, BranchName 
                    FROM [vw_SC_CustomerBills]
                    INNER JOIN SC_tblUOM ON [vw_SC_CustomerBills].UOMID =  SC_tblUOM.UOMID 
                    WHERE [vw_SC_CustomerBills].CompanyID = @CompanyID {strWhere}";

                var parameters = new Dictionary<string, object>();
                if (!string.IsNullOrWhiteSpace(pParamModel.BetweenFromDate) && !string.IsNullOrWhiteSpace(pParamModel.BetweenToDate))
                {
                    parameters.Add("@FromDate", pParamModel.BetweenFromDate);
                    parameters.Add("@ToDate", pParamModel.BetweenToDate);
                }

                if (pParamModel.pTransactioNo.Count() > 0)
                    parameters.Add("@TransactionID", pParamModel.pTransactioNo);

                parameters.Add("@CompanyID", pParamModel.pCompanyID);
                dt_SaleInvoiceDocumentReport = _con.Query<SaleInvoiceDocumentReport>(strQuery, parameters).ToList();

                _con.Close();
            }
            catch (Exception)
            {
                _con.Close();
                dt_SaleInvoiceDocumentReport = new List<SaleInvoiceDocumentReport>();
            }

            return dt_SaleInvoiceDocumentReport;
        }

        public List<SaleInvoiceDetailReport> GetDashboardTopInvoices(pParamModel pParamModel)
        {
            List<SaleInvoiceDetailReport> dt_SaleInvoiceDetailReport = new List<SaleInvoiceDetailReport>();
            try
            {
                string strQuery = "", pWhereClause = "";
                var parameters = new Dictionary<string, object>();

                if (_con.State == System.Data.ConnectionState.Closed)
                    _con.Open();

                if (!string.IsNullOrWhiteSpace(pParamModel.BetweenFromDate) && !string.IsNullOrWhiteSpace(pParamModel.BetweenToDate))
                    pWhereClause = " AND TransactionDate Between @FromDate AND @ToDate ";

                if (pParamModel.Branch.Count() > 0)
                    pWhereClause = " AND BranchID IN @BranchID ";

                strQuery = @$"SELECT TransactionID AS InvoiceNo, ISNULL(CONVERT(VARCHAR, TransactionDate, 103), '') As InvoiceDate, DocumentType AS InvoiceType,
                            PartyName, SUM(TotalGrossAmount) AS GrossAmount
                            FROM [vw_SC_CustomerBills] WHERE CompanyID = @CompanyID {pWhereClause} 
                            GROUP BY TransactionID,TransactionDate,DocumentType, PartyName
                            ORDER BY GrossAmount DESC ";

                if (!string.IsNullOrWhiteSpace(pParamModel.BetweenFromDate) && !string.IsNullOrWhiteSpace(pParamModel.BetweenToDate))
                {
                    parameters.Add("@FromDate", pParamModel.BetweenFromDate);
                    parameters.Add("@ToDate", pParamModel.BetweenToDate);
                }

                if (pParamModel.Branch.Count() > 0)
                    parameters.Add("@BranchID", pParamModel.Branch);

                parameters.Add("@CompanyID", pParamModel.pCompanyID);

                dt_SaleInvoiceDetailReport = _con.Query<SaleInvoiceDetailReport>(strQuery, parameters).ToList();

                _con.Close();

            }
            catch (Exception)
            {
                _con.Close();
                dt_SaleInvoiceDetailReport = new List<SaleInvoiceDetailReport>();
            }

            return dt_SaleInvoiceDetailReport;
        }
        #endregion
    }
}
