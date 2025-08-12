using System;
using System.Collections.Generic;
using System.Data;
using ClosedXML.Excel;
using System.Reflection;
using ERP_BLL.Classes;
using Microsoft.Extensions.Configuration;
using MODELS_DLL.Data;
using Microsoft.EntityFrameworkCore;
using System.Text;
using static ERP_BLL.Classes.clsGeneralFunction;
using BL_DLL.General;
using System.Net;
using Microsoft.Data.SqlClient;
using Dapper;
using DocumentFormat.OpenXml.Wordprocessing;
using System.Threading.Tasks;
using MODELS_DLL.Models;

namespace BL_DLL.Controller
{
    public class CostCenterRepository
    {
        private readonly SqlConnection _con;
        private readonly clsGeneralFunction objgeneral;
        //private ERPCoreContextDataAnnotations dbContext;

        public CostCenterRepository(clsGeneralFunction general)
        {
            objgeneral = general;
            //dbContext = db;

            _con = new SqlConnection(GetConnectionString());
        }

        #region --------------------CRUD Methods---------------------

        public async Task<CostCenterResult> GetCostCenters(int companyId, CostCenterFilter filter)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@CompanyId", companyId);
                parameters.Add("@CostCenterCode", string.IsNullOrEmpty(filter.CostCenterCode) ? null : filter.CostCenterCode);
                parameters.Add("@CostCenterName", string.IsNullOrEmpty(filter.CostCenterName) ? null : filter.CostCenterName);
                parameters.Add("@CostCenterType", string.IsNullOrEmpty(filter.CostCenterType) ? null : filter.CostCenterType);
                parameters.Add("@Active", filter.Active);
                parameters.Add("@IsDefault", filter.IsDefault);
                parameters.Add("@PageNumber", filter.PageNumber );
                parameters.Add("@PageSize", filter.PageSize);
                parameters.Add("@TotalCount", dbType: DbType.Int32, direction: ParameterDirection.Output);

                var list = db.Query<GL_CostCenter>(
                    "sp_GetCostCenters",
                    parameters,
                    commandType: CommandType.StoredProcedure
                ).ToList();

                int totalCount = parameters.Get<int>("@TotalCount");

                return new CostCenterResult
                {
                    CostCenter = list,
                    TotalCount = totalCount
                };
            }
        }
        public class CostCenterResult
        {
            public List<GL_CostCenter> CostCenter { get; set; }
            public int TotalCount { get; set; }
        }

        public long GetCostCenterByName(string costCenterName)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@CostCenterName", costCenterName);
                parameters.Add("@CostCenterType", "D");
                parameters.Add("@Active", true);

                var costCenter = db.QueryFirstOrDefault<GL_CostCenter>(
                    "sp_GetCostCenterByNameTypeActive",
                    parameters,
                    commandType: CommandType.StoredProcedure);
                if(costCenter!=null)
                {
                    return costCenter.CostCenterID;
                }
                else { return 0; }
            }
        }

        public async Task<List<GL_CostCenter>> GetCostCenterByType(int companyId, string costCenterType, bool? active = null)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@companyId", companyId);
                parameters.Add("@costCenterType", costCenterType);
                parameters.Add("@active", active.HasValue ? (object)active.Value : null);

                List<GL_CostCenter> list = db.Query<GL_CostCenter>("sp_GetCostCenterByType", parameters, null, commandType: CommandType.StoredProcedure).ToList();
                return list;
            }
        }

        public async Task<GL_CostCenter?> GetCostCenterById(long id, long? companyId)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@CostCenterId", id);
                parameters.Add("@CompanyId", companyId);

                return (await db.QueryAsync<GL_CostCenter>(
                    "usp_GL_GetCostCenterById",
                    parameters,
                    commandType: CommandType.StoredProcedure
                )).FirstOrDefault();
            }
        }


        public async Task<GL_CostCenter> CreateCostCenter(GL_CostCenter model)
        {
            // Determine Level
            int level = 1;
            long currentParentId = model.ParentCostCenterID;

            while (currentParentId != 0)
            {
                var parent = await GetCostCenterById(currentParentId, null);
                if (parent == null)
                    throw new Exception("Invalid ParentCostCenterID provided.");

                currentParentId = parent.ParentCostCenterID;
                level++;
            }
            var code = model.CostCenterCode;
            if (string.IsNullOrEmpty(code))
            {
                code = await GenerateCostCenterCode(model.ParentCostCenterID, model.CompanyID);
            }
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();

                long newId = GetMaxID(TableNames.CostCenter.TableName, TableNames.CostCenter.PrimaryKey);
                model.CostCenterID = newId;

                parameters.Add("@CostCenterID", newId, DbType.Int64, ParameterDirection.InputOutput);
                parameters.Add("@CostCenterCode", code);
                parameters.Add("@CostCenterName", model.CostCenterName);
                parameters.Add("@ParentCostCenterID", model.ParentCostCenterID);
                parameters.Add("@CostCenterLevel", level);
                parameters.Add("@CostCenterType", model.CostCenterType);
                parameters.Add("@Active", model.Active);
                parameters.Add("@CompanyID", model.CompanyID);
                parameters.Add("@CreatedDate", DateTime.Now);
                parameters.Add("@CreatedUserID", model.CreatedUserID);
                parameters.Add("@IsDefault", model.IsDefault);

                await db.ExecuteAsync("sp_InsertCostCenter", parameters, commandType: CommandType.StoredProcedure);

                return model;
            }
        }

        public async Task<int> UpdateCostCenter(GL_CostCenter model)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();

                parameters.Add("@CostCenterID", model.CostCenterID);
                parameters.Add("@CostCenterCode", model.CostCenterCode);
                parameters.Add("@CostCenterName", model.CostCenterName);
                parameters.Add("@ParentCostCenterID", model.ParentCostCenterID);
                parameters.Add("@CostCenterLevel", model.CostCenterLevel);
                parameters.Add("@CostCenterType", model.CostCenterType);
                parameters.Add("@Active", model.Active);
                parameters.Add("@CompanyID", model.CompanyID);
                parameters.Add("@ModifiedDate", model.ModifiedDate);
                parameters.Add("@ModifiedUserID", model.ModifiedUserID);
                parameters.Add("@IsDefault", model.IsDefault);

                return await db.ExecuteAsync("sp_UpdateCostCenter", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<int> DeleteCostCenter(long costCenterId)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@CostCenterID", costCenterId);
                parameters.Add("@Result", dbType: DbType.Int32, direction: ParameterDirection.Output);
                await db.ExecuteAsync("sp_DeleteCostCenter", parameters, commandType: CommandType.StoredProcedure);

                int result = parameters.Get<int>("@Result");

                return result;

            }
        }

        public async Task<int> GetLevelLength(int level, long companyId,
                                            int featureId = 16)   // default 16
        {
            await using var db = new SqlConnection(GetConnectionString());

            var p = new DynamicParameters();
            p.Add("@FeatureId", featureId, DbType.Int32);
            p.Add("@LevelNo", level, DbType.Int32);
            p.Add("@CompanyId", companyId, DbType.Int64);

            /* QueryFirstOrDefaultAsync<int> returns 0 if no row (same as EF) */
            return await db.QueryFirstOrDefaultAsync<int>(
                "dbo.usp_CFG_GetLevelLength",
                p,
                commandType: CommandType.StoredProcedure);
        }
        public async Task<IReadOnlyList<string>> GetCostCenterCodes(long companyId,
                                                                     int level,
                                                                     string parentPrefix)
        {
            await using var db = new SqlConnection(GetConnectionString());
            var rows = await db.QueryAsync<string>(
                "dbo.usp_GL_GetCostCenterCodes",
                new { CompanyId = companyId, LevelNo = level, ParentPrefix = parentPrefix },
                commandType: CommandType.StoredProcedure);
            return rows.AsList();   // IReadOnlyList<string>
        }
        #endregion

        public async Task<string> GenerateCostCenterCode(long parentCostCenterId, long companyId)
        {
            int level = 1;
            string parentCode = string.Empty;

            // 1️⃣  Parent info (if any)
            if (parentCostCenterId != 0)
            {
                var parent = await GetCostCenterById(parentCostCenterId, companyId);
                if (parent is null)
                    throw new InvalidOperationException("Invalid ParentCostCenterID.");

                level = parent.CostCenterLevel + 1;
                parentCode = parent.CostCenterCode;
            }

            // 2️⃣  Level-length rule
            int levelLength = await GetLevelLength(level, companyId);
            if (levelLength == 0)
                throw new InvalidOperationException(
                    $"No LevelLength configured for Level {level} in Company {companyId}.");

            // 3️⃣  Existing codes with same prefix & level
            IReadOnlyList<string> matchingCodes =
                await GetCostCenterCodes(companyId, level, parentCode);

            // 4️⃣  Calculate next suffix
            var suffixNumbers = matchingCodes
                .Select(c => c.Substring(parentCode.Length))
                .Where(s => int.TryParse(s, out _))
                .Select(int.Parse);

            int nextSuffix = suffixNumbers.Any() ? suffixNumbers.Max() + 1 : 1;
            string paddedSuffix = nextSuffix.ToString().PadLeft(levelLength, '0');

            return parentCode + paddedSuffix;
        }

        // Temporary DTO class for Excel data
        public class CostCenterImportDTO
        {
            public string CostCenterName { get; set; }
            public string ParentCostCenterName { get; set; }
            public string CostCenterType { get; set; }
            public long ParentCostCenterID { get; set; }
            public string CostCenterCode { get; set; }
            public int CompanyID { get; set; }
            public long CreatedUserID { get; set; }
            public long ModifiedUserID { get; set; }
            public DateTime CreatedDate { get; set; }
            public DateTime ModifiedDate { get; set; }
            public bool Active { get; set; }
        }

        public (bool success, string message, List<GL_CostCenter> costCenters) ValidateAndPrepareCostCenters(
            DataTable dataTable,
            int companyId,
            long userId,
            List<GL_CostCenter> existingCostCenters)
        {
            var costCenters = new List<GL_CostCenter>();
            var duplicateNames = new HashSet<string>();
            var existingNames = new HashSet<string>();
            var uploadedNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            try
            {
                foreach (DataRow row in dataTable.Rows)
                {
                    var costCenterName = row["CostCenterName"]?.ToString()?.Trim();
                    var parentCostCenter = row["ParentCostCenter"]?.ToString()?.Trim();

                    if (string.IsNullOrEmpty(costCenterName))
                        continue;

                    // Check for duplicates within the upload file
                    if (!uploadedNames.Add(costCenterName))
                    {
                        duplicateNames.Add(costCenterName);
                        continue;
                    }

                    // Check if name already exists in database
                    if (existingCostCenters.Any(c => c.CostCenterName.ToLower() == costCenterName.ToLower()))
                    {
                        existingNames.Add(costCenterName);
                        continue;
                    }

                    var costCenter = new GL_CostCenter
                    {
                        CostCenterName = costCenterName,
                        CostCenterType = string.IsNullOrEmpty(parentCostCenter) ? "C" : "D",
                        CompanyID = companyId,
                        CreatedUserID = userId,
                        ModifiedUserID = userId,
                        CreatedDate = DateTime.Now,
                        ModifiedDate = DateTime.Now,
                        Active = true,
                        ParentCostCenterID = 0
                    };

                    costCenters.Add(costCenter);
                }

                // If any errors found, return error message
                if (duplicateNames.Any() || existingNames.Any())
                {
                    var errorMessage = new StringBuilder();
                    if (duplicateNames.Any())
                        errorMessage.AppendLine($"Duplicate cost center names found in upload file: {string.Join(", ", duplicateNames)}");
                    if (existingNames.Any())
                        errorMessage.AppendLine($"Cost center names already exist in database: {string.Join(", ", existingNames)}");

                    return (false, errorMessage.ToString().Trim(), null);
                }

                return (true, null, costCenters);
            }
            catch (Exception ex)
            {
                return (false, ex.Message, null);
            }
        }

        public async Task<ApiResponse> BatchCreateCostCenters(
            List<GL_CostCenter> costCenters,
            int companyId,
            DataTable dataTable)
        {
            ApiResponse response = new ApiResponse();
            var createdCostCenters = new List<GL_CostCenter>();
            var createdCentersByName = new Dictionary<string, GL_CostCenter>(StringComparer.OrdinalIgnoreCase);

            try
            {
                var result = await GetCostCenters(companyId, null);
                var centers = result.CostCenter;

                var existingCostCenters = centers
                    .ToDictionary(c => c.CostCenterName.ToLower(), StringComparer.OrdinalIgnoreCase);

                // Create a dictionary to store parent names for cost centers
                var parentNames = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                foreach (DataRow row in dataTable.Rows)
                {
                    var costCenterName = row["CostCenterName"]?.ToString()?.Trim();
                    var parentCostCenter = row["ParentCostCenter"]?.ToString()?.Trim();
                    if (!string.IsNullOrEmpty(costCenterName) && !string.IsNullOrEmpty(parentCostCenter))
                    {
                        parentNames[costCenterName] = parentCostCenter;
                    }
                }
                var db = new SqlConnection(GetConnectionString());
                using (var transaction = db.BeginTransaction())
                {
                    try
                    {
                        // First pass: Create all parent cost centers (Type C)
                        foreach (var costCenter in costCenters.Where(c => c.CostCenterType == "C"))
                        {
                            costCenter.ParentCostCenterID = 0;
                            costCenter.CostCenterCode = await GenerateCostCenterCode(0, companyId);

                            var createdParent = await CreateCostCenter(costCenter);
                            createdCostCenters.Add(createdParent);
                            createdCentersByName[createdParent.CostCenterName] = createdParent;
                        }

                        // Second pass: Create all child cost centers (Type D)
                        foreach (var costCenter in costCenters.Where(c => c.CostCenterType == "D"))
                        {
                            if (!parentNames.TryGetValue(costCenter.CostCenterName, out string parentCostCenterName))
                            {
                                transaction.Rollback();
                                response.Message = $"Parent cost center name not found for child cost center '{costCenter.CostCenterName}'";
                                response.StatusCode = 400;
                                response.Data = null;
                                response.MessageStatus = "Error";
                                //return (false, $"Parent cost center name not found for child cost center '{costCenter.CostCenterName}'", null);
                            }

                            GL_CostCenter parentCostCenter;

                            // Look for parent in newly created centers first
                            if (createdCentersByName.TryGetValue(parentCostCenterName, out parentCostCenter))
                            {
                                // Parent found in newly created centers
                            }
                            // Then look in existing database records
                            else if (existingCostCenters.TryGetValue(parentCostCenterName.ToLower(), out parentCostCenter))
                            {
                                // Parent found in existing records
                            }
                            else
                            {
                                // If parent not found, create a new parent cost center
                                var newParent = new GL_CostCenter
                                {
                                    CostCenterName = parentCostCenterName,
                                    ParentCostCenterID = 0,
                                    CostCenterType = "C",
                                    CompanyID = companyId,
                                    CreatedUserID = costCenter.CreatedUserID,
                                    ModifiedUserID = costCenter.ModifiedUserID,
                                    CreatedDate = DateTime.Now,
                                    ModifiedDate = DateTime.Now,
                                    Active = true
                                };

                                newParent.CostCenterCode = await GenerateCostCenterCode(0, companyId);
                                parentCostCenter = await CreateCostCenter(newParent);
                                createdCostCenters.Add(parentCostCenter);
                                createdCentersByName[parentCostCenter.CostCenterName] = parentCostCenter;
                            }

                            costCenter.ParentCostCenterID = parentCostCenter.CostCenterID;
                            costCenter.CostCenterCode = await GenerateCostCenterCode(parentCostCenter.CostCenterID, companyId);

                            var createdChild = await CreateCostCenter(costCenter);
                            createdCostCenters.Add(createdChild);
                            createdCentersByName[createdChild.CostCenterName] = createdChild;
                        }

                        transaction.Commit();
                        response.Message = $"Successfully created {createdCostCenters.Count} cost centers.";
                        response.StatusCode = 200;
                        response.Data = createdCostCenters;
                        response.MessageStatus = "Success";
                        return response;
                        //return (true, $"Successfully created {createdCostCenters.Count} cost centers.", createdCostCenters);
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        response.Message = $"Error during batch creation: {ex.Message}";
                        response.StatusCode = 400;
                        response.Data = null;
                        response.MessageStatus = "Error";
                        //return (false, $"Error during batch creation: {ex.Message}", null);
                        return response;
                    }
                }
            }
            catch (Exception ex)
            {
                response.Message = $"Error initializing batch creation: {ex.Message}";
                response.StatusCode = 400;
                response.Data = null;
                response.MessageStatus = "Error";
                return response;
                //return (false, $"Error initializing batch creation: {ex.Message}", null);
            }
        }

        #region Use Dapper For Reports

        public List<GL_CCReport> GetCostCenterByCC(string pFromCC = "", string pToCC = "")
        {
            List<GL_CCReport> dt_GL_CCReport = new List<GL_CCReport>();
            try
            {
                string strQuery = "", pWhereClause = "";

                if (!string.IsNullOrWhiteSpace(pFromCC) && !string.IsNullOrWhiteSpace(pToCC) && !pFromCC.Equals("-1") && !pToCC.Equals("-1"))
                    pWhereClause += $" Where GL_CostCenter.CostCenterID BETWEEN {pFromCC} AND {pToCC} ";


                if (_con.State == System.Data.ConnectionState.Closed)
                    _con.Open();

                strQuery = @$"Select GL_CostCenter.CostCenterCode,GL_CostCenter.CostCenterName,GL_CostCenter.CostCenterLevel, 
                        Case When GL_CostCenter.CostCenterType = 'D' Then 'Detail'   Else 'Control' End As CostCenterType
                        FROM GL_CostCenter
                        INNER JOIN CFG_tblCompany ON GL_CostCenter.CompanyID=CFG_tblCompany.CompanyID
                        {pWhereClause}
                        Order By CostCenterCode";

                dt_GL_CCReport = _con.Query<GL_CCReport>(strQuery).ToList();
                _con.Close();
            }
            catch (Exception)
            {
                _con.Close();
                dt_GL_CCReport = new List<GL_CCReport>();
            }

            return dt_GL_CCReport;
        }
        #endregion
    }
}