using System.Data;
using System.Data.Entity;
using System.Globalization;
using System.Threading.Tasks;
using BL_DLL.Controller.Configuration;
using BL_DLL.General;
using Dapper;
using DocumentFormat.OpenXml.Wordprocessing;
using DocumentFormat.OpenXml.InkML;
using DocumentFormat.OpenXml.Spreadsheet;
using ERP_BLL.Classes;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using MODELS_DLL.Data;
using MODELS_DLL.Models;
using static ERP_BLL.Classes.clsGeneralFunction;
using BL_DLL.GeneralRepo;
using BL_DLL.GeneralFunctions;
using static Org.BouncyCastle.Asn1.Cmp.Challenge;
using MODELS_DLL.Models.WorkFlow;


namespace BL_DLL.Controller.GeneralLedger
{
    public class VoucherRepository
    {
        private readonly SqlConnection _con;
        private readonly clsGeneralFunction objgeneral;
        private readonly BranchRepository branchRepository;
        private readonly CurrencyRepository currencyRepository;
        private readonly ProjectRepository projectRepository;
        private readonly CostCenterRepository costCenterRepository;
        private readonly ChartOfAccountRepository coaRepository;
        private readonly clsEncryption _clsEncryption;
        private readonly IConfiguration _configuration;
        private readonly Email _email;
        private readonly GeneralRepository _generalRepository;


        public VoucherRepository(clsGeneralFunction general,
            IHttpContextAccessor httpContextAccessor, BranchRepository _branchRepository, CurrencyRepository _currencyRepository,
            ProjectRepository _projectRepository, CostCenterRepository _costCenterRepository, ChartOfAccountRepository _coaRepository, clsEncryption clsEncryption, IConfiguration configuration, Email email)
        {
            objgeneral = general;
            _con = new SqlConnection(GetConnectionString());
            branchRepository = _branchRepository;
            currencyRepository = _currencyRepository;
            projectRepository = _projectRepository;
            costCenterRepository = _costCenterRepository;
            coaRepository = _coaRepository;
            _clsEncryption = clsEncryption;
            _configuration = configuration;
            _email = email;
            _generalRepository = new GeneralRepository(configuration, objgeneral, clsEncryption, email);

        }
        public async Task<bool> DeleteVoucher(long tranId)
        {
            using (var db = new SqlConnection(GetConnectionString()))
            {
                await db.OpenAsync();

                using (var transaction = db.BeginTransaction())
                {
                    try
                    {
                        // Delete voucher details
                        await db.ExecuteAsync("sp_DeleteVoucherDetails",
                            new { TranID = tranId },
                            transaction,
                            commandType: CommandType.StoredProcedure);

                        // Delete voucher head
                        int affectedRows = await db.ExecuteAsync("sp_DeleteVoucherHead",
                            new { TranID = tranId },
                            transaction,
                            commandType: CommandType.StoredProcedure);

                        transaction.Commit();

                        return affectedRows > 0;
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        public async Task<bool> DeleteVoucherDetail(long tranDtlId)
        {
            using (var db = new SqlConnection(GetConnectionString()))
            {
                int affectedRows = await db.ExecuteAsync(
                    "sp_DeleteVoucherDetail",
                    new { TranDtlID = tranDtlId },
                    commandType: CommandType.StoredProcedure);

                return affectedRows > 0;
            }
        }
        #region ----------------Voucher Entry---------------------

        public async Task<VoucherResult> getVouchers(VoucherHeadFilter filter, int companyId)
        {
            using var db = new SqlConnection(GetConnectionString());
            await db.OpenAsync();

            var parameters = new DynamicParameters();
            parameters.Add("@CompanyID", companyId);
            parameters.Add("@StartDate", filter.StartDate);
            parameters.Add("@EndDate", filter.EndDate);
            parameters.Add("@VoucherID", string.IsNullOrEmpty(filter.VoucherID) ? null : filter.VoucherID);
            parameters.Add("@VoucherTypeID", filter.VoucherTypeID);
            parameters.Add("@ApprovalStatus", string.IsNullOrEmpty(filter.ApprovalStatus) ? null : filter.ApprovalStatus);
            parameters.Add("@EntryType", filter.EntryType);
            parameters.Add("@TotalDebit", filter.TotalDebit);
            parameters.Add("@TotalCredit", filter.TotalCredit);
            parameters.Add("@PageNumber", filter.PageNumber);
            parameters.Add("@PageSize", filter.PageSize);
            parameters.Add("@TotalCount", dbType: DbType.Int32, direction: ParameterDirection.Output);

            var result = await db.QueryMultipleAsync("sp_GetVouchers", parameters, commandType: CommandType.StoredProcedure);

            var voucherHeads = (await result.ReadAsync<GL_tblVoucherHead>()).ToList();
            var voucherDetails = (await result.ReadAsync<GL_tblVoucherDetail>()).ToList();

            var voucherHeadsDict = voucherHeads.ToDictionary(vh => vh.TranID);

            foreach (var detail in voucherDetails)
            {
                if (voucherHeadsDict.TryGetValue(detail.TranID, out var head))
                {
                    head.GL_tblVoucherDetails ??= new List<GL_tblVoucherDetail>();
                    head.GL_tblVoucherDetails.Add(detail);
                }
            }

            int totalCount = parameters.Get<int>("@TotalCount");

            return new VoucherResult
            {
                Voucher = voucherHeads,
                TotalCount = totalCount
            };
        }

        public class VoucherResult
        {
            public List<GL_tblVoucherHead> Voucher { get; set; }
            public int TotalCount { get; set; }
        }

        public async Task<List<GL_tblVoucherHead>> getVouchersByBranchId(long branchId, long companyId, DateTime closingDate)
        {
            using var db = new SqlConnection(GetConnectionString());
            await db.OpenAsync();

            var lookup = new Dictionary<int, GL_tblVoucherHead>();

            var sql = @"EXEC sp_GetVouchersByBranchId @BranchId, @CompanyID, @ClosingDate";

            var result = await db.QueryMultipleAsync(sql, new { BranchId = branchId, CompanyID = companyId, ClosingDate = closingDate });

            // Read voucher heads
            var voucherHeads = (await result.ReadAsync<GL_tblVoucherHead>()).ToList();

            // Read voucher details
            var voucherDetails = (await result.ReadAsync<GL_tblVoucherDetail>()).ToList();

            // Map details to respective heads
            var voucherHeadsDict = voucherHeads.ToDictionary(vh => vh.TranID);

            foreach (var detail in voucherDetails)
            {
                if (voucherHeadsDict.TryGetValue(detail.TranID, out var head))
                {
                    if (head.GL_tblVoucherDetails == null)
                        head.GL_tblVoucherDetails = new List<GL_tblVoucherDetail>();

                    head.GL_tblVoucherDetails.Add(detail);
                }
            }

            return voucherHeads;
        }
        public async Task<List<GL_tblVoucherHead>> getVouchersByCostCenterId(long costCenterId, long branchId, long companyId, DateTime closingDate)
        {
            using var db = new SqlConnection(GetConnectionString());
            await db.OpenAsync();

            var lookup = new Dictionary<int, GL_tblVoucherHead>();

            var sql = @"EXEC sp_GetVouchersByCostCenterId @BranchId, @CostCenterId, @CompanyID, @ClosingDate";

            var result = await db.QueryMultipleAsync(sql, new { BranchId = branchId, CostCenterId = costCenterId, CompanyID = companyId, ClosingDate = closingDate });

            // Read voucher heads
            var voucherHeads = (await result.ReadAsync<GL_tblVoucherHead>()).ToList();

            // Read voucher details
            var voucherDetails = (await result.ReadAsync<GL_tblVoucherDetail>()).ToList();

            // Map details to respective heads
            var voucherHeadsDict = voucherHeads.ToDictionary(vh => vh.TranID);

            foreach (var detail in voucherDetails)
            {
                if (voucherHeadsDict.TryGetValue(detail.TranID, out var head))
                {
                    if (head.GL_tblVoucherDetails == null)
                        head.GL_tblVoucherDetails = new List<GL_tblVoucherDetail>();

                    head.GL_tblVoucherDetails.Add(detail);
                }
            }

            return voucherHeads;
        }
        public async Task<List<GL_tblVoucherHead>> getVouchersByVoucherTypeId(long voucherTypeId, int companyId, int userId)
        {
            using var db = new SqlConnection(GetConnectionString());
            await db.OpenAsync();

            var lookup = new Dictionary<int, GL_tblVoucherHead>();

            var sql = @"EXEC sp_GetVouchersByVoucherTypeId @CompanyID, @VoucherTypeId, @UserId";

            var result = await db.QueryMultipleAsync(sql, new { CompanyID = companyId, VoucherTypeId = voucherTypeId, UserId = userId });

            // Read voucher heads
            var voucherHeads = (await result.ReadAsync<GL_tblVoucherHead>()).ToList();

            // Read voucher details
            var voucherDetails = (await result.ReadAsync<GL_tblVoucherDetail>()).ToList();

            // Map details to respective heads
            var voucherHeadsDict = voucherHeads.ToDictionary(vh => vh.TranID);

            foreach (var detail in voucherDetails)
            {
                if (voucherHeadsDict.TryGetValue(detail.TranID, out var head))
                {
                    if (head.GL_tblVoucherDetails == null)
                        head.GL_tblVoucherDetails = new List<GL_tblVoucherDetail>();

                    head.GL_tblVoucherDetails.Add(detail);
                }
            }

            return voucherHeads;
        }

        public async Task<GL_tblVoucherHead?> getVoucherById(string entryType, int companyId, long voucherId)
        {
            using var db = new SqlConnection(GetConnectionString());
            await db.OpenAsync();

            var sql = "sp_GetVoucherById";

            using var multi = await db.QueryMultipleAsync(sql,
                new { EntryType = entryType, CompanyID = companyId, VoucherID = voucherId },
                commandType: CommandType.StoredProcedure);

            var voucherHead = await multi.ReadFirstOrDefaultAsync<GL_tblVoucherHead>();

            if (voucherHead != null)
            {
                var details = (await multi.ReadAsync<GL_tblVoucherDetail>()).ToList();
                voucherHead.GL_tblVoucherDetails = details;
            }

            return voucherHead;
        }

        public async Task<GL_tblVoucherHead> getVoucherByVoucherId(long voucherId)
        {
            using var db = new SqlConnection(GetConnectionString());
            await db.OpenAsync();

            var voucher = (await db.QueryMultipleAsync("sp_GetVoucherByVoucherId",
                        new { VoucherID = voucherId },
                        commandType: CommandType.StoredProcedure));
            var voucherHead = await voucher.ReadFirstOrDefaultAsync<GL_tblVoucherHead>();

            if (voucherHead != null)
            {
                var details = (await voucher.ReadAsync<GL_tblVoucherDetail>()).ToList();
                voucherHead.GL_tblVoucherDetails = details;
            }
            return voucherHead;
        }
        public async Task<string> CreateVoucherEntryWithDetails(GL_tblVoucherHead dto)
        {
            string pStatus = GetDefaultOneValue<string>(GetOneValue("CFG_tblCompanyConfig With (NOLOCK)", "ConfigValue", $"Where CompanyID = {dto.CompanyID} AND ConfigName = 'DefaultApprovalStatus'"));
            long tranid = dto.TranID;
            string newVoucherID = dto.VoucherID;
            if (dto.TranID == 0)
            {
                tranid = GetMaxID(TableNames.VoucherHead.TableName, TableNames.VoucherHead.PrimaryKey);

                newVoucherID = GenerateTransactionID(
                    Convert.ToInt64(FeatureTable.VoucherHead),
                    dto.CompanyID,
                    Convert.ToDateTime(dto.VoucherDate),
                    dto.VoucherTypeID,
                    0
                );
            }
            using var db = new SqlConnection(GetConnectionString());
            await db.OpenAsync();

            using var transaction = db.BeginTransaction();
            try
            {
                // Insert Voucher Head
                var headParams = new DynamicParameters();
                headParams.Add("@TranID", tranid);
                headParams.Add("@BranchID", dto.BranchID);
                headParams.Add("@DivisionID", dto.DivisionID);
                headParams.Add("@VoucherTypeID", dto.VoucherTypeID);
                headParams.Add("@VoucherID", newVoucherID);
                headParams.Add("@VoucherDate", dto.VoucherDate);
                headParams.Add("@EntryType", dto.EntryType);
                headParams.Add("@ApprovalStatus", dto.ApprovalStatus);
                headParams.Add("@CurrencyID", dto.CurrencyID);
                headParams.Add("@TotalDebit", dto.TotalDebit);
                headParams.Add("@TotalCredit", dto.TotalCredit);
                headParams.Add("@TotalBaseDebit", dto.TotalBaseDebit);
                headParams.Add("@TotalBaseCredit", dto.TotalBaseCredit);
                headParams.Add("@Remarks", dto.Remarks);
                headParams.Add("@ReferenceNo", dto.ReferenceNo);
                headParams.Add("@ReferenceDate", dto.ReferenceDate);
                headParams.Add("@CreatedUserID", dto.CreatedUserID);
                headParams.Add("@CreatedDate", DateTime.UtcNow);
                headParams.Add("@Source", dto.Source);
                headParams.Add("@ExchangeRate", dto.ExchangeRate);
                headParams.Add("@CompanyID", dto.CompanyID);
                headParams.Add("@WorkFlowID", dto.WorkFlowID);


                await db.ExecuteAsync("sp_InsertVoucherHead", headParams, transaction, commandType: CommandType.StoredProcedure);

                // Insert Voucher Details
                foreach (var detailDto in dto.GL_tblVoucherDetails)
                {
                    var detailParams = new DynamicParameters();
                    detailParams.Add("@TranID", tranid);  // Important: Use the new TranID here
                    detailParams.Add("@BranchID", detailDto.BranchID);
                    detailParams.Add("@AccountID", detailDto.AccountID);
                    detailParams.Add("@CostCenterID", detailDto.CostCenterID);
                    detailParams.Add("@ProjectID", detailDto.ProjectID);
                    detailParams.Add("@Debit", detailDto.Debit);
                    detailParams.Add("@Credit", detailDto.Credit);
                    detailParams.Add("@BaseDebitAmount", detailDto.BaseDebitAmount);
                    detailParams.Add("@BaseCreditAmount", detailDto.BaseCreditAmount);
                    detailParams.Add("@ChequeNo", detailDto.ChequeNo);
                    detailParams.Add("@ChequeDate", detailDto.ChequeDate);
                    detailParams.Add("@BankStatus", detailDto.BankStatus);
                    detailParams.Add("@Narration", detailDto.Narration);
                    detailParams.Add("@HeaderRow", detailDto.HeaderRow);
                    detailParams.Add("@SortIndex", detailDto.SortIndex);
                    detailParams.Add("@CompanyID", dto.CompanyID);
                    detailParams.Add("@BeneficiaryID", detailDto.BeneficiaryID);

                    await db.ExecuteAsync("sp_InsertVoucherDetail", detailParams, transaction, commandType: CommandType.StoredProcedure);
                }

                //WorkFlow Process Working 
                bool isWF = GetDefaultOneValue<bool>(GetOneValue("CFG_tblCompanyConfig With (NOLOCK)", "ConfigValue", $"Where CompanyID = {dto.CompanyID} AND ConfigName = 'IsShowWorkFlow'"));
                List<EmailSchema> pEmailToUsers = new List<EmailSchema>();
                if (isWF)
                {
                    clsWorkFlowUtility clsWFUtility = new clsWorkFlowUtility(_configuration, _clsEncryption, objgeneral);
                    long autoTranID = GetMaxID(TableNames.WFTransaction.TableName, TableNames.WFTransaction.PrimaryKey);
                    long pWorkFlowID = dto.WorkFlowID;
                    long pCompanyID = dto.CompanyID;
                    long pUserID = dto.CreatedUserID;

                    if (pStatus == "Submitted")
                    {
                        // 🔹 Initiate Workflow
                        var wfParams = new Dictionary<string, string> { { "Status", pStatus } };

                        //clsWFUtility.WFInitiateApproval(db, transaction, autoID, autoID, tranid, pWorkFlowID, pCompanyID, pUserID, pUserID, pStatus, companyUnitID, wfParams);
                        clsWFUtility.WFInitiateApproval(db, transaction, tranid, autoTranID, newVoucherID, pWorkFlowID, pCompanyID, pUserID, pUserID, pStatus, dto.BranchID, wfParams);

                        // 🔹 Generate Email Schema
                        pEmailToUsers = clsWFUtility.SetEmailSchema();

                        // 🔹 Fill Email Table
                        //clsWFUtility.BuildEmailWF(db, transaction, autoID, tranID, status, userID, dtEmail, companyID, workflowID);
                        clsWFUtility.BuildEmailWF(db, transaction, tranid, newVoucherID, pStatus, pUserID, pEmailToUsers, pCompanyID, pWorkFlowID);

                        // 🔹 Send Emails
                        if (pEmailToUsers.Count > 0)
                        {
                            clsWFUtility.EmailTask(db, transaction, tranid, pEmailToUsers, pUserID, pCompanyID);
                        }
                    }

                    // 🔹 Update Status in Header Table
                    if (pWorkFlowID > 0)
                    {
                        _generalRepository.UpdateStatus(db, transaction, "GL_tblVoucherHead", tranid, pStatus);
                    }
                }
                //WorkFlow Process Working 
                transaction.Commit();

                //Sending Email Performing
                if (pStatus.Equals("Submitted") && isWF && pEmailToUsers.Count() > 0)
                {
                    foreach (var email in pEmailToUsers)
                    {
                        _email.SendEmail(email.Recepient, email.EmailSubject, email.EmailText, email.FromEmail, true);
                    }
                }
                //Sending Email Performing

                return AppMessages.Insert;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public async Task<string> UpdateVoucherWithDetails(GL_tblVoucherHead dto)
        {
            using (var db = new SqlConnection(GetConnectionString()))
            {
                await db.OpenAsync();

                using var transaction = db.BeginTransaction();

                try
                {
                    // Update voucher head (same as before)
                    var headParams = new DynamicParameters();
                    headParams.Add("@TranID", dto.TranID);
                    headParams.Add("@BranchID", dto.BranchID);
                    headParams.Add("@DivisionID", dto.DivisionID);
                    headParams.Add("@VoucherTypeID", dto.VoucherTypeID);
                    headParams.Add("@VoucherDate", dto.VoucherDate);
                    headParams.Add("@EntryType", dto.EntryType);
                    headParams.Add("@ApprovalStatus", dto.ApprovalStatus);
                    headParams.Add("@CurrencyID", dto.CurrencyID);
                    headParams.Add("@TotalDebit", dto.TotalDebit);
                    headParams.Add("@TotalCredit", dto.TotalCredit);
                    headParams.Add("@TotalBaseDebit", dto.TotalBaseDebit);
                    headParams.Add("@TotalBaseCredit", dto.TotalBaseCredit);
                    headParams.Add("@Remarks", dto.Remarks);
                    headParams.Add("@ReferenceNo", dto.ReferenceNo);
                    headParams.Add("@ReferenceDate", dto.ReferenceDate);
                    headParams.Add("@ModifiedDate", DateTime.UtcNow);
                    headParams.Add("@ModifiedUserID", dto.ModifiedUserID);
                    headParams.Add("@Source", dto.Source);
                    headParams.Add("@CompanyID", dto.CompanyID);


                    await db.ExecuteAsync("sp_UpdateVoucherHead", headParams, transaction, commandType: CommandType.StoredProcedure);

                    // Delete all existing voucher details for this TranID
                    await db.ExecuteAsync("sp_DeleteVoucherDetailsByTranID",
                        new { TranID = dto.TranID },
                        transaction,
                        commandType: CommandType.StoredProcedure);

                    // Insert all new voucher details
                    foreach (var detailDto in dto.GL_tblVoucherDetails)
                    {
                        var detailParams = new DynamicParameters();
                        detailParams.Add("@TranID", dto.TranID);
                        detailParams.Add("@BranchID", detailDto.BranchID);
                        detailParams.Add("@AccountID", detailDto.AccountID);
                        detailParams.Add("@CostCenterID", detailDto.CostCenterID);
                        detailParams.Add("@ProjectID", detailDto.ProjectID);
                        detailParams.Add("@Debit", detailDto.Debit);
                        detailParams.Add("@Credit", detailDto.Credit);
                        detailParams.Add("@BaseDebitAmount", detailDto.BaseDebitAmount);
                        detailParams.Add("@BaseCreditAmount", detailDto.BaseCreditAmount);
                        detailParams.Add("@ChequeNo", detailDto.ChequeNo);
                        detailParams.Add("@ChequeDate", detailDto.ChequeDate);
                        detailParams.Add("@BankStatus", detailDto.BankStatus);
                        detailParams.Add("@Narration", detailDto.Narration);
                        detailParams.Add("@HeaderRow", detailDto.HeaderRow);
                        detailParams.Add("@SortIndex", detailDto.SortIndex);
                        detailParams.Add("@CompanyID", dto.CompanyID);
                        detailParams.Add("@BeneficiaryID", detailDto.BeneficiaryID);

                        await db.ExecuteAsync("sp_InsertVoucherDetail", detailParams, transaction, commandType: CommandType.StoredProcedure);
                    }

                    await transaction.CommitAsync();

                    return "Voucher updated successfully";
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();
                    // Log error as needed
                    return $"Error updating voucher: {ex.Message}";
                }
            }
        }

        public async Task<ApiResponse> UploadVoucherData(DataTable dataTable, int companyId, long userId)
        {

            ApiResponse response = new ApiResponse();

            try
            {
                List<VoucherImportDTO> listOfVouchers = new List<VoucherImportDTO>();


                // Dictionary to store validation results
                var validationResults = new List<string>();
                bool isValid = false;

                // Validate each row in the DataTable
                foreach (DataRow dr in dataTable.Rows)
                {
                    var voucherType = await GetVoucherTypeByName(dr["VoucherType"].ToString());
                    if (voucherType == null)
                    {
                        ValidateExistance(validationResults, dr["VoucherType"].ToString());
                    }
                    var branch = branchRepository.GetBranchByName(dr["Branch"].ToString());
                    if (branch == null)
                    {
                        ValidateExistance(validationResults, dr["Branch"].ToString());
                    }
                    var currency = currencyRepository.GetCurrencyByName(dr["Currency"].ToString());
                    if (currency == null)
                    {
                        ValidateExistance(validationResults, dr["Currency"].ToString());
                    }
                    var account = await coaRepository.GetAccountByName(dr["AccountName"].ToString());
                    if (account == null)
                    {
                        ValidateExistance(validationResults, dr["AccountName"].ToString());

                    }
                    else
                    {
                        if (account.AccountType != "D")
                        {
                            validationResults.Add(dr["AccountName"] + " is not detail account.");
                        }
                    }

                    var costCenter = costCenterRepository.GetCostCenterByName(dr["CostCenterName"].ToString());
                    if (costCenter == null)
                    {
                        ValidateExistance(validationResults, dr["CostCenterName"].ToString());
                    }
                    var project = projectRepository.GetProjectByName(dr["Project"].ToString());
                    if (project == null)
                    {
                        ValidateExistance(validationResults, dr["Project"].ToString());
                    }
                    // Check the voucher date format 
                    isValid = objgeneral.IsValidDate(dr["VoucherDate"].ToString());
                    if (isValid == false)
                    {
                        validationResults.Add(dr["VoucherDate"] + " is not correct date time format.");
                    }

                    if (validationResults.Count > 0)
                    {
                        response.MessageStatus = "Validation";
                        response.StatusCode = StatusCodes.Status400BadRequest;
                        response.Data = null;
                        response.Message = string.Join(", ", validationResults);

                        return response;
                    }

                    var dto = new VoucherImportDTO
                    {
                        Source = "GL",
                        EntryType = voucherType.EntryType,
                        VoucherNo = dr["VoucherNo"]?.ToString() ?? string.Empty,
                        VoucherDate = DateTime.ParseExact(dr["VoucherDate"]?.ToString(), "dd/MM/yyyy", CultureInfo.InvariantCulture),
                        VoucherTypeID = voucherType.VoucherTypeID,
                        VoucherTypeName = dr["VoucherType"]?.ToString() ?? string.Empty,
                        BranchID = branch,
                        BranchName = dr["Branch"]?.ToString() ?? string.Empty,
                        RefNo = dr["RefNo"]?.ToString() ?? string.Empty,
                        RefDate = DateTime.ParseExact(dr["RefDate"]?.ToString(), "dd/MM/yyyy", CultureInfo.InvariantCulture),
                        CurrencyID = currency,
                        CurrencyName = dr["Currency"]?.ToString() ?? string.Empty,
                        ExchangeRate = dr["ExchangeRate"] != DBNull.Value ? Convert.ToSingle(dr["ExchangeRate"]) : 0f,
                        Remarks = dr["Remarks"]?.ToString() ?? string.Empty,
                        AccountID = account.AccountID,
                        AccountName = dr["AccountName"]?.ToString() ?? string.Empty,
                        CostCenterID = costCenter,
                        CostCenterName = dr["CostCenterName"]?.ToString() ?? string.Empty,
                        ProjectID = project,
                        ProjectName = dr["Project"]?.ToString() ?? string.Empty,
                        Narration = dr["Narration"]?.ToString() ?? string.Empty,
                        Debit = dr["Debit"] != DBNull.Value ? Convert.ToSingle(dr["Debit"]) : 0f,
                        Credit = dr["Credit"] != DBNull.Value ? Convert.ToSingle(dr["Credit"]) : 0f,
                        BankStatus = "P",
                        ChequeNo = dr["ChequeNo"]?.ToString() ?? string.Empty,
                        ChequeDate = dr["ChequeDate"]?.ToString() ?? string.Empty,
                    };
                    dto.BaseDebit = (dto.ExchangeRate ?? 1f) * (dto.Debit ?? 0f);
                    dto.BaseCredit = (dto.ExchangeRate ?? 1f) * (dto.Credit ?? 0f);

                    if (voucherType.EntryType == "PR" && voucherType.VoucherCategory == "PV" || voucherType.VoucherCategory == "RV")
                    {
                        dto.HeaderRow = true;
                    }
                    else
                    {
                        dto.HeaderRow = false;
                    }

                    listOfVouchers.Add(dto);

                }
                ValidateEquality(dataTable, validationResults);

                if (validationResults.Count > 0)
                {
                    response.MessageStatus = "Validation";
                    response.StatusCode = StatusCodes.Status400BadRequest;
                    response.Data = null;
                    response.Message = string.Join(", ", validationResults);

                    return response;
                }
                string result = await UploadVoucher(listOfVouchers, companyId, userId);
                if (result == AppMessages.Insert)
                {
                    response.Message = result;
                    response.MessageStatus = "Import";
                    response.StatusCode = StatusCodes.Status201Created;
                }
                else
                {
                    response.Message = result;
                    response.MessageStatus = AppMessages.ValidationError;
                    response.StatusCode = StatusCodes.Status400BadRequest;
                }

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

        private void ValidateEquality(DataTable dataTable, List<string> validationResults)
        {
            // Check total debit should be equal to total credit of that account
            //var voucherNos = dataTable.AsEnumerable()
            //   .Select(r => r.Field<string>("VoucherNo"))
            //   .Distinct();

            var voucherNos = dataTable.AsEnumerable()
    .Select(r => r["VoucherNo"].ToString())
    .Where(v => !string.IsNullOrWhiteSpace(v))
    .Distinct()
    .ToList();
            foreach (var voucherNo in voucherNos)
            {
                bool isBalanced = IsAccountBalanced(dataTable, voucherNo);

                if (isBalanced == false)
                {
                    validationResults.Add("Total debit and credit of " + voucherNo + " is not equal.");
                }
            }

        }

        public async Task<string> UploadVoucher(List<VoucherImportDTO> listOfVouchers, int companyId, long userId)
        {
            if (listOfVouchers == null || !listOfVouchers.Any())
                return "";

            var groupedVouchers = listOfVouchers.GroupBy(t => t.VoucherNo).ToList();

            using (var db = new SqlConnection(GetConnectionString()))
            {
                await db.OpenAsync();

                foreach (var group in groupedVouchers)
                {
                    var firstVoucher = group.First();
                    long tranid = GetMaxID(TableNames.VoucherHead.TableName, TableNames.VoucherHead.PrimaryKey);
                    // Prepare parameters for voucher head SP
                    var headParams = new DynamicParameters();
                    headParams.Add("@BranchID", firstVoucher.BranchID);
                    headParams.Add("@DivisionID", 0);
                    headParams.Add("@VoucherTypeID", firstVoucher.VoucherTypeID);
                    headParams.Add("@VoucherID", GenerateTransactionID(Convert.ToInt64(FeatureTable.VoucherHead), companyId, firstVoucher.VoucherDate, firstVoucher.VoucherTypeID, 0));
                    headParams.Add("@VoucherDate", firstVoucher.VoucherDate);
                    headParams.Add("@EntryType", firstVoucher.EntryType);
                    headParams.Add("@ApprovalStatus", "Submitted");
                    headParams.Add("@CurrencyID", firstVoucher.CurrencyID);
                    headParams.Add("@TotalDebit", group.Sum(v => v.Debit));
                    headParams.Add("@TotalCredit", group.Sum(v => v.Credit));
                    headParams.Add("@TotalBaseDebit", group.Sum(v => v.BaseDebit));
                    headParams.Add("@TotalBaseCredit", group.Sum(v => v.BaseCredit));
                    headParams.Add("@Remarks", firstVoucher.Remarks);
                    headParams.Add("@ReferenceNo", firstVoucher.RefNo);
                    headParams.Add("@ReferenceDate", firstVoucher.RefDate);
                    headParams.Add("@CreatedUserID", userId);
                    headParams.Add("@CreatedDate", DateTime.UtcNow);
                    headParams.Add("@Source", firstVoucher.Source);
                    headParams.Add("@ExchangeRate", firstVoucher.ExchangeRate);
                    headParams.Add("@CompanyID", companyId);
                    headParams.Add("@BeneficiaryID", 0);
                    headParams.Add("@TranID", tranid);

                    // Execute head insert SP
                    await db.ExecuteAsync("sp_InsertVoucherHead", headParams, commandType: CommandType.StoredProcedure);

                    //int tranid = headParams.Get<int>("@TranID");

                    int index = 0;
                    foreach (var voucher in group)
                    {
                        index++;

                        var detailParams = new DynamicParameters();
                        detailParams.Add("@TranID", tranid);
                        detailParams.Add("@BranchID", voucher.BranchID);
                        detailParams.Add("@AccountID", voucher.AccountID);
                        detailParams.Add("@CostCenterID", voucher.CostCenterID);
                        detailParams.Add("@ProjectID", voucher.ProjectID);
                        detailParams.Add("@Debit", voucher.Debit);
                        detailParams.Add("@Credit", voucher.Credit);
                        detailParams.Add("@BaseDebitAmount", voucher.BaseDebit);
                        detailParams.Add("@BaseCreditAmount", voucher.BaseCredit);
                        detailParams.Add("@ChequeNo", voucher.ChequeNo);
                        detailParams.Add("@ChequeDate", string.IsNullOrEmpty(voucher.ChequeDate) ? (DateTime?)null : Convert.ToDateTime(voucher.ChequeDate));
                        detailParams.Add("@BankStatus", voucher.BankStatus);
                        detailParams.Add("@Narration", voucher.Narration);
                        detailParams.Add("@HeaderRow", voucher.HeaderRow);
                        detailParams.Add("@SortIndex", index);
                        detailParams.Add("@CompanyID", companyId);
                        detailParams.Add("@BeneficiaryID", voucher.BeneficiaryID);
                        await db.ExecuteAsync("sp_InsertVoucherDetail", detailParams, commandType: CommandType.StoredProcedure);
                    }
                }
            }

            return AppMessages.Insert;
        }

        private void ValidateExistance(List<string> results, string name)
        {
            results.Add(name + " is not exists in the system.");
        }

        private bool IsAccountBalanced(DataTable dt, string accountName)
        {
            var rows = dt.AsEnumerable()
                         .Where(r => r["VoucherNo"].ToString() == accountName);

            decimal totalDebit = rows
                .Where(r => r["Debit"] != DBNull.Value)
                .Sum(r => Convert.ToDecimal(r["Debit"]));

            decimal totalCredit = rows
                .Where(r => r["Credit"] != DBNull.Value)
                .Sum(r => Convert.ToDecimal(r["Credit"]));

            return totalDebit == totalCredit;
        }


        #endregion

        #region ---------------------Voucher Type------------------

        public async Task<List<GL_VoucherType>> getVoucherTypesByUserID(int userID, long companyID)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@UserID", userID, DbType.Int32);
                parameters.Add("@CompanyID", companyID, DbType.Int64);

                var list = (await db.QueryAsync<GL_VoucherType>(
                    "usp_GetVoucherTypesByUserID",
                    parameters,
                    commandType: CommandType.StoredProcedure
                )).ToList();

                return list;
            }
        }

        public async Task<List<GL_VoucherType>> getVoucherTypeByUserMapping(long companyid, long userid)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@CompanyID", companyid, DbType.Int64);
                parameters.Add("@UserID", userid, DbType.Int64);

                var voucherTypes = (await db.QueryAsync<GL_VoucherType>(
                    "usp_GetVoucherTypesByUserMapping",
                    parameters,
                    commandType: CommandType.StoredProcedure
                )).ToList();

                return voucherTypes;
            }
        }
        public async Task<VoucherTypeResult> GetVoucherTypes(int companyid, long userId, VoucherTypeFilter filter)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@CompanyId", companyid);
                parameters.Add("@UserId", userId);
                parameters.Add("@VoucherTypeName", string.IsNullOrEmpty(filter.VoucherTypeName) ? null : filter.VoucherTypeName);
                parameters.Add("@VoucherCategory", string.IsNullOrEmpty(filter.VoucherCategory) ? null : filter.VoucherCategory);
                parameters.Add("@EntryType", string.IsNullOrEmpty(filter.EntryType) ? null : filter.EntryType);
                parameters.Add("@LastVoucherNumber", string.IsNullOrEmpty(filter.LastVoucherNumber) ? null : filter.LastVoucherNumber);
                parameters.Add("@Active", filter.Active);
                parameters.Add("@PageNumber", filter.PageNumber);
                parameters.Add("@PageSize", filter.PageSize);
                parameters.Add("@TotalCount", dbType: DbType.Int32, direction: ParameterDirection.Output);

                var list = db.Query<GL_VoucherType>(
                    "sp_GetVoucherTypes",
                    parameters,
                    commandType: CommandType.StoredProcedure
                ).ToList();

                //var usedVoucherTypeIds = new HashSet<long>(
                //    await db.QueryAsync<long>("SELECT DISTINCT VoucherTypeID FROM GL_tblVoucherHead")
                //);

                //foreach (var item in list)
                //{
                //    item.IsInUse = usedVoucherTypeIds.Contains(item.VoucherTypeID);
                //}

                int totalCount = parameters.Get<int>("@TotalCount");

                return new VoucherTypeResult
                {
                    VoucherTypeList = list,
                    TotalCount = totalCount
                };
            }
        }
        public class VoucherTypeResult
        {
            public List<GL_VoucherType> VoucherTypeList { get; set; }
            public int TotalCount { get; set; }
        }


        public async Task<List<GL_VoucherType>> getAllVoucherTypes(int companyId)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var result = (await db.QueryAsync<GL_VoucherType>(
             "sp_GetAllVoucherTypesWithUsage",
             new { CompanyID = companyId },
             commandType: CommandType.StoredProcedure
         )).ToList();

                return result;
            }
        }
        public async Task<GL_VoucherType> GetVoucherTypeById(long voucherid)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@VoucherTypeID", voucherid);

                // 1. Fetch the voucher type via stored procedure
                var type = await db.QueryFirstOrDefaultAsync<GL_VoucherType>(
                    "sp_GetVoucherTypeById",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                if (type == null)
                    return null;

                // 2. Check if the voucher type is in use
                type.IsInUse = await db.ExecuteScalarAsync<bool>(
                    "sp_IsVoucherTypeInUse",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                return type;
            }
        }


        public async Task<bool> DeleteVoucherType(long? voucherId)
        {
            if (voucherId == null || voucherId == 0)
                return false;

           

            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@VoucherTypeID", voucherId);

                int rowsAffected = await db.ExecuteAsync(
                    "sp_DeleteVoucherType",
                    parameters,
                    commandType: CommandType.StoredProcedure);

                return rowsAffected > 0;
            }
        }
        public async Task<string> updateVoucherType(GL_VoucherType entity)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@VoucherTypeID", entity.VoucherTypeID);
                parameters.Add("@VoucherTypeName", entity.VoucherTypeName);
                parameters.Add("@VoucherPrefix", entity.VoucherPrefix);
                parameters.Add("@VoucherCategory", entity.VoucherCategory);
                parameters.Add("@EntryType", entity.EntryType);
                parameters.Add("@Active", entity.Active);
                parameters.Add("@LastVoucherNumber", entity.LastVoucherNumber);
                parameters.Add("@DefaultAccountID", entity.DefaultAccountID);
                parameters.Add("@DefaultCostCenterID", entity.DefaultCostCenterID);
                parameters.Add("@DefaultCurrencyID", entity.DefaultCurrencyID);
                parameters.Add("@ModifiedDate", DateTime.UtcNow);
                parameters.Add("@ModifiedUserID", entity.ModifiedUserID);
                parameters.Add("@CompanyID", entity.CompanyID);

                try
                {
                    var result = await db.ExecuteAsync("sp_UpdateVoucherType", parameters, commandType: CommandType.StoredProcedure);
                    if (result == -1)
                    {
                        return "Duplicate VoucherTypeName or VoucherPrefix";
                    }
                    return AppMessages.Update;
                }
                catch (SqlException ex) when (ex.Message.Contains("Duplicate"))
                {
                    return "Duplicate VoucherTypeName or VoucherPrefix";
                }
                catch (Exception)
                {
                    throw; // or handle/log as needed
                }
            }
        }
        public async Task<string> createVoucherType(GL_VoucherType entity)
        {
            // Step 1: Validate name
            if (await ValidateVoucherTypeName(entity.VoucherTypeName))
                return AppMessages.DuplicateVoucherName;

            // Step 2: Validate prefix
            if (await ValidateVoucherTypePrefix(entity.VoucherPrefix))
                return AppMessages.DuplicateVoucherPrefix;

            // Step 3: Assign new ID and timestamps
            int accid = GetMaxID(TableNames.VoucherType.TableName, TableNames.VoucherType.PrimaryKey);
            entity.VoucherTypeID = accid;
            entity.CreatedDate = DateTime.UtcNow;
            entity.ModifiedDate = DateTime.UtcNow;

            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@VoucherTypeID", entity.VoucherTypeID);
                parameters.Add("@VoucherTypeName", entity.VoucherTypeName);
                parameters.Add("@VoucherPrefix", entity.VoucherPrefix);
                parameters.Add("@VoucherCategory", entity.VoucherCategory);
                parameters.Add("@EntryType", entity.EntryType);
                parameters.Add("@Active", entity.Active);
                parameters.Add("@LastVoucherNumber", entity.LastVoucherNumber);
                parameters.Add("@DefaultAccountID", entity.DefaultAccountID);
                parameters.Add("@DefaultCostCenterID", entity.DefaultCostCenterID);
                parameters.Add("@DefaultCurrencyID", entity.DefaultCurrencyID);
                parameters.Add("@CreatedDate", entity.CreatedDate);
                parameters.Add("@CreatedUserID", entity.CreatedUserID);
                parameters.Add("@ModifiedDate", entity.ModifiedDate);
                parameters.Add("@ModifiedUserID", entity.ModifiedUserID);
                parameters.Add("@CompanyID", entity.CompanyID);

                await db.ExecuteAsync("usp_CreateVoucherType", parameters, commandType: CommandType.StoredProcedure);
            }

            return AppMessages.Insert;
        }

        public async Task<bool> ValidateVoucherTypeName(string name)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var sql = "SELECT CASE WHEN EXISTS (SELECT 1 FROM GL_VoucherType WHERE VoucherTypeName = @Name AND Active = 1) THEN CAST(1 AS BIT) ELSE CAST(0 AS BIT) END";
                bool exists = await db.ExecuteScalarAsync<bool>(sql, new { Name = name });
                return exists;
            }
        }

        public async Task<string> ValidateVoucherType(GL_VoucherType type)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                string result = "";

                // Check duplicate VoucherTypeName
                var sqlName = @"
            SELECT TOP 1 1 
            FROM GL_VoucherType 
            WHERE VoucherTypeName = @VoucherTypeName 
              AND VoucherTypeID != @VoucherTypeID 
              AND Active = 1";

                var nameExists = await db.QueryFirstOrDefaultAsync<int?>(sqlName, new
                {
                    VoucherTypeName = type.VoucherTypeName,
                    VoucherTypeID = type.VoucherTypeID
                });

                if (nameExists.HasValue)
                {
                    return AppMessages.DuplicateVoucherName;
                }

                // Check duplicate VoucherPrefix
                var sqlPrefix = @"
            SELECT TOP 1 1 
            FROM GL_VoucherType 
            WHERE VoucherPrefix = @VoucherPrefix 
              AND VoucherTypeID != @VoucherTypeID 
              AND Active = 1";

                var prefixExists = await db.QueryFirstOrDefaultAsync<int?>(sqlPrefix, new
                {
                    VoucherPrefix = type.VoucherPrefix,
                    VoucherTypeID = type.VoucherTypeID
                });

                if (prefixExists.HasValue)
                {
                    return AppMessages.DuplicateVoucherPrefix;
                }

                return result; // empty string means no error
            }
        }

        public async Task<bool> ValidateVoucherTypePrefix(string name)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var sql = @"
            SELECT TOP 1 1 
            FROM GL_VoucherType 
            WHERE VoucherPrefix = @VoucherPrefix 
              AND Active = 1";

                var exists = await db.QueryFirstOrDefaultAsync<int?>(sql, new { VoucherPrefix = name });
                return exists.HasValue;
            }
        }
        public async Task<GL_VoucherType> GetVoucherTypeByName(string voucherTypeName)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@VoucherTypeName", voucherTypeName);

                var voucherType = await db.QueryFirstOrDefaultAsync<GL_VoucherType>(
                    "sp_GetVoucherTypeByName",
                    parameters,
                    commandType: CommandType.StoredProcedure);

                return voucherType;
            }
        }

        public List<GL_tblVoucherHead> GetVoucherIDsByVoucherTypeID(VoucherParamModel voucherParamModel)
        {
            List<GL_tblVoucherHead> voucherIDs = new List<GL_tblVoucherHead>();
            string strQuery = "";
            try
            {
                if (_con.State == System.Data.ConnectionState.Closed)
                    _con.Open();

                strQuery = @$"SELECT VoucherTypeID,VoucherID FROM GL_tblVoucherHead WHERE CompanyID = @CompanyID AND VoucherTypeID IN @VoucherTypeID";

                voucherIDs = _con.Query<GL_tblVoucherHead>(strQuery, new
                {
                    @CompanyID = voucherParamModel.pCompanyID,
                    @VoucherTypeID = voucherParamModel.pVoucherTypeID
                }).ToList();

                _con.Close();
            }
            catch (Exception)
            {
                _con.Close();
                voucherIDs = new List<GL_tblVoucherHead>();
            }
            finally
            {
                if (_con.State == System.Data.ConnectionState.Open)
                    _con.Close();
            }

            return voucherIDs;
        }


        #endregion

        #region Use Dapper For Reports

        public List<LedgerReport> GetLedger(pParamModel pParamModel)
        {
            List<LedgerReport> dt_LedgerReport = new List<LedgerReport>();
            try
            {
                string strQuery = "", pWhereClause = "", pWhereClause2 = "";

                if (!pWhereClause.Contains("Where") && !string.IsNullOrWhiteSpace(pParamModel.BetweenFromDate) &&
                    !pParamModel.BetweenFromDate.Equals("1900-01-01") && pParamModel.ChartOfAccount_from > 0 && pParamModel.ChartOfAccount_to > 0)
                {
                    pWhereClause += @$" Where GL_tblVoucherHead.VoucherDate > '{pParamModel.BetweenFromDate}' AND GL_ChartOfAccount.AccountID BETWEEN {pParamModel.ChartOfAccount_from} 
                                    AND {pParamModel.ChartOfAccount_to} ";
                }
                else if (pWhereClause.Contains("Where") && !string.IsNullOrWhiteSpace(pParamModel.BetweenFromDate) &&
                    !pParamModel.BetweenFromDate.Equals("1900-01-01") && pParamModel.ChartOfAccount_from > 0 && pParamModel.ChartOfAccount_to > 0)
                {
                    pWhereClause += @$" AND GL_tblVoucherHead.VoucherDate > '{pParamModel.BetweenFromDate}' AND GL_ChartOfAccount.AccountID BETWEEN {pParamModel.ChartOfAccount_from} 
                                    AND {pParamModel.ChartOfAccount_to} ";
                }

                if (!pWhereClause2.Contains("Where") && !string.IsNullOrWhiteSpace(pParamModel.BetweenFromDate) &&
                    !pParamModel.BetweenFromDate.Equals("1900-01-01") && !string.IsNullOrWhiteSpace(pParamModel.BetweenToDate) &&
                    !pParamModel.BetweenToDate.Equals("1900-01-01") && pParamModel.ChartOfAccount_from > 0 && pParamModel.ChartOfAccount_to > 0)
                {
                    pWhereClause2 += @$" Where GL_tblVoucherHead.VoucherDate BETWEEN '{pParamModel.BetweenFromDate}' AND '{pParamModel.BetweenToDate}'
                                    AND GL_ChartOfAccount.AccountID BETWEEN {pParamModel.ChartOfAccount_from} AND {pParamModel.ChartOfAccount_to} ";
                }
                else if (pWhereClause2.Contains("Where") && !string.IsNullOrWhiteSpace(pParamModel.BetweenFromDate) &&
                    !pParamModel.BetweenFromDate.Equals("1900-01-01") && pParamModel.ChartOfAccount_from > 0 && pParamModel.ChartOfAccount_to > 0)
                {
                    pWhereClause2 += @$" AND GL_tblVoucherHead.VoucherDate BETWEEN '{pParamModel.BetweenFromDate}' AND '{pParamModel.BetweenToDate}'
                                    AND GL_ChartOfAccount.AccountID BETWEEN {pParamModel.ChartOfAccount_from} AND {pParamModel.ChartOfAccount_to} ";
                }

                if (!pWhereClause2.Contains("Where") && pParamModel.CostCenter_from > 0 && pParamModel.CostCenter_to > 0)
                {
                    pWhereClause += @$" Where GL_tblVoucherDetail.CostCenterID BETWEEN {pParamModel.CostCenter_from} AND {pParamModel.CostCenter_to} ";
                    pWhereClause2 += @$" Where GL_tblVoucherDetail.CostCenterID BETWEEN {pParamModel.CostCenter_from} AND {pParamModel.CostCenter_to} ";
                }
                else if (pWhereClause2.Contains("Where") && pParamModel.CostCenter_from > 0 && pParamModel.CostCenter_to > 0)
                {
                    pWhereClause += @$" AND GL_tblVoucherDetail.CostCenterID BETWEEN {pParamModel.CostCenter_from} AND {pParamModel.CostCenter_to} ";
                    pWhereClause2 += @$" AND GL_tblVoucherDetail.CostCenterID BETWEEN {pParamModel.CostCenter_from} AND {pParamModel.CostCenter_to} ";
                }

                if (!pWhereClause2.Contains("Where") && pParamModel.AccountsCategory.Count() > 0)
                {
                    string commaSeparated = string.Join(",", pParamModel.AccountsCategory);
                    pWhereClause += @$" Where GL_ChartOfAccount.AccountCategoryID IN ({commaSeparated}) ";
                    pWhereClause2 += @$" Where GL_ChartOfAccount.AccountCategoryID IN ({commaSeparated}) ";
                }
                else if (pWhereClause2.Contains("Where") && pParamModel.AccountsCategory.Count() > 0)
                {
                    string commaSeparated = string.Join(",", pParamModel.AccountsCategory);
                    pWhereClause += @$" AND GL_ChartOfAccount.AccountCategoryID IN ({commaSeparated}) ";
                    pWhereClause2 += @$" AND GL_ChartOfAccount.AccountCategoryID IN ({commaSeparated}) ";
                }

                if (!pWhereClause2.Contains("Where") && pParamModel.VoucherType.Count() > 0)
                {
                    string commaSeparated = string.Join(",", pParamModel.VoucherType);
                    pWhereClause += @$" Where GL_VoucherType.VoucherTypeID IN ({commaSeparated}) ";
                    pWhereClause2 += @$" Where GL_VoucherType.VoucherTypeID IN ({commaSeparated}) ";
                }
                else if (pWhereClause2.Contains("Where") && pParamModel.VoucherType.Count() > 0)
                {
                    string commaSeparated = string.Join(",", pParamModel.VoucherType);
                    pWhereClause += @$" AND GL_VoucherType.VoucherTypeID IN ({commaSeparated}) ";
                    pWhereClause2 += @$" AND GL_VoucherType.VoucherTypeID IN ({commaSeparated}) ";
                }

                if (!pWhereClause2.Contains("Where") && pParamModel.Currency.Count() > 0)
                {
                    string commaSeparated = string.Join(",", pParamModel.Currency);
                    pWhereClause += @$" Where GL_tblVoucherHead.CurrencyID IN ({commaSeparated}) ";
                    pWhereClause2 += @$" Where GL_tblVoucherHead.CurrencyID IN ({commaSeparated}) ";
                }
                else if (pWhereClause2.Contains("Where") && pParamModel.Currency.Count() > 0)
                {
                    string commaSeparated = string.Join(",", pParamModel.Currency);
                    pWhereClause += @$" AND GL_tblVoucherHead.CurrencyID IN ({commaSeparated}) ";
                    pWhereClause2 += @$" AND GL_tblVoucherHead.CurrencyID IN ({commaSeparated}) ";
                }

                if (!pWhereClause.Contains("Where") && !pWhereClause2.Contains("Where") && pParamModel.OpeningBalanceOption.Equals(2))
                {
                    string commaSeparated = string.Join(",", pParamModel.Branch);
                    pWhereClause += @$" WHERE GL_tblVoucherHead.BranchID IN ({commaSeparated})";
                    pWhereClause2 += @$" WHERE GL_tblVoucherHead.BranchID IN ({commaSeparated})";
                }
                else if (pWhereClause.Contains("Where") && pWhereClause2.Contains("Where") && pParamModel.OpeningBalanceOption.Equals(2))
                {
                    string commaSeparated = string.Join(",", pParamModel.Branch);
                    pWhereClause += @$" AND GL_tblVoucherHead.BranchID IN ({commaSeparated})";
                    pWhereClause2 += @$" AND GL_tblVoucherHead.BranchID IN ({commaSeparated})";
                }

                if (_con.State == System.Data.ConnectionState.Closed)
                    _con.Open();

                strQuery = @$"SELECT VoucherID, VoucherDate, BranchName, RefNo, Narration, CostCenterName, RefDate, Debit, Credit, 
                    SUM(Bal) OVER (PARTITION BY AccountCode ORDER BY VoucherDate, BranchName, SEQ, VoucherID) AS Balance, AccountCode, AccountName, TranType, SEQ
                            FROM (
                               SELECT '' AS VoucherID,'1900-01-01' AS VoucherDate,BranchName, '' AS RefNo, 'Opening Balance' AS Narration,
                                '' AS CostCenterName, '1900-01-01' AS RefDate, SUM(GL_tblVoucherDetail.Debit) AS Debit, SUM(GL_tblVoucherDetail.Credit) AS Credit,
                                SUM(GL_tblVoucherDetail.Debit - GL_tblVoucherDetail.Credit) AS Bal, GL_ChartOfAccount.AccountCode, GL_ChartOfAccount.AccountName,
                                'Opening' AS TranType, 0 AS SEQ
                            FROM GL_tblVoucherHead
                            INNER JOIN GL_tblVoucherDetail ON GL_tblVoucherHead.TranID = GL_tblVoucherDetail.TranID 
                            INNER JOIN GL_CostCenter ON GL_tblVoucherDetail.CostCenterID = GL_CostCenter.CostCenterID
                            INNER JOIN GL_ChartOfAccount ON GL_tblVoucherDetail.AccountID = GL_ChartOfAccount.AccountID
                            INNER JOIN CFG_tblBranch ON GL_tblVoucherHead.BranchID = CFG_tblBranch.BranchID
                            INNER JOIN CFG_tblCompany ON GL_tblVoucherHead.CompanyID = CFG_tblCompany.CompanyID
                            INNER JOIN GL_AccountCategory ON GL_ChartOfAccount.AccountCategoryID = GL_AccountCategory.AccountCategoryID
                            INNER JOIN GL_VoucherType ON GL_tblVoucherHead.VoucherTypeID = GL_VoucherType.VoucherTypeID
                            INNER JOIN GEN_tblCurrency ON GL_tblVoucherHead.CurrencyID = GEN_tblCurrency.CurrencyID
                             {pWhereClause} 
                            GROUP BY BranchName, GL_ChartOfAccount.AccountCode, GL_ChartOfAccount.AccountName
                            
                            UNION ALL
                            
                            SELECT GL_tblVoucherHead.VoucherID, GL_tblVoucherHead.VoucherDate, CFG_tblBranch.BranchName, ISNULL(GL_tblVoucherDetail.ChequeNo, '') AS RefNo,
                                GL_tblVoucherDetail.Narration, GL_CostCenter.CostCenterName, GL_tblVoucherDetail.ChequeDate AS RefDate,
                                SUM(GL_tblVoucherDetail.Debit) AS Debit, SUM(GL_tblVoucherDetail.Credit) AS Credit, SUM(GL_tblVoucherDetail.Debit - GL_tblVoucherDetail.Credit) AS Bal,
                                GL_ChartOfAccount.AccountCode, GL_ChartOfAccount.AccountName, 'Transaction' AS TranType, 1 AS SEQ
                            FROM GL_tblVoucherHead
                            INNER JOIN GL_tblVoucherDetail ON GL_tblVoucherHead.TranID = GL_tblVoucherDetail.TranID 
                            INNER JOIN GL_CostCenter ON GL_tblVoucherDetail.CostCenterID = GL_CostCenter.CostCenterID
                            INNER JOIN GL_ChartOfAccount ON GL_tblVoucherDetail.AccountID = GL_ChartOfAccount.AccountID
                            INNER JOIN CFG_tblBranch ON GL_tblVoucherHead.BranchID = CFG_tblBranch.BranchID
                            INNER JOIN CFG_tblCompany ON GL_tblVoucherHead.CompanyID = CFG_tblCompany.CompanyID
                            INNER JOIN GL_AccountCategory ON GL_ChartOfAccount.AccountCategoryID = GL_AccountCategory.AccountCategoryID
                            INNER JOIN GL_VoucherType ON GL_tblVoucherHead.VoucherTypeID = GL_VoucherType.VoucherTypeID
                            INNER JOIN GEN_tblCurrency ON GL_tblVoucherHead.CurrencyID = GEN_tblCurrency.CurrencyID
                            {pWhereClause2} 
                            GROUP BY GL_tblVoucherHead.VoucherID, GL_tblVoucherHead.VoucherDate, CFG_tblBranch.BranchName, 
                                     GL_tblVoucherDetail.ChequeNo, GL_tblVoucherDetail.Narration, 
                                     GL_CostCenter.CostCenterName, GL_tblVoucherDetail.ChequeDate, 
                                     GL_ChartOfAccount.AccountCode, GL_ChartOfAccount.AccountName
                            ) AS tbltemp";

                dt_LedgerReport = _con.Query<LedgerReport>(strQuery).ToList();
                _con.Close();
            }
            catch (Exception)
            {
                _con.Close();
                dt_LedgerReport = new List<LedgerReport>();
            }

            return dt_LedgerReport;
        }

        public List<JVDocumentReport> GetJournalVoucherDocument(pParamModel pParamModel)
        {
            List<JVDocumentReport> dt_JVDocumentReport = new List<JVDocumentReport>();
            try
            {
                string strQuery = "", pWhereClause = "";
                List<string> whereConditions = new List<string>();

                whereConditions.Add($"CompanyID = @CompanyID ");

                string fromDate = DateTime.TryParse(pParamModel.BetweenFromDate, out var dtFr) && pParamModel.BetweenFromDate != "1900-01-01"
              ? dtFr.ToString(ServerDateFormat)
              : string.Empty;

                string toDate = DateTime.TryParse(pParamModel.BetweenToDate, out var dtTo) && pParamModel.BetweenToDate != "1900-01-01"
                    ? dtTo.ToString(ServerDateFormat)
                    : string.Empty;

                string whereClause = "";
                if (!string.IsNullOrEmpty(fromDate) && !string.IsNullOrEmpty(toDate))
                    whereConditions.Add("VoucherDate BETWEEN @FromDate AND @ToDate");

                if (pParamModel.VoucherType != null && pParamModel.VoucherType.Any())
                    whereConditions.Add($"VoucherTypeID IN @VoucherTypeID ");

                if (pParamModel.pVNo != null && pParamModel.pVNo.Any())
                    whereConditions.Add($"VoucherID IN @VoucherID ");

                pWhereClause = whereConditions.Count > 0
                    ? " WHERE " + string.Join(" AND ", whereConditions)
                    : "";

                if (_con.State == System.Data.ConnectionState.Closed)
                    _con.Open();

                strQuery = @$"SELECT VoucherID,VoucherTypeName AS VoucherName, BranchName,Remarks,VoucherDate,Narration,AccountCode,AccountName,Debit,Credit,
                    VoucherTypeName,ChequeNo,ChequeDate,CostCenterCode,CostCenterName,ReferenceNo,UserName, ProjectName
                    FROM vw_GL_JournalVoucher {pWhereClause}";

                var parameters = new Dictionary<string, object>
                {
                    ["@CompanyID"] = pParamModel.pCompanyID
                };
                if (!string.IsNullOrEmpty(pParamModel.BetweenFromDate)) parameters["@FromDate"] = fromDate;
                if (!string.IsNullOrEmpty(pParamModel.BetweenFromDate)) parameters["@ToDate"] = toDate;
                if (pParamModel.VoucherType?.Any() == true) parameters["@VoucherTypeID"] = pParamModel.VoucherType;
                if (pParamModel.pVNo?.Any() == true) parameters["@VoucherID"] = pParamModel.pVNo;

                dt_JVDocumentReport = _con.Query<JVDocumentReport>(strQuery, parameters).ToList();

                _con.Close();
            }
            catch (Exception)
            {
                _con.Close();
                dt_JVDocumentReport = new List<JVDocumentReport>();
            }
            finally
            {
                if (_con.State == System.Data.ConnectionState.Open)
                    _con.Close();
            }

            return dt_JVDocumentReport;
        }


        #endregion
    }

    public class VoucherImportDTO
    {
        public String Source { get; set; }
        public String EntryType { get; set; }
        public string VoucherNo { get; set; }
        public DateTime VoucherDate { get; set; }
        public Int64 VoucherTypeID { get; set; }
        public string VoucherTypeName { get; set; }
        public Int64 BranchID { get; set; }
        public string BranchName { get; set; }
        public string RefNo { get; set; }
        public DateTime RefDate { get; set; }
        public Int64 CurrencyID { get; set; }
        public string CurrencyName { get; set; }
        public float? ExchangeRate { get; set; }
        public string Remarks { get; set; }
        public Int64 AccountID { get; set; }
        public string AccountName { get; set; }
        public Int64 CostCenterID { get; set; }
        public string CostCenterName { get; set; }
        public Int64 ProjectID { get; set; }
        public string ProjectName { get; set; }
        public string Narration { get; set; }
        public float? Debit { get; set; }
        public float? Credit { get; set; }
        public float? BaseDebit { get; set; }
        public float? BaseCredit { get; set; }
        public string BankStatus { get; set; }
        public bool HeaderRow { get; set; }
        public string ChequeNo { get; set; }
        public string ChequeDate { get; set; }
        public long BeneficiaryID { get; set; }
    }
}
