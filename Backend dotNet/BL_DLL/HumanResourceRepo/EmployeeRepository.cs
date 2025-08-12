using System;
using System.Collections.Generic;
using System.Linq;
using System.Data.SqlClient;
using System.Threading.Tasks;
using static ERP_BLL.Classes.clsGeneralFunction;
using ERP_BLL.Classes;
using Dapper;
using MODELS_DLL.Models;
using System.Data;

namespace BL_DLL.HumanResourceRepo
{
    public class EmployeeRepository
    {
        private readonly clsGeneralFunction objgeneral;
        private readonly string _connectionString;
        public EmployeeRepository(clsGeneralFunction general)
        {
            objgeneral = general;
            _connectionString = GetConnectionString();
        }

        #region -------------------Employee Setup--------------------

        public async Task<List<HR_tblEmployee>> GetEmployees(int companyId, EmployeeFilter filter)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@CompanyID", companyId);
                parameters.Add("@Active", filter.Active);
                parameters.Add("@PageNumber", filter.PageNumber);
                parameters.Add("@PageSize", filter.PageSize);

                var list = db.Query<HR_tblEmployee>("sp_HR_GetEmployees", parameters, commandType: CommandType.StoredProcedure).ToList();
                return list;
            }
        }

        public async Task<HR_tblEmployee> GetEmployeeByID(long id)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@EmployeeID", id);

                var record = db.Query<HR_tblEmployee>("sp_HR_GetEmployeeByID", parameters, commandType: CommandType.StoredProcedure).FirstOrDefault();
                return record;
            }
        }

        public async Task<long> CreateEmployee(HR_tblEmployee employee)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                long newId = GetMaxID(TableNames.Employee.TableName, TableNames.Employee.PrimaryKey);
                employee.EmployeeID = newId;

                var parameters = new DynamicParameters();
                parameters.Add("@EmployeeID", employee.EmployeeID);
                parameters.Add("@EmployeeName", employee.EmployeeName);
                parameters.Add("@EmployeeType", employee.EmployeeType);
                parameters.Add("@CommissionType", employee.CommissionType);
                parameters.Add("@CommissionRate", employee.CommissionRate);
                parameters.Add("@Active", employee.Active);
                parameters.Add("@CompanyID", employee.CompanyID);
                parameters.Add("@BranchID", employee.BranchID);
                
                parameters.Add("@CreatedUserID", employee.CreatedUserID);

                await db.ExecuteAsync("sp_HR_CreateEmployee", parameters, commandType: CommandType.StoredProcedure);
                return newId;
            }
        }

        public async Task<int> UpdateEmployee(HR_tblEmployee employee)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@EmployeeID", employee.EmployeeID);
                parameters.Add("@EmployeeName", employee.EmployeeName);
                parameters.Add("@EmployeeType", employee.EmployeeType);
                parameters.Add("@CommissionType", employee.CommissionType);
                parameters.Add("@CommissionRate", employee.CommissionRate);
                parameters.Add("@Active", employee.Active);
                parameters.Add("@CompanyID", employee.CompanyID);
                parameters.Add("@BranchID", employee.BranchID);
                
                parameters.Add("@ModifiedUserID", employee.ModifiedUserID);

                return await db.ExecuteAsync("sp_HR_UpdateEmployee", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<int> DeleteEmployee(long employeeID)
        {
            using (IDbConnection db = new SqlConnection(GetConnectionString()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@EmployeeID", employeeID);

                return await db.ExecuteAsync("sp_HR_DeleteEmployee", parameters, commandType: CommandType.StoredProcedure);
            }
        }
        public async Task<int> DeleteMultipleEmployee(List<long> employeeIDs)
        {
            using var db = new SqlConnection(_connectionString);
            db.Open();

            using var transaction = db.BeginTransaction();
            try
            {
                int totalRowsAffected = 0;

                foreach (var employeeID in employeeIDs)
                {
                    string validation = objgeneral.CheckDeleteValidation("EmployeeID", employeeID, TableNameEnum.HR_tblEmployee.ToString());

                    if (string.IsNullOrEmpty(validation))
                    {
                        var parameters = new DynamicParameters();
                        parameters.Add("@EmployeeID", employeeID);

                        int rowsAffected = await db.ExecuteAsync(
                            "sp_HR_DeleteEmployee",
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
        #endregion
    }
}
