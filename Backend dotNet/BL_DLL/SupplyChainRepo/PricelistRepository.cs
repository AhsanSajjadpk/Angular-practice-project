using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using Dapper;
using DocumentFormat.OpenXml.Office2010.ExcelAc;
using ERP_BLL.Classes;
using MODELS_DLL.Models;
using static ERP_BLL.Classes.clsGeneralFunction;
using static Org.BouncyCastle.Asn1.Cmp.Challenge;

namespace BL_DLL.SupplyChainRepo
{
    public class PricelistRepository
    {
        private readonly clsGeneralFunction objgeneral;

        public PricelistRepository(clsGeneralFunction general)
        {
            objgeneral = general;
        }

        #region -------------------Pricelist Master Setup--------------------

        public async Task<PriceListResult> GetAllPriceListsWithDetails(long? companyId, PriceListFilter filter)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@CompanyID", companyId);
                parameters.Add("@PriceListTitle", filter.PriceListTitle);
                parameters.Add("@Effectfrom", filter.Effectfrom);
                parameters.Add("@Effectto", filter.Effectto);
                parameters.Add("@PartyID", filter.PartyID);
                parameters.Add("@PageNumber", filter.PageNumber);
                parameters.Add("@PageSize", filter.PageSize);
                parameters.Add("@TotalCount", dbType: DbType.Int32, direction: ParameterDirection.Output);

                var priceListDict = new Dictionary<long, SC_tblPricelistMaster>();
                var result = await db.QueryAsync<SC_tblPricelistMaster, SC_tblPricelistDetail, SC_tblPricelistMaster>(
                    "sp_GetAllPriceListsWithDetails",
                    (master, detail) =>
                    {
                        if (!priceListDict.TryGetValue(master.TranID, out var priceMaster))
                        {
                            priceMaster = master;
                            priceMaster.SC_tblPricelistDetail = new List<SC_tblPricelistDetail>();
                            priceListDict.Add(priceMaster.TranID, priceMaster);
                        }

                        // Check that detail is valid (null-safe)
                        if (detail != null && detail.TranDtlID != 0)
                        {
                            priceMaster.SC_tblPricelistDetail.Add(detail);
                        }

                        return priceMaster;
                    },
                    parameters,
                    splitOn: "TranDtlID",  // Make sure it's exactly the first column of second object
                    commandType: CommandType.StoredProcedure
                );

                int totalCount = parameters.Get<int>("@TotalCount");

                return new PriceListResult
                {
                    PriceList = priceListDict.Values.ToList(),
                    TotalCount = totalCount
                };
                 
            }
        }

        public async Task<List<SC_tblPricelistMaster>> GetPriceListByTranID(long tranId)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@TranID", tranId);


                var priceListDict = new Dictionary<long, SC_tblPricelistMaster>();

                var result = await db.QueryAsync<SC_tblPricelistMaster, SC_tblPricelistDetail, SC_tblPricelistMaster>(
                    "sp_GetPriceListByTranID",
                    (master, detail) =>
                    {
                        if (!priceListDict.TryGetValue(master.TranID, out var priceMaster))
                        {
                            priceMaster = master;
                            priceMaster.SC_tblPricelistDetail = new List<SC_tblPricelistDetail>();
                            priceListDict.Add(priceMaster.TranID, priceMaster);
                        }

                        if (detail != null && detail.TranDtlID != 0)
                        {
                            priceMaster.SC_tblPricelistDetail.Add(detail);
                        }

                        return priceMaster;
                    },
                    parameters,
                    splitOn: "TranDtlID",
                    commandType: CommandType.StoredProcedure
                );

                return priceListDict.Values.ToList();
            }
        }


        public async Task<string> CreatePricelistMasterWithDetails(SC_tblPricelistMaster masterDto)
        {
            long masterTranId = GetMaxID(TableNames.PriceList.TableName, TableNames.PriceList.PrimaryKey);
            masterDto.TranID = masterTranId;
            using (var db = new SqlConnection(GetConnectionString()))
            {
                await db.OpenAsync();
                using (var transaction = db.BeginTransaction())
                {
                    try
                    {
                        // Master Insert
                        var masterParams = new DynamicParameters();
                        masterParams.Add("@TranID", masterDto.TranID);
                        masterParams.Add("@TranType", masterDto.TranType);
                        
                        masterParams.Add("@PriceListTitle", masterDto.PriceListTitle);
                        masterParams.Add("@effectfrom", masterDto.Effectfrom);
                        masterParams.Add("@effectto", masterDto.Effectto);
                        masterParams.Add("@Narration", masterDto.Narration);
                        masterParams.Add("@PartyID", masterDto.PartyID);
                        masterParams.Add("@Active", masterDto.Active);
                        masterParams.Add("@createdUserID", masterDto.CreatedUserID);
                        //masterParams.Add("@CreatedDate", masterDto.CreatedDate);
                        masterParams.Add("@ModifiedUserID", masterDto.ModifiedUserID);
                        //masterParams.Add("@ModifiedDate", masterDto.ModifiedDate);
                        masterParams.Add("@CompanyID", masterDto.CompanyID);
                        masterParams.Add("@BranchID", masterDto.BranchID);
                        masterParams.Add("@DivisionID", masterDto.DivisionID);

                        await db.ExecuteAsync("sp_SC_CreatePricelistMaster", masterParams, transaction, commandType: CommandType.StoredProcedure);

                        // Detail Insert
                        foreach (var detail in masterDto.SC_tblPricelistDetail)
                        {
                            var detailParams = new DynamicParameters();
                            detailParams.Add("@TranID", masterDto.TranID);
                            //detailParams.Add("@TranDtlID", detail.TranDtlID);
                            detailParams.Add("@ItemID", detail.ItemID);
                            detailParams.Add("@ItemUoMID", detail.ItemUoMID);
                            detailParams.Add("@RetailPrice", detail.RetailPrice);
                            detailParams.Add("@TradePrice", detail.TradePrice);
                            detailParams.Add("@Discountrate", detail.Discountrate);
                            detailParams.Add("@Discountperunit", detail.Discountperunit);
                            detailParams.Add("@Remarks", detail.Remarks);

                            await db.ExecuteAsync("sp_SC_CreatePricelistDetail", detailParams, transaction, commandType: CommandType.StoredProcedure);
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

        public async Task<string> UpdatePricelistMasterWithDetails(SC_tblPricelistMaster masterDto)
        {
            using (var db = new SqlConnection(GetConnectionString()))
            {
                await db.OpenAsync();
                using (var transaction = db.BeginTransaction())
                {
                    try
                    {
                        // Update Pricelist Master
                        var masterParams = new DynamicParameters();
                        masterParams.Add("@TranID", masterDto.TranID);
                        masterParams.Add("@TranType", masterDto.TranType);
                        masterParams.Add("@PriceListTitle", masterDto.PriceListTitle);
                        masterParams.Add("@effectfrom", masterDto.Effectfrom);
                        masterParams.Add("@effectto", masterDto.Effectto);
                        masterParams.Add("@Narration", masterDto.Narration);
                        masterParams.Add("@PartyID", masterDto.PartyID);
                        masterParams.Add("@Active", masterDto.Active);
                        masterParams.Add("@createdUserID", masterDto.CreatedUserID);
                        //masterParams.Add("@CreatedDate", masterDto.CreatedDate);
                        masterParams.Add("@ModifiedUserID", masterDto.ModifiedUserID);
                        //masterParams.Add("@ModifiedDate", masterDto.ModifiedDate);
                        masterParams.Add("@CompanyID", masterDto.CompanyID);
                        masterParams.Add("@BranchID", masterDto.BranchID);
                        masterParams.Add("@DivisionID", masterDto.DivisionID);

                        await db.ExecuteAsync("sp_SC_UpdatePricelistMaster", masterParams, transaction, commandType: CommandType.StoredProcedure);

                        // Delete existing details first (if needed)
                        await db.ExecuteAsync("sp_SC_DeletePricelistDetailByTranId", new { TranID = masterDto.TranID }, transaction, commandType: CommandType.StoredProcedure);

                        // Re-insert all detail records
                        foreach (var detail in masterDto.SC_tblPricelistDetail)
                        {
                            var detailParams = new DynamicParameters();
                            detailParams.Add("@TranID", masterDto.TranID);
                            //detailParams.Add("@TranDtlID", detail.TranDtlID);
                            detailParams.Add("@ItemID", detail.ItemID);
                            detailParams.Add("@ItemUoMID", detail.ItemUoMID);
                            detailParams.Add("@RetailPrice", detail.RetailPrice);
                            detailParams.Add("@TradePrice", detail.TradePrice);
                            detailParams.Add("@Discountrate", detail.Discountrate);
                            detailParams.Add("@Discountperunit", detail.Discountperunit);
                            detailParams.Add("@Remarks", detail.Remarks);

                            await db.ExecuteAsync("sp_SC_CreatePricelistDetail", detailParams, transaction, commandType: CommandType.StoredProcedure);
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

        public async Task<int> DeletePricelistMaster(long tranID)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@TranID", tranID);

                return await db.ExecuteAsync("sp_SC_DeletePricelistMaster", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<int> DeletePricelistMaster(List<long> tranID)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                foreach (var del in tranID)
                {
                    var parameters = new DynamicParameters();
                    parameters.Add("@TranID", del);

                    await db.ExecuteAsync("sp_SC_DeletePricelistMaster", parameters, commandType: CommandType.StoredProcedure);
                }
            }
            return 0;
        }

        #endregion
    }
}
