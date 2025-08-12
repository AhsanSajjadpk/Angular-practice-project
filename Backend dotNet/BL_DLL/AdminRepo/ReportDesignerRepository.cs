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

namespace BL_DLL.AdminRepo
{
    public class ReportDesignerRepository
    {
        public async Task<List<CFG_tblDashboards>> GetAllDashboardsAsync()
        {
            const string proc = "dbo.sp_GetDashboard";
            await using var db = new SqlConnection(GetConnectionString());
            var result = await db.QueryAsync<CFG_tblDashboards>(proc, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<CFG_tblDashboards> GetDashboardByIdAsync(long tranId)
        {
            const string proc = "dbo.sp_GetDashboardById";
            await using var db = new SqlConnection(GetConnectionString());
            return await db.QueryFirstOrDefaultAsync<CFG_tblDashboards>(proc,
                new { TranID = tranId },
            commandType: CommandType.StoredProcedure);
        }

        public async Task<int> InsertDashboardAsync(List<CFG_tblDashboards> dashboard)
        {
            foreach (CFG_tblDashboards dash in dashboard)
            {
                const string proc = "dbo.sp_InsertDashboard";

                long newId = GetMaxID(TableNames.Dashboards.TableName, TableNames.Dashboards.PrimaryKey);

                var p = new DynamicParameters();
                p.Add("@TranID", newId);
                p.Add("@FeatureID", dash.FeatureID);
                p.Add("@Row", dash.Row);
                p.Add("@Col", dash.Col);
                p.Add("@ChildFeatureID", dash.ChildFeatureID);
                p.Add("@ColorScheme", dash.ColorScheme);

                await using var db = new SqlConnection(GetConnectionString());
                await db.ExecuteAsync(proc, p, commandType: CommandType.StoredProcedure);
                
            }
            return 0;
        }

        public async Task<int> UpdateDashboardAsync(List<CFG_tblDashboards> dash)
        {
            DeleteDashboardByFeatureID(dash[0].FeatureID);

            foreach (CFG_tblDashboards d in dash)
            {
                const string proc = "dbo.sp_UpdateDashboard";
                long newId = GetMaxID(TableNames.Dashboards.TableName, TableNames.Dashboards.PrimaryKey);
                
                var p = new DynamicParameters();
                p.Add("@TranID", newId);
                p.Add("@FeatureID", d.FeatureID);
                p.Add("@Row", d.Row);
                p.Add("@Col", d.Col);
                p.Add("@ChildFeatureID", d.ChildFeatureID);
                p.Add("@ColorScheme", d.ColorScheme);

                await using var db = new SqlConnection(GetConnectionString());
                await db.ExecuteAsync(proc, p, commandType: CommandType.StoredProcedure);
            }
            return 0;
        }

        public int DeleteDashboardByFeatureID(long FeatureID)
        {
            using var db = new SqlConnection(GetConnectionString());
            db.Open();
            using (var command = db.CreateCommand())
            {
                command.CommandText = $"Delete FROM CFG_tblDashboards where FeatureId = {FeatureID}";
                //db.OpenConnection();

                var result = command.ExecuteScalar();
                int id = result != DBNull.Value ? Convert.ToInt32(result) : 0;
                return id + 1;
            }
        }
        public async Task<int> DeleteDashboardAsync(long tranId)
        {
            const string proc = "dbo.sp_DeleteDashboard";

            var p = new DynamicParameters();
            p.Add("@TranID", tranId);

            try
            {
                await using var db = new SqlConnection(GetConnectionString());
                return await db.ExecuteAsync(proc, p, commandType: CommandType.StoredProcedure);
            }
            catch
            {
                return 0;
            }
        }

        public async Task<int> DeleteDashboardsAsync(List<long> FeatureIds)
        {
            int result = 0;

            foreach (var id in FeatureIds)
            {
                const string proc = "dbo.sp_DeleteDashboard";

                var p = new DynamicParameters();
                p.Add("@TranID", id);

                try
                {
                    await using var db = new SqlConnection(GetConnectionString());
                    result = await db.ExecuteAsync(proc, p, commandType: CommandType.StoredProcedure);
                }
                catch
                {
                    return 0;
                }
            }

            return result;
        }
    }
}