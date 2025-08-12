using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using Dapper;
using ERP_BLL.Classes;
using MODELS_DLL.Models;
using static ERP_BLL.Classes.clsGeneralFunction;

namespace BL_DLL.SupplyChainRepo
{
    public class RequisitionRepository
    {
        private readonly clsGeneralFunction _general;

        public RequisitionRepository(clsGeneralFunction general)
        {
            _general = general;
        }

        public async Task<RequisitionResult> GetAllRequisitionsWithDetails(long? companyId, RequisitionFilter filter)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@DocumentTypeID", filter.DocumentTypeID);
                parameters.Add("@TransactionID", filter.TransactionID);
                parameters.Add("@WorkflowID", filter.WorkflowID);
                parameters.Add("@DateFrom", filter.DateFrom);
                parameters.Add("@DateTo", filter.DateTo);
                parameters.Add("@PageNumber", filter.PageNumber);
                parameters.Add("@PageSize", filter.PageSize);
                parameters.Add("@TotalCount", dbType: DbType.Int32, direction: ParameterDirection.Output);

                var requisitionDict = new Dictionary<long, SC_tblRequisitionHead>();

                var result = await db.QueryAsync<SC_tblRequisitionHead, SC_tblRequisitionDetail, SC_tblRequisitionHead>(
                    "sp_GetRequisitionsWithDetails",
                    (head, detail) =>
                    {
                        if (!requisitionDict.TryGetValue(head.TranID, out var requisition))
                        {
                            requisition = head;
                            requisition.SC_tblRequisitionDetail = new List<SC_tblRequisitionDetail>();
                            requisitionDict.Add(requisition.TranID, requisition);
                        }

                        if (detail != null && detail.TranDtlID != 0)
                        {
                            requisition.SC_tblRequisitionDetail.Add(detail);
                        }

                        return requisition;
                    },
                    parameters,
                    splitOn: "TranDtlID",
                    commandType: CommandType.StoredProcedure
                );

                int totalCount = parameters.Get<int>("@TotalCount");

                return new RequisitionResult
                {
                    Requisitions = requisitionDict.Values.ToList(),
                    TotalCount = totalCount
                };
            }
        }

        public async Task<SC_tblRequisitionHead> GetRequisitionByTranID(long tranId)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@TranID", tranId);

                var requisitionDict = new Dictionary<long, SC_tblRequisitionHead>();

                var result = await db.QueryAsync<SC_tblRequisitionHead, SC_tblRequisitionDetail, SC_tblRequisitionHead>(
                    "sp_GetRequisitionByTranID",
                    (head, detail) =>
                    {
                        if (!requisitionDict.TryGetValue(head.TranID, out var requisition))
                        {
                            requisition = head;
                            requisition.SC_tblRequisitionDetail = new List<SC_tblRequisitionDetail>();
                            requisitionDict.Add(requisition.TranID, requisition);
                        }

                        if (detail != null && detail.TranDtlID != 0)
                        {
                            requisition.SC_tblRequisitionDetail.Add(detail);
                        }

                        return requisition;
                    },
                    parameters,
                    splitOn: "TranDtlID",
                    commandType: CommandType.StoredProcedure
                );

                return requisitionDict.Values.FirstOrDefault();
            }
        }

        public async Task<string> CreateRequisitionWithDetails(SC_tblRequisitionHead head)
        {
            long tranID = GetMaxID("SC_tblRequisitionHead", "TranID");
            head.TranID = tranID;

            using (var db = new SqlConnection(GetConnectionString()))
            {
                await db.OpenAsync();
                using (var transaction = db.BeginTransaction())
                {
                    try
                    {
                        // Insert Head
                        var headParams = new DynamicParameters();
                        headParams.Add("@TranID", head.TranID);
                        headParams.Add("@DocumentTypeID", head.DocumentTypeID);
                        headParams.Add("@TransactionID", head.TransactionID);
                        headParams.Add("@Transactiondate", head.Transactiondate);
                        headParams.Add("@DepartmentID", head.DepartmentID);
                        headParams.Add("@ReceiverWarehouseID", head.ReceiverWarehouseID);
                        headParams.Add("@WorkflowID", head.WorkflowID);
                        headParams.Add("@Narration", head.Narration);
                        headParams.Add("@CreatedUserID", head.CreatedUserID);
                        headParams.Add("@ModifiedUserID", head.ModifiedUserID);
                        headParams.Add("@CompanyID", head.CompanyID);
                        headParams.Add("@BranchID", head.BranchID);
                        headParams.Add("@DivisionID", head.DivisionID);
                        headParams.Add("@Status", head.Status);
                        headParams.Add("@ApprovalStatus", head.ApprovalStatus);

                        await db.ExecuteAsync("sp_SC_CreateRequisitionHead", headParams, transaction, commandType: CommandType.StoredProcedure);

                        // Insert Details
                        foreach (var detail in head.SC_tblRequisitionDetail)
                        {
                            var detailParams = new DynamicParameters();
                            detailParams.Add("@TranID", head.TranID);
                            detailParams.Add("@TransactionID", detail.TransactionID);
                            detailParams.Add("@TransactionDate", detail.TransactionDate);
                            detailParams.Add("@ItemID", detail.ItemID);
                            detailParams.Add("@ItemDescription", detail.ItemDescription);
                            detailParams.Add("@BaseQuantity", detail.BaseQuantity);
                            detailParams.Add("@QuantityUoMID", detail.QuantityUoMID);
                            detailParams.Add("@Conversion", detail.Conversion);
                            detailParams.Add("@Quantity", detail.Quantity);
                            detailParams.Add("@PackUoMID", detail.PackUoMID);
                            detailParams.Add("@PartyID", detail.PartyID);
                            detailParams.Add("@Remarks", detail.Remarks);
                            detailParams.Add("@RequiredBy", detail.RequiredBy);
                            detailParams.Add("@MRID", detail.MRID);
                            detailParams.Add("@MRDtlID", detail.MRDtlID);
                            detailParams.Add("@BranchID", detail.BranchID);
                            detailParams.Add("@CompanyID", detail.CompanyID);

                            await db.ExecuteAsync("sp_SC_CreateRequisitionDetail", detailParams, transaction, commandType: CommandType.StoredProcedure);
                        }

                        transaction.Commit();
                        return "Inserted Successfully";
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        throw new Exception("Insertion Failed: " + ex.Message);
                    }
                }
            }
        }

        public async Task<string> UpdateRequisitionWithDetails(SC_tblRequisitionHead head)
        {
            using (var db = new SqlConnection(GetConnectionString()))
            {
                await db.OpenAsync();
                using (var transaction = db.BeginTransaction())
                {
                    try
                    {
                        // Update Head
                        var headParams = new DynamicParameters();
                        headParams.Add("@TranID", head.TranID);
                        headParams.Add("@DocumentTypeID", head.DocumentTypeID);
                        headParams.Add("@TransactionID", head.TransactionID);
                        headParams.Add("@Transactiondate", head.Transactiondate);
                        headParams.Add("@DepartmentID", head.DepartmentID);
                        headParams.Add("@ReceiverWarehouseID", head.ReceiverWarehouseID);
                        headParams.Add("@WorkflowID", head.WorkflowID);
                        headParams.Add("@Narration", head.Narration);
                        headParams.Add("@ModifiedUserID", head.ModifiedUserID);
                        headParams.Add("@CompanyID", head.CompanyID);
                        headParams.Add("@BranchID", head.BranchID);
                        headParams.Add("@DivisionID", head.DivisionID);
                        headParams.Add("@Status", head.Status);
                        headParams.Add("@ApprovalStatus", head.ApprovalStatus);

                        await db.ExecuteAsync("sp_SC_UpdateRequisitionHead", headParams, transaction, commandType: CommandType.StoredProcedure);

                        // Delete existing details
                        await db.ExecuteAsync("sp_SC_DeleteRequisitionDetailByTranId", new { TranID = head.TranID }, transaction, commandType: CommandType.StoredProcedure);

                        // Insert new details
                        foreach (var detail in head.SC_tblRequisitionDetail)
                        {
                            var detailParams = new DynamicParameters();
                            detailParams.Add("@TranID", head.TranID);
                            detailParams.Add("@TransactionID", detail.TransactionID);
                            detailParams.Add("@TransactionDate", detail.TransactionDate);
                            detailParams.Add("@ItemID", detail.ItemID);
                            detailParams.Add("@ItemDescription", detail.ItemDescription);
                            detailParams.Add("@BaseQuantity", detail.BaseQuantity);
                            detailParams.Add("@QuantityUoMID", detail.QuantityUoMID);
                            detailParams.Add("@Conversion", detail.Conversion);
                            detailParams.Add("@Quantity", detail.Quantity);
                            detailParams.Add("@PackUoMID", detail.PackUoMID);
                            detailParams.Add("@PartyID", detail.PartyID);
                            detailParams.Add("@Remarks", detail.Remarks);
                            detailParams.Add("@RequiredBy", detail.RequiredBy);
                            detailParams.Add("@MRID", detail.MRID);
                            detailParams.Add("@MRDtlID", detail.MRDtlID);
                            detailParams.Add("@BranchID", detail.BranchID);
                            detailParams.Add("@CompanyID", detail.CompanyID);

                            await db.ExecuteAsync("sp_SC_CreateRequisitionDetail", detailParams, transaction, commandType: CommandType.StoredProcedure);
                        }

                        transaction.Commit();
                        return "Updated Successfully";
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        throw new Exception("Update Failed: " + ex.Message);
                    }
                }
            }
        }

        public async Task<int> DeleteRequisitionMaster(long tranID)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@TranID", tranID);

                return await db.ExecuteAsync("sp_SC_DeleteRequisitionHead", parameters, commandType: CommandType.StoredProcedure);
            }
        }
        public async Task<int> DeleteMultipleRequisitionMaster(List<long> tranID)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                foreach (var del in tranID)
                {
                    var parameters = new DynamicParameters();
                    parameters.Add("@TranID", del);

                    await db.ExecuteAsync("sp_SC_DeleteRequisitionHead", parameters, commandType: CommandType.StoredProcedure);
                }
            }
            return 0;
        }

    }
}
