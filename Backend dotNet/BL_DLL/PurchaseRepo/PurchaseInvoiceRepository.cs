using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Data.SqlClient;
using System.Linq.Expressions;
using System.Reflection;
using BL_DLL.Controller;
using BL_DLL.Controller.GeneralLedger;
using BL_DLL.Controller.SupplyChain;
using BL_DLL.General;
using BL_DLL.GeneralRepo;
using Dapper;
using ERP_BLL.Classes;
using Microsoft.Extensions.Configuration;
using MODELS_DLL.Models;
using static ERP_BLL.Classes.clsGeneralFunction;

namespace BL_DLL.PurchaseRepo
{
    public class PurchaseInvoiceRepository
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
        private readonly PaymentModeRepository _paymentMode;
        private readonly PaymentTermsRepository _paymentTerm;
        private readonly TaxRepository _taxRepo;
        private readonly BranchRepository _branchRepo;
        private readonly CostCenterRepository _costCenterRepo;
        private readonly ProjectRepository _projectRepository;
        private readonly DocumentTypeRepository _documentTypeRepository;

        public PurchaseInvoiceRepository(clsGeneralFunction general, CurrencyRepository currRepo, CompanyRepository compRepo,
            VoucherRepository voucherRepo, PartyRepository partyRepo, ItemRepository itemRepository, PaymentModeRepository paymentModeRepository, PaymentTermsRepository paymentTermsRepository, TaxRepository taxRepository
            , BranchRepository branchRepository, CostCenterRepository costCenterRepository, ProjectRepository projectRepository,
            DocumentTypeRepository documentTypeRepository)
        {
            objgeneral = general;
            _connectionString = GetConnectionString();
            _currRepo = currRepo;
            _compRepo = compRepo;
            _voucherRepo = voucherRepo;

            string connectionString = GetConnectionString();
            _con = new SqlConnection(connectionString);
            _partyRepo = partyRepo;
            _itemRepo = itemRepository;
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
                var account = GetPurchaseInvoicePosting(Convert.ToInt64(FeatureTable.PurchaseInvoice), tranidList, CompanyId);

                PUR_tblPurchaseInvoiceHead si = GetPurchaseInvoiceHeadById(tranId);
                List<PUR_tblPurchaseInvoiceDetail> sidetail = si.PUR_tblPurchaseInvoiceDetails.ToList();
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
                        else if (i.PurchaseAccountID == 0)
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
                    head.VoucherTypeID = list[0].VoucherTypeID ?? 0;
                    head.VoucherID = head.VoucherID;
                    head.VoucherDate = si.TransactionDate;

                    head.EntryType = list[0].EntryType;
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
                    head.Source = "PI";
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
                    head.VoucherTypeID = list[0].VoucherTypeID ?? 0;
                    head.VoucherID = newVoucherID;
                    head.VoucherDate = si.TransactionDate;

                    head.EntryType = list[0].EntryType;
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
                    head.Source = "PI";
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
                p.Add("@TranID", tranId);
                p.Add("@VoucherTranID", head.TranID);
                p.Add("@PostedTag", PostedTag);
                p.Add("@TransactionType", "purchase");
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
                PUR_tblPurchaseInvoiceHead si = GetPurchaseInvoiceHeadById(tranId);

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
                p.Add("@TransactionType", "purchase");
                result = db.Execute("sp_updateInvoicePosting", p, commandType: CommandType.StoredProcedure).ToString();
                // }
            }

            return result;
        }
        public List<AccountPostingDTO> GetPurchaseInvoicePosting(long featureId, List<long> tranid, long companyid)
        {
            List<AccountPostingDTO> list = new List<AccountPostingDTO>();
            using var db = new SqlConnection(GetConnectionString());
            foreach (var tran in tranid)
            {
                string query = @$"SELECT 
                        tblAcc.BranchID, tblAcc.BranchName,tblAcc.TranID,  
						vt.VoucherTypeName,vt.VoucherPrefix,vt.EntryType,vt.VoucherTypeID,
                          tblAcc.TransactionID,    ISNULL(CONVERT(VARCHAR, TranDate, 103), '') AS TransactionDate,   tblAcc.Source,    SourceID,
                        tblAcc.COAID,    ISNULL(g.AccountName, '') AS AccountTitle, tblAcc.CCID, isnull(tblAcc.CostCenter,'') as CostCenter,    Debit,    Credit,    SEQ,    LEFT(tblAcc.Remarks, 250) AS Remarks,
                        LEFT(Details, 250) AS Details, tblacc.DocumentTypeID
	
                        FROM
                        (
                            SELECT distinct s.BranchID, b.BranchName,
                                s.TranID, s.TransactionID, s.TransactionDate AS TranDate,'Party' AS Source,   p.PartyID AS SourceID, p.ReceivableAccountID AS COAID,
                                sd.CostCenterID AS CCID, ISNULL(cc.CostCenterName, '') as CostCenter, TotalGrossAmount AS Debit, 0 AS Credit, '1' AS SEQ, s.Remarks, PartyName AS Details -- costcenter,
		                        ,DocumentTypeID
                            FROM PUR_tblPurchaseInvoiceHead s
	                        inner join PUR_tblPurchaseInvoiceDetail sd on sd.TranID = s.TranID
	                        inner join GL_CostCenter cc on cc.CostCenterID = sd.CostCenterID
                            INNER JOIN SC_tblParty p ON s.PartyID = p.PartyID
						    inner join CFG_tblBranch b on b.BranchID = s.BranchID

                            UNION ALL

                            SELECT s.BranchID, b.BranchName,
                                s.TranID, s.TransactionID, s.TransactionDate AS TranDate, 'Tax Rule' AS Source,  d.TaxID AS SourceID, t.COAID,
                                d.CostCenterID AS CCID,ISNULL(cc.CostCenterName, '') as CostCenter,  0 AS Debit, d.Tax1 AS Credit,  '2' AS SEQ,  s.Remarks,  'Tax1' AS Details --add charges
		                        ,DocumentTypeID
                            FROM PUR_tblPurchaseInvoiceHead s
                            INNER JOIN PUR_tblPurchaseInvoiceDetail d ON s.TranID = d.TranID
	                        inner join GL_CostCenter cc on cc.CostCenterID = d.CostCenterID
                            INNER JOIN GEN_tblTaxDetail t 
                                ON d.TaxID = t.TaxID 
                               AND t.ApplyOn = 'T1' 
                               AND d.Tax1 > 0
						       inner join CFG_tblBranch b on b.BranchID = s.BranchID

	                           union all 

	                           SELECT s.BranchID, b.BranchName,
                                s.TranID, s.TransactionID, s.TransactionDate AS TranDate, 'Tax Rule' AS Source,  d.TaxID AS SourceID, t.COAID,
                                d.CostCenterID AS CCID, ISNULL(cc.CostCenterName, '') as CostCenter, 0 AS Debit, d.Tax2 AS Credit,  '3' AS SEQ,  s.Remarks,  'Tax2' AS Details --add charges
		                        ,DocumentTypeID
                            FROM PUR_tblPurchaseInvoiceHead s
                            INNER JOIN PUR_tblPurchaseInvoiceDetail d ON s.TranID = d.TranID
	                        inner join GL_CostCenter cc on cc.CostCenterID = d.CostCenterID
                            INNER JOIN GEN_tblTaxDetail t 
                                ON d.TaxID = t.TaxID 
                               AND t.ApplyOn = 'T2' 
                               AND d.Tax2 > 0
						       inner join CFG_tblBranch b on b.BranchID = s.BranchID

	                           union all

	                            SELECT s.BranchID, b.BranchName,
                                s.TranID, s.TransactionID, s.TransactionDate AS TranDate, 'Tax Rule' AS Source,  d.TaxID AS SourceID, t.COAID,
                                d.CostCenterID AS CCID, ISNULL(cc.CostCenterName, '') as CostCenter, 0 AS Debit, d.Tax3 AS Credit,  '3' AS SEQ,  s.Remarks,  'Tax3' AS Details --add charges
		                        ,DocumentTypeID
                            FROM PUR_tblPurchaseInvoiceHead s
                            INNER JOIN PUR_tblPurchaseInvoiceDetail d ON s.TranID = d.TranID
	                        inner join GL_CostCenter cc on cc.CostCenterID = d.CostCenterID
                            INNER JOIN GEN_tblTaxDetail t 
                                ON d.TaxID = t.TaxID 
                               AND t.ApplyOn = 'T3' 
                               AND d.Tax3 > 0
						       inner join CFG_tblBranch b on b.BranchID = s.BranchID
	                       
                            union all 

	                           SELECT s.BranchID, b.BranchName,
                                s.TranID, s.TransactionID, s.TransactionDate AS TranDate, 'Tax Rule' AS Source,  d.TaxID AS SourceID, t.COAID,
                                d.CostCenterID AS CCID, ISNULL(cc.CostCenterName, '') as CostCenter, 0 AS Debit, d.Tax4 AS Credit,  '3' AS SEQ,  s.Remarks,  'Tax4' AS Details --add charges
		                        ,DocumentTypeID
                            FROM PUR_tblPurchaseInvoiceHead s
                            INNER JOIN PUR_tblPurchaseInvoiceDetail d ON s.TranID = d.TranID
	                        inner join GL_CostCenter cc on cc.CostCenterID = d.CostCenterID
                            INNER JOIN GEN_tblTaxDetail t 
                                ON d.TaxID = t.TaxID 
                               AND t.ApplyOn = 'T4' 
                               AND d.Tax4 > 0
						       inner join CFG_tblBranch b on b.BranchID = s.BranchID
					
                            union all 

						        SELECT s.BranchID, b.BranchName,
                                s.TranID, s.TransactionID, s.TransactionDate AS TranDate, 'Tax Rule' AS Source,  d.TaxID AS SourceID, t.COAID,
                                d.CostCenterID AS CCID, ISNULL(cc.CostCenterName, '') as CostCenter, 0 AS Debit, d.Tax5 AS Credit,  '3' AS SEQ,  s.Remarks,  'Tax4' AS Details --add charges
		                        ,DocumentTypeID
                            FROM PUR_tblPurchaseInvoiceHead s
                            INNER JOIN PUR_tblPurchaseInvoiceDetail d ON s.TranID = d.TranID
	                        inner join GL_CostCenter cc on cc.CostCenterID = d.CostCenterID
                            INNER JOIN GEN_tblTaxDetail t 
                                ON d.TaxID = t.TaxID 
                               AND t.ApplyOn = 'T5' 
                               AND d.Tax5 > 0
						       inner join CFG_tblBranch b on b.BranchID = s.BranchID

						       -----charges
					     union all

						       SELECT s.BranchID, b.BranchName,
                                s.TranID, s.TransactionID, s.TransactionDate AS TranDate, 'Tax Rule' AS Source,  d.TaxID AS SourceID, t.COAID,
                                d.CostCenterID AS CCID, ISNULL(cc.CostCenterName, '') as CostCenter, 0 AS Debit, d.Tax5 AS Credit,  '3' AS SEQ,  s.Remarks,  'Tax4' AS Details --add charges
		                        ,DocumentTypeID
                            FROM PUR_tblPurchaseInvoiceHead s
                            INNER JOIN PUR_tblPurchaseInvoiceDetail d ON s.TranID = d.TranID
	                        inner join GL_CostCenter cc on cc.CostCenterID = d.CostCenterID
                            INNER JOIN GEN_tblTaxDetail t 
                                ON d.TaxID = t.TaxID 
                               AND t.ApplyOn = 'T5' 
                               AND d.Tax5 > 0
						       inner join CFG_tblBranch b on b.BranchID = s.BranchID

	                     union all 
						   
					    SELECT s.BranchID, b.BranchName,s.TranID,s.TransactionID,s.TransactionDate As TranDate,'Discount' As Source,
                         sd.ItemID As SourceID, i.PurchaseDiscountAccountID As COAID,sd.CostCenterID As CCID,cc.CostCenterName,
                        0 As Debit, 
                          sd.Discount1   as  Credit,
                        '4' as SEQ,s.Remarks,'Purchase' As Details 
                        ,dt.DocumentTypeID
                        FROM PUR_tblPurchaseInvoiceHead s
                        INNER JOIN PUR_tblPurchaseInvoiceDetail sd ON s.TranID=sd.TranID 
                        INNER JOIN SC_tblItem  i ON sd.ItemID=i.ItemID
                        inner join GL_CostCenter cc on cc.CostCenterID = sd.CostCenterID
                        inner join GEN_tblDocumentType dt on dt.DocumentTypeID = s.DocumentTypeID
					    inner join CFG_tblBranch b on b.BranchID = s.BranchID
					    and DiscountRate1 > 0

					    union all

					    SELECT s.BranchID, b.BranchName,s.TranID,s.TransactionID,s.TransactionDate As TranDate,'Discount' As Source,
                         sd.ItemID As SourceID, i.PurchaseDiscountAccountID As COAID,sd.CostCenterID As CCID,cc.CostCenterName,
                         0 As Debit, 
                         sd.Discount2 as  Credit,
                        '4' as SEQ,s.Remarks,'Purchase' As Details 
                        ,dt.DocumentTypeID
                        FROM PUR_tblPurchaseInvoiceHead s
                        INNER JOIN PUR_tblPurchaseInvoiceDetail sd ON s.TranID=sd.TranID 
                        INNER JOIN SC_tblItem  i ON sd.ItemID=i.ItemID
                        inner join GL_CostCenter cc on cc.CostCenterID = sd.CostCenterID
                        inner join GEN_tblDocumentType dt on dt.DocumentTypeID = s.DocumentTypeID
					    inner join CFG_tblBranch b on b.BranchID = s.BranchID
					    and DiscountRate2 > 0

					    union all 

					    SELECT s.BranchID, b.BranchName,s.TranID,s.TransactionID,s.TransactionDate As TranDate,'Discount' As Source,
                         sd.ItemID As SourceID, i.PurchaseDiscountAccountID As COAID,sd.CostCenterID As CCID,cc.CostCenterName,
                         0  As Debit, 
                         sd.Discount3 as  Credit,
                        '4' as SEQ,s.Remarks,'Purchase' As Details 
                        ,dt.DocumentTypeID
                        FROM PUR_tblPurchaseInvoiceHead s
                        INNER JOIN PUR_tblPurchaseInvoiceDetail sd ON s.TranID=sd.TranID 
                        INNER JOIN SC_tblItem  i ON sd.ItemID=i.ItemID
                        inner join GL_CostCenter cc on cc.CostCenterID = sd.CostCenterID
                        inner join GEN_tblDocumentType dt on dt.DocumentTypeID = s.DocumentTypeID
					    inner join CFG_tblBranch b on b.BranchID = s.BranchID
					    and DiscountRate3 > 0

					    union all 

					    SELECT s.BranchID, b.BranchName,s.TranID,s.TransactionID,s.TransactionDate As TranDate,'Discount' As Source,
                         sd.ItemID As SourceID, i.PurchaseDiscountAccountID As COAID,sd.CostCenterID As CCID,cc.CostCenterName,
                         0 As Debit, 
                         sd.Discount4 as  Credit,
                        '4' as SEQ,s.Remarks,'Purchase' As Details 
                        ,dt.DocumentTypeID
                        FROM PUR_tblPurchaseInvoiceHead s
                        INNER JOIN PUR_tblPurchaseInvoiceDetail sd ON s.TranID=sd.TranID 
                        INNER JOIN SC_tblItem  i ON sd.ItemID=i.ItemID
                        inner join GL_CostCenter cc on cc.CostCenterID = sd.CostCenterID
                        inner join GEN_tblDocumentType dt on dt.DocumentTypeID = s.DocumentTypeID
					    inner join CFG_tblBranch b on b.BranchID = s.BranchID
					    and DiscountRate4 > 0

					    union all 

					    SELECT s.BranchID, b.BranchName,s.TranID,s.TransactionID,s.TransactionDate As TranDate,'Discount' As Source,
                         sd.ItemID As SourceID, i.PurchaseDiscountAccountID As COAID,sd.CostCenterID As CCID,cc.CostCenterName,
                         0 As Debit, 
                         sd.Discount5 as  Credit,
                        '4' as SEQ,s.Remarks,'Purchase' As Details 
                        ,dt.DocumentTypeID
                        FROM PUR_tblPurchaseInvoiceHead s
                        INNER JOIN PUR_tblPurchaseInvoiceDetail sd ON s.TranID=sd.TranID 
                        INNER JOIN SC_tblItem  i ON sd.ItemID=i.ItemID
                        inner join GL_CostCenter cc on cc.CostCenterID = sd.CostCenterID
                        inner join GEN_tblDocumentType dt on dt.DocumentTypeID = s.DocumentTypeID
					    inner join CFG_tblBranch b on b.BranchID = s.BranchID
					    and DiscountRate5 > 0

					    union all
	                       
                        SELECT s.BranchID, b.BranchName,s.TranID,s.TransactionID,s.TransactionDate As TranDate,'Item' As Source,
                         sd.ItemID As SourceID, i.PurchaseAccountID As COAID,sd.CostCenterID As CCID,cc.CostCenterName,
                         0 As Debit,sd.Amount  As Credit,
                        '4' as SEQ,s.Remarks,'Purchase' As Details 
                        ,dt.DocumentTypeID
                        FROM PUR_tblPurchaseInvoiceHead s
                        INNER JOIN PUR_tblPurchaseInvoiceDetail sd ON s.TranID=sd.TranID 
                        INNER JOIN SC_tblItem  i ON sd.ItemID=i.ItemID
                        inner join GL_CostCenter cc on cc.CostCenterID = sd.CostCenterID
                        inner join GEN_tblDocumentType dt on dt.DocumentTypeID = s.DocumentTypeID
					    inner join CFG_tblBranch b on b.BranchID = s.BranchID
                        ) AS tblAcc

                    inner JOIN GL_ChartOfAccount g ON tblAcc.COAID = g.AccountID
					inner join GEN_tblDocumentType dt on dt.documenttypeid = tblAcc.documenttypeid
 					inner join GL_VoucherType vt on vt.VoucherTypeID = dt.VoucherTypeID					
                    WHERE tblAcc.TranID in({tran})
                    ORDER BY TransactionID, SEQ;";
                list = db.Query<AccountPostingDTO>(query).ToList();
            }
            return list;
        }
        #endregion
        #region ------------------------Sales Invoice-------------------------
        public PurchaseInvoiceResult GetPurchaseInvoices(int companyId, PurchaseInvoiceFilter filter)
        {
            using var connection = new SqlConnection(GetConnectionString());

            var parameters = new DynamicParameters();
            parameters.Add("@CompanyID", companyId);
            parameters.Add("@TransactionID", filter.TransactionID);
            parameters.Add("@DateFrom", filter.DateFrom);
            parameters.Add("@DateTo", filter.DateTo);
            parameters.Add("@PartyName", filter.PartyName);
            parameters.Add("@TotalGrossAmount", filter.TotalGrossAmount == 0 ? null : filter.TotalGrossAmount);
            parameters.Add("@PostedTag", filter.PostedTag);
            parameters.Add("@PageNumber", filter.PageNumber );
            parameters.Add("@PageSize", filter.PageSize);
            parameters.Add("@TotalCount", dbType: DbType.Int32, direction: ParameterDirection.Output);

            using var multi = connection.QueryMultiple("sp_PUR_GetPurchaseInvoices", parameters, commandType: CommandType.StoredProcedure);
            var heads = multi.Read<PUR_tblPurchaseInvoiceHead>().ToList();
            var details = multi.Read<PUR_tblPurchaseInvoiceDetail>().ToList();

            foreach (var head in heads)
            {
                head.PUR_tblPurchaseInvoiceDetails = details
                    .Where(d => d.TranID == head.TranID)
                    .ToList();
            }

            int totalCount = parameters.Get<int>("@TotalCount");

            return new PurchaseInvoiceResult
            {
                PurchaseInvoices = heads,
                TotalCount = totalCount
            };
        }

        public class PurchaseInvoiceResult
        {
            public List<PUR_tblPurchaseInvoiceHead> PurchaseInvoices { get; set; }
            public int TotalCount { get; set; }
        }

        public PUR_tblPurchaseInvoiceHead GetPurchaseInvoiceHeadById(long tranId)
        {
            using var connection = new SqlConnection(GetConnectionString());
            var parameters = new DynamicParameters();
            parameters.Add("@TranID", tranId);

            using var multi = connection.QueryMultiple("sp_PUR_GetPurchaseInvoiceById", parameters, commandType: CommandType.StoredProcedure);

            var head = multi.ReadFirstOrDefault<PUR_tblPurchaseInvoiceHead>();
            if (head != null)
            {
                head.PUR_tblPurchaseInvoiceDetails = multi.Read<PUR_tblPurchaseInvoiceDetail>().ToList();
            }

            return head;
        }


        public async Task<bool> InsertPurchaseInvoice(PUR_tblPurchaseInvoiceHead head, int CompanyId)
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

                        parameters.Add("@CreatedUserID", head.CreatedUserID);

                        //headParams.Add("@TranID", dbType: DbType.Int64, direction: ParameterDirection.Output);

                        connection.Execute("sp_PUR_InsertPurchaseInvoice", parameters, transaction, commandType: CommandType.StoredProcedure);

                        long newTranID = head.TranID;

                        // 2. Insert Detail Records
                        foreach (var detail in head.PUR_tblPurchaseInvoiceDetails)
                        {
                            //List<CFG_tblCompanyConfig> config = await _compRepo.getCompanyConfigByType("General", "Tax", head.CompanyID);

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
                            detail.TranID = head.TranID;
                            detail.CompanyID = head.CompanyID;
                            detail.BranchID = head.BranchID;
                            detail.TransactionID = head.TransactionID;

                            var detailParams = PrepareDetailParams(detail);

                            connection.Execute("sp_PUR_InsertPurchaseInvoiceDetail", detailParams, transaction, commandType: CommandType.StoredProcedure);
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

        public async Task<bool> UpdatePurchaseInvoice(PUR_tblPurchaseInvoiceHead head, string ipAddress, int CompanyId)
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
                        parameters.Add("@ModifiedUserId", head.ModifiedUserID);
                        //headParams.Add("@TranID", dbType: DbType.Int64, direction: ParameterDirection.Output);

                        connection.Execute("sp_PUR_UpdatePurchaseInvoice", parameters, transaction, commandType: CommandType.StoredProcedure);

                        long newTranID = head.TranID;

                        // 2. Insert Detail Records
                        foreach (var detail in head.PUR_tblPurchaseInvoiceDetails)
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
                            //List<CFG_tblCompanyConfig> config = await _compRepo.getCompanyConfigByType("General", "Tax", head.CompanyID);

                            //string tax = objgeneral.CalculateTax(detail.TaxID, detail.Quantity, detail.Rate, 0, detail.Tax1, detail.Tax2, detail.Tax3, detail.Tax4, detail.Tax5, detail.Discount1, detail.Discount2, detail.Discount3, detail.Discount4, detail.Discount5);
                            //var valueList = tax.Split(',')
                            //  .Select(v => Convert.ToDecimal(v.Trim()))
                            //.ToList();
                            //try
                            //{

                            //    if (config.Count > 0)
                            //    {
                            //        for (int i = 0; i < config.Count - 1; i++)
                            //        {
                            //            var tax1 = config[i].ConfigName?.ToLower() ?? "";
                            //            if (tax1 == "tax 1 required" && config[i].ConfigValue.ToLower() == "true")
                            //            {
                            //                detail.Tax1 = valueList.Count > 1 ? Convert.ToDouble(valueList[1]) : 0;
                            //                detail.TaxRate1 = valueList.Count > 1 ? Convert.ToDouble(valueList[2]) : 0;
                            //            }
                            //            var tax2 = config[i].ConfigName?.ToLower() ?? "";
                            //            if (tax2 == "tax 2 required" && config[i].ConfigValue.ToLower() == "true")
                            //            {
                            //                detail.Tax2 = valueList.Count > 1 ? Convert.ToDouble(valueList[3]) : 0;
                            //                detail.TaxRate2 = valueList.Count > 2 ? Convert.ToDouble(valueList[4]) : 0;
                            //            }
                            //            var tax3 = config[i].ConfigName?.ToLower() ?? "";
                            //            if (tax3 == "tax 3 required" && config[i].ConfigValue.ToLower() == "true")
                            //            {
                            //                detail.Tax3 = valueList.Count > 1 ? Convert.ToDouble(valueList[5]) : 0;
                            //                detail.TaxRate3 = valueList.Count > 2 ? Convert.ToDouble(valueList[6]) : 0;
                            //            }
                            //            var tax4 = config[i].ConfigName?.ToLower() ?? "";
                            //            if (tax4 == "tax 4 required" && config[i].ConfigValue.ToLower() == "true")
                            //            {
                            //                detail.Tax4 = valueList.Count > 1 ? Convert.ToDouble(valueList[7]) : 0;
                            //                detail.TaxRate4 = valueList.Count > 2 ? Convert.ToDouble(valueList[8]) : 0;
                            //            }
                            //            var tax5 = config[i].ConfigName?.ToLower() ?? "";
                            //            if (tax5 == "tax 5 required" && config[i].ConfigValue.ToLower() == "true")
                            //            {
                            //                detail.Tax5 = valueList.Count > 1 ? Convert.ToDouble(valueList[9]) : 0;
                            //                detail.TaxRate5 = valueList.Count > 2 ? Convert.ToDouble(valueList[10]) : 0;
                            //            }
                            //        }
                            //    }

                            //}
                            //catch (Exception ex)
                            //{

                            //}
                            detail.CompanyID = head.CompanyID;
                            detail.BranchID = head.BranchID;
                            detail.TransactionID = head.TransactionID;

                            var detailParams = PrepareDetailParams(detail);
                            if (detail.TranDtlID > 0)
                            {
                                detailParams.Add("@TranDtlID", detail.TranDtlID);
                                connection.Execute("sp_PUR_UpdatetPurchaseInvoiceDetail", detailParams, transaction, commandType: CommandType.StoredProcedure);
                            }
                            else
                            {
                                detailParams.Add("@TranID", head.TranID);
                                connection.Execute("sp_PUR_InsertPurchaseInvoiceDetail", detailParams, transaction, commandType: CommandType.StoredProcedure);

                            }
                        }

                        transaction.Commit();
                        List<object> objectList = head.PUR_tblPurchaseInvoiceDetails.Cast<object>().ToList();

                        objgeneral.InsertSystemLogs(
                          head, objectList, "",
                          Convert.ToInt64(FeatureTable.PurchaseInvoice), Convert.ToInt64(Activity.Edit),
                          head.ModifiedUserID, head.TranID, ipAddress, "User updated the purchase invoice", "UL", head.CompanyID);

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


        public int DeletePurchaseInvoice(long tranId, string ipAddress)
        {
            using var connection = new SqlConnection(GetConnectionString());

            var p = new DynamicParameters();
            p.Add("@TranID", tranId);
            p.Add("@RetVal", dbType: DbType.Int32,
                             direction: ParameterDirection.ReturnValue);

            connection.Execute("dbo.sp_DeletePurchaseInvoice",
                               p,
                               commandType: CommandType.StoredProcedure);

            int result = p.Get<int>("@RetVal");

            try
            {
                // Assuming you want to log deletion with minimal info
                objgeneral.InsertSystemLogs(
                    null, null, "",
                    Convert.ToInt64(FeatureTable.PurchaseInvoice), Convert.ToInt64(Activity.Delete),
                    0, tranId, ipAddress, "User deleted the purchase invoice", "UL", 0);
            }
            catch { }

            return result;
        }
        public async Task<int> DeleteMultiPurchaseInvoice(List<long> ids)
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
                            string res = objgeneral.CheckDeleteValidation("TranId", id, TableNameEnum.PUR_tblPurchaseInvoiceHead.ToString());
                            if (res == "")
                            {
                                var parameters = new DynamicParameters();
                                parameters.Add("@TranID", id);
                                parameters.Add("@RetVal", dbType: DbType.Int32,
                             direction: ParameterDirection.ReturnValue);

                                int rowsAffected = await db.ExecuteAsync(
                                    "sp_DeletePurchaseInvoice",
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

        private DynamicParameters PrepareParams(PUR_tblPurchaseInvoiceHead p)
        {
            var d = new DynamicParameters();

            d.Add("@TranID", p.TranID);
            d.Add("@TransactionID", p.TransactionID);
            d.Add("@DocumentTypeID", p.DocumentTypeID);

            d.Add("@TransactionDate", p.TransactionDate);
            d.Add("@PartyID", p.PartyID);
            d.Add("@PaymentTermID", p.PaymentTermID);
            d.Add("@PaymentModeID", p.PaymentModeID);
            d.Add("@CurrencyID", p.CurrencyID);
            d.Add("@ExchangeRate", p.ExchangeRate);
            d.Add("@RefNo", p.RefNo);
            d.Add("@RefDate", p.RefDate);
            d.Add("@BillNo", p.BillNo);
            d.Add("@BillDate", p.BillDate);
            d.Add("@Remarks", p.Remarks);
            d.Add("@TotalAmount", p.TotalAmount);
            d.Add("@BaseTotalAmount", p.BaseTotalAmount); // Note: Was named TotalBaseAmount before; renamed to match SQL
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

            d.Add("@VehicleNumber", p.VehicleNumber);
            d.Add("@DriverName", p.DriverName);
            d.Add("@DriverAdress", p.DriverAdress);
            d.Add("@DriverContactNumber", p.DriverContactNumber);
            d.Add("@CommissionRate", p.CommissionRate);
            d.Add("@CommissionPerPiece", p.CommissionPerPiece);
            d.Add("@CommissionAmount", p.CommissionAmount);
            d.Add("@ReceiverWarehouseID", p.ReceiverWarehouseID);
            d.Add("@Status", p.Status);
            return d;
        }
        private DynamicParameters PrepareDetailParams(PUR_tblPurchaseInvoiceDetail d)
        {
            var p = new DynamicParameters();

            p.Add("@TranID", d.TranID);
            //p.Add("@TranDtlID", d.TranDtlID);
            p.Add("@TransactionID", d.TransactionID);
            p.Add("@TransactionDate", d.TransactionDate);
            p.Add("@ItemID", d.ItemID);
            p.Add("@Description", d.Description);
            p.Add("@CostCenterID", d.CostCenterID);
            p.Add("@ProjectID", d.ProjectID);
            p.Add("@Quantity", d.Quantity);
            p.Add("@Rate", d.Rate);
            p.Add("@Amount", d.Amount);
            p.Add("@CurrencyID", d.CurrencyID);
            p.Add("@ExchangeRate", d.ExchangeRate);
            p.Add("@TotalBaseAmount", d.TotalBaseAmount);
            p.Add("@TaxID", d.TaxID);
            p.Add("@DiscountRate1", d.DiscountRate1);
            p.Add("@Discount1", d.Discount1);
            p.Add("@DiscountRate2", d.DiscountRate2);
            p.Add("@Discount2", d.Discount2);
            p.Add("@DiscountRate3", d.DiscountRate3);
            p.Add("@Discount3", d.Discount3);
            p.Add("@DiscountRate4", d.DiscountRate4);
            p.Add("@Discount4", d.Discount4);
            p.Add("@DiscountRate5", d.DiscountRate5);
            p.Add("@Discount5", d.Discount5);
            p.Add("@DiscountedAmount", d.DiscountedAmount);
            p.Add("@TaxRate1", d.TaxRate1);
            p.Add("@Tax1", d.Tax1);
            p.Add("@TaxRate2", d.TaxRate2);
            p.Add("@Tax2", d.Tax2);
            p.Add("@TaxRate3", d.TaxRate3);
            p.Add("@Tax3", d.Tax3);
            p.Add("@TaxRate4", d.TaxRate4);
            p.Add("@Tax4", d.Tax4);
            p.Add("@TaxRate5", d.TaxRate5);
            p.Add("@Tax5", d.Tax5);
            p.Add("@InclTaxAmount", d.InclTaxAmount);
            p.Add("@ChargesRate1", d.ChargesRate1);
            p.Add("@Charges1", d.Charges1);
            p.Add("@ChargesRate2", d.ChargesRate2);
            p.Add("@Charges2", d.Charges2);
            p.Add("@ChargesRate3", d.ChargesRate3);
            p.Add("@Charges3", d.Charges3);
            p.Add("@ChargesRate4", d.ChargesRate4);
            p.Add("@Charges4", d.Charges4);
            p.Add("@ChargesRate5", d.ChargesRate5);
            p.Add("@Charges5", d.Charges5);
            p.Add("@GrossAmount", d.GrossAmount);
            p.Add("@BranchID", d.BranchID);
            p.Add("@CompanyID", d.CompanyID);

            p.Add("@WarehouseID", d.WarehouseID);
            p.Add("@CommissionRate", d.CommissionRate);
            p.Add("@CommissionPerPiece", d.CommissionPerPiece);
            p.Add("@CommissionAmount", d.CommissionAmount);
            p.Add("@BaseQuantity", d.BaseQuantity);
            p.Add("@BaseQuantityUoMID", d.BaseQuantityUoMID);
            p.Add("@Conversion", d.Conversion);
            p.Add("@QuantityUoMID", d.QuantityUoMID);
            p.Add("@GrossWeight", d.GrossWeight);
            p.Add("@TareWeight", d.TareWeight);

            return p;
        }

        #endregion

        public async Task<ApiResponse> UploadPurchaseInvoice(DataTable dataTable, int companyId, int userid)
        {
            ApiResponse response = new ApiResponse();
            try
            {
                var validationResults = new List<string>();
                bool isValid = false;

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

                        long TaxID = GetIdSafe(dataTable, row, "TaxName", lineNumber, NameIDCheck);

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

                //DataTable dtfilter = dataTable.DefaultView.RowFilter("SNo.");
                //Insert in table
                foreach (DataRow row in dataTable.Rows)
                {
                    long DocumentTypeID = _documentTypeRepository.GetDocumentTypeNameFromId(row["DocumentType"]?.ToString()?.Trim());
                    long BranchID = _branchRepo.GetBranchByName(row["BranchName"]?.ToString()?.Trim());
                    long PartyID = _partyRepo.GetPartyIdFromName(row["PartyName"]?.ToString()?.Trim());
                    long PaymentTermID = _paymentTerm.GetPaymentTermByName(row["PaymentTerm"]?.ToString()?.Trim());
                    long PaymentModeID = _paymentMode.GetPaymentModeByName(row["PaymentMode"]?.ToString()?.Trim());
                    long CurrencyID = _currRepo.GetCurrencyByName(row["CurrencyName"]?.ToString()?.Trim());
                    long TaxID = _taxRepo.getTaxByName(row["TaxName"]?.ToString()?.Trim(), "SI");

                    string ExchangeRate = row["ExchangeRate"]?.ToString()?.Trim();
                    string TransactionDate = row["TransactionDate"]?.ToString()?.Trim();
                    string DueDate = row["DueDate"]?.ToString()?.Trim();
                    string RefNo = row["RefNo"]?.ToString()?.Trim();
                    string RefDate = row["RefDate"]?.ToString()?.Trim();
                    string Remarks = row["remarks"]?.ToString()?.Trim();

                    string TotalAmount = row["TotalAmount"]?.ToString()?.Trim();
                    string GrossAmount = row["GrossAmount"]?.ToString()?.Trim();
                    string DeliveryDate = row["DeliveryDate"]?.ToString()?.Trim();

                    long ItemID = _itemRepo.GetItemIDFromName(row["ItemName"]?.ToString()?.Trim());
                    string Description = row["Description"]?.ToString()?.Trim();

                    long CostCenterID = _costCenterRepo.GetCostCenterByName(row["CostCenter"]?.ToString()?.Trim());
                    long ProjectID = _projectRepository.GetProjectByName(row["ProjectName"]?.ToString()?.Trim());

                    double Quantity = Convert.ToDouble(row["Quantity"]?.ToString()?.Trim());
                    double Rate = Convert.ToDouble(row["Rate"]?.ToString()?.Trim());
                    double Amount = Quantity * Rate;
                    double Discount = Convert.ToDouble(row["Discount"]?.ToString()?.Trim());
                    double DiscountRate = Convert.ToDouble(row["DiscountRate"]?.ToString()?.Trim());

                    PUR_tblPurchaseInvoiceHead head = new PUR_tblPurchaseInvoiceHead();
                    head.TranID = GetMaxID(TableNames.VoucherHead.TableName, TableNames.VoucherHead.PrimaryKey);
                    head.TransactionID = GenerateTransactionID(Convert.ToInt64(FeatureTable.SalesInvoice), companyId, DateTime.Now, 0, DocumentTypeID);
                    head.PartyID = PartyID;
                    head.PaymentTermID = PaymentTermID;
                    //head.DueDate = Convert.ToDateTime(ConvertToFormattedDate(DueDate));
                    head.PaymentModeID = PaymentModeID;
                    head.CurrencyID = CurrencyID;
                    if (!String.IsNullOrEmpty(ExchangeRate) || ExchangeRate == "0")
                    { head.ExchangeRate = _currRepo.GetCurrency(CurrencyID).Result.ExchangeRate; }
                    else
                    { head.ExchangeRate = Convert.ToDouble(ExchangeRate); }

                    head.RefNo = RefNo;
                    head.RefDate = Convert.ToDateTime(ConvertToFormattedDate(RefDate));
                    head.Remarks = Remarks;
                    //head.TotalBaseAmount = 0;
                    head.TotalAmount = 0;

                    head.TotalDiscount1 = 0;
                    head.TotalDiscount2 = 0;
                    head.TotalDiscount3 = 0;
                    head.TotalDiscount4 = 0;
                    head.TotalDiscount5 = 0;

                    head.TotalTax1 = 0;
                    head.TotalTax2 = 0;
                    head.TotalTax3 = 0;
                    head.TotalTax4 = 0;
                    head.TotalTax5 = 0;

                    head.TotalCharges1 = 0;
                    head.TotalCharges2 = 0;
                    head.TotalCharges3 = 0;
                    head.TotalCharges4 = 0;
                    head.TotalCharges5 = 0;
                    head.TotalGrossAmount = 0;
                    head.RemainingAmount = 0;

                    head.VoucherTranID = 0;
                    head.PostedTag = false;
                    head.BranchID = BranchID;
                    head.CompanyID = companyId;
                    head.CreatedDate = DateTime.Now;
                    head.CreatedUserID = userid;
                    head.ModifiedDate = DateTime.Now;
                    head.ModifiedUserID = userid;

                    //filter rows
                    PUR_tblPurchaseInvoiceDetail detail = new PUR_tblPurchaseInvoiceDetail();

                    detail.TransactionID = head.TransactionID;
                    detail.TransactionDate = head.TransactionDate;
                    //detail.DeliveryDate = head.TransactionDate;
                    detail.CostCenterID = CostCenterID;
                    detail.ProjectID = ProjectID;
                    detail.ItemID = ItemID;
                    detail.Description = Description;
                    detail.Quantity = Quantity;
                    detail.Rate = Rate;
                    detail.Amount = Quantity * Rate;
                    //detail.BaseAmount = 0;
                    detail.DiscountRate1 = DiscountRate;
                    detail.Discount1 = Discount;
                    detail.DiscountRate2 = 0;
                    detail.Discount2 = 0;
                    detail.DiscountRate3 = 0;
                    detail.Discount3 = 0;
                    detail.DiscountRate4 = 0;
                    detail.Discount4 = 0;
                    detail.DiscountRate5 = 0;
                    detail.Discount5 = 0;
                    detail.DiscountedAmount = 0;
                    detail.TaxID = TaxID;
                    detail.TaxRate1 = 0;
                    detail.Tax1 = 0;
                    detail.TaxRate2 = 0;
                    detail.Tax2 = 0;
                    detail.TaxRate3 = 0;
                    detail.Tax3 = 0;
                    detail.TaxRate4 = 0;
                    detail.Tax4 = 0;
                    detail.TaxRate5 = 0;
                    detail.Tax5 = 0;
                    detail.InclTaxAmount = 0;
                    detail.ChargesRate1 = 0;
                    detail.Charges1 = 0;
                    detail.ChargesRate2 = 0;
                    detail.Charges2 = 0;
                    detail.ChargesRate3 = 0;
                    detail.Charges3 = 0;
                    detail.ChargesRate4 = 0;
                    detail.Charges4 = 0;
                    detail.ChargesRate5 = 0;
                    detail.Charges5 = 0;
                    detail.GrossAmount = 0;
                    detail.BranchID = BranchID;

                    head.PUR_tblPurchaseInvoiceDetails.Add(detail);

                    bool result = await InsertPurchaseInvoice(head, companyId);


                }

                response.MessageStatus = "Success";
                response.StatusCode = 200;
                response.Data = "Sales Invoices successfully imported.";
                response.Message = "Sales Invoices successfully imported.";
                return response;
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
                    long taxId = _taxRepo.getTaxByName(name, "SI");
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
        #region Use Dapper 

        public List<PurchaseInvoiceDetailReport> GetPurchaseInvoiceDetail(pParamModel pParamModel)
        {
            List<PurchaseInvoiceDetailReport> dt_PurchaseInvoiceDetailReport = new List<PurchaseInvoiceDetailReport>();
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

                strQuery = @$"SELECT TransactionID AS InvoiceNo, ISNULL(CONVERT(VARCHAR, TransactionDate, 103), '') As InvoiceDate, ISNULL(CONVERT(VARCHAR, BillDate, 103), '') As DueDate, PartyName, ItemName AS ProductName,
                    Quantity, Rate, '' AS [Status], ISNULL(DocumentType, '') AS InvoiceType, CurrencyName, Amount AS AmountBeforeTax, Tax1,Tax2,Tax3,Tax4,Tax5,TotalAmount, CostCenterName, ProjectName, ISNULL(BranchName, '') AS BranchName, Remarks
                     FROM  [vw_SC_SupplierBills] WHERE CompanyID = @CompanyID {pWhereClause} ";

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

                if (pParamModel.pItemList.Count() > 0)
                    parameters.Add("@ItemID", pParamModel.pItemList);

                parameters.Add("@CompanyID", pParamModel.pCompanyID);

                dt_PurchaseInvoiceDetailReport = _con.Query<PurchaseInvoiceDetailReport>(strQuery, parameters).ToList();

                _con.Close();

            }
            catch (Exception)
            {
                _con.Close();
                dt_PurchaseInvoiceDetailReport = new List<PurchaseInvoiceDetailReport>();
            }

            return dt_PurchaseInvoiceDetailReport;
        }
        public List<PurchaseInvoiceSummaryReport> GetPurchaseInvoiceSummary(pParamModel pParamModel)
        {
            List<PurchaseInvoiceSummaryReport> dt_PurchaseInvoiceSummaryReport = new List<PurchaseInvoiceSummaryReport>();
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

                strQuery = @$"SELECT  TransactionID AS InvoiceNo, ISNULL(CONVERT(VARCHAR, TransactionDate, 103), '') As InvoiceDate, ISNULL(DocumentType, '') AS InvoiceType,
                    ISNULL(CONVERT(VARCHAR, BillDate, 103), '') As DueDate, PartyName, '' AS [Status], CurrencyName, Amount AS AmountBeforeTax, Tax1,Tax2,Tax3,Tax4,Tax5,TotalAmount,
                    AmountPaid, AmountDue, '' As PaymentStatus , BillNo AS ReferenceBillNo, CostCenterName, ProjectName, ISNULL(BranchName, '') AS BranchName, Remarks 
                    from  [vw_SC_SupplierBills] Where CompanyID = @CompanyID {pWhereClause} 
                    GROUP BY TransactionID , TransactionDate , BillDate, DocumentType, PartyName, CurrencyName, Amount,
                    Tax1,Tax2,Tax3,Tax4,Tax5,TotalAmount,AmountPaid, AmountDue, BillNo, CostCenterName, ProjectName, BranchName, Remarks ";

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
                dt_PurchaseInvoiceSummaryReport = _con.Query<PurchaseInvoiceSummaryReport>(strQuery, parameters).ToList();

                _con.Close();

            }
            catch (Exception)
            {
                _con.Close();
                dt_PurchaseInvoiceSummaryReport = new List<PurchaseInvoiceSummaryReport>();
            }

            return dt_PurchaseInvoiceSummaryReport;
        }
        public List<PurchaseInvoiceDocumentReport> GetPurchaseInvoiceDocument(pParamModel pParamModel)
        {
            List<PurchaseInvoiceDocumentReport> dt_PurchaseInvoiceDocumentReport = new List<PurchaseInvoiceDocumentReport>();
            string strWhere = "";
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
                    strWhere = " AND TransactionDate BETWEEN @FromDate AND @ToDate ";

                if (pParamModel.pTransactioNo.Count() > 0)
                    strWhere += " AND TransactionID IN @TransactionID ";

                string strQuery = "", pWhereClause = "";

                strQuery = @$"SELECT  TransactionID, TransactionDate, BillNo, BillDate, BranchName, PartyCode, PartyName, Address, Telephone, Remarks, '' AS SBNo, ItemCode, ItemName,
                    Quantity, Rate, Amount,0 As TotalDiscount, 0 AS TotalTax, 0 AS OtherCost, TotalAmount, TotalGrossAmount, 0 AS AdditionalDiscount, 0 as AdditionalCost,
                    DiscountRate1, Discount1,DiscountRate2, Discount2,DiscountRate3, Discount3,DiscountRate4, Discount4,DiscountRate5, Discount5, TaxRate1, Tax1, TaxRate2, Tax2, TaxRate3, Tax3, 
                    TaxRate4, Tax4, TaxRate5, Tax5
                    FROM [vw_SC_SupplierBills] WHERE CompanyID = @CompanyID {strWhere}";

                var parameters = new Dictionary<string, object>();
                if (!string.IsNullOrWhiteSpace(pParamModel.BetweenFromDate) && !string.IsNullOrWhiteSpace(pParamModel.BetweenToDate))
                {
                    parameters.Add("@FromDate", pParamModel.BetweenFromDate);
                    parameters.Add("@ToDate", pParamModel.BetweenToDate);
                }

                if (pParamModel.pTransactioNo.Count() > 0)
                    parameters.Add("@TransactionID", pParamModel.pTransactioNo);

                parameters.Add("@CompanyID", pParamModel.pCompanyID);

                dt_PurchaseInvoiceDocumentReport = _con.Query<PurchaseInvoiceDocumentReport>(strQuery, parameters).ToList();

                _con.Close();
            }
            catch (Exception)
            {
                _con.Close();
                dt_PurchaseInvoiceDocumentReport = new List<PurchaseInvoiceDocumentReport>();
            }

            return dt_PurchaseInvoiceDocumentReport;
        }

        #endregion

    }
}
