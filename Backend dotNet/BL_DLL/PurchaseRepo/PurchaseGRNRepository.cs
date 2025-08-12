using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BL_DLL.Controller.GeneralLedger;
using BL_DLL.Controller.SupplyChain;
using BL_DLL.Controller;
using BL_DLL.GeneralRepo;
using Dapper;
using ERP_BLL.Classes;
using Microsoft.Extensions.Configuration;
using MODELS_DLL.Models.Purchase;
using static ERP_BLL.Classes.clsGeneralFunction;
using System.Data.SqlClient;

namespace BL_DLL.PurchaseRepo
{
    public class PurchaseGRNRepository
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

        public PurchaseGRNRepository(clsGeneralFunction general, CurrencyRepository currRepo, CompanyRepository compRepo,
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
        #region ------------------------Purchase Order-------------------------
        public PurchaseGRNResult GetPurchaseGRNs(int companyId, PurchaseGRNFilter filter)
        {
            using var connection = new SqlConnection(GetConnectionString());

            var parameters = new DynamicParameters();
            parameters.Add("@CompanyID", companyId);
            parameters.Add("@TransactionID", filter.TransactionID);
            parameters.Add("@DateFrom", filter.DateFrom);
            parameters.Add("@DateTo", filter.DateTo);
            parameters.Add("@PartyName", filter.PartyName);
            parameters.Add("@PageNumber", filter.PageNumber);
            parameters.Add("@PageSize", filter.PageSize);
            parameters.Add("@TotalCount", dbType: DbType.Int32, direction: ParameterDirection.Output);

            using var multi = connection.QueryMultiple("sp_GetPurchaseGRN", parameters, commandType: CommandType.StoredProcedure);
            var heads = multi.Read<SC_tblPurGoodReceipthead>().ToList();
            var details = multi.Read<SC_tblPurGoodReceiptdetail>().ToList();

            foreach (var head in heads)
            {
                head.SC_tblPurGoodReceiptdetails = details
                    .Where(d => d.TranID == head.TranID)
                    .ToList();
            }

            int totalCount = parameters.Get<int>("@TotalCount");

            return new PurchaseGRNResult
            {
                PurchaseGRN = heads,
                TotalCount = totalCount
            };
        }
        public SC_tblPurGoodReceipthead GetPurchaseGRNById(long tranId)
        {
            using var connection = new SqlConnection(GetConnectionString());
            var parameters = new DynamicParameters();
            parameters.Add("@TranID", tranId);

            using var multi = connection.QueryMultiple("sp_GetPurchaseGRNById", parameters, commandType: CommandType.StoredProcedure);

            var head = multi.ReadFirstOrDefault<SC_tblPurGoodReceipthead>();
            if (head != null)
            {
                head.SC_tblPurGoodReceiptdetails = multi.Read<SC_tblPurGoodReceiptdetail>().ToList();
            }

            return head;
        }

        public async Task<bool> InsertPurchaseGRN(SC_tblPurGoodReceipthead head, int CompanyId)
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
                        parameters.Add("@ModifiedUserID", head.CreatedUserID);
                        connection.Execute("sp_InsertPurchaseGRN", parameters, transaction, commandType: CommandType.StoredProcedure);

                        long newTranID = head.TranID;

                        // 2. Insert Detail Records
                        foreach (var detail in head.SC_tblPurGoodReceiptdetails)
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

                            connection.Execute("sp_InsertPurchaseGRNDetail", detailParams, transaction, commandType: CommandType.StoredProcedure);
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

        public async Task<bool> UpdatePurchaseGRN(SC_tblPurGoodReceipthead head, string ipAddress, int CompanyId)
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
                        //headParams.Add("@TranID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                        parameters.Add("@ModifiedUserID", head.CreatedUserID);
                        connection.Execute("sp_UpdatePurchaseGRN", parameters, transaction, commandType: CommandType.StoredProcedure);

                        long newTranID = head.TranID;

                        // 2. Insert Detail Records
                        foreach (var detail in head.SC_tblPurGoodReceiptdetails)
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
                                connection.Execute("sp_UpdatePurchaseGRNDetail", detailParams, transaction, commandType: CommandType.StoredProcedure);
                            }
                            else
                            {
                                detailParams.Add("@TranID", head.TranID);
                                connection.Execute("sp_InsertPurchaseGRNDetail", detailParams, transaction, commandType: CommandType.StoredProcedure);

                            }
                        }

                        transaction.Commit();
                        List<object> objectList = head.SC_tblPurGoodReceiptdetails.Cast<object>().ToList();

                        objgeneral.InsertSystemLogs(
                          head, objectList, "",
                          Convert.ToInt64(FeatureTable.PurchaseOrder), Convert.ToInt64(Activity.Edit),
                          0, head.TranID, ipAddress, "User updated the purchase Order", LogActionType.UserLog, head.CompanyID);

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


        public int DeletePurchaseGRN(long tranId, string ipAddress)
        {
            using var connection = new SqlConnection(GetConnectionString());

            var p = new DynamicParameters();
            p.Add("@TranID", tranId);
            p.Add("@RetVal", dbType: DbType.Int32,
                             direction: ParameterDirection.ReturnValue);

            connection.Execute("dbo.sp_DeletePurchaseGRN",
                               p,
                               commandType: CommandType.StoredProcedure);

            int result = p.Get<int>("@RetVal");

            try
            {
                // Assuming you want to log deletion with minimal info
                objgeneral.InsertSystemLogs(
                    null, null, "",
                    Convert.ToInt64(FeatureTable.PurchaseOrder), Convert.ToInt64(Activity.Delete),
                    0, tranId, ipAddress, "User deleted the purchase GRN", LogActionType.UserLog, 0);
            }
            catch { }

            return result;
        }
        public async Task<int> DeleteMultiPurchaseGRN(List<long> ids)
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
                            //string res = objgeneral.CheckDeleteValidation("TranId", id, TableNameEnum.SC_tblPurOrderhead.ToString());
                            //if (res == "")
                            //{
                            var parameters = new DynamicParameters();
                            parameters.Add("@TranID", id);
                            parameters.Add("@RetVal", dbType: DbType.Int32,
                         direction: ParameterDirection.ReturnValue);

                            int rowsAffected = await db.ExecuteAsync(
                                "sp_DeletePurchaseGRN",
                                parameters,
                                transaction: transaction,
                                commandType: CommandType.StoredProcedure);

                            totalRowsAffected += rowsAffected;
                            //}
                            //else
                            // {
                            //    throw new Exception("Delete conflict");
                            // }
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

        private DynamicParameters PrepareParams(SC_tblPurGoodReceipthead p)
        {
            var d = new DynamicParameters();

            d.Add("@TranID", p.TranID);
            d.Add("@DocumentTypeID", p.DocumentTypeID);
            d.Add("@TransactionID", p.TransactionID);
            d.Add("@Transactiondate", p.TransactionDate);
            d.Add("@PartyID", p.PartyID);
            d.Add("@DepartmentID", p.DepartmentID);
            d.Add("@ReceiverWarehouseID", p.ReceiverWarehouseID);
            d.Add("@PaymentTermID", p.PaymentTermID);
            d.Add("@PaymentModeID", p.PaymentModeID);
            d.Add("@VehicleNumber", p.VehicleNumber);
            d.Add("@DriverName", p.DriverName);
            d.Add("@DriverAddress", p.DriverAddress);
            d.Add("@DriverContactNumber", p.DriverContactNumber);
            d.Add("@CurrencyID", p.CurrencyID);
            d.Add("@ExchangeRate", p.ExchangeRate);
            d.Add("@TotalAmount", p.TotalAmount);
            d.Add("@TotalBaseAmount", p.TotalBaseAmount);
            d.Add("@Narration", p.Narration);
            d.Add("@EmployeeID", p.EmployeeID);
            d.Add("@CommissionRate", p.CommissionRate);
            d.Add("@CommissionPerPiece", p.CommissionPerPiece);
            d.Add("@CommissionAmount", p.CommissionAmount);
            d.Add("@Referenceno", p.Referenceno);
            d.Add("@Referencedate", p.Referencedate);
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
            d.Add("@VoucherTranID", p.VoucherTranID);
            d.Add("@PostedTag", p.PostedTag);
            //d.Add("@CreatedUserID", p.CreatedUserID);
            //d.Add("@Createddate", p.Createddate);
            //d.Add("@ModifiedUserID", p.ModifiedUserID);
            //d.Add("@Modifieddate", p.Modifieddate);
            d.Add("@CompanyID", p.CompanyID);
            d.Add("@BranchID", p.BranchID);
            d.Add("@DivisionID", p.DivisionID);
            d.Add("@Status", p.Status);

            return d;
        }

        private DynamicParameters PrepareDetailParams(SC_tblPurGoodReceiptdetail dDetail)
        {
            var d = new DynamicParameters();

            d.Add("@TranID", dDetail.TranID);
            //d.Add("@TranDtlID", dDetail.TranDtlID);
            d.Add("@TransactionID", dDetail.TransactionID);
            d.Add("@TransactionDate", dDetail.TransactionDate);
            d.Add("@GPID", dDetail.GPID);
            d.Add("@GPDtlID", dDetail.GPDtlID);
            d.Add("@POID", dDetail.POID);
            d.Add("@PODtlID", dDetail.PODtlID);
            d.Add("@WarehouseID", dDetail.WarehouseID);
            d.Add("@DeliveryDate", dDetail.DeliveryDate);
            d.Add("@CommissionRate", dDetail.CommissionRate);
            d.Add("@CommissionPerPiece", dDetail.CommissionPerPiece);
            d.Add("@CommissionAmount", dDetail.CommissionAmount);
            d.Add("@ItemID", dDetail.ItemID);
            d.Add("@BatchNumber", dDetail.BatchNumber);
            d.Add("@SubBatchNumber1", dDetail.SubBatchNumber1);
            d.Add("@SubBatchNumber2", dDetail.SubBatchNumber2);
            d.Add("@Mfgdate", dDetail.Mfgdate);
            d.Add("@Expdate", dDetail.Expdate);
            d.Add("@StockTypeID", dDetail.StockTypeID);
            d.Add("@BaseQuantity", dDetail.BaseQuantity);
            d.Add("@BaseQuantityUoMID", dDetail.BaseQuantityUoMID);
            d.Add("@Conversion", dDetail.Conversion);
            d.Add("@Quantity", dDetail.Quantity);
            d.Add("@QuantityUoMID", dDetail.QuantityUoMID);
            d.Add("@GrossWeight", dDetail.GrossWeight);
            d.Add("@TareWeight", dDetail.TareWeight);
            d.Add("@Quantityremain", dDetail.Quantityremain);
            d.Add("@BaseQuantityremain", dDetail.BaseQuantityremain);
            d.Add("@Rate", dDetail.Rate);
            d.Add("@TotalBaseAmount", dDetail.TotalBaseAmount);
            d.Add("@Amount", dDetail.Amount);
            d.Add("@DiscountRate1", dDetail.DiscountRate1);
            d.Add("@Discount1", dDetail.Discount1);
            d.Add("@DiscountRate2", dDetail.DiscountRate2);
            d.Add("@Discount2", dDetail.Discount2);
            d.Add("@DiscountRate3", dDetail.DiscountRate3);
            d.Add("@Discount3", dDetail.Discount3);
            d.Add("@DiscountRate4", dDetail.DiscountRate4);
            d.Add("@Discount4", dDetail.Discount4);
            d.Add("@DiscountRate5", dDetail.DiscountRate5);
            d.Add("@Discount5", dDetail.Discount5);
            d.Add("@DiscountedAmount", dDetail.DiscountedAmount);
            d.Add("@TaxID", dDetail.TaxID);
            d.Add("@TaxRate1", dDetail.TaxRate1);
            d.Add("@Tax1", dDetail.Tax1);
            d.Add("@TaxRate2", dDetail.TaxRate2);
            d.Add("@Tax2", dDetail.Tax2);
            d.Add("@TaxRate3", dDetail.TaxRate3);
            d.Add("@Tax3", dDetail.Tax3);
            d.Add("@TaxRate4", dDetail.TaxRate4);
            d.Add("@Tax4", dDetail.Tax4);
            d.Add("@TaxRate5", dDetail.TaxRate5);
            d.Add("@Tax5", dDetail.Tax5);
            d.Add("@InclTaxAmount", dDetail.InclTaxAmount);
            d.Add("@ChargesRate1", dDetail.ChargesRate1);
            d.Add("@Charges1", dDetail.Charges1);
            d.Add("@ChargesRate2", dDetail.ChargesRate2);
            d.Add("@Charges2", dDetail.Charges2);
            d.Add("@ChargesRate3", dDetail.ChargesRate3);
            d.Add("@Charges3", dDetail.Charges3);
            d.Add("@ChargesRate4", dDetail.ChargesRate4);
            d.Add("@Charges4", dDetail.Charges4);
            d.Add("@ChargesRate5", dDetail.ChargesRate5);
            d.Add("@Charges5", dDetail.Charges5);
            d.Add("@GrossAmount", dDetail.GrossAmount);
            d.Add("@BranchID", dDetail.BranchID);
            d.Add("@CompanyID", dDetail.CompanyID);

            return d;
        }

        #endregion

    }
}