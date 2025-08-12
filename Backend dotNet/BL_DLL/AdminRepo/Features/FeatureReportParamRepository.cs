using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using MODELS_DLL.Models;
using static ERP_BLL.Classes.clsGeneralFunction;

namespace BL_DLL.AdminRepo.Features
{
    public class FeatureReportParamRepository
    {
        public async Task<List<CFG_tblFeatureReportParam>> GetAllFeatureReportParamsAsync()
        {
            const string proc = "dbo.sp_GetFeatureReportParams";

            await using var db = new SqlConnection(GetConnectionString());
            var rows = await db.QueryAsync<CFG_tblFeatureReportParam>(proc, commandType: CommandType.StoredProcedure);
            return rows.AsList();
        }

        public async Task<CFG_tblFeatureReportParam?> GetFeatureReportParamByIdAsync(long reportParamId)
        {
            const string proc = "dbo.sp_GetFeatureReportParamByID";

            await using var db = new SqlConnection(GetConnectionString());
            return await db.QuerySingleOrDefaultAsync<CFG_tblFeatureReportParam>(
                proc,
                new { ReportParamID = reportParamId },
                commandType: CommandType.StoredProcedure);
        }

        public async Task<int> InsertFeatureReportParamAsync(CFG_tblFeatureReportParam param)
        {
            int tranid = GetMaxID(TableNames.FeatureReportParam.TableName, TableNames.FeatureReportParam.PrimaryKey);
            const string proc = "dbo.sp_InsertFeatureReportParam";

            var p = new DynamicParameters();
            p.Add("@ReportParamID", tranid);
            p.Add("@ReportParamName", param.ReportParamName);
            p.Add("@ReportParamType", param.ReportParamType);
            p.Add("@ReportParamValue", param.ReportParamValue);
            p.Add("@GlobalParamName", param.GlobalParamName);
            p.Add("@FeatureID", param.FeatureID);
            p.Add("@ParameterID", param.ParameterID);
            p.Add("@PMID", param.PMID);
            p.Add("@TableName", param.TableName);
            p.Add("@ColumnName", param.ColumnName);
            p.Add("@WhereClause", param.WhereClause);

            await using var db = new SqlConnection(GetConnectionString());
            return await db.ExecuteAsync(proc, p, commandType: CommandType.StoredProcedure);
        }

        public async Task<int> UpdateFeatureReportParamAsync(CFG_tblFeatureReportParam param)
        {
            const string proc = "dbo.sp_UpdateFeatureReportParam";

            var p = new DynamicParameters();
            p.Add("@ReportParamID", param.ReportParamID);
            p.Add("@ReportParamName", param.ReportParamName);
            p.Add("@ReportParamType", param.ReportParamType);
            p.Add("@ReportParamValue", param.ReportParamValue);
            p.Add("@GlobalParamName", param.GlobalParamName);
            p.Add("@FeatureID", param.FeatureID);
            p.Add("@ParameterID", param.ParameterID);
            p.Add("@PMID", param.PMID);
            p.Add("@TableName", param.TableName);
            p.Add("@ColumnName", param.ColumnName);
            p.Add("@WhereClause", param.WhereClause);

            await using var db = new SqlConnection(GetConnectionString());
            return await db.ExecuteAsync(proc, p, commandType: CommandType.StoredProcedure);
        }

        public async Task<bool> DeleteFeatureReportParamAsync(long reportParamId)
        {
            const string proc = "dbo.sp_DeleteFeatureReportParam";

            var p = new DynamicParameters();
            p.Add("@ReportParamID", reportParamId);
            p.Add("@ReturnVal", dbType: DbType.Int32, direction: ParameterDirection.Output);

            try
            {
                await using var db = new SqlConnection(GetConnectionString());
                await db.ExecuteAsync(proc, p, commandType: CommandType.StoredProcedure);
            }
            catch (Exception ex)
            {
                return false; 
                // Handle/log exception
            }

            return p.Get<int>("@ReturnVal") > 0;
        }
        public async Task<bool> DeleteFeatureReportParam(List<long> reportParamId)
        {
            const string proc = "dbo.sp_DeleteFeatureReportParam";
            var p = new DynamicParameters();
            foreach (var param in reportParamId)
            {
                p = new DynamicParameters();
                p.Add("@ReportParamID", param);
                p.Add("@ReturnVal", dbType: DbType.Int32, direction: ParameterDirection.Output);

                try
                {
                    await using var db = new SqlConnection(GetConnectionString());
                    await db.ExecuteAsync(proc, p, commandType: CommandType.StoredProcedure);
                }
                catch (Exception ex)
                {
                    return false;
                    // Handle/log exception
                }
            }
            return p.Get<int>("@ReturnVal") > 0;
        }
    }
}
