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
using MODELS_DLL.Models.Purchase;
using static ERP_BLL.Classes.clsGeneralFunction;

namespace BL_DLL.PurchaseRepo
{
    public class PurchaseQuotationRepository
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

        public PurchaseQuotationRepository(clsGeneralFunction general, CurrencyRepository currRepo, CompanyRepository compRepo,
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
   
        #region ------------------------Purchase Quotation-------------------------
        public PurchaseQuotationResult GetPurchaseQuotations(int companyId, PurchaseQuotationFilter filter)
        {
            using var connection = new SqlConnection(GetConnectionString());

            var parameters = new DynamicParameters();
            parameters.Add("@CompanyID", companyId);
            parameters.Add("@TransactionID", filter.TransactionID);
            parameters.Add("@DateFrom", filter.DateFrom);
            parameters.Add("@DateTo", filter.DateTo);
            parameters.Add("@PartyName", filter.PartyName);
            //parameters.Add("@TotalGrossAmount", filter.TotalGrossAmount == 0 ? null : filter.TotalGrossAmount);
            //parameters.Add("@PostedTag", filter.PostedTag);
            parameters.Add("@PageNumber", filter.PageNumber );
            parameters.Add("@PageSize", filter.PageSize);
            parameters.Add("@TotalCount", dbType: DbType.Int32, direction: ParameterDirection.Output);

            using var multi = connection.QueryMultiple("sp_GetPurchaseQuotations", parameters, commandType: CommandType.StoredProcedure);
            var heads = multi.Read<SC_tblPurQuotehead>().ToList();
            var details = multi.Read<SC_tblPurQuotedetail>().ToList();

            foreach (var head in heads)
            {
                head.SC_tblPurQuotedetails = details
                    .Where(d => d.TranID == head.TranID)
                    .ToList();
            }

            int totalCount = parameters.Get<int>("@TotalCount");

            return new PurchaseQuotationResult
            {
                PurchaseQuotations = heads,
                TotalCount = totalCount
            };
        }

        public class PurchaseQuotationResult
        {
            public List<SC_tblPurQuotehead> PurchaseQuotations { get; set; }
            public int TotalCount { get; set; }
        }

        public SC_tblPurQuotehead GetPurchaseQuotationHeadById(long tranId)
        {
            using var connection = new SqlConnection(GetConnectionString());
            var parameters = new DynamicParameters();
            parameters.Add("@TranID", tranId);

            using var multi = connection.QueryMultiple("sp_GetPurchaseQuotationById", parameters, commandType: CommandType.StoredProcedure);

            var head = multi.ReadFirstOrDefault<SC_tblPurQuotehead>();
            if (head != null)
            {
                head.SC_tblPurQuotedetails = multi.Read<SC_tblPurQuotedetail>().ToList();
            }

            return head;
        }


        public async Task<bool> InsertPurchaseQuotation(SC_tblPurQuotehead head, int CompanyId)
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

                        connection.Execute("sp_InsertPurchaseQuotation", parameters, transaction, commandType: CommandType.StoredProcedure);

                        long newTranID = head.TranID;

                        // 2. Insert Detail Records
                        foreach (var detail in head.SC_tblPurQuotedetails)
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

                            connection.Execute("sp_InsertPurQuoteDetail", detailParams, transaction, commandType: CommandType.StoredProcedure);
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

        public async Task<bool> UpdatePurchaseQuotation(SC_tblPurQuotehead head, string ipAddress, int CompanyId)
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

                        connection.Execute("sp_UpdatePurchaseQuotation", parameters, transaction, commandType: CommandType.StoredProcedure);

                        long newTranID = head.TranID;

                        // 2. Insert Detail Records
                        foreach (var detail in head.SC_tblPurQuotedetails)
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
                                connection.Execute("sp_UpdatePurQuoteDetail", detailParams, transaction, commandType: CommandType.StoredProcedure);
                            }
                            else
                            {
                                detailParams.Add("@TranID", head.TranID);
                                connection.Execute("sp_InsertPurQuoteDetail", detailParams, transaction, commandType: CommandType.StoredProcedure);

                            }
                        }

                        transaction.Commit();
                        List<object> objectList = head.SC_tblPurQuotedetails.Cast<object>().ToList();

                        objgeneral.InsertSystemLogs(
                          head, objectList, "",
                          Convert.ToInt64(FeatureTable.PurchaseQuotation), Convert.ToInt64(Activity.Edit),
                          head.ModifiedUserID, head.TranID, ipAddress, "User updated the purchase Quotation", LogActionType.UserLog, head.CompanyID);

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


        public int DeletePurchaseQuotation(long tranId, string ipAddress)
        {
            using var connection = new SqlConnection(GetConnectionString());

            var p = new DynamicParameters();
            p.Add("@TranID", tranId);
            p.Add("@RetVal", dbType: DbType.Int32,
                             direction: ParameterDirection.ReturnValue);

            connection.Execute("dbo.sp_DeletePurchaseQuotation",
                               p,
                               commandType: CommandType.StoredProcedure);

            int result = p.Get<int>("@RetVal");

            try
            {
                // Assuming you want to log deletion with minimal info
                objgeneral.InsertSystemLogs(
                    null, null, "",
                    Convert.ToInt64(FeatureTable.PurchaseQuotation), Convert.ToInt64(Activity.Delete),
                    0, tranId, ipAddress, "User deleted the purchase Quotation", LogActionType.UserLog, 0);
            }
            catch { }

            return result;
        }
        public async Task<int> DeleteMultiPurchaseQuotation(List<long> ids)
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
                            //string res = objgeneral.CheckDeleteValidation("TranId", id, TableNameEnum.SC_tblPurQuotehead.ToString());
                            //if (res == "")
                            //{
                                var parameters = new DynamicParameters();
                                parameters.Add("@TranID", id);
                                parameters.Add("@RetVal", dbType: DbType.Int32,
                             direction: ParameterDirection.ReturnValue);

                                int rowsAffected = await db.ExecuteAsync(
                                    "sp_DeletePurchaseQuotation",
                                    parameters,
                                    transaction: transaction,
                                    commandType: CommandType.StoredProcedure);

                                totalRowsAffected += rowsAffected;
                            //}
                            //else
                            //{
                            //    throw new Exception("Delete conflict");
                            //}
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

        private DynamicParameters PrepareParams(SC_tblPurQuotehead p)
        {
            var d = new DynamicParameters();

            d.Add("@TranID", p.TranID);
            d.Add("@TransactionID", p.TransactionID);
            //d.Add("@DocumentTypeID", p.DocumentTypeID);

            d.Add("@TransactionDate", p.TransactionDate);
            d.Add("@PartyID", p.PartyID);
            d.Add("@PaymentTermID", p.PaymentTermID);
            d.Add("@PaymentModeID", p.PaymentModeID);
            d.Add("@CurrencyID", p.CurrencyID);
            d.Add("@ExchangeRate", p.ExchangeRate);
          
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
      
            d.Add("@BranchID", p.BranchID);
            d.Add("@CompanyID", p.CompanyID);
            d.Add("@DocumentTypeID", p.DocumentTypeID);
            d.Add("@DepartmentID", p.DepartmentID);
            d.Add("@ValidFrom", p.ValidFrom);
            d.Add("@ValidTo", p.ValidTo);
            d.Add("@WorkflowID", p.WorkflowID);
            d.Add("@TotalBaseAmount", p.TotalBaseAmount);
            d.Add("@GrossAmount", p.GrossAmount);
            d.Add("@Narration", p.Narration);
            d.Add("@ReferenceNo", p.ReferenceNo);
            d.Add("@ReferenceDate", p.ReferenceDate);
            d.Add("@ApprovedTag", p.ApprovedTag);
            d.Add("@DivisionID", p.DivisionID);
            d.Add("@Status", p.Status);
            d.Add("@ApprovalStatus", p.ApprovalStatus);

            return d;
        }
        private DynamicParameters PrepareDetailParams(SC_tblPurQuotedetail d)
        {
            var p = new DynamicParameters();

            p.Add("@TranID", d.TranID);
            //p.Add("@TranDtlID", d.TranDtlID);
            p.Add("@TransactionID", d.TransactionID);
            p.Add("@TransactionDate", d.TransactionDate);
            p.Add("@ItemID", d.ItemID);
          
            p.Add("@Quantity", d.Quantity);
            p.Add("@Rate", d.Rate);
            p.Add("@Amount", d.Amount);
      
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
            p.Add("@DeliveryDate", d.DeliveryDate);
            p.Add("@BaseQuantity", d.BaseQuantity);
            p.Add("@BaseAmount", d.BaseAmount);
            p.Add("@RefDocumentTypeID", d.RefDocumentTypeID);
            p.Add("@RefTransactionID", d.RefTransactionID);
            p.Add("@ApprovedTag", d.ApprovedTag);
            p.Add("@ApprovedDate", d.ApprovedDate);
            p.Add("@QuantityRemain", d.QuantityRemain);
            p.Add("@BaseQuantityRemain", d.BaseQuantityRemain);

            return p;
        }

        #endregion

        //public async Task<ApiResponse> UploadPurchaseQuotation(DataTable dataTable, int companyId, int userid)
        //{
        //    ApiResponse response = new ApiResponse();
        //    try
        //    {
        //        var validationResults = new List<string>();
        //        bool isValid = false;

        //        // 1. Get required columns from DTO
        //        var requiredColumns = typeof(SalesOrderDTO)
        //         .GetProperties(BindingFlags.Public | BindingFlags.Instance)
        //         .Where(p => p.GetCustomAttribute<RequiredAttribute>() != null)
        //         .Select(p => p.Name)
        //         .ToList();

        //        var fileColumns = dataTable.Columns.Cast<DataColumn>().Select(c => c.ColumnName).ToList();

        //        var missingCols = requiredColumns.Except(fileColumns, StringComparer.OrdinalIgnoreCase).ToList();

        //        if (missingCols.Any())
        //        {
        //            response.StatusCode = 400;
        //            response.MessageStatus = "Error";
        //            response.Message = $"Missing required columns: {string.Join(", ", missingCols)}";
        //            response.Data = missingCols;
        //            return response;
        //        }
        //        // 2. Check for empty values in required columns
        //        var rowsWithMissingValues = new List<string>();

        //        for (int i = 0; i < dataTable.Rows.Count; i++)
        //        {
        //            foreach (var col in requiredColumns)
        //            {
        //                var actualCol = fileColumns.FirstOrDefault(f => string.Equals(f, col, StringComparison.OrdinalIgnoreCase));
        //                if (actualCol != null)
        //                {
        //                    var value = dataTable.Rows[i][actualCol]?.ToString();
        //                    if (actualCol == "Quantity" || actualCol == "Rate" || actualCol == "Amount")
        //                    {
        //                        if (string.IsNullOrWhiteSpace(value) || (value == "0"))
        //                        {
        //                            rowsWithMissingValues.Add($"Row {i + 1}, Column '{actualCol}' can't be ZERO");
        //                        }
        //                    }
        //                    if (string.IsNullOrWhiteSpace(value))
        //                    {
        //                        rowsWithMissingValues.Add($"Row {i + 1}, Column '{actualCol}' is empty");
        //                    }
        //                }
        //            }
        //        }

        //        if (rowsWithMissingValues.Any())
        //        {
        //            response.StatusCode = 400;
        //            response.MessageStatus = "Error";
        //            response.Message = "Required fields can not contain empty or zero values.";
        //            response.Data = rowsWithMissingValues;
        //            return response;
        //        }

        //        var NameIDCheck = new List<string>();
        //        int lineNumber = 0;

        //        //Check ID Columns exists
        //        foreach (DataRow row in dataTable.Rows)
        //        {
        //            lineNumber++;
        //            var DocumentType = row["DocumentType"]?.ToString()?.Trim();
        //            var BranchName = row["BranchName"]?.ToString()?.Trim();
        //            var PartyName = row["PartyName"]?.ToString()?.Trim();
        //            var PaymentTerm = row["PaymentTerm"]?.ToString()?.Trim();
        //            var PaymentMode = row["PaymentMode"]?.ToString()?.Trim();
        //            var CurrencyName = row["CurrencyName"]?.ToString()?.Trim();
        //            var ItemName = row["ItemName"]?.ToString()?.Trim();
        //            var CostCenter = row["CostCenter"]?.ToString()?.Trim();
        //            var ProjectName = row["ProjectName"]?.ToString()?.Trim();
        //            var TaxName = row["TaxName"]?.ToString()?.Trim();
        //            try
        //            {
        //                long DocumentTypeID = GetIdSafe(dataTable, row, "DocumentType", lineNumber, NameIDCheck);

        //                long BranchId = GetIdSafe(dataTable, row, "BranchName", lineNumber, NameIDCheck);

        //                long PartyId = GetIdSafe(dataTable, row, "PartyName", lineNumber, NameIDCheck);

        //                long PaymentTermId = GetIdSafe(dataTable, row, "PaymentTerm", lineNumber, NameIDCheck);

        //                long PaymentModeId = GetIdSafe(dataTable, row, "PaymentMode", lineNumber, NameIDCheck);

        //                long CurrencyId = GetIdSafe(dataTable, row, "CurrencyName", lineNumber, NameIDCheck);

        //                long ItemId = GetIdSafe(dataTable, row, "ItemName", lineNumber, NameIDCheck);

        //                long CostCenterId = GetIdSafe(dataTable, row, "CostCenter", lineNumber, NameIDCheck);

        //                long ProjectId = GetIdSafe(dataTable, row, "ProjectName", lineNumber, NameIDCheck);

        //                long TaxID = GetIdSafe(dataTable, row, "TaxName", lineNumber, NameIDCheck);

        //                // Use accountId as needed
        //            }
        //            catch (Exception ex)
        //            {
        //                NameIDCheck.Add(ex.Message);
        //                Console.WriteLine($"Error at line {lineNumber}: {ex.Message}");
        //            }
        //        }
        //        if (NameIDCheck.Any())
        //        {
        //            response.StatusCode = 400;
        //            response.MessageStatus = "Error";
        //            response.Message = $"Data not exist for: {string.Join(", ", NameIDCheck.Distinct())}";
        //            response.Data = NameIDCheck.Distinct().ToList();
        //            return response;
        //        }

        //        //DataTable dtfilter = dataTable.DefaultView.RowFilter("SNo.");
        //        //Insert in table
        //        foreach (DataRow row in dataTable.Rows)
        //        {
        //            long DocumentTypeID = _documentTypeRepository.GetDocumentTypeNameFromId(row["DocumentType"]?.ToString()?.Trim());
        //            long BranchID = _branchRepo.GetBranchByName(row["BranchName"]?.ToString()?.Trim());
        //            long PartyID = _partyRepo.GetPartyIdFromName(row["PartyName"]?.ToString()?.Trim());
        //            long PaymentTermID = _paymentTerm.GetPaymentTermByName(row["PaymentTerm"]?.ToString()?.Trim());
        //            long PaymentModeID = _paymentMode.GetPaymentModeByName(row["PaymentMode"]?.ToString()?.Trim());
        //            long CurrencyID = _currRepo.GetCurrencyByName(row["CurrencyName"]?.ToString()?.Trim());
        //            long TaxID = _taxRepo.getTaxByName(row["TaxName"]?.ToString()?.Trim(), "SI");

        //            string ExchangeRate = row["ExchangeRate"]?.ToString()?.Trim();
        //            string TransactionDate = row["TransactionDate"]?.ToString()?.Trim();
        //            string DueDate = row["DueDate"]?.ToString()?.Trim();
        //            string RefNo = row["RefNo"]?.ToString()?.Trim();
        //            string RefDate = row["RefDate"]?.ToString()?.Trim();
        //            string Remarks = row["remarks"]?.ToString()?.Trim();

        //            string TotalAmount = row["TotalAmount"]?.ToString()?.Trim();
        //            string GrossAmount = row["GrossAmount"]?.ToString()?.Trim();
        //            string DeliveryDate = row["DeliveryDate"]?.ToString()?.Trim();

        //            long ItemID = _itemRepo.GetItemIDFromName(row["ItemName"]?.ToString()?.Trim());
        //            string Description = row["Description"]?.ToString()?.Trim();

        //            long CostCenterID = _costCenterRepo.GetCostCenterByName(row["CostCenter"]?.ToString()?.Trim());
        //            long ProjectID = _projectRepository.GetProjectByName(row["ProjectName"]?.ToString()?.Trim());

        //            double Quantity = Convert.ToDouble(row["Quantity"]?.ToString()?.Trim());
        //            double Rate = Convert.ToDouble(row["Rate"]?.ToString()?.Trim());
        //            double Amount = Quantity * Rate;
        //            double Discount = Convert.ToDouble(row["Discount"]?.ToString()?.Trim());
        //            double DiscountRate = Convert.ToDouble(row["DiscountRate"]?.ToString()?.Trim());

        //            PUR_tblPurchaseQuotationHead head = new PUR_tblPurchaseQuotationHead();
        //            head.TranID = GetMaxID(TableNames.VoucherHead.TableName, TableNames.VoucherHead.PrimaryKey);
        //            head.TransactionID = GenerateTransactionID(Convert.ToInt64(FeatureTable.SalesQuotation), companyId, DateTime.Now, 0, DocumentTypeID);
        //            head.PartyID = PartyID;
        //            head.PaymentTermID = PaymentTermID;
        //            //head.DueDate = Convert.ToDateTime(ConvertToFormattedDate(DueDate));
        //            head.PaymentModeID = PaymentModeID;
        //            head.CurrencyID = CurrencyID;
        //            if (!String.IsNullOrEmpty(ExchangeRate) || ExchangeRate == "0")
        //            { head.ExchangeRate = _currRepo.GetCurrency(CurrencyID).Result.ExchangeRate; }
        //            else
        //            { head.ExchangeRate = Convert.ToDouble(ExchangeRate); }

        //            head.RefNo = RefNo;
        //            head.RefDate = Convert.ToDateTime(ConvertToFormattedDate(RefDate));
        //            head.Remarks = Remarks;
        //            //head.TotalBaseAmount = 0;
        //            head.TotalAmount = 0;

        //            head.TotalDiscount1 = 0;
        //            head.TotalDiscount2 = 0;
        //            head.TotalDiscount3 = 0;
        //            head.TotalDiscount4 = 0;
        //            head.TotalDiscount5 = 0;

        //            head.TotalTax1 = 0;
        //            head.TotalTax2 = 0;
        //            head.TotalTax3 = 0;
        //            head.TotalTax4 = 0;
        //            head.TotalTax5 = 0;

        //            head.TotalCharges1 = 0;
        //            head.TotalCharges2 = 0;
        //            head.TotalCharges3 = 0;
        //            head.TotalCharges4 = 0;
        //            head.TotalCharges5 = 0;
        //            head.TotalGrossAmount = 0;
        //            head.RemainingAmount = 0;

        //            head.VoucherTranID = 0;
        //            head.PostedTag = false;
        //            head.BranchID = BranchID;
        //            head.CompanyID = companyId;
        //            head.CreatedDate = DateTime.Now;
        //            head.CreatedUserID = userid;
        //            head.ModifiedDate = DateTime.Now;
        //            head.ModifiedUserID = userid;

        //            //filter rows
        //            PUR_tblPurchaseQuotationDetail detail = new PUR_tblPurchaseQuotationDetail();

        //            detail.TransactionID = head.TransactionID;
        //            detail.TransactionDate = head.TransactionDate;
        //            //detail.DeliveryDate = head.TransactionDate;
        //            detail.CostCenterID = CostCenterID;
        //            detail.ProjectID = ProjectID;
        //            detail.ItemID = ItemID;
        //            detail.Description = Description;
        //            detail.Quantity = Quantity;
        //            detail.Rate = Rate;
        //            detail.Amount = Quantity * Rate;
        //            //detail.BaseAmount = 0;
        //            detail.DiscountRate1 = DiscountRate;
        //            detail.Discount1 = Discount;
        //            detail.DiscountRate2 = 0;
        //            detail.Discount2 = 0;
        //            detail.DiscountRate3 = 0;
        //            detail.Discount3 = 0;
        //            detail.DiscountRate4 = 0;
        //            detail.Discount4 = 0;
        //            detail.DiscountRate5 = 0;
        //            detail.Discount5 = 0;
        //            detail.DiscountedAmount = 0;
        //            detail.TaxID = TaxID;
        //            detail.TaxRate1 = 0;
        //            detail.Tax1 = 0;
        //            detail.TaxRate2 = 0;
        //            detail.Tax2 = 0;
        //            detail.TaxRate3 = 0;
        //            detail.Tax3 = 0;
        //            detail.TaxRate4 = 0;
        //            detail.Tax4 = 0;
        //            detail.TaxRate5 = 0;
        //            detail.Tax5 = 0;
        //            detail.InclTaxAmount = 0;
        //            detail.ChargesRate1 = 0;
        //            detail.Charges1 = 0;
        //            detail.ChargesRate2 = 0;
        //            detail.Charges2 = 0;
        //            detail.ChargesRate3 = 0;
        //            detail.Charges3 = 0;
        //            detail.ChargesRate4 = 0;
        //            detail.Charges4 = 0;
        //            detail.ChargesRate5 = 0;
        //            detail.Charges5 = 0;
        //            detail.GrossAmount = 0;
        //            detail.BranchID = BranchID;

        //            head.PUR_tblPurchaseQuotationDetails.Add(detail);

        //            bool result = await InsertPurchaseQuotation(head, companyId);


        //        }

        //        response.MessageStatus = "Success";
        //        response.StatusCode = 200;
        //        response.Data = "Sales Quotations successfully imported.";
        //        response.Message = "Sales Quotations successfully imported.";
        //        return response;
        //    }
        //    catch (Exception ex)
        //    {
        //        response.MessageStatus = "Error";
        //        response.StatusCode = 500;
        //        response.Data = null;
        //        response.Message = ex.Message;
        //        return response;
        //    }
        //}
        //private long GetIdSafe(DataTable table, DataRow row, string columnName, int lineNumber, List<string> errorList)
        //{
        //    try
        //    {
        //        string name = row[columnName]?.ToString()?.Trim();
        //        int columnNumber = table.Columns.IndexOf(columnName) + 1; // +1 for 1-based index

        //        if (string.IsNullOrEmpty(name) || name == "0")
        //            return 0;
        //        if (columnName.Contains("DocumentType"))
        //        {
        //            var account = _documentTypeRepository.GetDocumentTypeNameFromId(name);

        //            if (account == null)
        //                throw new Exception("Document Type not found");

        //            return account;
        //        }
        //        else if (columnName.Contains("BranchName"))
        //        {
        //            var account = _branchRepo.GetBranchByName(name);

        //            if (account == null)
        //                throw new Exception("Branch not found");

        //            return account;
        //        }
        //        else if (columnName.Contains("PartyName"))
        //        {
        //            var account = _partyRepo.GetPartyIdFromName(name);

        //            if (account == null)
        //                throw new Exception("Party Name not found");

        //            return account;
        //        }
        //        else if (columnName.Contains("PaymentTerm"))
        //        {
        //            long account = _paymentTerm.GetPaymentTermByName(name);

        //            if (account == 0)
        //                throw new Exception("Payment Term not found");

        //            return account;
        //        }
        //        else if (columnName.Contains("PaymentMode"))
        //        {
        //            long account = _paymentMode.GetPaymentModeByName(name);

        //            if (account == 0)
        //                throw new Exception("Payment Mode not found");

        //            return account;
        //        }
        //        else if (columnName.Contains("CurrencyName"))
        //        {
        //            var account = _currRepo.GetCurrencyByName(name);

        //            if (account == null)
        //                throw new Exception("CurrencyName not found");

        //            return account;
        //        }
        //        else if (columnName.Contains("ItemName"))
        //        {
        //            var account = _itemRepo.GetItemIDFromName(name);

        //            if (account == null)
        //                throw new Exception("Item Name not found");

        //            return account;
        //        }
        //        else if (columnName.Contains("CostCenter"))
        //        {
        //            var account = _costCenterRepo.GetCostCenterByName(name);

        //            if (account == null)
        //                throw new Exception("Cost Center not found");

        //            return account;
        //        }
        //        else if (columnName.Contains("ProjectName"))
        //        {
        //            var account = _projectRepository.GetProjectByName(name);

        //            if (account == null)
        //                throw new Exception("Project Name not found");

        //            return account;
        //        }
        //        else
        //        {
        //            long taxId = _taxRepo.getTaxByName(name, "SI");
        //            if (taxId == 0)
        //                throw new Exception("Tax not found");

        //            return taxId;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        string rawValue = row[columnName]?.ToString() ?? "NULL";
        //        int columnNumber = table.Columns.IndexOf(columnName) + 1;

        //        string errorMsg = $"[Row {lineNumber}, Col {columnNumber}] Column: '{columnName}', Value: '{rawValue}' → {ex.Message}";

        //        errorList.Add(errorMsg);
        //        Console.WriteLine(errorMsg);

        //        return 0;
        //    }
        //}

    }
}
