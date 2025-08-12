using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Threading.Tasks;
using BL_DLL.Controller.Configuration;
using BL_DLL.Controller.GeneralLedger;
using BL_DLL.Controller.SupplyChain;
using BL_DLL.General;
using BL_DLL.GeneralRepo;
using Dapper;
using DocumentFormat.OpenXml.Drawing.Diagrams;
using DocumentFormat.OpenXml.Spreadsheet;
using ERP_BLL.Classes;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using MODELS_DLL.Models;
using static BL_DLL.Controller.Configuration.SalesInvoiceRepository;
using static ERP_BLL.Classes.clsGeneralFunction;

namespace BL_DLL.Controller
{
    public class ReceiptPaymentRepository
    {
        private readonly IConfiguration _configuration;
        private readonly clsGeneralFunction objgeneral;
        private readonly VoucherRepository _voucherRepo;
        private readonly DebitCreditNoteRepository _drcrRepository;
        private readonly PartyAdjustmentRepository _partyAdjustmentRepository;
        private readonly DocumentTypeRepository _documentTypeRepository;        
        private readonly PartyRepository _partyRepo;
        private readonly ItemRepository _itemRepo;
        private readonly ChartOfAccountRepository _chartOfAccountRepo;
        private readonly PaymentModeRepository _paymentMode;
        private readonly PaymentTermsRepository _paymentTerm;
        private readonly TaxRepository _taxRepo;
        private readonly BranchRepository _branchRepo;
        private readonly CostCenterRepository _costCenterRepo;
        private readonly ProjectRepository _projectRepository;
        private readonly CurrencyRepository _currRepo;

        public ReceiptPaymentRepository(IConfiguration configuration, clsGeneralFunction generalFunction, VoucherRepository voucherRepository, DebitCreditNoteRepository debitCreditNoteRepository
            , PartyAdjustmentRepository partyAdjustmentRepository, DocumentTypeRepository documentTypeRepository,PartyRepository partyRepo, ItemRepository itemRepository, ChartOfAccountRepository chartOfAccountRepository
            , PaymentModeRepository paymentModeRepository, PaymentTermsRepository paymentTermsRepository, TaxRepository taxRepository
            , BranchRepository branchRepository, CostCenterRepository costCenterRepository, ProjectRepository projectRepository, CurrencyRepository currRepo)
        {
            _configuration = configuration;
            objgeneral = generalFunction;
            _voucherRepo = voucherRepository;
            _drcrRepository = debitCreditNoteRepository;
            _partyAdjustmentRepository = partyAdjustmentRepository;
            _documentTypeRepository = documentTypeRepository;
            _partyRepo = partyRepo;
            _itemRepo = itemRepository;
            _chartOfAccountRepo = chartOfAccountRepository;
            _paymentTerm = paymentTermsRepository;
            _paymentMode = paymentModeRepository;
            _taxRepo = taxRepository;
            _branchRepo = branchRepository;
            _costCenterRepo = costCenterRepository;
            _projectRepository = projectRepository;
            _currRepo = currRepo;
        }
        public async Task<RecPayResult> GetRecPayEntries(long FeatureID, int companyId, ReceiptPaymentFilter filter)
        {
            using var db = new SqlConnection(GetConnectionString());

            var parameters = new DynamicParameters();
            parameters.Add("@CompanyID", companyId);
            parameters.Add("@FeatureID", FeatureID);
            parameters.Add("@PartyID", filter.PartyId);
            parameters.Add("@TransactionID", filter.TransactionID);
            parameters.Add("@StartDate", filter.StartDate);
            parameters.Add("@EndDate", filter.EndDate);
            parameters.Add("@Amount", filter.Amount);
            parameters.Add("@PostedTag", filter.PostedTag);
            parameters.Add("@PageNumber", filter.PageNumber);
            parameters.Add("@PageSize", filter.PageSize);
            parameters.Add("@TotalCount", dbType: DbType.Int32, direction: ParameterDirection.Output);

            List<SC_tblRecPayHead> headList = new List<SC_tblRecPayHead>();
            List<SC_tblRecPayDetail> detailList = new List<SC_tblRecPayDetail>();
            List<SC_tblPartyAdjustment> adjList = new List<SC_tblPartyAdjustment>();
            List<SC_tblPartyCheque> adjParty = new List<SC_tblPartyCheque>();

            using (var multi = await db.QueryMultipleAsync("sp_SC_GetRecPayEntries", parameters, commandType: CommandType.StoredProcedure))
            {
                if (!multi.IsConsumed) headList = (await multi.ReadAsync<SC_tblRecPayHead>()).ToList();
                if (!multi.IsConsumed) detailList = (await multi.ReadAsync<SC_tblRecPayDetail>()).ToList();
                if (!multi.IsConsumed) adjList = (await multi.ReadAsync<SC_tblPartyAdjustment>()).ToList();
                if (!multi.IsConsumed) adjParty = (await multi.ReadAsync<SC_tblPartyCheque>()).ToList();
            }


            // Link child records
            foreach (var head in headList)
            {
                head.receiptPaymentDetails = detailList
                    .Where(d => d.TranID == head.TranID)
                    .ToList();

                head.PartyAdjustmentDetails = adjList
                    .Where(a => a.TranID == head.TranID)
                    .ToList();

                head.PartyCheques = adjParty
                    .Where(a => a.TranID == head.TranID)
                    .ToList();
            }

            int totalCount = parameters.Get<int>("@TotalCount");

            return new RecPayResult
            {
                RecPayList = headList,
                TotalCount = totalCount
            };
        }
        
        

        public async Task<List<SC_tblRecPayHead>> GetRecPayEntriesByParty(int partyId, int companyId, string nature)
        {
            using var db = new SqlConnection(GetConnectionString());

            var parameters = new DynamicParameters();
            parameters.Add("@CompanyID", companyId);
            parameters.Add("@PartyId", partyId);
            parameters.Add("@Nature", nature);

            var multi = db.Query<SC_tblRecPayHead>("sp_SC_GetPartyRecPayEntries", parameters, commandType: CommandType.StoredProcedure).ToList();

            return multi;
        }
        public async Task<List<SC_tblRecPayHead>> GetRecPayEntriesByPartyAdjustment(int tranId, int companyId)
        {
            using var db = new SqlConnection(GetConnectionString());

            var parameters = new DynamicParameters();
            parameters.Add("@TranID", tranId);
            parameters.Add("@CompanyId", companyId);

            var multi = db.Query<SC_tblRecPayHead>("sp_SC_GetPartyRecPayEntriesById", parameters, commandType: CommandType.StoredProcedure).ToList();

            return multi;
        }


        public int CreateAdjustment(SC_tblPartyAdjustment entity, string ipAddress)
        {

            entity.CreatedDate = DateTime.Now;

            var parameters = new DynamicParameters();
            parameters.Add("@TranID", entity.TranID);
            parameters.Add("@RefID", entity.RefID);
            parameters.Add("@RefType", entity.RefType);
            parameters.Add("@AdjustmentDate", entity.AdjustmentDate);
            parameters.Add("@AdjustmentAmount", entity.AdjustmentAmount);
            parameters.Add("@VoucherTranID", entity.VoucherTranID);
            parameters.Add("@PostedTag", entity.PostedTag);
            parameters.Add("@CompanyID", entity.CompanyID);

            parameters.Add("@CreatedUserID", entity.CreatedUserID);

            using var db = new SqlConnection(GetConnectionString());
            int result = db.ExecuteScalar<int>("sp_SC_InsertPartyAdjustment", parameters, commandType: CommandType.StoredProcedure);

            // TryLog(entity, FeatureTable.Party, Activity.Create, entity.CreatedUserID, entity.TranID, ipAddress, "Created party adjustment");

            return result;
        }
        public SC_tblRecPayHead GetRecPayHeadById(long tranId)
        {
            using var db = new SqlConnection(GetConnectionString());
            db.Open();
            var parameters = new DynamicParameters();
            parameters.Add("@TranID", tranId);

            using var multi = db.QueryMultiple("sp_SC_GetRecPayEntryById", parameters, commandType: CommandType.StoredProcedure);
            var head = multi.ReadFirstOrDefault<SC_tblRecPayHead>();
            if (head != null)
            {
                //if (!multi.IsConsumed)
                    head.receiptPaymentDetails = multi.Read<SC_tblRecPayDetail>().ToList();

               // if (!multi.IsConsumed)
                    head.PartyAdjustmentDetails = multi.Read<SC_tblPartyAdjustment>().ToList();

                //if (!multi.IsConsumed)
                    head.PartyCheques = multi.Read<SC_tblPartyCheque>().ToList();
            }

            return head;
        }
        public bool sp_CheckAmountAdjustment(long refId, string refType, double adjustedAmount)
        {
            try
            {
                using var db = new SqlConnection(GetConnectionString());
                db.Open();

                var parameters = new DynamicParameters();
                parameters.Add("@RefId", refId);
                parameters.Add("@RefType", refType);
                parameters.Add("@NewAdjustmentAmount", adjustedAmount);
                parameters.Add("@IsValid", dbType: DbType.Boolean, direction: ParameterDirection.Output);

                db.Execute("sp_CheckAmountAdjustment", parameters, commandType: CommandType.StoredProcedure, commandTimeout: 60);
                db.Close();
                return parameters.Get<bool>("@IsValid");
            }
            catch (Exception ex)
            {
                return false;
            }

        }

        public async Task<List<GetInvoiceData>> GetPayableReceivableInvoice(long featureId, int partyId, long companyId)
        {
            if (featureId == Convert.ToInt64(FeatureTable.PartyPayments))
            {
                using var db = new SqlConnection(GetConnectionString());
                var parameters = new DynamicParameters();
                parameters.Add("@CompanyId", companyId);
                parameters.Add("@PartyID", partyId);
                var multi = db.Query<GetInvoiceData>("sp_GetPayable", parameters, commandType: CommandType.StoredProcedure).ToList();
                return multi;
            }
            else
            {
                using var db = new SqlConnection(GetConnectionString());
                var parameters = new DynamicParameters();
                parameters.Add("@CompanyId", companyId);
                parameters.Add("@PartyID", partyId);

                var multi = db.Query<GetInvoiceData>("sp_GetReceivable", parameters, commandType: CommandType.StoredProcedure).ToList();
                return multi;
            }
        }
        public async Task<List<GetInvoiceData>> GetPayableReceivableInvoiceByParty(long partyId, string nature, long companyId)
        {
            if (nature == "P")
            {
                using var db = new SqlConnection(GetConnectionString());
                var parameters = new DynamicParameters();
                parameters.Add("@PartyId", partyId);
                parameters.Add("@CompanyId", companyId);

                var multi = db.Query<GetInvoiceData>("sp_GetPartyPayable", parameters, commandType: CommandType.StoredProcedure).ToList();
                return multi;
            }
            else
            {
                using var db = new SqlConnection(GetConnectionString());
                var parameters = new DynamicParameters();
                parameters.Add("@PartyId", partyId);
                parameters.Add("@CompanyId", companyId);

                var multi = db.Query<GetInvoiceData>("sp_GetPartyReceivable", parameters, commandType: CommandType.StoredProcedure).ToList();
                return multi;
            }
        }
        public async Task<List<GetInvoiceData>> GetPayableReceivableInvoiceByPartyAdjustment(long tranId, long companyId)
        {
            using var db = new SqlConnection(GetConnectionString());
            var parameters = new DynamicParameters();
            parameters.Add("@TranId", tranId);
            parameters.Add("@CompanyId", companyId);

            var multi = db.Query<GetInvoiceData>("sp_GetPayableReceivableInvoiceByPartyAdjustment", parameters, commandType: CommandType.StoredProcedure).ToList();
            return multi;
        }
        public async Task<bool> InsertRecPayEntry(SC_tblRecPayHead head)
        {
            using var db = new SqlConnection(GetConnectionString());

            await db.OpenAsync();

            using var transaction = db.BeginTransaction();
            try
            {
                var headParams = PrepareHeadParams(head);
                headParams.Add("@CreatedUserID", head.CreatedUserID);
                await db.ExecuteScalarAsync<long>("sp_SC_InsertRecPayHead", headParams, transaction, commandType: CommandType.StoredProcedure);

                foreach (var detail in head.receiptPaymentDetails)
                {
                    try
                    {
                        detail.TranID = head.TranID;
                        detail.CompanyID = head.CompanyID;
                        detail.BranchID = head.BranchID;
                        detail.TransactionID = head.TransactionID;
                        var detailParams = PrepareDetailParams(detail);
                        await db.ExecuteAsync("sp_SC_InsertRecPayDetail", detailParams, transaction, commandType: CommandType.StoredProcedure);

                    }
                    catch (Exception ex)
                    {
                        return false;

                    }
                }
                if (head.PartyCheques.Count > 0)
                {
                    foreach (var cheque in head.PartyCheques)
                    {
                        DynamicParameters para = new DynamicParameters();
                        para.Add("@TranID", head.TranID);
                        para.Add("@BankID", cheque.BankID);
                        para.Add("@ChequeNo", cheque.ChequeNo ?? (object)DBNull.Value);
                        para.Add("@ChequeDate", cheque.ChequeDate);
                        para.Add("@CrossCheque", cheque.CrossCheque);
                        para.Add("@Amount", cheque.Amount);
                        para.Add("@IsAdvance", cheque.IsAdvance);
                        para.Add("@CreatedUserID", head.CreatedUserID);

                        await db.ExecuteAsync("sp_InsertPartyCheque", para, transaction, commandType: CommandType.StoredProcedure);

                    }

                }
                if (head.AdvancePayment == false)
                {

                    foreach (var detail in head.PartyAdjustmentDetails)
                    {
                        //Check Amount is suitable for insert 
                        //if (true || sp_CheckAmountAdjustment(detail.RefID, detail.RefType, detail.AdjustmentAmount) == true)//Check later for this validation
                        //{
                        //SC_tblPartyAdjustment party = new SC_tblPartyAdjustment();
                        //party.TranID = head.TranID;
                        var parameters = new DynamicParameters();
                        parameters.Add("@TranID", head.TranID);
                        parameters.Add("@RefID", detail.RefID);
                        parameters.Add("@RefType", detail.RefType);
                        parameters.Add("@AdjustmentDate", detail.AdjustmentDate);
                        parameters.Add("@AdjustmentAmount", detail.AdjustmentAmount);
                        parameters.Add("@VoucherTranID", detail.VoucherTranID);
                        parameters.Add("@PostedTag", detail.PostedTag);
                        parameters.Add("@CompanyID", head.CompanyID);
                        parameters.Add("@DocumentTypeID", head.DocumentTypeID);
                        parameters.Add("@CreatedUserID", head.CreatedUserID);
                        parameters.Add("@IsManual", 0);

                        await db.ExecuteAsync("sp_SC_InsertPartyAdjustment", parameters, transaction, commandType: CommandType.StoredProcedure);
                        //}

                    }
                }

                transaction.CommitAsync();
                return true;
            }
            catch (Exception ex)
            {
                transaction.RollbackAsync();
                db.CloseAsync();
                return false;
            }
        }

        public async Task<bool> UpdateRecPayEntry(SC_tblRecPayHead head)
        {
            var db = new SqlConnection(GetConnectionString());
            await db.OpenAsync();
            using var transaction = db.BeginTransaction();
            try
            {
                var headParams = PrepareHeadParams(head);
                headParams.Add("@ModifiedUserID", head.ModifiedUserID);
                await db.ExecuteAsync("sp_SC_UpdateRecPayHead", headParams, transaction, commandType: CommandType.StoredProcedure);

                #region ----check for delete------
                List<long> existingDetails = (await db.QueryAsync<long>(
                    "sp_SC_GetRecPayDetailIDsByTranID",
                    new { TranID = head.TranID },
                    transaction,
                    commandType: CommandType.StoredProcedure
                )).ToList();

                if (existingDetails.Count > 0)
                {
                    var submittedIDs = head.receiptPaymentDetails
                        .Where(x => x.TranDtlID > 0)
                        .Select(x => x.TranDtlID)
                        .ToList();

                    var deletedIDs = existingDetails.Except(submittedIDs).ToList();

                    foreach (var deletedID in deletedIDs)
                    {
                        await db.ExecuteAsync(
                            "sp_SC_DeleteRecPayDetail",
                            new { TranDtlID = deletedID },
                            transaction,
                            commandType: CommandType.StoredProcedure
                        );
                    }
                }
                #endregion

                foreach (var detail in head.receiptPaymentDetails)
                {    
                    var detailParams = PrepareDetailParams(detail);
                    detailParams.Add("TransactionDate", head.TransactionDate);
                    detailParams.Add("CompanyID", head.CompanyID);
                    if (detail.TranDtlID > 0)
                    {
                        detailParams.Add("TranDtlID", detail.TranDtlID);
                        await db.ExecuteAsync("sp_SC_UpdateRecPayDetail", detailParams, transaction, commandType: CommandType.StoredProcedure);
                    }
                    else
                    {
                        detailParams.Add("TranID", head.TranID);                        
                        detailParams.Add("TransactionID", head.TransactionID);
                        int result = await db.ExecuteAsync("sp_SC_InsertRecPayDetail", detailParams, transaction, commandType: CommandType.StoredProcedure);
                    }
                }

                #region Check delete cheques ------
                List<long> existingChqs = (await db.QueryAsync<long>(
                    "sp_SC_GetRecPayChequeIDsByTranID",
                    new { TranID = head.TranID },
                    transaction,
                    commandType: CommandType.StoredProcedure
                )).ToList();

                if (existingChqs.Count > 0)
                {
                    var submittedIDs = head.PartyCheques
                        .Where(x => x.TranDtlID > 0)
                        .Select(x => x.TranDtlID)
                        .ToList();

                    var deletedIDs = existingChqs.Except(submittedIDs).ToList();

                    foreach (var deletedID in deletedIDs)
                    {
                        await db.ExecuteAsync(
                            "sp_SC_DeletePartyCheque",
                            new { TranDtlID = deletedID },
                            transaction,
                            commandType: CommandType.StoredProcedure
                        );
                    }
                }
                #endregion
                if (head.PartyCheques.Count > 0)
                {
                    foreach (var cheque in head.PartyCheques)
                    {
                        DynamicParameters para = new DynamicParameters();
                        if (cheque.TranDtlID > 0)
                        {
                            para.Add("@TranDtlID", cheque.TranDtlID);
                            para.Add("@TranID", cheque.TranID);
                            para.Add("@BankID", cheque.BankID);
                            para.Add("@ChequeNo", cheque.ChequeNo ?? (object)DBNull.Value);
                            para.Add("@ChequeDate", cheque.ChequeDate);
                            para.Add("@CrossCheque", cheque.CrossCheque);
                            para.Add("@Amount", cheque.Amount);
                            para.Add("@IsAdvance", cheque.IsAdvance);


                            await db.ExecuteAsync("sp_UpdatePartyCheque", para, transaction, commandType: CommandType.StoredProcedure);
                        }
                        else
                        {
                            para.Add("@TranID", head.TranID);
                            para.Add("@BankID", cheque.BankID);
                            para.Add("@ChequeNo", cheque.ChequeNo ?? (object)DBNull.Value);
                            para.Add("@ChequeDate", cheque.ChequeDate);
                            para.Add("@CrossCheque", cheque.CrossCheque);
                            para.Add("@Amount", cheque.Amount);
                            para.Add("@IsAdvance", cheque.IsAdvance);
                            para.Add("@CreatedUserID", head.CreatedUserID);
                            await db.ExecuteAsync("sp_insertPartyCheque", para, transaction, commandType: CommandType.StoredProcedure);

                        }
                    }

                }

                if (head.AdvancePayment == false)
                {
                    foreach (var detail in head.PartyAdjustmentDetails)
                    {
                        //if (true || sp_CheckAmountAdjustment(detail.RefID, detail.RefType, detail.AdjustmentAmount) == true)
                        //{
                        if (detail.PartyAdjustmentId > 0)
                        {
                            var parameters = new DynamicParameters();
                            parameters.Add("@PartyAdjustmentId", detail.PartyAdjustmentId);
                            parameters.Add("@TranID", head.TranID);
                            parameters.Add("@RefID", detail.RefID);
                            parameters.Add("@RefType", detail.RefType);
                            parameters.Add("@AdjustmentDate", detail.AdjustmentDate);
                            parameters.Add("@AdjustmentAmount", detail.AdjustmentAmount);
                            parameters.Add("@VoucherTranID", detail.VoucherTranID);
                            parameters.Add("@PostedTag", detail.PostedTag);
                            parameters.Add("@CompanyID", head.CompanyID);
                            parameters.Add("@ModifiedUserID", head.ModifiedUserID);

                            await db.ExecuteAsync("sp_SC_UpdatePartyAdjustment", parameters, transaction, commandType: CommandType.StoredProcedure);

                        }
                        else
                        {
                            var parameters = new DynamicParameters();
                            parameters.Add("@TranID", head.TranID);
                            parameters.Add("@RefID", detail.RefID);
                            parameters.Add("@RefType", detail.RefType);
                            parameters.Add("@AdjustmentDate", detail.AdjustmentDate);
                            parameters.Add("@AdjustmentAmount", detail.AdjustmentAmount);
                            parameters.Add("@VoucherTranID", detail.VoucherTranID);
                            parameters.Add("@PostedTag", detail.PostedTag);
                            parameters.Add("@CompanyID", head.CompanyID);

                            parameters.Add("@CreatedUserID", head.CreatedUserID);

                            await db.ExecuteAsync("sp_SC_InsertPartyAdjustment", parameters, transaction, commandType: CommandType.StoredProcedure);
                        }
                        // }


                        // else { return false; }
                    }
                }
                transaction.Commit();
                return true;
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                return false;
            }
        }

        public async Task<bool> DeleteRecPayEntry(long tranId)
        {
            SC_tblRecPayHead head = GetRecPayHeadById(tranId);
            if (head.PostedTag == false)
            {
                using var db = new SqlConnection(GetConnectionString());
                var parameters = new DynamicParameters();
                parameters.Add("@TranID", tranId);

                return await db.ExecuteAsync("sp_SC_DeleteRecPay", parameters, commandType: CommandType.StoredProcedure) > 0;
            }
            else
            {
                return false;
            }
        }

        private DynamicParameters PrepareHeadParams(SC_tblRecPayHead head)
        {
            var p = new DynamicParameters();
            p.Add("@TranID", head.TranID);
            p.Add("@TransactionID", head.TransactionID);
            p.Add("@TransactionDate", head.TransactionDate);
            p.Add("@BranchID", head.BranchID);
            p.Add("@DivisionID", head.DivisionID);
            p.Add("@DocumentTypeID", head.DocumentTypeID);
            p.Add("@Nature", head.Nature);
            p.Add("@PartyID", head.PartyID);
            p.Add("@ReferenceNo", head.ReferenceNo);
            p.Add("@ReferenceDate", head.ReferenceDate);
            p.Add("@PaymentModeID", head.PaymentModeID);
            p.Add("@BankID", head.BankID);
            p.Add("@InstrumentNumber", head.InstrumentNumber);
            p.Add("@InstrumentDate", head.InstrumentDate);
            p.Add("@AdvancePayment", head.AdvancePayment);
            p.Add("@CrossCheque", head.CrossCheque);
            p.Add("@BankStatus", 'P');
            p.Add("@BankDate", head.BankDate);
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
            p.Add("@TotalOtherDeduction1", head.TotalOtherDeduction1);
            p.Add("@TotalOtherDeduction2", head.TotalOtherDeduction2);
            p.Add("@TotalOtherDeduction3", head.TotalOtherDeduction3);
            p.Add("@TotalNetAmount", head.TotalNetAmount);
            p.Add("@VoucherTranID", head.VoucherTranID);
            p.Add("@PostedTag", head.PostedTag);
            p.Add("@CompanyID", head.CompanyID);
            return p;
        }

        private DynamicParameters PrepareDetailParams(SC_tblRecPayDetail detail)
        {
            var p = new DynamicParameters();
            //p.Add("@TranDtlID", detail.TranDtlID);
            p.Add("@TranID", detail.TranID);
            p.Add("@TransactionID", detail.TransactionID);
            p.Add("@TransactionDate", detail.TransactionDate);
            p.Add("@BranchID", detail.BranchID);
            p.Add("@DivisionID", detail.DivisionID);
            p.Add("@ProjectID", detail.ProjectID);
            p.Add("@CostCenterID", detail.CostCenterID);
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
            p.Add("@OtherDeduction1", detail.OtherDeduction1);
            p.Add("@OtherDeductionAccountID1", detail.OtherDeductionAccountID1);
            p.Add("@OtherDeduction2", detail.OtherDeduction2);
            p.Add("@OtherDeductionAccountID2", detail.OtherDeductionAccountID2);
            p.Add("@OtherDeduction3", detail.OtherDeduction3);
            p.Add("@OtherDeductionAccountID3", detail.OtherDeductionAccountID3);
            p.Add("@NetAmount", detail.NetAmount);
            p.Add("@IsAdvancePayment", detail.IsAdvancePayment);
            p.Add("@CompanyID", detail.CompanyID);
            return p;
        }

        public List<AccountPostingDTO> GetPartyKnockPosting(long featureId, List<long> tranid, long companyid)
        {
            List<AccountPostingDTO> list = new List<AccountPostingDTO>();
            using var db = new SqlConnection(GetConnectionString());
            foreach (var tran in tranid)
            {
                SC_tblPartyAdjustment adjustment = _partyAdjustmentRepository.GetAdjustmentById(tran);

                if (adjustment.RefType == "SI")
                {
                    List<AccountPostingDTO> SIposting = GetPartyPosting(Convert.ToInt64(FeatureTable.PartyReceipts), tranid, companyid);
                    list.AddRange(SIposting);
                }
                else if (adjustment.RefType == "PI")
                {
                    List<AccountPostingDTO> PIposting = GetPartyPosting(Convert.ToInt64(FeatureTable.PartyPayments), tranid, companyid);
                    list.AddRange(PIposting);
                }
                //else
                //{
                //    List<AccountPostingDTO> DRposting = _drcrRepository.GetDebitCreditPosting(Convert.ToInt64(FeatureTable.PartyDebitCreditNote), tranid, companyid);
                //    list.AddRange(DRposting);
                //}                                  
            }
            return list;
        }
        public List<AccountPostingDTO> GetPartyPosting(long featureId, List<long> tranid, long companyid)
        {
            List<AccountPostingDTO> list = new List<AccountPostingDTO>();
            using var db = new SqlConnection(GetConnectionString());
            if (featureId == Convert.ToInt64(FeatureTable.PartyReceipts))//39
            {
                foreach (var tran in tranid)
                {
                    string query = @$"SELECT tblAcc.TranID,tblAcc.TransactionID,IsNULL(tblAcc.VoucherTranID,0) As VoucherID,vt.VoucherTypeName,vt.VoucherPrefix,vt.EntryType,
                    TranDate As TransactionDate,tblAcc.PaymentModeID,
					Source,tblAcc.CompanyID,SourceID,tblAcc.COAID,
					ISNULL(c.AccountName,'') As AccountTitle,
                    Debit,Credit,SEQ,tblAcc.Remarks,Details,tblAcc.VoucherTranID,
                    CASE WHEN CCID=0 THEN tblAcc.CCID ELSE CCID END CostCenterID , isnull(cc.CostCenterName,'') as CostCenter, 
					tblAcc.DocumentTypeID, vt.VoucherTypeID

                    FROM (
                    SELECT distinct  pr.TranID,pr.TransactionID,pr.TransactionDate As TranDate,p.PaymentModeID,
                    CASE WHEN pm.PaymentModeID='3' THEN 'CASH' ELSE 'BANK' END Source,pr.CompanyID ,
                    CASE WHEN pm.PaymentModeID='3' THEN pr.PaymentModeID ELSE pr.BankID END SourceID, 
                    CASE WHEN pr.PaymentModeID = '3' THEN pm.AccountID ELSE b.accountid END COAID,
					pd.CostCenterID As CCID,
                    TotalNetAmount As Debit, 0 As Credit,'0' as SEQ,pr.Remarks,PartyName As Details 
                    ,pr.VoucherTranID, pr.DocumentTypeID
                    FROM SC_tblRecPayHead pr
                    inner join SC_tblRecPayDetail pd on pd.TranID = pr.TranID
                    INNER JOIN SC_tblParty p ON pr.PartyID = p.PartyID 
                    INNER JOIN GEN_tblPaymentMode pm ON pr.PaymentModeID = pm.PaymentModeID 
                    left JOIN GEN_tblBank b ON b.BankID = pr.BankID
					

                    UNION ALL
                    SELECT  pr.TranID,pr.TransactionID,pr.TransactionDate As TranDate,pr.PaymentModeID,'Tax Rule' As Source,
                    pr.CompanyID ,pd.TaxID As SourceID, td.COAID,pd.CostCenterID As CCID,
                    pd.TaxAmount1 As Debit, 0 As Credit,'1' as SEQ,pr.Remarks,td.Description As Details ,pr.VoucherTranID, pr.DocumentTypeID
                    FROM SC_tblRecPayHead pr
                    INNER JOIN SC_tblRecPayDetail pd ON pd.TranID=pd.TranID 
                    INNER JOIN GEN_tblTaxDetail td ON pd.TaxID =td.TaxID
                    AND td.ApplyOn ='Tax1' AND pd.TaxAmount1 > 0

                    UNION ALL
                    SELECT  pr.TranID,pr.TransactionID,pr.TransactionDate As TranDate,pr.PaymentModeID,'Tax Rule' As Source,
                    pr.CompanyID ,
                    pd.TaxID As SourceID, td.COAID,pd.CostCenterID As CCID,
                    pd.TaxAmount2 As Debit, 0 As Credit,'2' as SEQ,pr.Remarks,td.Description As Details ,pr.VoucherTranID, pr.DocumentTypeID
                    FROM SC_tblRecPayHead pr
                    INNER JOIN SC_tblRecPayDetail pd ON pr.TranID=pr.TranID 
                    INNER JOIN GEN_tblTaxDetail td ON pd.TaxID = td.TaxID
                    AND td.ApplyOn ='Tax2' AND pd.TaxAmount2>0

                    UNION ALL
                    SELECT  pr.TranID,pr.TransactionID,pr.TransactionDate As TranDate,pr.PaymentModeID,'Party' As Source,
                    pr.CompanyID ,pr.PartyID As SourceID, 
                    CASE WHEN (p.PartyType='C' and pr.AdvancePayment =0) THEN p.ReceivableAccountID 
					WHEN (p.PartyType='S' and pr.AdvancePayment =0) THEN p.PayableAccountID 
					WHEN (p.PartyType='C' and pr.AdvancePayment =1) THEN p.AdvReceivableAccountID  
					WHEN (p.PartyType='S' and pr.AdvancePayment =1) THEN p.AdvPayableAccountID else p.PayableAccountID  end
					COAID,
                    pd.CostCenterID As CCID,
                    0 As Debit,SUM(Amount) As Credit,'3' as SEQ,pr.Remarks,PartyName As Details ,pr.VoucherTranID, pr.DocumentTypeID
                    FROM SC_tblRecPayHead pr
                    INNER JOIN SC_tblRecPayDetail pd ON pr.TranID=pd.TranID 
                    INNER JOIN SC_tblParty p ON pr.PartyID=p.PartyID
                    GROUP BY pr.TranID,pr.TransactionID,pr.TransactionDate,pr.PartyID,PartyName,pr.PaymentModeID,
                    p.PartyType,p.ReceivableAccountID,p.PayableAccountID,p.AdvReceivableAccountID,p.AdvPayableAccountID, 
					pd.CostCenterID,pr.Remarks, pr.CompanyID,pr.VoucherTranID, pr.DocumentTypeID, AdvancePayment

                    ) as tblAcc

                    LEFT JOIN GL_ChartOfAccount c ON tblAcc.COAID= c.AccountID 
                    LEFT JOIN SC_tblRecPayhead ON tblAcc.TranID=SC_tblRecPayhead.TranID
                    --AND SC_tblRecPayhead.PaymentModeID =tblAcc.PaymentModeID
                    AND SC_tblRecPayhead.CompanyID = c.CompanyID
                    left join GEN_tblDocumentType d on d.DocumentTypeID = tblAcc.DocumentTypeID
                    LEFT JOIN GL_VoucherType vt ON vt.VoucherTypeID = d.VoucherTypeID
                    left join GL_CostCenter cc on cc.CostCenterID = tblAcc.CCID
                    WHERE tblAcc.TranID IN ({tran}) and SC_tblRecPayhead.Nature = 'R' 
                    ORDER BY SC_tblRecPayhead.TransactionID,SEQ   ";
                    list = db.Query<AccountPostingDTO>(query).ToList();
                }
            }
            else
            {
                foreach (var tran in tranid)
                {
                    string query = @$"SELECT  tblAcc.TranID,IsNULL(VoucherTranID,0) As VoucherID,vt.VoucherTypeName,VoucherPrefix,EntryType,
                    tblAcc.TransactionID,TranDate As TransactionDate,tblAcc.PaymentModeID,Source,tblAcc.CompanyID ,SourceID,tblAcc.COAID
					,ISNULL(c.AccountName,'') As AccountTitle,Debit,Credit,SEQ,tblAcc.Remarks,Details,
                    CASE WHEN CCID=0 THEN tblAcc.CCID ELSE CCID END CostCenterID ,isnull(cc.CostCenterName,'') as CostCenter, tblAcc.DocumentTypeID, vt.VoucherTypeID

                    FROM (
                    SELECT distinct  pr.TranID,pr.TransactionID,pr.TransactionDate As TranDate,pr.PaymentModeID,'PARTY' As Source,
                    pr.CompanyID ,pr.PartyID As SourceID, 
                    CASE WHEN (p.PartyType='C' and pr.AdvancePayment =0) THEN p.ReceivableAccountID 
					WHEN (p.PartyType='S' and pr.AdvancePayment =0) THEN p.PayableAccountID 
					WHEN (p.PartyType='C' and pr.AdvancePayment =1) THEN p.AdvReceivableAccountID  
					WHEN (p.PartyType='S' and pr.AdvancePayment =1) THEN p.AdvPayableAccountID else p.PayableAccountID  
					END COAID,
                    pd.CostCenterID As CCID,
                    SUM(Amount) As Debit,0 As Credit,'0' as SEQ,pr.Remarks,PartyName As Details , pr.DocumentTypeID
                    FROM SC_tblRecPayHead pr
                    INNER JOIN SC_tblRecPayDetail pd ON pr.TranID=pd.TranID 
                    INNER JOIN SC_tblParty p ON pr.PartyID=p.PartyID
                    GROUP BY pr.TranID,pr.TransactionID,pr.TransactionDate,pr.PartyID,PartyName,pr.PaymentModeID,
                    pr.CompanyID,p.PartyType,p.ReceivableAccountID,p.PayableAccountID,pd.CostCenterID,pr.Remarks,pr.DocumentTypeID,
					pr.AdvancePayment,p.AdvReceivableAccountID,p.AdvPayableAccountID

                    UNION ALL

                    SELECT pr.TranID,pr.TransactionID,pr.TransactionDate As TranDate,pr.PaymentModeID,'Tax Rule' As Source,
                    pr.CompanyID ,pd.TaxID As SourceID, td.COAID,pd.CostCenterID As CCID,
                    0 As Debit, pd.TaxAmount1 As Credit,'1' as SEQ,pr.Remarks,td.Description As Details , pr.DocumentTypeID
                    FROM SC_tblRecPayHead pr
                    INNER JOIN SC_tblRecPayDetail pd ON pr.TranID=pd.TranID 
                    INNER JOIN GEN_tblTaxDetail td ON pd.TaxID =td.TaxID
                    AND td.ApplyOn ='Tax1' AND pd.TaxAmount1 >0

                    UNION ALL

                    SELECT pr.TranID,pr.TransactionID,pr.TransactionDate As TranDate,pr.PaymentModeID,'Tax Rule' As Source,
                    pr.CompanyID ,pd.TaxID As SourceID, td.COAID,pd.CostCenterID As CCID,
                    0 As Debit, pd.TaxAmount2 As Credit,'2' as SEQ,pr.Remarks,td.Description As Details , pr.DocumentTypeID
                    FROM SC_tblRecPayHead pr
                    INNER JOIN SC_tblRecPayDetail pd ON pr.TranID=pd.TranID 
                    INNER JOIN GEN_tblTaxDetail td ON pd.TaxID =td.TaxID
                    AND td.ApplyOn ='Tax2' AND pd.TaxAmount2>0
                    UNION ALL

                    SELECT distinct  pr.TranID,pr.TransactionID,pr.TransactionDate As TranDate,pr.PaymentModeID,
					
                    CASE WHEN pm.PaymentModeID='3' THEN 'CASH' ELSE 'BANK' END Source,
					pr.CompanyID ,
                    CASE WHEN pm.PaymentModeID='3' THEN pr.PaymentModeID ELSE pr.BankID END SourceID, 
                    CASE WHEN pr.PaymentModeID = '3' THEN pm.AccountID ELSE b.accountid END COAID,
					pd.CostCenterID As CCID,
                    0 As Debit, TotalNetAmount As Credit,'0' as SEQ,pr.Remarks,PartyName As Details 
                    , pr.DocumentTypeID
                    FROM SC_tblRecPayHead pr
                    inner join SC_tblRecPayDetail pd on pd.TranID = pr.TranID
                    INNER JOIN SC_tblParty p ON pr.PartyID = p.PartyID 
                    INNER JOIN GEN_tblPaymentMode pm ON pr.PaymentModeID = pm.PaymentModeID 
                    left JOIN GEN_tblBank b ON b.BankID = pr.BankID
                    ) as tblAcc 

                    LEFT JOIN GL_ChartOfAccount c ON tblAcc.COAID= c.AccountID 
                    LEFT JOIN SC_tblRecPayHead pr ON tblAcc.TranID=pr.TranID
                                      
                    left join GEN_tblDocumentType d on d.DocumentTypeID = tblAcc.DocumentTypeID
                    LEFT JOIN GL_VoucherType vt ON vt.VoucherTypeID = d.VoucherTypeID
                    left join GL_CostCenter cc on cc.CostCenterID = tblAcc.CCID 
                    WHERE tblAcc.TranID IN ({tran}) and pr.Nature = 'P' 
                    ORDER BY pr.TransactionID,SEQ
                    ";
                    list = db.Query<AccountPostingDTO>(query).ToList();
                }
            }
            return list;
        }
        #region ----------------Posting---------------

        public async Task<string> SavePosting(long featureId, List<AccountPostingDTO> list, long userID, bool PostedTag, long CompanyID)
        {
            if (list == null || list.Count == 0)
                return "No data provided.";

            var result = "";
            var newVoucherID = "";
            string source = "";

            GL_tblVoucherHead head = new GL_tblVoucherHead();
            var uniqueTranIds = list.Select(x => x.TranID).Distinct().ToList();

            foreach (var tranId in uniqueTranIds)
            {
                //long tranId = group.Key;
                List<long> tranidList = new List<long> { tranId };
                //List<AccountPostingDTO> entries = group.TranID; // All items with the same TranID


                SC_tblRecPayHead si = GetRecPayHeadById(tranId);

                int tranid = GetMaxID(TableNames.VoucherHead.TableName, TableNames.VoucherHead.PrimaryKey);

                if (featureId == Convert.ToInt64(FeatureTable.PartyPayments))
                {
                    var account = GetPartyPosting(Convert.ToInt64(FeatureTable.PartyPayments), tranidList, CompanyID);

                    newVoucherID = GenerateTransactionID(
                    Convert.ToInt64(FeatureTable.VoucherHead), account[0].CompanyId ?? 0,
                    Convert.ToDateTime(DateTime.Now),
                    account[0].VoucherTypeID,
                    0);
                    source = "PP";
                }
                else
                {
                    var account = GetPartyPosting(Convert.ToInt64(FeatureTable.PartyReceipts), tranidList, CompanyID);
                    newVoucherID = GenerateTransactionID(
                    Convert.ToInt64(FeatureTable.VoucherHead), account[0].CompanyId ?? 0,
                    Convert.ToDateTime(DateTime.Now),
                    account[0].VoucherTypeID,
                    0);
                    source = "PR";
                }

                double totalDebit = 0;
                double totalCredit = 0;
                foreach (var item in list)
                {
                    totalDebit += item.Debit ?? 0;
                    totalCredit += item.Credit ?? 0;
                }
                // Round both to 2 decimal places before comparing
                totalDebit = (float)Math.Round(totalDebit, 2, MidpointRounding.AwayFromZero);
                totalCredit = (float)Math.Round(totalCredit, 2, MidpointRounding.AwayFromZero);

                if (totalDebit != totalCredit)
                {
                    throw new Exception("The total credit and debit amounts must be equal.");
                }

                SC_tblRecPayHead dc = GetRecPayHeadById(list[0].TranID);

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
                head.Source = source;
                head.CompanyID = list[0].CompanyId ?? 0;
                head.ExchangeRate = dc.ExchangeRate;

                int index = 0;
                foreach (var item in list)
                {
                    GL_tblVoucherDetail detail = new GL_tblVoucherDetail();
                    detail.TranID = tranid;

                    detail.BranchID = dc.BranchID;
                    detail.AccountID = item.COAID ?? 0;
                    detail.CostCenterID = item.CCID ?? 0;
                    detail.ProjectID = 0;
                    detail.BeneficiaryID = 0;
                    detail.Debit = item.Debit ?? 0;
                    detail.Credit = item.Credit ?? 0;
                    detail.BaseDebitAmount = item.Debit * dc.ExchangeRate ?? 0;
                    detail.BaseCreditAmount = item.Credit * dc.ExchangeRate ?? 0;
                    detail.ChequeNo = "";
                    detail.ChequeDate = null;
                    detail.BankStatus = "P";
                    detail.Narration = "";
                    detail.HeaderRow = false;
                    detail.SortIndex = index + 1;
                    detail.CompanyID = item.CompanyId ?? 0;
                    head.GL_tblVoucherDetails.Add(detail);
                }

                result = await _voucherRepo.CreateVoucherEntryWithDetails(head);
                var db = new SqlConnection(GetConnectionString());

                DynamicParameters p = new DynamicParameters();
                p.Add("@TranID", list[0].TranID);
                p.Add("@VoucherTranID", tranid);
                p.Add("@PostedTag", PostedTag);
                p.Add("@TransactionType", "paymentreceipt");
                db.Execute("sp_updateInvoicePosting", p, commandType: CommandType.StoredProcedure);
            }
            return result;
        }
        public async Task<string> SaveUnPosting(long featureId, List<AccountPostingDTO> list, long userID, bool PostedTag, long CompanyId)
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
                SC_tblRecPayHead si = GetRecPayHeadById(tranId);

                GL_tblVoucherHead vhead = await _voucherRepo.getVoucherByVoucherId(si.VoucherTranID);

                foreach (var i in vhead.GL_tblVoucherDetails)
                {
                    await _voucherRepo.DeleteVoucherDetail(i.TranDtlID); // assuming method takes the ID
                }
                var db = new SqlConnection(GetConnectionString());
                DynamicParameters p = new DynamicParameters();
                p.Add("@TranID", tranId);

                p.Add("@PostedTag", false);
                p.Add("@TransactionType", "paymentreceipt");
                result = db.Execute("sp_updateInvoicePosting", p, commandType: CommandType.StoredProcedure).ToString();
                // }
            }

            return result;
        }
        #endregion

        #region ------------Upload Party Payment Receipt---------------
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
        public async Task<ApiResponse> UploadPartyPayments(DataTable dataTable, int companyId, int userid)
        {
            bool result = false;
            ApiResponse response = new ApiResponse();

            try
            {
                var validationResults = new List<string>();
                bool isValid = false;

                response = ValidateData(dataTable);
                if (response != null)
                {
                    if (response.StatusCode != StatusCodes.Status200OK)
                    {
                        return response;
                    }
                }

                //Insert in table
                var uniqueRows = dataTable.AsEnumerable()
                .GroupBy(row => Convert.ToInt32(row["Sno"]))
                .Select(group => group.First());

                DataTable uniqueSnoTable = uniqueRows.Any() ? uniqueRows.CopyToDataTable() : dataTable.Clone();

                long DocumentType1 = _documentTypeRepository.GetDocumentTypeNameFromId("Party Payments");

                long tranid = 0;
                string transactionId = "";
                SC_tblRecPayHead head = new SC_tblRecPayHead();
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
                    //head.PaymentTermID = PaymentTermID;
                    head.DocumentTypeID = DocumentTypeID;
                    //head.DueDate = Convert.ToDateTime(ParseBrowserDateString(DueDate));
                    head.PaymentModeID = PaymentModeID;
                    head.CurrencyID = CurrencyID;

                    if (!System.String.IsNullOrEmpty(ExchangeRate) || ExchangeRate == "0")
                    { head.ExchangeRate = _currRepo.GetCurrency(CurrencyID).Result.ExchangeRate; }
                    else
                    {
                        head.ExchangeRate = Convert.ToDouble(ExchangeRate);
                    }
                    head.TransactionDate = Convert.ToDateTime(ParseBrowserDateString(TransactionDate));

                    //head.RefNo = row["RefNo"]?.ToString()?.Trim();
                    //head.RefDate = Convert.ToDateTime(ParseBrowserDateString(RefDate));
                    head.Remarks = Remarks;
                    head.BranchID = BranchID;

                    DataRow[] filteredRows = dataTable.Select("Sno = " + row["Sno"]);

                    //Detail rows
                    foreach (DataRow detailrow in filteredRows)
                    {
                        SC_tblRecPayDetail detail = new SC_tblRecPayDetail();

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

                        head.VoucherTranID = 0;
                        head.PostedTag = false;

                        head.CompanyID = companyId;
                        head.CreatedDate = DateTime.Now;
                        head.CreatedUserID = userid;
                        head.ModifiedDate = DateTime.Now;
                        head.ModifiedUserID = userid;

                        detail.TranID = tranid;
                        detail.TransactionID = head.TransactionID;
                        detail.TransactionDate = Convert.ToDateTime(ParseBrowserDateString(TransactionDate));
                       
                        detail.CostCenterID = CostCenterID;
                        detail.ProjectID = ProjectID;
                        
                        detail.Amount = Quantity * Rate;
                        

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

                        

                        head.receiptPaymentDetails.Add(detail);
                    }
                }
                using (var connection = new SqlConnection(GetConnectionString()))
                {
                    connection.Open();

                    transactionId = GenerateTransactionID(Convert.ToInt64(FeatureTable.SalesInvoice), companyId, DateTime.Now, 0, DocumentType1);
                    head.TransactionID = transactionId;
                    var parameters = PrepareHeadParams(head);
                    parameters.Add("@CreatedUserID", head.CreatedUserID);
                    connection.Execute("sp_SC_InsertRecPayHead", parameters, commandType: CommandType.StoredProcedure);

                    long newTranID = head.TranID;
                    var filteredRows = head.receiptPaymentDetails.AsEnumerable().Where(row => row.TranID == head.TranID).ToArray();
                    // 2. Insert Detail Records
                    foreach (var det in filteredRows)
                    {
                        det.TranID = newTranID;
                        det.CompanyID = companyId;
                        det.BranchID = head.BranchID;
                        det.TransactionID = head.TransactionID;
                        var detailParams = PrepareDetailParams(det);

                        connection.Execute("sp_SC_InsertRecPayDetail", detailParams, commandType: CommandType.StoredProcedure);
                    }
                }
                if (validationResults.Count > 0)
                {
                    response.MessageStatus = "Error";
                    response.StatusCode = 400;
                    response.Data = null;
                    response.Message = string.Join(", ", validationResults);
                    objgeneral.InsertSystemLogs(null, null, validationResults, Convert.ToInt64(FeatureTable.SalesInvoice), Convert.ToInt64(Activity.Import),
                        userid, 0, "", "User import Payment invoice", "EX", companyId);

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

        public async Task<ApiResponse> UploadPartyReceipts(DataTable dataTable, int companyId, int userid)
        {
            bool result = false;
            ApiResponse response = new ApiResponse();

            try
            {
                var validationResults = new List<string>();
                bool isValid = false;

                response = ValidateData(dataTable);
                if (response != null)
                {
                    if (response.StatusCode != StatusCodes.Status200OK)
                    {
                        return response;
                    }
                }

                //Insert in table
                var uniqueRows = dataTable.AsEnumerable()
                .GroupBy(row => Convert.ToInt32(row["Sno"]))
                .Select(group => group.First());

                DataTable uniqueSnoTable = uniqueRows.Any() ? uniqueRows.CopyToDataTable() : dataTable.Clone();

                long DocumentType1 = _documentTypeRepository.GetDocumentTypeNameFromId("Party Payments");

                long tranid = 0;
                string transactionId = "";
                SC_tblRecPayHead head = new SC_tblRecPayHead();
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
                    //head.PaymentTermID = PaymentTermID;
                    head.DocumentTypeID = DocumentTypeID;
                    //head.DueDate = Convert.ToDateTime(ParseBrowserDateString(DueDate));
                    head.PaymentModeID = PaymentModeID;
                    head.CurrencyID = CurrencyID;

                    if (!System.String.IsNullOrEmpty(ExchangeRate) || ExchangeRate == "0")
                    { head.ExchangeRate = _currRepo.GetCurrency(CurrencyID).Result.ExchangeRate; }
                    else
                    {
                        head.ExchangeRate = Convert.ToDouble(ExchangeRate);
                    }
                    head.TransactionDate = Convert.ToDateTime(ParseBrowserDateString(TransactionDate));

                    //head.RefNo = row["RefNo"]?.ToString()?.Trim();
                    //head.RefDate = Convert.ToDateTime(ParseBrowserDateString(RefDate));
                    head.Remarks = Remarks;
                    head.BranchID = BranchID;

                    DataRow[] filteredRows = dataTable.Select("Sno = " + row["Sno"]);

                    //Detail rows
                    foreach (DataRow detailrow in filteredRows)
                    {
                        SC_tblRecPayDetail detail = new SC_tblRecPayDetail();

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

                                              head.VoucherTranID = 0;
                        head.PostedTag = false;

                        head.CompanyID = companyId;
                        head.CreatedDate = DateTime.Now;
                        head.CreatedUserID = userid;
                        head.ModifiedDate = DateTime.Now;
                        head.ModifiedUserID = userid;

                        
                        detail.TranID = tranid;
                        detail.TransactionID = head.TransactionID;
                        detail.TransactionDate = Convert.ToDateTime(ParseBrowserDateString(TransactionDate));
                        
                        detail.CostCenterID = CostCenterID;
                        detail.ProjectID = ProjectID;
                        
                        detail.Amount = Quantity * Rate;                        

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

                        head.receiptPaymentDetails.Add(detail);
                    }
                }
                using (var connection = new SqlConnection(GetConnectionString()))
                {
                    connection.Open();

                    transactionId = GenerateTransactionID(Convert.ToInt64(FeatureTable.SalesInvoice), companyId, DateTime.Now, 0, DocumentType1);
                    head.TransactionID = transactionId;
                    var parameters = PrepareHeadParams(head);
                    parameters.Add("@CreatedUserID", head.CreatedUserID);
                    connection.Execute("sp_SC_InsertRecPayHead", parameters, commandType: CommandType.StoredProcedure);

                    long newTranID = head.TranID;
                    var filteredRows = head.receiptPaymentDetails.AsEnumerable().Where(row => row.TranID == head.TranID).ToArray();
                    // 2. Insert Detail Records
                    foreach (var det in filteredRows)
                    {
                        det.TranID = head.TranID;
                        det.CompanyID = companyId;
                        det.BranchID = head.BranchID;
                        det.TransactionID = head.TransactionID;
                        var detailParams = PrepareDetailParams(det);

                        connection.Execute("sp_SC_InsertRecPayDetail", detailParams, commandType: CommandType.StoredProcedure);
                    }
                }
                if (validationResults.Count > 0)
                {
                    response.MessageStatus = "Error";
                    response.StatusCode = 400;
                    response.Data = null;
                    response.Message = string.Join(", ", validationResults);
                    objgeneral.InsertSystemLogs(null, null, validationResults, Convert.ToInt64(FeatureTable.SalesInvoice), Convert.ToInt64(Activity.Import),
                        userid, 0, "", "User import Receipts invoice", "EX", companyId);

                    return response;
                }
                else
                {
                    response.MessageStatus = "Success";
                    response.StatusCode = 200;
                    response.Data = "Receipts Invoices successfully imported.";
                    response.Message = "Receipts Invoices successfully imported.";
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
                int columnNumber = table.Columns.IndexOf(columnName) + 1; 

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

        #endregion
        //private DynamicParameters PrepareAdjustmentDetailParams(SC_tblPartyAdjustment detail)
        //{
        //    var p = new DynamicParameters();

        //    p.Add("@RefID", detail.RefID);
        //    p.Add("@RefType", detail.RefType);
        //    p.Add("@AdjustmentAmount", detail.AdjustmentAmount);
        //    p.Add("@AdjustmentDate", detail.AdjustmentDate);
        //    p.Add("@VoucherTranID", detail.VoucherTranID);
        //    p.Add("@CompanyID", detail.CompanyID);
        //    p.Add("@PostedTag", detail.PostedTag);
        //    return p;
        //}
    }
}
