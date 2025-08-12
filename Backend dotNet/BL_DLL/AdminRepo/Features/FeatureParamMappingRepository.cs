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
    public class FeatureParamMappingRepository
    {
        public async Task<List<CFG_tblFeatureParamMapping>> GetAllFeatureParamMappingsAsync()
        {
            const string proc = "dbo.sp_GetFeatureParamMappings";

            await using var db = new SqlConnection(GetConnectionString());
            var rows = await db.QueryAsync<CFG_tblFeatureParamMapping>(proc, commandType: CommandType.StoredProcedure);
            return rows.AsList();
        }

        public async Task<CFG_tblFeatureParamMapping?> GetFeatureParamMappingByIdAsync(long pmid)
        {
            const string proc = "dbo.sp_GetFeatureParamMappingByID";

            await using var db = new SqlConnection(GetConnectionString());
            return await db.QuerySingleOrDefaultAsync<CFG_tblFeatureParamMapping>(
                proc,
                new { PMID = pmid },
                commandType: CommandType.StoredProcedure);
        }

        public async Task<int> InsertFeatureParamMappingAsync(CFG_tblFeatureParamMapping mapping)
        {
            long newPmid = GetMaxID(TableNames.FeatureParamMapping.TableName, TableNames.FeatureParamMapping.PrimaryKey);
            const string proc = "dbo.sp_InsertFeatureParamMapping";

            var p = new DynamicParameters();
            p.Add("@PMID", newPmid);
            p.Add("@FeatureID", mapping.FeatureID);
            p.Add("@ParameterID", mapping.ParameterID);
            p.Add("@DefaultOperator", mapping.DefaultOperator);
            p.Add("@WhereClause", mapping.WhereClause);
            p.Add("@DefaultValue", mapping.DefaultValue);
            p.Add("@SortIndex", mapping.SortIndex);

            await using var db = new SqlConnection(GetConnectionString());
            return await db.ExecuteAsync(proc, p, commandType: CommandType.StoredProcedure);
        }

        public async Task<int> UpdateFeatureParamMappingAsync(CFG_tblFeatureParamMapping mapping)
        {
            const string proc = "dbo.sp_UpdateFeatureParamMapping";

            var p = new DynamicParameters();
            p.Add("@PMID", mapping.PMID);
            p.Add("@FeatureID", mapping.FeatureID);
            p.Add("@ParameterID", mapping.ParameterID);
            p.Add("@DefaultOperator", mapping.DefaultOperator);
            p.Add("@WhereClause", mapping.WhereClause);
            p.Add("@DefaultValue", mapping.DefaultValue);
            p.Add("@SortIndex", mapping.SortIndex);

            await using var db = new SqlConnection(GetConnectionString());
            return await db.ExecuteAsync(proc, p, commandType: CommandType.StoredProcedure);
        }

        public async Task<bool> DeleteFeatureParamMapping(List<long> ids)
        {
            int result = 0;
            var p = new DynamicParameters();
            foreach (var param in ids)
            {
                const string proc = "dbo.sp_DeleteFeatureParamMapping";

                p = new DynamicParameters();
                p.Add("@ParameterID", param);
                p.Add("@ReturnVal", dbType: DbType.Int32, direction: ParameterDirection.Output);

                try
                {
                    await using var db = new SqlConnection(GetConnectionString());
                    result = await db.ExecuteAsync(proc, p, commandType: CommandType.StoredProcedure);
                }
                catch
                {
                    return false;
                }
            }
            return p.Get<int>("@ReturnVal") > 0;
        }
        public async Task<bool> DeleteFeatureParamMappingAsync(long pmid)
        {
            const string proc = "dbo.sp_DeleteFeatureParamMapping";

            var p = new DynamicParameters();
            p.Add("@PMID", pmid);
            p.Add("@ReturnVal", dbType: DbType.Int32, direction: ParameterDirection.Output);

            try
            {
                await using var db = new SqlConnection(GetConnectionString());
                await db.ExecuteAsync(proc, p, commandType: CommandType.StoredProcedure);
            }
            catch (Exception ex)
            {
                return false;
            }

            return p.Get<int>("@ReturnVal") > 0;
        }
    }
}