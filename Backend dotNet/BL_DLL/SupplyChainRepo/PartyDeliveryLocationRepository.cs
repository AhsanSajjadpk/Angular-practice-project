using System;
using System.Collections.Generic;
using System.Linq;
using System.Data.SqlClient;
using System.Text;
using System.Threading.Tasks;
using static ERP_BLL.Classes.clsGeneralFunction;
using ERP_BLL.Classes;
using Dapper;
using MODELS_DLL.Models;
using System.Data;
using DocumentFormat.OpenXml.Office2010.Excel;

namespace BL_DLL.SupplyChainRepo
{
    public class PartyDeliveryLocationRepository
    {
        private readonly clsGeneralFunction objgeneral;

        public PartyDeliveryLocationRepository(clsGeneralFunction general)
        {
            objgeneral = general;
        }

        #region -------------------Party Delivery Location Setup--------------------

        public async Task<PartyDeliveryLocationListResult> GetPartyDeliveryLocations(long companyId, PartyDeliveryLocationFilter filter)
        {
            using var db = new SqlConnection(GetConnectionString());
            var parameters = new DynamicParameters();

            parameters.Add("@CompanyID", companyId);
            parameters.Add("@LocationName", filter.LocationName);
            parameters.Add("@Active", filter.Active);
            parameters.Add("@PartyID", filter.PartyID);
            parameters.Add("@CityID", filter.CityID);
            parameters.Add("@BranchID", filter.BranchID);
            parameters.Add("@PageNumber", filter.PageNumber <= 0 ? 1 : filter.PageNumber);
            parameters.Add("@PageSize", filter.PageSize <= 0 ? 10 : filter.PageSize);
            parameters.Add("@TotalCount", dbType: DbType.Int32, direction: ParameterDirection.Output);

            var list = (await db.QueryAsync<SC_tblPartyDeliveryLocation>(
                "sp_SC_GetPartyDeliveryLocations", parameters, commandType: CommandType.StoredProcedure)).ToList();

            int totalCount = parameters.Get<int>("@TotalCount");

            return new PartyDeliveryLocationListResult
            {
                Locations = list,
                TotalCount = totalCount
            };
        }


        public async Task<SC_tblPartyDeliveryLocation> GetPartyDeliveryLocationByID(long id)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@LocationID", id);

                SC_tblPartyDeliveryLocation record = db.Query<SC_tblPartyDeliveryLocation>("sp_SC_GetPartyDeliveryLocationByID", parameters, null, commandType: CommandType.StoredProcedure).FirstOrDefault();
                return record;
            }
        }

        public async Task<long> CreatePartyDeliveryLocation(SC_tblPartyDeliveryLocation location)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                long newId = GetMaxID(TableNames.PartyDeliveryLocation.TableName, TableNames.PartyDeliveryLocation.PrimaryKey);
                location.LocationID = newId;

                var parameters = new DynamicParameters();
                parameters.Add("@LocationID", location.LocationID);
                parameters.Add("@LocationName", location.LocationName);
                parameters.Add("@Active", location.Active);
                parameters.Add("@DeliveryAddress", location.DeliveryAddress);
                parameters.Add("@PhoneNumber", location.PhoneNumber);
                parameters.Add("@Email", location.Email);
                parameters.Add("@CityID", location.CityID);
                parameters.Add("@PartyID", location.PartyID);
                parameters.Add("@DefaultTag", location.DefaultTag);
                parameters.Add("@PartyContactID", location.PartyContactID);
                parameters.Add("@CompanyID", location.CompanyID);
                parameters.Add("@BranchID", location.BranchID);
                parameters.Add("@CreatedUserID", location.CreatedUserID);
                parameters.Add("@ModifiedUserID", location.ModifiedUserID);

                await db.ExecuteAsync("sp_SC_CreatePartyDeliveryLocation", parameters, commandType: CommandType.StoredProcedure);
                return newId;
            }
        }

        public async Task<int> UpdatePartyDeliveryLocation(SC_tblPartyDeliveryLocation location)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@LocationID", location.LocationID);
                parameters.Add("@LocationName", location.LocationName);
                parameters.Add("@Active", location.Active);
                parameters.Add("@DeliveryAddress", location.DeliveryAddress);
                parameters.Add("@PhoneNumber", location.PhoneNumber);
                parameters.Add("@Email", location.Email);
                parameters.Add("@CityID", location.CityID);
                parameters.Add("@PartyID", location.PartyID);
                parameters.Add("@DefaultTag", location.DefaultTag);
                parameters.Add("@PartyContactID", location.PartyContactID);
                parameters.Add("@CompanyID", location.CompanyID);
                parameters.Add("@BranchID", location.BranchID);
                parameters.Add("@ModifiedUserID", location.ModifiedUserID);

                return await db.ExecuteAsync("sp_SC_UpdatePartyDeliveryLocation", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<int> DeletePartyDeliveryLocation(long locationID)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@LocationID", locationID);

                return await db.ExecuteAsync("sp_SC_DeletePartyDeliveryLocation", parameters, commandType: CommandType.StoredProcedure);
            }
        }
        public async Task<int> DeleteMultiplePartyDeliveryLocations(List<long> locationIds)
        {
            using IDbConnection db = new SqlConnection(GetConnectionString());
            db.Open();
            using var transaction = db.BeginTransaction();

            try
            {
                int totalRowsAffected = 0;

                foreach (var id in locationIds)
                {
                    string validation = objgeneral.CheckDeleteValidation("LocationID", id, TableNameEnum.SC_tblPartyDeliveryLocation.ToString());

                    if (string.IsNullOrEmpty(validation))
                    {
                        var parameters = new DynamicParameters();
                        parameters.Add("@LocationID", id);

                        int rowsAffected = await db.ExecuteAsync(
                            "sp_SC_DeletePartyDeliveryLocation",
                            parameters,
                            transaction: transaction,
                            commandType: CommandType.StoredProcedure
                        );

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

        #endregion
    }
}
