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
    public class PurchaseInvoiceReturnRepository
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

        public PurchaseInvoiceReturnRepository(clsGeneralFunction general, CurrencyRepository currRepo, CompanyRepository compRepo,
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

        #region ------------------------Purchase Invoice Return-------------------------
        public PurchaseInvRtnResult GetPurchaseInvoiceReturn(int companyId, PurchaseInvoiceReturnFilter filter)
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
            parameters.Add("@PageNumber", filter.PageNumber);
            parameters.Add("@PageSize", filter.PageSize);
            parameters.Add("@TotalCount", dbType: DbType.Int32, direction: ParameterDirection.Output);

            using var multi = connection.QueryMultiple("sp_GetPurchaseInvoiceReturn", parameters, commandType: CommandType.StoredProcedure);
            var heads = multi.Read<PUR_tblPurInvReturnHead>().ToList();
            var details = multi.Read<PUR_tblPurInvReturnDetail>().ToList();

            foreach (var head in heads)
            {
                head.PUR_tblPurInvReturnDetails = details
                    .Where(d => d.TranID == head.TranID)
                    .ToList();
            }

            int totalCount = parameters.Get<int>("@TotalCount");

            return new PurchaseInvRtnResult
            {
                PurchaseInvReturn = heads,
                TotalCount = totalCount
            };
        }

       public PUR_tblPurInvReturnHead GetPurchaseInvoiceReturnById(long tranId)
        {
            using var connection = new SqlConnection(GetConnectionString());
            var parameters = new DynamicParameters();
            parameters.Add("@TranID", tranId);

            using var multi = connection.QueryMultiple("sp_GetPurchaseInvoiceReturnById", parameters, commandType: CommandType.StoredProcedure);

            var head = multi.ReadFirstOrDefault<PUR_tblPurInvReturnHead>();
            if (head != null)
            {
                head.PUR_tblPurInvReturnDetails = multi.Read<PUR_tblPurInvReturnDetail>().ToList();
            }

            return head;
        }


        public async Task<bool> InsertPurchaseInvoiceReturn(PUR_tblPurInvReturnHead head, int CompanyId)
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

                        connection.Execute("sp_InsertPurchaseInvoiceReturn", parameters, transaction, commandType: CommandType.StoredProcedure);

                        long newTranID = head.TranID;

                        // 2. Insert Detail Records
                        foreach (var detail in head.PUR_tblPurInvReturnDetails)
                        {
                            //List<CFG_tblCompanyConfig> config = await _compRepo.getCompanyConfigByType("General", "Tax", head.CompanyID);

                            string tax = objgeneral.CalculateTax(detail.TaxID, detail.BaseQuantityReturn, detail.Rate, 0, detail.Tax1, detail.Tax2, detail.Tax3, detail.Tax4, detail.Tax5, detail.Discount1, detail.Discount2, detail.Discount3, detail.Discount4, detail.Discount5, CompanyId);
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

                            connection.Execute("sp_InsertPurchaseInvoiceReturnDetail", detailParams, transaction, commandType: CommandType.StoredProcedure);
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

        public async Task<bool> UpdatePurchaseInvoiceReturn(PUR_tblPurInvReturnHead head, string ipAddress, int CompanyId)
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

                        connection.Execute("sp_UpdatePurchaseInvoiceReturn", parameters, transaction, commandType: CommandType.StoredProcedure);

                        long newTranID = head.TranID;

                        // 2. Insert Detail Records
                        foreach (var detail in head.PUR_tblPurInvReturnDetails)
                        {
                            //string tax = objgeneral.CalculateTax(detail.TaxID, detail.Quantity, detail.Rate, 0, detail.Tax1, detail.Tax2, detail.Tax3, detail.Tax4, detail.Tax5, detail.Discount1, detail.Discount2, detail.Discount3, detail.Discount4, detail.Discount5, CompanyId);
                            //var valueList = tax.Split(',')
                            //  .Select(v => Convert.ToDecimal(v.Trim()))
                            //.ToList();
                            //try
                            //{
                            //    detail.Tax1 = Convert.ToDouble(valueList[0]);
                            //    detail.Tax2 = Convert.ToDouble(valueList[1]);
                            //    detail.Tax3 = Convert.ToDouble(valueList[2]);
                            //    detail.Tax4 = Convert.ToDouble(valueList[3]);
                            //    detail.Tax5 = Convert.ToDouble(valueList[4]);
                            //}
                            //catch (Exception ex)
                            //{

                            //}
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
                                connection.Execute("sp_UpdatePurchaseInvoiceReturnDetail", detailParams, transaction, commandType: CommandType.StoredProcedure);
                            }
                            else
                            {
                                detailParams.Add("@TranID", head.TranID);
                                connection.Execute("sp_InsertPurchaseInvoiceReturnDetail", detailParams, transaction, commandType: CommandType.StoredProcedure);

                            }
                        }

                        transaction.Commit();
                        List<object> objectList = head.PUR_tblPurInvReturnDetails.Cast<object>().ToList();

                        objgeneral.InsertSystemLogs(
                          head, objectList, "",
                          Convert.ToInt64(FeatureTable.PurchaseInvoice), Convert.ToInt64(Activity.Edit),
                          head.ModifiedUserID, head.TranID, ipAddress, "User updated the purchase invoice", LogActionType.UserLog, head.CompanyID);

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


        public int DeletePurchaseInvoiceReturn(long tranId, string ipAddress)
        {
            using var connection = new SqlConnection(GetConnectionString());

            var p = new DynamicParameters();
            p.Add("@TranID", tranId);
            p.Add("@RetVal", dbType: DbType.Int32,
                             direction: ParameterDirection.ReturnValue);

            connection.Execute("dbo.sp_DeletePurchaseInvoiceReturn",
                               p,
                               commandType: CommandType.StoredProcedure);

            int result = p.Get<int>("@RetVal");

            try
            {
                // Assuming you want to log deletion with minimal info
                objgeneral.InsertSystemLogs(
                    null, null, "",
                    Convert.ToInt64(FeatureTable.PurchaseInvoice), Convert.ToInt64(Activity.Delete),
                    0, tranId, ipAddress, "User deleted the purchase invoice return", LogActionType.UserLog, 0);
            }
            catch { }

            return result;
        }
        public async Task<int> DeleteMultiPurchaseInvoiceReturn(List<long> ids)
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
                            //string res = objgeneral.CheckDeleteValidation("TranId", id, TableNameEnum.PUR_tblPurchaseInvoiceHead.ToString());
                           // if (res == "")
                           // {
                                var parameters = new DynamicParameters();
                                parameters.Add("@TranID", id);
                                parameters.Add("@RetVal", dbType: DbType.Int32,
                             direction: ParameterDirection.ReturnValue);

                                int rowsAffected = await db.ExecuteAsync(
                                    "sp_DeletePurchaseInvoiceReturn",
                                    parameters,
                                    transaction: transaction,
                                    commandType: CommandType.StoredProcedure);

                                totalRowsAffected += rowsAffected;
                            //}
                           // else
                           // {
                             //   throw new Exception("Delete conflict");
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

        private DynamicParameters PrepareParams(PUR_tblPurInvReturnHead p)
        {
            var d = new DynamicParameters();

            d.Add("@TranID", p.TranID);
            d.Add("@TransactionID", p.TransactionID);
            d.Add("@DocumentTypeID", p.DocumentTypeID);
            d.Add("@TransactionDate", p.TransactionDate);
            d.Add("@PartyID", p.PartyID);
            d.Add("@PaymentTermID", p.PaymentTermID);
            d.Add("@PaymentModeID", p.PaymentModeID);
            d.Add("@RefNo", p.RefNo);
            d.Add("@RefDate", p.RefDate);
            d.Add("@Remarks", p.Remarks);
            d.Add("@VoucherTranID", p.VoucherTranID);
            d.Add("@PostedTag", p.PostedTag);
            d.Add("@BranchID", p.BranchID);
            d.Add("@CompanyID", p.CompanyID);
            d.Add("@CreatedUserID", p.CreatedUserID);
            d.Add("@Createddate", p.Createddate);
            d.Add("@ModifiedUserID", p.ModifiedUserID);
            d.Add("@Modifieddate", p.ModifiedDate);
            d.Add("@WarehouseID", p.WarehouseID);
            d.Add("@Status", p.Status);

            return d;
        }

        private DynamicParameters PrepareDetailParams(PUR_tblPurInvReturnDetail p)
        {
            var d = new DynamicParameters();

            //d.Add("@TranDtlID", p.TranDtlID);
            d.Add("@TranID", p.TranID);
            d.Add("@TransactionID", p.TransactionID);
            d.Add("@TransactionDate", p.TransactionDate);
            d.Add("@WarehouseID", p.WarehouseID);
            d.Add("@DeliveryDate", p.DeliveryDate);
            d.Add("@ItemID", p.ItemID);
            d.Add("@BatchNumber", p.BatchNumber);
            d.Add("@SubBatchNumber1", p.SubBatchNumber1);
            d.Add("@SubBatchNumber2", p.SubBatchNumber2);
            d.Add("@Mfgdate", p.Mfgdate);
            d.Add("@Expdate", p.Expdate);
            d.Add("@StockTypeID", p.StockTypeID);
            d.Add("@GRNBaseQuantity", p.GRNBaseQuantity);
            d.Add("@BaseQuantityReturn", p.BaseQuantityReturn);
            d.Add("@BaseQuantityUoMID", p.BaseQuantityUoMID);
            d.Add("@Conversion", p.Conversion);
            d.Add("@GRNQuantity", p.GRNQuantity);
            d.Add("@GRNQuantityUoMID", p.GRNQuantityUoMID);
            d.Add("@QuantityReturn", p.QuantityReturn);
            d.Add("@GrossWeight", p.GrossWeight);
            d.Add("@TareWeight", p.TareWeight);
            d.Add("@Rate", p.Rate);
            d.Add("@TotalBaseAmount", p.TotalBaseAmount);
            d.Add("@Amount", p.Amount);
            d.Add("@ChangedAmount", p.ChangedAmount);
            d.Add("@DiscountRate1", p.DiscountRate1);
            d.Add("@Discount1", p.Discount1);
            d.Add("@DiscountRate2", p.DiscountRate2);
            d.Add("@Discount2", p.Discount2);
            d.Add("@DiscountRate3", p.DiscountRate3);
            d.Add("@Discount3", p.Discount3);
            d.Add("@DiscountRate4", p.DiscountRate4);
            d.Add("@Discount4", p.Discount4);
            d.Add("@DiscountRate5", p.DiscountRate5);
            d.Add("@Discount5", p.Discount5);
            d.Add("@DiscountedAmount", p.DiscountedAmount);
            d.Add("@TaxID", p.TaxID);
            d.Add("@TaxRate1", p.TaxRate1);
            d.Add("@Tax1", p.Tax1);
            d.Add("@TaxRate2", p.TaxRate2);
            d.Add("@Tax2", p.Tax2);
            d.Add("@TaxRate3", p.TaxRate3);
            d.Add("@Tax3", p.Tax3);
            d.Add("@TaxRate4", p.TaxRate4);
            d.Add("@Tax4", p.Tax4);
            d.Add("@TaxRate5", p.TaxRate5);
            d.Add("@Tax5", p.Tax5);
            d.Add("@InclTaxAmount", p.InclTaxAmount);
            d.Add("@ChargesRate1", p.ChargesRate1);
            d.Add("@Charges1", p.Charges1);
            d.Add("@ChargesRate2", p.ChargesRate2);
            d.Add("@Charges2", p.Charges2);
            d.Add("@ChargesRate3", p.ChargesRate3);
            d.Add("@Charges3", p.Charges3);
            d.Add("@ChargesRate4", p.ChargesRate4);
            d.Add("@Charges4", p.Charges4);
            d.Add("@ChargesRate5", p.ChargesRate5);
            d.Add("@Charges5", p.Charges5);
            d.Add("@GrossAmount", p.GrossAmount);
            d.Add("@ChangedGrossAmount", p.ChangedGrossAmount);
            d.Add("@BranchID", p.BranchID);
            d.Add("@CompanyID", p.CompanyID);

            return d;
        }


        #endregion
    }
}
