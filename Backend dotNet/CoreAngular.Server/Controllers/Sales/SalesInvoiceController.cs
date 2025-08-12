using System.Data;
using BL_DLL.Controller.Configuration;
using BL_DLL.General;
using BL_DLL.GeneralRepo;
using ERP_BLL.Classes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using MODELS_DLL.Models;
using static CoreAngular.Server.Controllers.GeneralController;
using static ERP_BLL.Classes.clsGeneralFunction;

namespace CoreAngular.Server.Controllers.Sales
{
    [ApiController]
    [Route("Client/[controller]")]
    [EnableCors("AllowAngularDevOrigin")]
    public class SalesInvoiceController : BaseController<SalesInvoiceRepository>
    {
        private readonly ILogger<SalesInvoiceRepository> _logger;
        private readonly IConfiguration _configuration;
        private readonly clsGeneralFunction _objgeneral;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly string _connectionString;
        private readonly ClosingRepository closingRepository;
        private readonly SalesInvoiceRepository salesRepository;
        private readonly IConfiguration _localConfig;

        public SalesInvoiceController(
            clsGeneralFunction general,
            IHttpContextAccessor http, SalesInvoiceRepository _salesRepository,
            ClosingRepository _closingRepository)
        : base( general, http)
        {
            salesRepository = _salesRepository;
            _connectionString = GetConnectionString();
            closingRepository = _closingRepository;
        }
        #region CRUD 
        [Authorize]
        [HttpPost("getSalesInvoice")]
        public IActionResult GetSalesInvoice([FromBody] SaleInvoiceFilter filter)
        {
            var jwt = base.objgeneral.GetJWTResponse(base._httpContextAccessor.HttpContext);

            try
            {
                if (!base.objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.SalesInvoice), Convert.ToInt64(Activity.View), jwt.roleid))
                    return SetApiResponse(AppMessages.NotAccess, 200, null, AppMessages.NoFetchRight);

                var list = salesRepository.GetSaleInvoices(jwt.companyid, filter);
                if (filter?.isCreateLog != false)
                {
                    base.objgeneral.InsertSystemLogs(null, null, null, Convert.ToInt64(FeatureTable.SalesInvoice),
                    Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "User Get Sales Invoice", "UL", jwt.companyid);
                }
                return SetApiResponse(AppMessages.Success, 200, list, AppMessages.Fetch);
            }
            catch (Exception ex)
            {
                LogException(Convert.ToInt64(FeatureTable.SalesInvoice), Convert.ToInt64(Activity.View), jwt.userid, 0, "getSalesInvoice", ex, jwt.companyid);
                return SetApiResponse(AppMessages.Error, 500, null, ex.Message);
            }
        }


        [Authorize]
        [HttpGet("getSalesInvoiceById/{id}")]
        public IActionResult GetSalesOrderById(long id)
        {
            var jwt = base.objgeneral.GetJWTResponse(base._httpContextAccessor.HttpContext);
            try
            {
                if (!base.objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.SalesInvoice), Convert.ToInt64(Activity.View), jwt.roleid))
                    return SetApiResponse(AppMessages.NotAccess, 200, null, AppMessages.NoFetchRight);

                using var conn = new SqlConnection(_connectionString);
                var record = salesRepository.GetSaleInvoiceHeadById(id);

                base.objgeneral.InsertSystemLogs(record, null, null, Convert.ToInt64(FeatureTable.SalesInvoice),
                           Convert.ToInt64(Activity.View), jwt.userid, id, _ipAddress, "User View SalesInvoice", "UL", jwt.companyid);

                if (record == null)
                    return SetApiResponse(AppMessages.NotFound, 404, null, AppMessages.NotFound);

                return SetApiResponse(AppMessages.Success, 200, record, AppMessages.Fetch);
            }
            catch (Exception ex)
            {
                LogException(Convert.ToInt64(FeatureTable.SalesInvoice), Convert.ToInt64(Activity.View), jwt.userid, id, "GetSalesOrderById", ex, jwt.companyid);
                return SetApiResponse(AppMessages.Error, 500, null, ex.Message);
            }
        }

        [Authorize]
        [HttpPost("createSalesInvoice")]
        public async Task<IActionResult> CreateSalesInvoice([FromBody] SAL_tblSaleInvoiceHead request)
        {
            var jwt = base.objgeneral.GetJWTResponse(base._httpContextAccessor.HttpContext);
            try
            {
                if (!base.objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.SalesInvoice), Convert.ToInt64(Activity.Create), jwt.roleid))
                    return SetApiResponse(AppMessages.NotAccess, 200, null, AppMessages.NoCreateRight);

                //Check user has valid User Period Setting
                if(!base.objgeneral.ValidateUserPeriod(jwt.companyid, Convert.ToInt64(FeatureTable.SalesInvoice),jwt.userid, request.BranchID, request.TransactionDate))
                {
                    return SetApiResponse(AppMessages.PeriodNotAllowed, StatusCodes.Status422UnprocessableEntity, null, AppMessages.PeriodNotAllowed);
                }

                request.CompanyID = jwt.companyid;
                request.CreatedUserID = jwt.userid;                

                long salesid = await Task.Run(() =>
                    GetMaxID(TableNames.SalesInvoice.TableName, TableNames.SalesInvoice.PrimaryKey)
                );

                request.TranID = salesid;
               
                request.TransactionID = await Task.Run(() =>
                    GenerateTransactionID(Convert.ToInt64(FeatureTable.SalesInvoice), jwt.companyid, DateTime.Now, salesid,0)
                );

                bool isClosed = await closingRepository.ExistsClosingForTransactionDate(request.TransactionDate, jwt.companyid);

                if (isClosed)
                {
                    return SetApiResponse(AppMessages.CloseMonth, StatusCodes.Status409Conflict, null, AppMessages.CloseMonth);
                }


                bool rows = await Task.Run(() =>
                salesRepository.InsertSaleInvoice(request, jwt.companyid)
                );
                List<object> objectList = request.SAL_tblSaleInvoiceDetails.Cast<object>().ToList();

                base.objgeneral.InsertSystemLogs(request, objectList, null, Convert.ToInt64(FeatureTable.SalesInvoice),Convert.ToInt64(Activity.Create), request.CreatedUserID, salesid, _ipAddress, "User created Sales Invoice", "UL", jwt.companyid);

                return rows
                    ? SetApiResponse(AppMessages.Success, 200, rows, "Sales Invoice created.")
                    : SetApiResponse(AppMessages.NotFound, 404, null, AppMessages.NotFound);
            }
            catch (Exception ex)
            {
                LogException(Convert.ToInt64(FeatureTable.SalesInvoice), Convert.ToInt64(Activity.Create), jwt.userid, 0, "CreateSalesInvoice", ex, jwt.companyid);
                return SetApiResponse(AppMessages.Error, 500, null, ex.Message);
            }
        }


        [Authorize]
        [HttpPut("updateSalesInvoice")]
        public async Task<IActionResult> UpdateSalesInvoice([FromBody] SAL_tblSaleInvoiceHead request)
        {
            var jwt = base.objgeneral.GetJWTResponse(base._httpContextAccessor.HttpContext);
            try
            {
                if (!base.objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.SalesInvoice), Convert.ToInt64(Activity.Edit), jwt.roleid))
                    return SetApiResponse(AppMessages.NotAccess, 200, null, AppMessages.NoUpdateRight);

                request.CompanyID = jwt.companyid;
                request.ModifiedUserID = jwt.userid;

                //List<SAL_tblSaleInvoiceDetail> detail = request.SAL_tblSaleInvoiceDetails?.ToList() ?? new List<SAL_tblSaleInvoiceDetail>();
                bool isClosed = await closingRepository.ExistsClosingForTransactionDate(request.TransactionDate, jwt.companyid);

                if (isClosed)
                {
                    return SetApiResponse(AppMessages.CloseMonth, StatusCodes.Status409Conflict, null, AppMessages.CloseMonth);
                }

                bool rows = await Task.Run(() =>
                    salesRepository.UpdateSaleInvoice(request, _ipAddress, jwt.companyid)
                );
                List<object> objectList = request.SAL_tblSaleInvoiceDetails.Cast<object>().ToList();
                base.objgeneral.InsertSystemLogs(request, objectList, null, Convert.ToInt64(FeatureTable.SalesInvoice), Convert.ToInt64(Activity.Edit), request.CreatedUserID, request.TranID, _ipAddress, "User update Sales Invoice", "UL", jwt.companyid);

                return rows
                    ? SetApiResponse(AppMessages.Success, 200, rows, AppMessages.Update)
                    : SetApiResponse(AppMessages.NotFound, 404, null, AppMessages.NotFound);
            }
            catch (Exception ex)
            {
                LogException(Convert.ToInt64(FeatureTable.SalesInvoice), Convert.ToInt64(Activity.Edit), jwt.userid, request.TranID, "UpdateSalesInvoice", ex, jwt.companyid);
                return SetApiResponse(AppMessages.Error, 500, null, ex.Message);
            }
        }



        [Authorize]
        [HttpDelete("deleteSalesInvoice")]
        public async Task<IActionResult> DeleteSalesInvoiceAsync([FromBody] DeleteSalesInvoiceRequest req)
        {
            var jwt = base.objgeneral.GetJWTResponse(base._httpContextAccessor.HttpContext);
            try
            {
                if (!base.objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.SalesInvoice), Convert.ToInt64(Activity.Delete), jwt.roleid))
                    return SetApiResponse(AppMessages.NotAccess, 200, null, AppMessages.NoDeleteRight);

                var record = salesRepository.GetSaleInvoiceHeadById(req.TranID);

                bool isClosed = await closingRepository.ExistsClosingForTransactionDate(record.TransactionDate, jwt.companyid);

                if (isClosed)
                {
                    return SetApiResponse(AppMessages.CloseMonth, StatusCodes.Status409Conflict, null, AppMessages.CloseMonth);
                }


                var result = salesRepository.DeleteSaleInvoice(req.TranID, _ipAddress);

                if (result == 0)
                {
                    base.objgeneral.InsertSystemLogs(null, null, null, Convert.ToInt64(FeatureTable.SalesInvoice), Convert.ToInt64(Activity.Delete), jwt.userid, req.TranID, _ipAddress, "User delete Sales Invoice", "UL", jwt.companyid);

                    return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, true, AppMessages.Delete);
                }
                else if (result == 1)
                {
                    return SetApiResponse(AppMessages.AlreadyInUse, StatusCodes.Status409Conflict, true, AppMessages.AlreadyInUse);
                }
                else
                {
                    return SetApiResponse(AppMessages.UnknownError, StatusCodes.Status400BadRequest, true, AppMessages.UnknownError);
                }
            }
            catch (Exception ex)
            {
                LogException(Convert.ToInt64(FeatureTable.SalesInvoice), Convert.ToInt64(Activity.Delete), jwt.userid, req.TranID, "DeleteSalesInvoice", ex, jwt.companyid);
                return SetApiResponse(AppMessages.Error, 500, null, ex.Message);
            }
        }
        [Authorize]
        [HttpDelete("deleteMultiple")]
        public async Task<IActionResult> DeleteMultiple([FromBody] DeleteMultipleRequest req)
        {
            var jwt = base.objgeneral.GetJWTResponse(base._httpContextAccessor.HttpContext);
            try
            {
                if (!base.objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.SalesInvoice), Convert.ToInt64(Activity.Delete), jwt.roleid))
                    return SetApiResponse(AppMessages.NotAccess, 200, null, AppMessages.NoDeleteRight);

                foreach (var item in req.Ids)
                {
                    var record = salesRepository.GetSaleInvoiceHeadById(item);
                    if (record.PostedTag == true)
                    {
                        return SetApiResponse(AppMessages.PostedDataLocked, StatusCodes.Status409Conflict, null, AppMessages.PostedDataLocked);
                    }
                    bool isClosed = await closingRepository.ExistsClosingForTransactionDate(record.TransactionDate, jwt.companyid);

                    if (isClosed)
                    {
                        return SetApiResponse(AppMessages.CloseMonth, StatusCodes.Status409Conflict, null, AppMessages.CloseMonth);
                    }
                }

                int result =await  salesRepository.DeleteMultiSaleInvoice(req.Ids);

                if (result > 0)
                {
                    foreach (var item in req.Ids)
                    {
                        base.objgeneral.InsertSystemLogs(null, null, null, Convert.ToInt64(FeatureTable.SalesInvoice), Convert.ToInt64(Activity.Delete), jwt.userid, item, _ipAddress, "User delete Sales Invoice", "UL", jwt.companyid);
                    }
                    return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, true, AppMessages.Delete);
                }
                else if (result > 1)
                {
                    return SetApiResponse(AppMessages.AlreadyInUse, StatusCodes.Status409Conflict, true, AppMessages.AlreadyInUse);
                }
                else
                {
                    return SetApiResponse(AppMessages.UnknownError, StatusCodes.Status400BadRequest, true, AppMessages.UnknownError);
                }
            }
            catch (Exception ex)
            {
                LogException(Convert.ToInt64(FeatureTable.SalesInvoice), Convert.ToInt64(Activity.Delete), jwt.userid, req.Ids.First(), "Delete Sales Invoice", ex, jwt.companyid);
                return SetApiResponse(AppMessages.Error, 500, null, ex.Message);
            }
        }
        

        
        #endregion
        
        private void LogException(long feature, long action, long userId, long refId, string info, Exception ex, long companyId)
        {
            base.objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, feature, action, userId, refId, _ipAddress, info, "EX", companyId);
        }
    }
}
