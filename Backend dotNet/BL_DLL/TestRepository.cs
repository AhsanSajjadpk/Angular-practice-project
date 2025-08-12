using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BL_DLL.General;
using DocumentFormat.OpenXml.Spreadsheet;
using ERP_BLL.Classes;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using MODELS_DLL.Data;
using Dapper;
using System.Data.SqlClient;
using MODELS_DLL.Models;
using System.Drawing;
using Microsoft.EntityFrameworkCore;
using static ERP_BLL.Classes.clsGeneralFunction;
using BL_DLL.UserRepo;

namespace BL_DLL.Controller
{
    public class TestRepository
    {

        private readonly IConfiguration _configuration;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private ERPCoreContextDataAnnotations dbContext;
        private readonly clsNetworkUtils _network;
        private readonly UserRoleRepository _userRoleRepo;
        clsGeneralFunction objgeneral;
        private readonly string _connectionString;
        private readonly SqlConnection _con;
        public TestRepository(ERPCoreContextDataAnnotations db, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, clsNetworkUtils network, clsGeneralFunction general, UserRoleRepository userRepo)
        {
            _configuration = configuration;
            objgeneral = general;
            _httpContextAccessor = httpContextAccessor;
            dbContext = db;
            _network = network;
            _userRoleRepo = userRepo;
            _connectionString = GetConnectionString();
            _con = new SqlConnection(_connectionString);
        }
        public class TableColumnInfo
        {
            //public string TABLE_SCHEMA { get; set; }
            public string TABLE_NAME { get; set; }
            //public string COLUMN_NAME { get; set; }
        }

        //public List<ChartOfAccount> GetCostCenterData()
        //{

        //    using var connection = new SqlConnection(_connectionString);
        //    connection.Open();

        //    // var parameters = new DynamicParameters();
        //    //parameters.Add("@CategoryID", categoryId, DbType.Int32);

        //    var costcenter = connection.Query<CostCenter>("sp_GetCostCenter", commandType: CommandType.StoredProcedure).ToList();


        //    return costcenter;
        //}


        public string CalculateTax(string TaxID, string pQty, string pRate,
            string Tax1, string Tax2, string Tax3, string Tax4, string Tax5,
            string pDis1 = "0", string pDis2 = "0", string pDis3 = "0", string pDis4 = "0", string pDis5 = "0")
        {
            string strSQL;
            DataTable dt = new DataTable();
            string strTaxInfo = "";
            double dblQty, dblRate, dblRP;
            double dblAppliedValue;
            double dblTaxRate = 0, dblTaxRate1 = 0, dblTaxRate2 = 0, dblTaxRate3 = 0, dblTaxRate4 = 0, dblTaxRate5 = 0;
            double dblTaxAmount = 0, dblTaxAmount1 = 0, dblTaxAmount2 = 0, dblTaxAmount3 = 0, dblTaxAmount4 = 0;
            double dblDis1, dblDis2, dblDis3, dblDis4, dblDis5;

            if (!string.IsNullOrEmpty(TaxID))
            {
                dblQty = Convert.ToDouble(pQty);
                dblRate = Convert.ToDouble(pRate);
                dblDis1 = Convert.ToDouble(pDis1);
                dblDis2 = Convert.ToDouble(pDis2);
                dblDis3 = Convert.ToDouble(pDis3);
                dblDis4 = Convert.ToDouble(pDis4);
                dblDis5 = Convert.ToDouble(pDis5);

                var taxdetail = dbContext.GEN_tblTaxDetails.Where(t => t.TaxID == Convert.ToInt32(TaxID)).ToList();
                string result = "";
                foreach (var item in taxdetail)
                {
                    switch (item.CalculationType)
                    {
                        case "GA":
                            dblAppliedValue = dblQty * dblRate;
                            break;
                        case "DA":
                            dblAppliedValue = (dblQty * dblRate) - (dblDis1 + dblDis2 + dblDis3 + dblDis4 + dblDis5);
                            break;                        
                        default:
                            dblAppliedValue = 0;
                            break;
                    }
                    dblTaxRate = Convert.ToDouble(item.TaxRate);
                    dblTaxAmount = (dblAppliedValue * dblTaxRate) / 100;

                    string applyOn = item.ApplyOn;
                    if (applyOn == "T1")
                    {
                        dblTaxRate1 = dblTaxRate;
                        dblTaxAmount1 = dblTaxAmount;
                    }
                    else if (applyOn == "T2")
                    {
                        dblTaxRate2 = dblTaxRate;
                        dblTaxAmount2 = dblTaxAmount;
                    }
                    else if (applyOn == "T3")
                    {
                        dblTaxRate3 = dblTaxRate;
                        dblTaxAmount3 = dblTaxAmount;
                    }
                    else if (applyOn == "T4")
                    {
                        dblTaxRate3 = dblTaxRate;
                        dblTaxAmount3 = dblTaxAmount;
                    }
                    else if (applyOn == "T5")
                    {
                        dblTaxRate3 = dblTaxRate;
                        dblTaxAmount3 = dblTaxAmount;
                    }


                }

                // Advance Tax Calculation
                //dblAppliedValue = (dblQty * dblRate) - (dblDis1 + dblDis2 + dblDis3) + dblTaxAmount1 + dblTaxAmount2;



                if (!string.IsNullOrEmpty(strTaxInfo))
                {
                    strTaxInfo = strTaxInfo.Substring(0, strTaxInfo.Length - 1); // remove trailing |
                }

                return $"{dblTaxRate1},{dblTaxAmount1},{dblTaxRate2},{dblTaxAmount2},{dblTaxRate3},{dblTaxAmount3},{strTaxInfo}";

            }
            else
            {
                return "0,0,0,0,0,0,N";
            }
        }

    }
}
