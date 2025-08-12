using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using DocumentFormat.OpenXml.Spreadsheet;
using ERP_BLL.Classes;
using Microsoft.Extensions.Configuration;
using MODELS_DLL.Data;
using MODELS_DLL.Models;
using static BL_DLL.GeneralRepo.DocumentTypeRepository;
using static ERP_BLL.Classes.clsGeneralFunction;

namespace BL_DLL.GeneralRepo
{
    public class ProjectRepository
    {
        private readonly clsGeneralFunction objgeneral;

        public ProjectRepository(clsGeneralFunction general)
        {
            objgeneral = general;
        }
        #region --------------------Projects---------------------
        public async Task<ProjectResult> getProjects(int companyid, ProjectFilter filter)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@CompanyId", companyid);
                parameters.Add("@Active", filter.Active);
                parameters.Add("@ProjectCode", filter.ProjectCode);
                parameters.Add("@ProjectName", filter.ProjectName);
                parameters.Add("@ProjectCost", filter.ProjectCost);
                parameters.Add("@StartTime", filter.StartTime);
                parameters.Add("@EndTime", filter.EndTime);
                parameters.Add("@IsDefault", filter.IsDefault);
                parameters.Add("@PageNumber", filter.PageNumber);
                parameters.Add("@PageSize", filter.PageSize);
                parameters.Add("@TotalCount", dbType: DbType.Int32, direction: ParameterDirection.Output);

                var list = db.Query<GEN_tblProject>("sp_GetProjects", parameters, commandType: CommandType.StoredProcedure).ToList();

                foreach (var project in list)
                {
                    project.IsInUse = await objgeneral.CheckIsInUse("ProjectID", project.ProjectID, TableNameEnum.GEN_tblProject.ToString());
                }

                int totalCount = parameters.Get<int>("@TotalCount");

                return new ProjectResult
                {
                    Projects = list,
                    TotalCount = totalCount
                };
            }
        }
        public class ProjectResult
        {
            public List<GEN_tblProject> Projects { get; set; }
            public int TotalCount { get; set; }
        }


        public long GetProjectByName(string projectName)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@ProjectName", projectName);

                var project = db.QueryFirstOrDefault<GEN_tblProject>(
                    "sp_GetProjectByName",
                    parameters,
                    commandType: CommandType.StoredProcedure);
                if(project!=null)
                {
                    return project.ProjectID;
                }
                else
                {
                    return 0;
                }
            }
        }

        public async Task<GEN_tblProject> GetProjectById(long id)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@Id", id);

                GEN_tblProject record = db.Query<GEN_tblProject>("sp_GetProjectById", parameters, null, commandType: CommandType.StoredProcedure).FirstOrDefault();
                return record;
            }
        }
        public async Task<int> UpdateProject(GEN_tblProject project)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();

                parameters.Add("@ProjectID", project.ProjectID);
                parameters.Add("@ProjectCode", project.ProjectCode);
                parameters.Add("@ProjectName", project.ProjectName);                
                parameters.Add("@PartyID", project.PartyID);
                parameters.Add("@ProjectCost", project.ProjectCost);
                parameters.Add("@StartTime", project.StartTime);
                parameters.Add("@EndTime", project.EndTime);
                parameters.Add("@Active", project.Active);
                parameters.Add("@CompanyID", project.CompanyID);
                parameters.Add("@ModifiedDate", DateTime.Now);
                parameters.Add("@ModifiedUserID", project.ModifiedUserID);
                parameters.Add("@IsDefault", project.IsDefault);

                return await db.ExecuteAsync("sp_UpdateProject", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<int> createProject(GEN_tblProject entity)
        {
            int tranid = GetMaxID(TableNames.Projects.TableName, TableNames.Projects.PrimaryKey);
            entity.ProjectID = tranid;
            entity.ProjectCode = GenerateTransactionID(Convert.ToInt64(FeatureTable.Projects), entity.CompanyID, DateTime.Now, tranid, 0); ;
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();

                parameters.Add("@ProjectID", tranid, DbType.Int32, ParameterDirection.InputOutput);
                parameters.Add("@ProjectCode", entity.ProjectCode);
                parameters.Add("@ProjectName", entity.ProjectName);                
                parameters.Add("@PartyID", entity.PartyID);
                parameters.Add("@ProjectCost", entity.ProjectCost);
                parameters.Add("@StartTime", entity.StartTime);
                parameters.Add("@EndTime", entity.EndTime);
                parameters.Add("@Active", entity.Active);
                parameters.Add("@CompanyID", entity.CompanyID);
                parameters.Add("@CreatedDate", DateTime.Now);
                parameters.Add("@CreatedUserID", entity.CreatedUserID);
                parameters.Add("@IsDefault", entity.IsDefault);

                await db.ExecuteAsync("sp_InsertProject", parameters, commandType: CommandType.StoredProcedure);
                return tranid;
            }
        }


        public async Task<int> DeleteProject(long projectId)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@ProjectID", projectId);

                return await db.ExecuteAsync("sp_DeleteProject", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<int> DeleteMultipleProject(List<long> projectIds)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                db.Open();
                using (var transaction = db.BeginTransaction())
                {
                    try
                    {
                        int totalRowsAffected = 0;
                        foreach (var projectId in projectIds)
                        {
                            string res = objgeneral.CheckDeleteValidation("ProjectId", projectId, TableNameEnum.GEN_tblProject.ToString());
                            if (res == "")
                            {
                                var parameters = new DynamicParameters();
                                parameters.Add("@ProjectID", projectId); // SP should accept a single BankID

                                int rowsAffected = await db.ExecuteAsync(
                                    "sp_DeleteProject",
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

        public async Task<bool> ValidateProjectName(string projectName)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@ProjectName", projectName, DbType.String);

                var result = await db.QueryFirstOrDefaultAsync<bool>(
                    "sp_ValidateProjectName",
                    parameters,
                    commandType: CommandType.StoredProcedure);

                return result;
            }
        }

        #endregion
    }
}
