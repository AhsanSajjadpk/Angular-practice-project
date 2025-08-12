using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Data;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using DocumentFormat.OpenXml.InkML;
using DocumentFormat.OpenXml.Office2010.ExcelAc;
using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Wordprocessing;
using ERP_BLL.Classes;

using Microsoft.Extensions.Configuration;
using MODELS_DLL.Data;
using MODELS_DLL.Models;
using static BL_DLL.GeneralRepo.DocumentTypeRepository;
using static ERP_BLL.Classes.clsGeneralFunction;

namespace BL_DLL.GeneralRepo
{
    public class TaxRepository
    {
        private readonly clsGeneralFunction objgeneral;


        public TaxRepository(clsGeneralFunction general)
        {
            objgeneral = general;
        }

        public async Task<TaxResult> GetTax(int companyId, TaxFilter filter)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@CompanyID", companyId);
                parameters.Add("@TaxCode", string.IsNullOrWhiteSpace(filter.TaxCode) ? null : filter.TaxCode);
                parameters.Add("@TaxName", string.IsNullOrWhiteSpace(filter.TaxName) ? null : filter.TaxName);
                parameters.Add("@TaxType", string.IsNullOrWhiteSpace(filter.TaxType) ? null : filter.TaxType);
                parameters.Add("@Active", filter.Active);
                parameters.Add("@PageNumber", filter.PageNumber);
                parameters.Add("@PageSize", filter.PageSize);
                parameters.Add("@TotalCount", dbType: DbType.Int32, direction: ParameterDirection.Output);


                var taxHeadDictionary = new Dictionary<long, GEN_tblTaxHead>();

                var result = await db.QueryAsync<GEN_tblTaxHead, GEN_tblTaxDetail, GEN_tblTaxHead>(
                    "sp_GetTaxHeader",
                    (th, td) =>
                    {
                        if (!taxHeadDictionary.TryGetValue(th.TaxID, out var taxHead))
                        {
                            taxHead = th;
                            taxHead.GEN_tblTaxDetails = new List<GEN_tblTaxDetail>();
                            taxHeadDictionary.Add(taxHead.TaxID, taxHead);
                        }

                        if (td != null && td.TaxDetailID != 0)
                            taxHead.GEN_tblTaxDetails.Add(td);

                        return taxHead;
                    },
                    parameters,
                    splitOn: "TaxDetailID",
                    commandType: CommandType.StoredProcedure
                );
                int totalCount = parameters.Get<int>("@TotalCount");

                return new TaxResult
                {
                    TaxHead = taxHeadDictionary.Values.ToList(),
                    TotalCount = totalCount
                };

            }
        }
        public class TaxResult
        {
            public List<GEN_tblTaxHead> TaxHead { get; set; }
            public int TotalCount { get; set; }
        }

        public long getTaxByName(string TaxName, string TaxType)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@TaxName", TaxName);
                parameters.Add("@TaxType", TaxType);

                GEN_tblTaxHead record = db.Query<GEN_tblTaxHead>("sp_GetTaxByName", parameters, null, commandType: CommandType.StoredProcedure).FirstOrDefault();

                if (record != null)
                {
                    return record.TaxID;
                }
                else
                {
                    return 0;
                }
            }
        }

        public async Task<List<GEN_tblTaxHead>> getTaxHeader(int companyId, long taxId, bool? active)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@CompanyID", companyId);
                parameters.Add("@TaxID", taxId);
                parameters.Add("@Active", active, DbType.Boolean);

                var taxHeadDictionary = new Dictionary<long, GEN_tblTaxHead>();

                var result = await db.QueryAsync<GEN_tblTaxHead, GEN_tblTaxDetail, GEN_tblTaxHead>(
                    "sp_GetTaxHeaderById",
                    (th, td) =>
                    {
                        if (!taxHeadDictionary.TryGetValue(th.TaxID, out var taxHead))
                        {
                            taxHead = th;
                            taxHead.GEN_tblTaxDetails = new List<GEN_tblTaxDetail>();
                            taxHeadDictionary.Add(taxHead.TaxID, taxHead);
                        }

                        if (td != null && td.TaxDetailID != 0)
                            taxHead.GEN_tblTaxDetails.Add(td);

                        return taxHead;
                    },
                    parameters,
                    splitOn: "TaxDetailID",
                    commandType: CommandType.StoredProcedure
                );

                return taxHeadDictionary.Values.ToList();
            }
        }
        public async Task<bool> DeleteTax(long taxId)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@TaxID", taxId);

                try
                {
                    var affectedRows = await db.ExecuteAsync("sp_DeleteTax", parameters, commandType: CommandType.StoredProcedure);
                    return affectedRows > 0;  // If rows affected, deletion succeeded
                }
                catch (Exception ex)
                {
                    return false;
                }
            }
        }
        public async Task<int> DeleteMultipleTax(List<long> Ids)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                db.Open();
                using (var transaction = db.BeginTransaction())
                {
                    try
                    {
                        int totalRowsAffected = 0;
                        foreach (var id in Ids)
                        {
                            string res = objgeneral.CheckDeleteValidation("TaxID", id, TableNameEnum.GEN_tblTaxHead.ToString());
                            if (res == "")
                            {
                                var parameters = new DynamicParameters();
                                parameters.Add("@TaxID", id);

                                int rowsAffected = await db.ExecuteAsync(
                                    "sp_DeleteTax",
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

        public async Task<bool> DeleteTaxDetail(long taxDetailId)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@TaxDetailID", taxDetailId);

                try
                {
                    var affectedRows = await db.ExecuteAsync("sp_DeleteTaxDetail", parameters, commandType: CommandType.StoredProcedure);
                    return affectedRows > 0;
                }
                catch (Exception ex)
                {
                    return false;
                }
            }
        }


        public async Task<string> CreateTaxHeadWithDetails(GEN_tblTaxHead dto)
        {
            int taxid = GetMaxID(TableNames.TaxHead.TableName, TableNames.TaxHead.PrimaryKey);
            var newTaxCode = GenerateTransactionID(Convert.ToInt64(FeatureTable.Tax), dto.CompanyID, DateTime.Now, taxid, 0);

            using (var db = new SqlConnection(GetConnectionString()))
            {
                await db.OpenAsync();
                using (var transaction = db.BeginTransaction())
                {
                    try
                    {
                        var headParams = new DynamicParameters();
                        headParams.Add("@TaxID", taxid);
                        headParams.Add("@TaxCode", newTaxCode);
                        headParams.Add("@TaxName", dto.TaxName);
                        headParams.Add("@TaxType", dto.TaxType);
                        headParams.Add("@Active", dto.Active);
                        headParams.Add("@CompanyID", dto.CompanyID);
                        headParams.Add("@CreatedDate", DateTime.UtcNow);
                        headParams.Add("@CreatedUserID", dto.CreatedUserID);

                        await db.ExecuteAsync("sp_InsertTaxHead", headParams, transaction, commandType: CommandType.StoredProcedure);

                        foreach (var detail in dto.GEN_tblTaxDetails)
                        {
                            var detailParams = new DynamicParameters();
                            detailParams.Add("@TaxID", taxid);
                            detailParams.Add("@Description", detail.Description);
                            detailParams.Add("@COAID", detail.COAID);
                            detailParams.Add("@TaxRate", detail.TaxRate);
                            detailParams.Add("@CalculationType", detail.CalculationType);
                            detailParams.Add("@ApplyOn", detail.ApplyOn);
                            detailParams.Add("@SortIndex", detail.SortIndex);
                            detailParams.Add("@CompanyID", dto.CompanyID);

                            await db.ExecuteAsync("sp_InsertTaxDetail", detailParams, transaction, commandType: CommandType.StoredProcedure);
                        }

                        transaction.Commit();
                        return "Inserted successfully";
                    }
                    catch (Exception)
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        public async Task<string> UpdateTaxHeadWithDetails(GEN_tblTaxHead dto)
        {
            using (var db = new SqlConnection(GetConnectionString()))
            {
                await db.OpenAsync();
                using (var transaction = db.BeginTransaction())
                {
                    try
                    {
                        // Update the tax head
                        var headParams = new DynamicParameters();
                        headParams.Add("@TaxID", dto.TaxID); // Assuming dto contains existing TaxID
                        headParams.Add("@TaxCode", dto.TaxCode); // Or re-generate if needed
                        headParams.Add("@TaxName", dto.TaxName);
                        headParams.Add("@TaxType", dto.TaxType);
                        headParams.Add("@Active", dto.Active);
                        headParams.Add("@CompanyID", dto.CompanyID);
                        headParams.Add("@ModifiedDate", DateTime.UtcNow);
                        headParams.Add("@ModifiedUserID", dto.ModifiedUserID); // Assuming it's provided

                        await db.ExecuteAsync("sp_UpdateTaxHead", headParams, transaction, commandType: CommandType.StoredProcedure);

                        // Optionally delete existing details first
                        await db.ExecuteAsync("sp_DeleteTaxDetailsByTaxID", new { TaxID = dto.TaxID }, transaction, commandType: CommandType.StoredProcedure);

                        // Insert new/updated details
                        foreach (var detail in dto.GEN_tblTaxDetails)
                        {
                            var detailParams = new DynamicParameters();
                            detailParams.Add("@TaxID", dto.TaxID);
                            detailParams.Add("@Description", detail.Description);
                            detailParams.Add("@COAID", detail.COAID);
                            detailParams.Add("@TaxRate", detail.TaxRate);
                            detailParams.Add("@CalculationType", detail.CalculationType);
                            detailParams.Add("@ApplyOn", detail.ApplyOn);
                            detailParams.Add("@SortIndex", detail.SortIndex);
                            detailParams.Add("@CompanyID", dto.CompanyID);

                            await db.ExecuteAsync("sp_InsertTaxDetail", detailParams, transaction, commandType: CommandType.StoredProcedure);
                        }

                        transaction.Commit();
                        return "Updated successfully";
                    }
                    catch (Exception)
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }


    }
}
