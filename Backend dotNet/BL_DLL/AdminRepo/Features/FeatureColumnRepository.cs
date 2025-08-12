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
    public class FeatureColumnRepository
    {
        #region CRUD Methods

        public async Task<List<CFG_tblFeatureColumn>> GetAllFeatureColumnsAsync()
        {
            const string proc = "dbo.sp_GetAllFeatureColumns";

            await using var db = new SqlConnection(GetConnectionString());
            var rows = await db.QueryAsync<CFG_tblFeatureColumn>(proc, commandType: CommandType.StoredProcedure);
            return rows.ToList();
        }

        public async Task<CFG_tblFeatureColumn> GetFeatureColumnByIdAsync(long columnId)
        {
            const string proc = "dbo.sp_GetFeatureColumnByID";

            await using var db = new SqlConnection(GetConnectionString());
            return await db.QueryFirstOrDefaultAsync<CFG_tblFeatureColumn>(proc,
                new { FeatureColumnID = columnId },
                commandType: CommandType.StoredProcedure);
        }

        public async Task<List<CFG_tblFeatureColumn>> GetFeatureColumnsByFeatureIDAsync(long featureColumnId)
        {
            const string proc = "dbo.sp_GetFeatureColumnsByFeatureID";

            await using var db = new SqlConnection(GetConnectionString());
            var result = await db.QueryAsync<CFG_tblFeatureColumn>(proc,
                new { FeatureColumnID= featureColumnId },
                commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<int> InsertFeatureColumnAsync(CFG_tblFeatureColumn column)
        {
            const string proc = "dbo.sp_InsertFeatureColumn";

            long newId = GetMaxID(TableNames.FeatureColumn.TableName, TableNames.FeatureColumn.PrimaryKey);

            var p = new DynamicParameters();
            p.Add("@FeatureColumnID", newId);
            p.Add("@FeatureID", column.FeatureID);
            p.Add("@FeatureColumnName", column.FeatureColumnName);
            p.Add("@FeatureColumnTitle", column.FeatureColumnTitle);
            p.Add("@HeaderClasses", column.HeaderClasses);
            p.Add("@BodyClasses", column.BodyClasses);
            p.Add("@FooterClasses", column.FooterClasses);
            p.Add("@ColumnWidth", column.ColumnWidth);
            p.Add("@SortIndex", column.SortIndex);
            p.Add("@IsShowInSubTotal", column.IsShowInSubTotal);
            p.Add("@IsShowInGrandTotal", column.IsShowInGrandTotal);
            p.Add("@IsGroupBy", column.IsGroupBy);
            p.Add("@IsVisible", column.IsVisible);

            await using var db = new SqlConnection(GetConnectionString());
            return await db.ExecuteAsync(proc, p, commandType: CommandType.StoredProcedure);
        }

        public async Task<int> UpdateFeatureColumnAsync(CFG_tblFeatureColumn column)
        {
            const string proc = "dbo.sp_UpdateFeatureColumn";

            var p = new DynamicParameters();
            p.Add("@FeatureColumnID", column.FeatureColumnID);
            p.Add("@FeatureID", column.FeatureID);
            p.Add("@FeatureColumnName", column.FeatureColumnName);
            p.Add("@FeatureColumnTitle", column.FeatureColumnTitle);
            p.Add("@HeaderClasses", column.HeaderClasses);
            p.Add("@BodyClasses", column.BodyClasses);
            p.Add("@FooterClasses", column.FooterClasses);
            p.Add("@ColumnWidth", column.ColumnWidth);
            p.Add("@SortIndex", column.SortIndex);
            p.Add("@IsShowInSubTotal", column.IsShowInSubTotal);
            p.Add("@IsShowInGrandTotal", column.IsShowInGrandTotal);
            p.Add("@IsGroupBy", column.IsGroupBy);
            p.Add("@IsVisible", column.IsVisible);

            await using var db = new SqlConnection(GetConnectionString());
            return await db.ExecuteAsync(proc, p, commandType: CommandType.StoredProcedure);
        }

        public async Task<int> DeleteFeatureColumnAsync(long columnId)
        {
            const string proc = "dbo.sp_DeleteFeatureColumn";

            var p = new DynamicParameters();
            p.Add("@FeatureColumnID", columnId);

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

        public async Task<int> DeleteFeatureColumnsAsync(List<long> columnIds)
        {
            int result = 0;

            foreach (var id in columnIds)
            {
                const string proc = "dbo.sp_DeleteFeatureColumn";

                var p = new DynamicParameters();
                p.Add("@FeatureColumnID", id);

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

        #endregion
    }
}
