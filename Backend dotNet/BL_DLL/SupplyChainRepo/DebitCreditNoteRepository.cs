using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using BL_DLL.Controller.GeneralLedger;
using BL_DLL.Controller.SupplyChain;
using BL_DLL.General;
using BL_DLL.GeneralRepo;
using Dapper;
using ERP_BLL.Classes;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using MODELS_DLL.Models;
using static BL_DLL.Controller.GeneralLedger.VoucherRepository;
using static ERP_BLL.Classes.clsGeneralFunction;

namespace BL_DLL.Controller
{
    public class DebitCreditNoteRepository
    {
        private readonly IConfiguration _configuration;
        private readonly CompanyRepository _comRepo;
        private readonly GeneralRepository _generalRepo;
        private readonly VoucherRepository _voucherRepo;
        private readonly clsGeneralFunction _objgeneral;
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
        private readonly CurrencyRepository _currRepo;

        public DebitCreditNoteRepository(IConfiguration configuration, CompanyRepository comRepo, GeneralRepository generalRepo, VoucherRepository voucherRepository, clsGeneralFunction objgeneral,
            VoucherRepository voucherRepo, PartyRepository partyRepo, ItemRepository itemRepository, ChartOfAccountRepository chartOfAccountRepository
            , PaymentModeRepository paymentModeRepository, PaymentTermsRepository paymentTermsRepository, TaxRepository taxRepository
            , BranchRepository branchRepository, CostCenterRepository costCenterRepository, ProjectRepository projectRepository,
            DocumentTypeRepository documentTypeRepository, CurrencyRepository currRepo)
        {
            _configuration = configuration;
            _comRepo = comRepo;
            _generalRepo = generalRepo;
            _voucherRepo = voucherRepository;
            _objgeneral = objgeneral;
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
            _currRepo = currRepo;
        }

        #region ------------------Debit Credit Note Posting --------------------
        public async Task<string> SavePosting(List<AccountPostingDTO> list, long userID, bool postedTag, long CompanyId)
        {
            if (list == null || list.Count == 0)
                return "No data provided.";
            var result = "";
            var uniqueTranIds = list.Select(x => x.TranID).Distinct().ToList();

            foreach (var tranId in uniqueTranIds)
            {
                //long tranId = group.Key;
                List<long> tranidList = new List<long> { tranId };
                //List<AccountPostingDTO> entries = group.TranID; // All items with the same TranID
                var account = GetDebitCreditPosting(Convert.ToInt64(FeatureTable.PartyDebitCreditNote), tranidList, CompanyId);

                SC_tblDrCrHead si = GetDrCrHeadById(tranId);
                List<SC_tblDrCrDetail> sidetail = si.SC_tblDrCrDetails.ToList();
                if (si.PostedTag == true)
                    continue;

                int tranid = GetMaxID(TableNames.VoucherHead.TableName, TableNames.VoucherHead.PrimaryKey);

                var newVoucherID = GenerateTransactionID(
                    Convert.ToInt64(FeatureTable.VoucherHead), list[0].CompanyId ?? 0,
                    Convert.ToDateTime(DateTime.Now),
                    list[0].VoucherTypeID,
                    list[0].DocumentTypeID
                );
                double totalDebit = 0;
                double totalCredit = 0;
                foreach (var total in list)
                {
                    totalDebit += total.Debit ?? 0;
                    totalCredit += total.Credit ?? 0;
                }
                SC_tblDrCrHead dc = GetDrCrHeadById(tranId);

                GL_tblVoucherHead head = new GL_tblVoucherHead();
                head.TranID = tranid;
                head.BranchID = dc.BranchID;
                head.DivisionID = 0;
                head.VoucherTypeID = list[0].VoucherTypeID ?? 0;
                head.VoucherID = newVoucherID;
                head.VoucherDate = dc.TransactionDate;

                head.EntryType = list[0].EntryType;
                head.ApprovalStatus = "Submitted";
                head.CurrencyID = dc.CurrencyID;
                head.TotalDebit = totalDebit;
                head.TotalCredit = totalCredit;
                head.TotalBaseDebit = totalDebit * dc.ExchangeRate;
                head.TotalBaseCredit = totalCredit * dc.ExchangeRate;
                head.Remarks = dc.Remarks;
                head.ReferenceNo = dc.TransactionID;
                head.ReferenceDate = dc.TransactionDate;
                head.CreatedDate = DateTime.Now;
                head.CreatedUserID = userID;
                head.ModifiedDate = DateTime.Now;
                head.ModifiedUserID = userID;
                head.Source = "DC";
                head.CompanyID = list[0].CompanyId ?? 0;
                head.ExchangeRate = dc.ExchangeRate;
                

                int index = 0;
                foreach (var de in list)
                {
                    GL_tblVoucherDetail detail = new GL_tblVoucherDetail();
                    detail.TranID = tranid;

                    detail.BranchID = dc.BranchID;
                    detail.AccountID = de.COAID ?? 0;
                    detail.CostCenterID = de.CCID ?? 0;
                    detail.ProjectID = 0;
                    detail.BeneficiaryID = 0;
                    detail.Debit = de.Debit ?? 0;
                    detail.Credit = de.Credit ?? 0;
                    detail.BaseDebitAmount = de.Debit * dc.ExchangeRate ?? 0;
                    detail.BaseCreditAmount = de.Credit * dc.ExchangeRate ?? 0;
                    detail.ChequeNo = "";
                    detail.ChequeDate = null;
                    detail.BankStatus = "P";
                    detail.Narration = "";
                    detail.HeaderRow = false;
                    detail.SortIndex = index + 1;
                    detail.CompanyID = de.CompanyId ?? 0;
                    head.GL_tblVoucherDetails.Add(detail);
                }

                result = await _voucherRepo.CreateVoucherEntryWithDetails(head);

                var db = new SqlConnection(GetConnectionString());

                DynamicParameters p = new DynamicParameters();
                p.Add("@TranID", list[0].TranID);
                p.Add("@VoucherTranID", tranid);
                p.Add("@PostedTag", postedTag);
                p.Add("@TransactionType", "debitcredit");
                db.Execute("sp_updateInvoicePosting", p, commandType: CommandType.StoredProcedure);

            }
            return result;
        }

        public async Task<string> SaveUnPosting(List<AccountPostingDTO> list, long userID, bool PostedTag)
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

                SC_tblDrCrHead si = GetDrCrHeadById(tranId);

                GL_tblVoucherHead vhead = await _voucherRepo.getVoucherByVoucherId(si.VoucherTranID);

                foreach (var i in vhead.GL_tblVoucherDetails)
                {
                    await _voucherRepo.DeleteVoucherDetail(i.TranDtlID); // assuming method takes the ID
                }
                var db = new SqlConnection(GetConnectionString());
                DynamicParameters p = new DynamicParameters();
                p.Add("@TranID", tranId);
                
                p.Add("@PostedTag", false);
                p.Add("@TransactionType", "purchase");
                result = db.Execute("sp_updateInvoicePosting", p, commandType: CommandType.StoredProcedure).ToString();
            }

            return result;
        }
        
        public List<AccountPostingDTO> GetDebitCreditPosting(long featureId, List<long> tranid, long companyid)
        {
            List<AccountPostingDTO> list = new List<AccountPostingDTO>();
            using var db = new SqlConnection(GetConnectionString());
            foreach (var tran in tranid)
            {
                string query = @$"SELECT 
                        tblAcc.BranchID, tblAcc.BranchName,tblAcc.TranID,  
						vt.VoucherTypeName,vt.VoucherPrefix,vt.EntryType,vt.VoucherTypeID,
                          tblAcc.TransactionID,    TranDate AS TransactionDate,   tblAcc.Source,    SourceID,
                        tblAcc.COAID,    ISNULL(g.AccountName, '') AS AccountTitle, tblAcc.CCID, tblAcc.CostCenter,    Debit,    Credit,    SEQ,    LEFT(tblAcc.Remarks, 250) AS Remarks,
                        LEFT(Details, 250) AS Details, tblacc.DocumentTypeID, vt.VoucherTypeID
	
                    FROM
                    (
                        SELECT s.BranchID, b.BranchName,
                            s.TranID, s.TransactionID, s.TransactionDate AS TranDate,'Party' AS Source,   p.PartyID AS SourceID, p.ReceivableAccountID AS COAID,
                            sd.CostCenterID AS CCID, cc.CostCenterName as CostCenter, TotalAmount AS Debit, 0 AS Credit, '1' AS SEQ, s.Remarks, PartyName AS Details -- costcenter,
		                    ,DocumentTypeID
                        FROM SC_tblDrCrHead s
	                    inner join SC_tblDrCrDetail sd on sd.TranID = s.TranID
	                    inner join GL_CostCenter cc on cc.CostCenterID = sd.CostCenterID
                        INNER JOIN SC_tblParty p ON s.PartyID = p.PartyID
						inner join CFG_tblBranch b on b.BranchID = s.BranchID

                        UNION ALL

                        SELECT s.BranchID, b.BranchName,
                            s.TranID, s.TransactionID, s.TransactionDate AS TranDate, 'Tax Rule' AS Source,  d.TaxID AS SourceID, t.COAID,
                            d.CostCenterID AS CCID,cc.CostCenterName,  0 AS Debit, d.TaxAmount1 AS Credit,  '2' AS SEQ,  s.Remarks,  'Tax1' AS Details --add charges
		                    ,DocumentTypeID
                        FROM SC_tblDrCrHead s
                        INNER JOIN SC_tblDrCrDetail d ON s.TranID = d.TranID
	                    inner join GL_CostCenter cc on cc.CostCenterID = d.CostCenterID
                        INNER JOIN GEN_tblTaxDetail t 
                            ON d.TaxID = t.TaxID 
                           AND t.ApplyOn = 'T1' 
                           AND d.TaxAmount1 > 0
						   inner join CFG_tblBranch b on b.BranchID = s.BranchID
	                       union all 

	                       SELECT s.BranchID, b.BranchName,
                            s.TranID, s.TransactionID, s.TransactionDate AS TranDate, 'Tax Rule' AS Source,  d.TaxID AS SourceID, t.COAID,
                            d.CostCenterID AS CCID, cc.CostCenterName, 0 AS Debit, d.TaxAmount2 AS Credit,  '3' AS SEQ,  s.Remarks,  'Tax2' AS Details --add charges
		                    ,DocumentTypeID
                        FROM SC_tblDrCrHead s
                        INNER JOIN SC_tblDrCrDetail d ON s.TranID = d.TranID
	                    inner join GL_CostCenter cc on cc.CostCenterID = d.CostCenterID
                        INNER JOIN GEN_tblTaxDetail t 
                            ON d.TaxID = t.TaxID 
                           AND t.ApplyOn = 'T2' 
                           AND d.TaxAmount2 > 0
						   inner join CFG_tblBranch b on b.BranchID = s.BranchID
	                       union all
	                        SELECT s.BranchID, b.BranchName,
                            s.TranID, s.TransactionID, s.TransactionDate AS TranDate, 'Tax Rule' AS Source,  d.TaxID AS SourceID, t.COAID,
                            d.CostCenterID AS CCID, cc.CostCenterName, 0 AS Debit, d.TaxAmount3 AS Credit,  '3' AS SEQ,  s.Remarks,  'Tax3' AS Details --add charges
		                    ,DocumentTypeID
                        FROM SC_tblDrCrHead s
                        INNER JOIN SC_tblDrCrDetail d ON s.TranID = d.TranID
	                    inner join GL_CostCenter cc on cc.CostCenterID = d.CostCenterID
                        INNER JOIN GEN_tblTaxDetail t 
                            ON d.TaxID = t.TaxID 
                           AND t.ApplyOn = 'T3' 
                           AND d.TaxAmount3 > 0
						   inner join CFG_tblBranch b on b.BranchID = s.BranchID
	                       union all 

	                       SELECT s.BranchID, b.BranchName,
                            s.TranID, s.TransactionID, s.TransactionDate AS TranDate, 'Tax Rule' AS Source,  d.TaxID AS SourceID, t.COAID,
                            d.CostCenterID AS CCID, cc.CostCenterName, 0 AS Debit, d.TaxAmount4 AS Credit,  '3' AS SEQ,  s.Remarks,  'Tax4' AS Details --add charges
		                    ,DocumentTypeID
                        FROM SC_tblDrCrHead s
                        INNER JOIN SC_tblDrCrDetail d ON s.TranID = d.TranID
	                    inner join GL_CostCenter cc on cc.CostCenterID = d.CostCenterID
                        INNER JOIN GEN_tblTaxDetail t 
                            ON d.TaxID = t.TaxID 
                           AND t.ApplyOn = 'T4' 
                           AND d.TaxAmount4 > 0
						   inner join CFG_tblBranch b on b.BranchID = s.BranchID
	                       union all 

	                       SELECT s.BranchID, b.BranchName,s.TranID,s.TransactionID,s.TransactionDate As TranDate,'Item' As Source,
                     0  As SourceID, 0 As COAID,sd.CostCenterID As CCID,cc.CostCenterName,
                     0 As Debit,(sd.Amount) 
                     As Credit,
                    '4' as SEQ,s.Remarks,'Debit/Credit Note' As Details 
                    ,dt.DocumentTypeID
                    FROM SC_tblDrCrHead s
                    INNER JOIN SC_tblDrCrDetail sd ON s.TranID=sd.TranID 
                    --INNER JOIN SC_tblItem  i ON sd.ItemID=i.ItemID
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

        #region -------------------Debit Credit Note ------------------------
        public async Task<DebitCreditResult> GetDrCrEntries(int companyId, DrCrHeadFilter filter)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@CompanyId", companyId);
                parameters.Add("@TransactionID", filter.TransactionID);
                parameters.Add("@Type", filter.Type);
                parameters.Add("@Nature", filter.Nature);
                parameters.Add("@PostedTag", filter.PostedTag);
                parameters.Add("@PageNumber", filter.PageNumber);
                parameters.Add("@PageCount", filter.PageSize);
                parameters.Add("@TotalCount", dbType: DbType.Int32, direction: ParameterDirection.Output);

                using var multi = await db.QueryMultipleAsync("sp_SC_GetDrCrEntries", parameters, commandType: CommandType.StoredProcedure);
                var heads = multi.Read<SC_tblDrCrHead>().ToList();
                var details = multi.Read<SC_tblDrCrDetail>().ToList();

                foreach (var head in heads)
                {
                    head.SC_tblDrCrDetails = details.Where(d => d.TranID == head.TranID).ToList();
                }

                int totalCount = parameters.Get<int>("@TotalCount");

                return new DebitCreditResult
                {
                    DebitCreditList = heads,
                    TotalCount = totalCount
                };
            }
        }

        public SC_tblDrCrHead GetDrCrHeadById(long tranId)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@TranID", tranId);

                using var multi = db.QueryMultiple("sp_SC_GetDrCrEntryById", parameters, commandType: CommandType.StoredProcedure);
                var head = multi.ReadFirstOrDefault<SC_tblDrCrHead>();
                if (head != null)
                {
                    head.SC_tblDrCrDetails = multi.Read<SC_tblDrCrDetail>().ToList();
                }

                return head;
            }
        }

        public async Task<bool> InsertDrCrEntry(SC_tblDrCrHead head)
        {
            using (var db = new SqlConnection(GetConnectionString()))
            {
                await db.OpenAsync();

                using var transaction = db.BeginTransaction();
                try
                {
                    var headParams = PrepareHeadParams(head);
                    headParams.Add("@CreatedUserID", head.CreatedUserID);
                    await db.ExecuteScalarAsync<long>("sp_SC_InsertDrCrHead", headParams, transaction, commandType: CommandType.StoredProcedure);

                    foreach (var detail in head.SC_tblDrCrDetails)
                    {
                        List<CFG_tblCompanyConfig> config = await _comRepo.getCompanyConfigByType(null, "Tax", head.CompanyID);

                        if (config.Count > 0)
                        {
                            detail.TranID = head.TranID;
                            detail.CompanyID = head.CompanyID;
                            detail.BranchID = head.BranchID;
                            detail.TransactionID = head.TransactionID;

                            var detailParams = PrepareDetailParams(detail);
                            await db.ExecuteAsync("sp_SC_InsertDrCrDetail", detailParams, transaction, commandType: CommandType.StoredProcedure);
                        }
                    }
                    transaction.Commit();
                    db.Close();
                    return true;

                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    db.Close();
                    return false;
                }
            }
        }

        public async Task<bool> UpdateDrCrEntry(SC_tblDrCrHead head)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                db.Open();

                using var transaction = db.BeginTransaction();
                try
                {
                    var headParams = PrepareHeadParams(head);
                    headParams.Add("@ModifiedUserID", head.ModifiedUserID);
                    await db.ExecuteAsync("sp_SC_UpdateDrCrHead", headParams, transaction, commandType: CommandType.StoredProcedure);

                    foreach (var detail in head.SC_tblDrCrDetails)
                    {
                        var detailParams = PrepareDetailParams(detail);
                        if (detail.TranDtlID > 0)
                        {
                            await db.ExecuteAsync("sp_SC_UpdateDrCrDetail", detailParams, transaction, commandType: CommandType.StoredProcedure);
                        }
                        else
                        {
                            detail.TranID = head.TranID;
                            await db.ExecuteAsync("sp_SC_InsertDrCrDetail", detailParams, transaction, commandType: CommandType.StoredProcedure);
                        }
                    }

                    transaction.Commit();
                    return true;
                }
                catch (Exception Ex)
                {
                    transaction.Rollback();
                    return false;
                }
            }
        }

        public async Task<bool> DeleteDrCrEntry(long tranId)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@TranID", tranId);

                return db.Execute("sp_SC_DeleteDrCr", parameters, commandType: CommandType.StoredProcedure) > 0;
            }
        }

        #endregion

        #region ----------------Helper Methods---------------
        private DynamicParameters PrepareHeadParams(SC_tblDrCrHead head)
        {
            var p = new DynamicParameters();
            p.Add("@TranID", head.TranID);
            p.Add("@TransactionID", head.TransactionID);
            p.Add("@TransactionDate", head.TransactionDate);
            p.Add("@BranchID", head.BranchID);
            p.Add("@DivisionID", head.DivisionID);
            p.Add("@DocumentTypeID", head.DocumentTypeID);
            p.Add("@Type", head.Type);
            p.Add("@Nature", head.Nature);
            p.Add("@PartyID", head.PartyID);
            p.Add("@ReferenceNo", head.ReferenceNo);
            p.Add("@ReferenceDate", head.ReferenceDate);
            p.Add("@Remarks", head.Remarks);
            p.Add("@CurrencyID", head.CurrencyID);
            p.Add("@ExchangeRate", head.ExchangeRate);
            p.Add("@TotalAmount", head.TotalAmount);
            p.Add("@TotalBaseAmount", head.TotalBaseAmount);
            p.Add("@TotalTaxAmount1", head.TotalTaxAmount1);
            p.Add("@TotalTaxAmount2", head.TotalTaxAmount2);
            p.Add("@TotalTaxAmount3", head.TotalTaxAmount3);
            p.Add("@TotalTaxAmount4", head.TotalTaxAmount4);
            p.Add("@TotalTaxAmount5", head.TotalTaxAmount5);
            p.Add("@TotalNetAmount", head.TotalNetAmount);
            p.Add("@VoucherTranID", head.VoucherTranID);
            p.Add("@PostedTag", head.PostedTag);
            p.Add("@CompanyID", head.CompanyID);
            return p;
        }

        private DynamicParameters PrepareDetailParams(SC_tblDrCrDetail detail)
        {
            var p = new DynamicParameters();
            //p.Add("@TranID", detail.TranID);
            p.Add("@TranID", detail.TranID);
            p.Add("@TransactionID", detail.TransactionID);
            p.Add("@TransactionDate", detail.TransactionDate);
            p.Add("@BranchID", detail.BranchID);
            p.Add("@DivisionID", detail.DivisionID);
            p.Add("@ProjectID", detail.ProjectID);
            p.Add("@AccountID", detail.AccountID);
            p.Add("@CostCenterID", detail.CostCenterID);
            p.Add("@PartyID", detail.PartyID);
            p.Add("@Amount", detail.Amount);
            p.Add("@TaxID", detail.TaxID);
            p.Add("@TaxableAmount1", detail.TaxableAmount1);
            p.Add("@TaxRate1", detail.TaxRate1);
            p.Add("@TaxAmount1", detail.TaxAmount1);
            p.Add("@TaxableAmount2", detail.TaxableAmount2);
            p.Add("@TaxRate2", detail.TaxRate2);
            p.Add("@TaxAmount2", detail.TaxAmount2);
            p.Add("@TaxableAmount3", detail.TaxableAmount3);
            p.Add("@TaxRate3", detail.TaxRate3);
            p.Add("@TaxAmount3", detail.TaxAmount3);
            p.Add("@TaxableAmount4", detail.TaxableAmount4);
            p.Add("@TaxRate4", detail.TaxRate4);
            p.Add("@TaxAmount4", detail.TaxAmount4);
            p.Add("@TaxableAmount5", detail.TaxableAmount5);
            p.Add("@TaxRate5", detail.TaxRate5);
            p.Add("@TaxAmount5", detail.TaxAmount5);
            p.Add("@NetAmount", detail.NetAmount);
            p.Add("@CompanyID", detail.CompanyID);
            return p;
        }

        #endregion

        #region -----------------Debit Credit Note Uploader----------------------
        public ApiResponse ValidateData(DataTable dataTable)
        {
            ApiResponse response = new ApiResponse
            {
                StatusCode = 200,
                MessageStatus = "Success",
                Message = "Validation successful.",
                Data = ""
            };

            // 1. Identify required columns from SalesOrderDTO
            var requiredColumns = typeof(DebitCreditDTO)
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

            // 2. Check for missing or invalid values in required columns
            var rowsWithMissingValues = new List<string>();
            for (int i = 0; i < dataTable.Rows.Count; i++)
            {
                foreach (var col in requiredColumns)
                {
                    var actualCol = fileColumns.FirstOrDefault(f => string.Equals(f, col, StringComparison.OrdinalIgnoreCase));
                    if (actualCol == null) continue;

                    var value = dataTable.Rows[i][actualCol]?.ToString()?.Trim();

                    if (string.IsNullOrWhiteSpace(value))
                    {
                        rowsWithMissingValues.Add($"Row {i + 1}, Column '{actualCol}' is empty");
                        continue;
                    }

                    if ((actualCol.Equals("Quantity", StringComparison.OrdinalIgnoreCase) ||
                         actualCol.Equals("Rate", StringComparison.OrdinalIgnoreCase) ||
                         actualCol.Equals("Amount", StringComparison.OrdinalIgnoreCase)) &&
                        value == "0")
                    {
                        rowsWithMissingValues.Add($"Row {i + 1}, Column '{actualCol}' cannot be zero");
                    }
                }
            }

            if (rowsWithMissingValues.Any())
            {
                response.StatusCode = 400;
                response.MessageStatus = "Error";
                response.Message = "Required fields contain empty or invalid values.";
                response.Data = rowsWithMissingValues;
                return response;
            }

            // 3. Validate reference values by resolving names to IDs
            var nameResolutionErrors = new List<string>();
            int lineNumber = 0;

            foreach (DataRow row in dataTable.Rows)
            {
                lineNumber++;

                var fieldsToCheck = new[]
                {
                    "DocumentType", "BranchName", "PartyName", "CurrencyName", "ItemName", "CostCenter",
                    "ProjectName", "TaxName"
                };

                foreach (var columnName in fieldsToCheck)
                {
                    GetIdSafe(dataTable, row, columnName, lineNumber, nameResolutionErrors);
                }
            }

            if (nameResolutionErrors.Any())
            {
                response.StatusCode = 400;
                response.MessageStatus = "Error";
                response.Message = "Some lookup values do not exist.";
                response.Data = nameResolutionErrors.Distinct().ToList();
                return response;
            }

            return response;
        }
        private long GetIdSafe(DataTable table, DataRow row, string columnName, int lineNumber, List<string> errorList)
        {
            string name = row[columnName]?.ToString()?.Trim();
            int columnNumber = table.Columns.IndexOf(columnName) + 1; // 1-based index for error reporting

            if (string.IsNullOrEmpty(name) || name == "0")
                return 0;

            try
            {
                long id = 0;

                switch (columnName)
                {
                    case var col when col.Contains("DocumentType", StringComparison.OrdinalIgnoreCase):
                        id = _documentTypeRepository.GetDocumentTypeNameFromId(name);
                        if (id == 0) throw new Exception("Document Type not found");
                        return id;

                    case var col when col.Contains("BranchName", StringComparison.OrdinalIgnoreCase):
                        id = _branchRepo.GetBranchByName(name);
                        if (id == 0) throw new Exception("Branch not found");
                        return id;

                    case var col when col.Contains("PartyName", StringComparison.OrdinalIgnoreCase):
                        id = _partyRepo.GetPartyIdFromName(name);
                        if (id == 0) throw new Exception("Party Name not found");
                        return id;

                    case var col when col.Contains("PaymentTerm", StringComparison.OrdinalIgnoreCase):
                        id = _paymentTerm.GetPaymentTermByName(name);
                        if (id == 0) throw new Exception("Payment Term not found");
                        return id;

                    case var col when col.Contains("PaymentMode", StringComparison.OrdinalIgnoreCase):
                        id = _paymentMode.GetPaymentModeByName(name);
                        if (id == 0) throw new Exception("Payment Mode not found");
                        return id;

                    case var col when col.Contains("CurrencyName", StringComparison.OrdinalIgnoreCase):
                        id = _currRepo.GetCurrencyByName(name);
                        if (id == 0) throw new Exception("Currency not found");
                        return id;

                    case var col when col.Contains("ItemName", StringComparison.OrdinalIgnoreCase):
                        id = _itemRepo.GetItemIDFromName(name);
                        if (id == 0) throw new Exception("Item not found");
                        return id;

                    case var col when col.Contains("CostCenter", StringComparison.OrdinalIgnoreCase):
                        id = _costCenterRepo.GetCostCenterByName(name);
                        if (id == 0) throw new Exception("Cost Center not found");
                        return id;

                    case var col when col.Contains("ProjectName", StringComparison.OrdinalIgnoreCase):
                        id = _projectRepository.GetProjectByName(name);
                        if (id == 0) throw new Exception("Project not found");
                        return id;

                    case var col when col.Contains("TaxName", StringComparison.OrdinalIgnoreCase):
                        id = _taxRepo.getTaxByName(name, "SI");
                        if (id == 0) throw new Exception("Tax not found");
                        return id;

                    default:
                        throw new Exception("Unknown column for lookup");
                }
            }
            catch (Exception ex)
            {
                string rawValue = row[columnName]?.ToString() ?? "NULL";
                string errorMsg = $"[Row {lineNumber}, Col {columnNumber}] Column: '{columnName}', Value: '{rawValue}' → {ex.Message}";
                errorList.Add(errorMsg);
                Console.WriteLine(errorMsg);
                return 0;
            }
        }
        public async Task<ApiResponse> UploadDebitCreditNote(DataTable dataTable, int companyId, int userId)
        {
            ApiResponse response = new ApiResponse();
            try
            {
                var validationResults = new List<string>();
                response = ValidateData(dataTable);

                if (response != null && response.StatusCode != StatusCodes.Status200OK)
                {
                    return response;
                }

                var uniqueRows = dataTable.AsEnumerable()
                    .GroupBy(row => Convert.ToInt32(row["Sno"]))
                    .Select(group => group.First());

                DataTable uniqueSnoTable = uniqueRows.Any() ? uniqueRows.CopyToDataTable() : dataTable.Clone();

                foreach (DataRow row in uniqueSnoTable.Rows)
                {
                    long tranId = GetMaxID(TableNames.tblDrCrHead.TableName, TableNames.tblDrCrHead.PrimaryKey) + 1;

                    string transactionId = GenerateTransactionID(Convert.ToInt64(FeatureTable.PartyDebitCreditNote), companyId, DateTime.Now, 0, 0);

                    SC_tblDrCrHead head = new SC_tblDrCrHead
                    {
                        TranID = tranId,
                        TransactionID = transactionId,
                        TransactionDate = Convert.ToDateTime(row["TransactionDate"]),
                        BranchID = GetIdSafe(dataTable, row, "BranchName", 1, validationResults),
                        DivisionID = 0, // If needed
                        DocumentTypeID = GetIdSafe(dataTable, row, "DocumentType", 1, validationResults),
                        Nature = row["Nature"]?.ToString()?.Trim(),
                        Type = row["Type"]?.ToString()?.Trim(),
                        PartyID = GetIdSafe(dataTable, row, "PartyName", 1, validationResults),
                        ReferenceNo = row["RefNo"]?.ToString()?.Trim(),
                        ReferenceDate = string.IsNullOrWhiteSpace(row["RefDate"]?.ToString())
                                        ? (DateTime?)null
                                        : Convert.ToDateTime(row["RefDate"]),
                        Remarks = row["Remarks"]?.ToString()?.Trim(),
                        CurrencyID = GetIdSafe(dataTable, row, "CurrencyName", 1, validationResults),
                        ExchangeRate = Convert.ToDouble(row["ExchangeRate"] ?? "1"),
                        TotalAmount = Convert.ToDouble(row["TotalAmount"] ?? "0"),
                        TotalBaseAmount = Convert.ToDouble(row["TotalBaseAmount"] ?? "0"),
                        TotalTaxAmount1 = Convert.ToDouble(row["TotalTaxAmount1"] ?? "0"),
                        TotalTaxAmount2 = Convert.ToDouble(row["TotalTaxAmount2"] ?? "0"),
                        TotalTaxAmount3 = Convert.ToDouble(row["TotalTaxAmount3"] ?? "0"),
                        TotalTaxAmount4 = Convert.ToDouble(row["TotalTaxAmount4"] ?? "0"),
                        TotalTaxAmount5 = Convert.ToDouble(row["TotalTaxAmount5"] ?? "0"),
                        TotalNetAmount = Convert.ToDouble(row["TotalNetAmount"] ?? "0"),
                        RemainingAmount = Convert.ToDouble(row["RemainingAmount"] ?? "0"),
                        VoucherTranID = 0,
                        PostedTag = false,
                        CreatedDate = DateTime.Now,
                        CreatedUserID = userId,
                        ModifiedDate = DateTime.Now,
                        ModifiedUserID = userId,
                        CompanyID = companyId
                    };

                    using (var connection = new SqlConnection(GetConnectionString()))
                    {
                        connection.Open();

                        // Insert Head
                        var headParams = PrepareHeadParams(head);
                        await connection.ExecuteAsync("sp_SC_InsertDrCrHead", headParams, commandType: CommandType.StoredProcedure);

                        // Insert Detail Rows
                        var details = dataTable.Select("Sno = " + row["Sno"]);
                        foreach (var detailRow in details)
                        {
                            SC_tblDrCrDetail detail = new SC_tblDrCrDetail
                            {
                                TranID = tranId,
                                TransactionID = transactionId,
                                TransactionDate = head.TransactionDate,
                                BranchID = head.BranchID,
                                DivisionID = 0,
                                ProjectID = GetIdSafe(dataTable, detailRow, "ProjectName", 1, validationResults),
                                AccountID = GetIdSafe(dataTable, detailRow, "AccountName", 1, validationResults),
                                CostCenterID = GetIdSafe(dataTable, detailRow, "CostCenter", 1, validationResults),
                                PartyID = head.PartyID,
                                Amount = Convert.ToDouble(detailRow["Amount"] ?? "0"),
                                TaxID = GetIdSafe(dataTable, detailRow, "TaxName", 1, validationResults),
                                TaxableAmount1 = Convert.ToDouble(detailRow["TaxableAmount1"] ?? "0"),
                                TaxRate1 = Convert.ToDouble(detailRow["TaxRate1"] ?? "0"),
                                TaxAmount1 = Convert.ToDouble(detailRow["TaxAmount1"] ?? "0"),
                                TaxableAmount2 = Convert.ToDouble(detailRow["TaxableAmount2"] ?? "0"),
                                TaxRate2 = Convert.ToDouble(detailRow["TaxRate2"] ?? "0"),
                                TaxAmount2 = Convert.ToDouble(detailRow["TaxAmount2"] ?? "0"),
                                TaxableAmount3 = Convert.ToDouble(detailRow["TaxableAmount3"] ?? "0"),
                                TaxRate3 = Convert.ToDouble(detailRow["TaxRate3"] ?? "0"),
                                TaxAmount3 = Convert.ToDouble(detailRow["TaxAmount3"] ?? "0"),
                                TaxableAmount4 = Convert.ToDouble(detailRow["TaxableAmount4"] ?? "0"),
                                TaxRate4 = Convert.ToDouble(detailRow["TaxRate4"] ?? "0"),
                                TaxAmount4 = Convert.ToDouble(detailRow["TaxAmount4"] ?? "0"),
                                TaxableAmount5 = Convert.ToDouble(detailRow["TaxableAmount5"] ?? "0"),
                                TaxRate5 = Convert.ToDouble(detailRow["TaxRate5"] ?? "0"),
                                TaxAmount5 = Convert.ToDouble(detailRow["TaxAmount5"] ?? "0"),
                                NetAmount = Convert.ToDouble(detailRow["NetAmount"] ?? "0"),
                                CompanyID = companyId
                            };

                            var detailParams = PrepareDetailParams(detail);
                            await connection.ExecuteAsync("sp_SC_InsertDrCrDetail", detailParams, commandType: CommandType.StoredProcedure);
                        }
                    }
                }

                response.MessageStatus = "Success";
                response.StatusCode = 200;
                response.Message = "Dr/Cr Invoices imported successfully.";
                return response;
            }
            catch (Exception ex)
            {
                response.MessageStatus = "Error";
                response.StatusCode = 500;
                response.Message = ex.Message;
                return response;
            }
        }
        #endregion
    }
}