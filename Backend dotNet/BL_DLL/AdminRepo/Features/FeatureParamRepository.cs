using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using ERP_BLL.Classes;
using Microsoft.Extensions.Configuration;
using MODELS_DLL.Data;
using MODELS_DLL.Models;
using static ERP_BLL.Classes.clsGeneralFunction;

namespace BL_DLL.AdminRepo.Features
{
    public class FeatureParamRepository
    {
        #region Prop
        private readonly SqlConnection _con;
        clsGeneralFunction generalFun;

        #endregion

        #region Ctor

        public FeatureParamRepository(clsGeneralFunction _generalFun)
        {
            generalFun = _generalFun;

            _con = new SqlConnection(GetConnectionString());
        }

        #endregion

        #region FEATURE PARAM Methods 

        public async Task<List<CFG_tblFeatureParam>> GetAllFeatureParam()
        {
            const string proc = "dbo.sp_GetAllFeatureParams";

            await using var db = new SqlConnection(GetConnectionString());

            var rows = await db.QueryAsync<CFG_tblFeatureParam>(
                sql: proc,
                commandType: CommandType.StoredProcedure);

            return rows.AsList();               // IEnumerable→List
        }

        public async Task<CFG_tblFeatureParam> GetFeatureParamByID(long pParameterID)
        {
            const string proc = "dbo.sp_GetFeatureParamByID";

            await using var db = new SqlConnection(GetConnectionString());

            var result = await db.QueryFirstOrDefaultAsync<CFG_tblFeatureParam>(
                sql: proc,
                param: new { ParameterID = pParameterID },
                commandType: CommandType.StoredProcedure
            );

            return result;
        }
        public async Task<int> InsertFeatureParamAsync(CFG_tblFeatureParam param)
        {

            int tranid = GetMaxID(TableNames.FeatureParam.TableName, TableNames.FeatureParam.PrimaryKey);
            const string proc = "dbo.sp_InsertFeatureParam";

            var p = new DynamicParameters();
            p.Add("@ParameterID", tranid);
            p.Add("@ParameterTitle", param.ParameterTitle);
            p.Add("@ParameterType", param.ParameterType);
            p.Add("@CustomFillType", param.CustomFillType);

            await using var db = new SqlConnection(GetConnectionString());
            return await db.ExecuteAsync(proc, p, commandType: CommandType.StoredProcedure);
        }

        public async Task<int> UpdateFeatureParamAsync(CFG_tblFeatureParam param)
        {
            const string proc = "dbo.sp_UpdateFeatureParam";

            var p = new DynamicParameters();
            p.Add("@ParameterID", param.ParameterID);
            p.Add("@ParameterTitle", param.ParameterTitle);
            p.Add("@ParameterType", param.ParameterType);
            p.Add("@CustomFillType", param.CustomFillType);

            await using var db = new SqlConnection(GetConnectionString());
            return await db.ExecuteAsync(proc, p, commandType: CommandType.StoredProcedure);
        }

        public async Task<int> DeleteFeatureParamAsync(long parameterId)
        {
            const string proc = "dbo.sp_DeleteFeatureParam";

            var p = new DynamicParameters();
            p.Add("@ParameterID", parameterId);
            //p.Add("@ReturnVal", dbType: DbType.Int32, direction: ParameterDirection.Output);

            try
            {
                await using var db = new SqlConnection(GetConnectionString());
                return await db.ExecuteAsync(proc, p, commandType: CommandType.StoredProcedure);
            }
            catch
            {
                return 0;
            }

            //return p.Get<int>("@ReturnVal") > 0;
        }

        public async Task<int> DeleteFeatureParam(List<long> parameterId)
        {
            int result = 0;    
            foreach (var param in parameterId)
            {
                const string proc = "dbo.sp_DeleteFeatureParam";

                var p = new DynamicParameters();
                p.Add("@ParameterID", param);
                //p.Add("@ReturnVal", dbType: DbType.Int32, direction: ParameterDirection.Output);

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
            //return p.Get<int>("@ReturnVal") > 0;
        }
        #endregion

        public async Task<List<pFeatureParamModel>> GetFeatureParamByFeatureId(long featureId)
        {
            using var conn = new SqlConnection(GetConnectionString());
            var result = await conn.QueryAsync<pFeatureParamModel>(
                "usp_GetFeatureParamByFeatureId",
                new { FeatureID = featureId },
                commandType: CommandType.StoredProcedure);

            return result.ToList();
        }
        public async Task<List<CFG_tblFeatureReportParam>> GetReportParamListByFeatureID(long featureId)
        {
            await using var conn = new SqlConnection(GetConnectionString());

            var rows = await conn.QueryAsync<CFG_tblFeatureReportParam>(
                "dbo.usp_CFG_GetFeatureReportParams",
                new { FeatureID = featureId },
                commandType: CommandType.StoredProcedure);

            return rows.AsList();
        }

        public List<CFG_tblFeatureColumn> GetFeatureColumnByFeatureID(long pFeatureID)
        {
            List<CFG_tblFeatureColumn> dt_FeatureColumns = new List<CFG_tblFeatureColumn>();
            try
            {
                string strQuery = "", pWhereClause = "";

                if (_con.State == ConnectionState.Closed)
                    _con.Open();

                strQuery = @$"SELECT * FROM [dbo].[CFG_tblFeatureColumn] Where FeatureID = @FeatureID ";

                dt_FeatureColumns = _con.Query<CFG_tblFeatureColumn>(strQuery, new { @FeatureID = pFeatureID }).ToList();

                _con.Close();
            }
            catch (Exception)
            {
                _con.Close();
                dt_FeatureColumns = new List<CFG_tblFeatureColumn>();
            }

            return dt_FeatureColumns;
        }
    }
}
