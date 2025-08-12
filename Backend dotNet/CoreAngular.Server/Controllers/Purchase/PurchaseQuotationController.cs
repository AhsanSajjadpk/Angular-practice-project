using BL_DLL.General;
using BL_DLL.GeneralRepo;
using BL_DLL.PurchaseRepo;
using ERP_BLL.Classes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MODELS_DLL.Models.Purchase;
using MODELS_DLL.Models;
using static ERP_BLL.Classes.clsGeneralFunction;
using Microsoft.AspNetCore.Cors;
using System.Data.SqlClient;

namespace CoreAngular.Server.Controllers.PurchaseQuotation
{
    [ApiController]
    [Route("Client/[controller]")]
    [EnableCors("AllowAngularDevOrigin")]
    public class PurchaseQuotationController : BaseController<PurchaseQuotationRepository>
    {
        //private readonly ILogger<PurchaseQuotationRepository> _logger;
        private readonly IConfiguration _configuration;
        private readonly clsGeneralFunction _objgeneral;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly PurchaseQuotationRepository purchaseRepository;
        private readonly ClosingRepository closingRepository;


        public PurchaseQuotationController(
            clsGeneralFunction general,
            IHttpContextAccessor http, PurchaseQuotationRepository _purchaseRepository,
            ClosingRepository _closingRepository)
        : base(general, http)
        {
            purchaseRepository = _purchaseRepository;
            closingRepository = _closingRepository;
        }


        #region CRUD 

        [Authorize]
        [HttpPost("getPurchaseQuotation")]
        public IActionResult GetPurchaseQuotation([FromBody] PurchaseQuotationFilter filter)
        {
            var jwt = base.objgeneral.GetJWTResponse(base._httpContextAccessor.HttpContext);

            try
            {
                if (!base.objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.PurchaseQuotation), Convert.ToInt64(Activity.View), jwt.roleid))
                    return SetApiResponse(AppMessages.NotAccess, 200, null, AppMessages.NoFetchRight);

                var list = purchaseRepository.GetPurchaseQuotations(jwt.companyid, filter);
                if (filter?.isCreateLog != false)
                {
                    base.objgeneral.InsertSystemLogs(null, null, null, Convert.ToInt64(FeatureTable.PurchaseQuotation),
                    Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "User Get Purchase Quotation", LogActionType.UserLog, jwt.companyid);
                }
                return SetApiResponse(AppMessages.Success, 200, list, AppMessages.Fetch);
            }
            catch (Exception ex)
            {
                base.objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace,
                    Convert.ToInt64(FeatureTable.PurchaseQuotation), Convert.ToInt64(Activity.View),
                    jwt.userid, 0, _ipAddress, "Error in getting Purchase Quotation", LogActionType.Exception, jwt.companyid);

                return SetApiResponse(AppMessages.Error, 500, null, ex.Message);
            }
        }


        [Authorize]
        [HttpGet("getPurchaseQuotationById/{id}")]
        public IActionResult GetPurchaseQuotationById(long id)
        {
            var jwt = base.objgeneral.GetJWTResponse(base._httpContextAccessor.HttpContext);
            try
            {
                if (!base.objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.PurchaseQuotation), Convert.ToInt64(Activity.View), jwt.roleid))
                    return SetApiResponse(AppMessages.NotAccess, 200, null, AppMessages.NoFetchRight);

                using var conn = new SqlConnection(GetConnectionString());
                var record = purchaseRepository.GetPurchaseQuotationHeadById(id);

                if (record == null)
                    return SetApiResponse(AppMessages.NotFound, 404, null, AppMessages.NotFound);

                base.objgeneral.InsertSystemLogs(null, null, null, Convert.ToInt64(FeatureTable.PurchaseQuotation),
                            Convert.ToInt64(Activity.View), jwt.userid, id, _ipAddress, "User View Purchase Quotation", LogActionType.UserLog, jwt.companyid);

                return SetApiResponse(AppMessages.Success, 200, record, AppMessages.Fetch);
            }
            catch (Exception ex)
            {
                base.objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.PurchaseQuotation), Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "Error in getting Purchase Quotation", LogActionType.Exception, jwt.companyid);
                return SetApiResponse(AppMessages.Error, 500, null, ex.Message);
            }
        }

        [Authorize]
        [HttpPost("createPurchaseQuotation")]
        public async Task<IActionResult> CreatePurchaseQuotation([FromBody] SC_tblPurQuotehead request)
        {
            var jwt = base.objgeneral.GetJWTResponse(base._httpContextAccessor.HttpContext);
            try
            {
                if (!base.objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.PurchaseQuotation), Convert.ToInt64(Activity.Create), jwt.roleid))
                    return SetApiResponse(AppMessages.NotAccess, 200, null, AppMessages.NoCreateRight);

                //Check user has valid User Period Setting
                if (!base.objgeneral.ValidateUserPeriod(jwt.companyid, Convert.ToInt64(FeatureTable.PurchaseQuotation), jwt.userid, request.BranchID, request.TransactionDate))
                {
                    return SetApiResponse(AppMessages.PeriodNotAllowed, StatusCodes.Status422UnprocessableEntity, null, AppMessages.PeriodNotAllowed);
                }

                request.CompanyID = jwt.companyid;
                request.CreatedUserID = jwt.userid;

                // Async wrapper for blocking GetMaxID
                long purchaseid = await Task.Run(() =>
                    GetMaxID(TableNames.PurchaseQuotation.TableName, TableNames.PurchaseQuotation.PrimaryKey)
                );

                request.TranID = purchaseid;

                // Async wrapper for blocking CreateID
                request.TransactionID = GenerateTransactionID(Convert.ToInt64(FeatureTable.PurchaseQuotation), jwt.companyid, DateTime.Now, purchaseid, 0);


                List<SC_tblPurQuotedetail> detail = request.SC_tblPurQuotedetails.ToList();
                bool isClosed = await closingRepository.ExistsClosingForTransactionDate(request.TransactionDate, jwt.companyid);

                if (isClosed)
                {
                    return SetApiResponse(AppMessages.CloseMonth, StatusCodes.Status409Conflict, null, AppMessages.CloseMonth);
                }

                // Async wrapper for blocking InsertPurchaseInvoice
                bool rows = await Task.Run(() =>
                    purchaseRepository.InsertPurchaseQuotation(request, jwt.companyid)
                );
                List<object> objectList = request.SC_tblPurQuotedetails.Cast<object>().ToList();
                //base.objgeneral.InsertSystemLogs(request, objectList, null, Convert.ToInt64(FeatureTable.PurchaseQuotation),
                         // Convert.ToInt64(Activity.Create), jwt.userid, purchaseid, _ipAddress, "User create Purchase Quotation", LogActionType.UserLog, jwt.companyid);


                return rows
                    ? SetApiResponse(AppMessages.Success, 200, rows, "Purchase Quotation created.")
                    : SetApiResponse(AppMessages.NotFound, 404, null, AppMessages.NotFound);
            }
            catch (Exception ex)
            {
                //base.objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.PurchaseQuotation), Convert.ToInt64(Activity.Create), jwt.userid, 0, _ipAddress, "Error in creating Purchase invoice", LogActionType.Exception, jwt.companyid);
                return SetApiResponse(AppMessages.Error, 500, null, ex.Message);
            }
        }


        [Authorize]
        [HttpPut("updatePurchaseQuotation")]
        public async Task<IActionResult> UpdatePurchaseQuotation([FromBody] SC_tblPurQuotehead request)
        {
            var jwt = base.objgeneral.GetJWTResponse(base._httpContextAccessor.HttpContext);
            try
            {
                if (!base.objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.PurchaseQuotation), Convert.ToInt64(Activity.Edit), jwt.roleid))
                    return SetApiResponse(AppMessages.NotAccess, 200, null, AppMessages.NoUpdateRight);

                request.CompanyID = jwt.companyid;
                request.ModifiedUserID = jwt.userid;
                List<SC_tblPurQuotedetail> detail = request.SC_tblPurQuotedetails?.ToList() ?? new List<SC_tblPurQuotedetail>();
                bool isClosed = await closingRepository.ExistsClosingForTransactionDate(request.TransactionDate, jwt.companyid);

                if (isClosed)
                {
                    return SetApiResponse(AppMessages.CloseMonth, StatusCodes.Status409Conflict, null, AppMessages.CloseMonth);
                }

                // Wrap the synchronous repository call in Task.Run
                bool rows = await Task.Run(() =>
                    purchaseRepository.UpdatePurchaseQuotation(request, _ipAddress, jwt.companyid)
                );
                List<object> objectList = request.SC_tblPurQuotedetails.Cast<object>().ToList();
                base.objgeneral.InsertSystemLogs(request, objectList, null, Convert.ToInt64(FeatureTable.PurchaseQuotation),
                          Convert.ToInt64(Activity.Edit), jwt.userid, request.TranID, _ipAddress, "User update Purchase Quotation", "UL", jwt.companyid);

                return rows
                    ? SetApiResponse(AppMessages.Success, 200, rows, AppMessages.Update)
                    : SetApiResponse(AppMessages.NotFound, 404, null, AppMessages.NotFound);
            }
            catch (Exception ex)
            {
                base.objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.PurchaseQuotation), Convert.ToInt64(Activity.Edit), jwt.userid, 0, _ipAddress, "Error in updating Purchase invoice", LogActionType.Exception, jwt.companyid);
                return SetApiResponse(AppMessages.Error, 500, null, ex.Message);
            }
        }



        [Authorize]
        [HttpDelete("deletePurchaseQuotation")]
        public async Task<IActionResult> DeletePurchaseQuotationAsync([FromBody] DeletePQRequest req)
        {
            var jwt = base.objgeneral.GetJWTResponse(base._httpContextAccessor.HttpContext);
            try
            {
                if (!base.objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.PurchaseQuotation), Convert.ToInt64(Activity.Delete), jwt.roleid))
                    return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status200OK, null, AppMessages.NoDeleteRight);


                var record = purchaseRepository.GetPurchaseQuotationHeadById(req.TranID);
                bool isClosed = await closingRepository.ExistsClosingForTransactionDate(record.TransactionDate, jwt.companyid);

                if (isClosed)
                {
                    return SetApiResponse(AppMessages.CloseMonth, StatusCodes.Status409Conflict, null, AppMessages.CloseMonth);
                }

                using var conn = new SqlConnection(GetConnectionString());
                int result = purchaseRepository.DeletePurchaseQuotation(req.TranID, _ipAddress);
                if (result == 0)
                {
                    base.objgeneral.InsertSystemLogs(null, null, null, Convert.ToInt64(FeatureTable.PurchaseInvoice),
                          Convert.ToInt64(Activity.Delete), jwt.userid, req.TranID, _ipAddress, "User delete Purchase Quotation", LogActionType.UserLog, jwt.companyid);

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
                base.objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.PurchaseQuotation), Convert.ToInt64(Activity.Delete), jwt.userid, 0, _ipAddress, "Error in deleting Purchase Quotation", LogActionType.Exception, jwt.companyid);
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
                if (!base.objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.PurchaseQuotation), Convert.ToInt64(Activity.Delete), jwt.roleid))
                    return SetApiResponse(AppMessages.NotAccess, 200, null, AppMessages.NoDeleteRight);

                foreach (var item in req.Ids)
                {
                    var record = purchaseRepository.GetPurchaseQuotationHeadById(item);

                    bool isClosed = await closingRepository.ExistsClosingForTransactionDate(record.TransactionDate, jwt.companyid);

                    if (isClosed)
                    {
                        return SetApiResponse(AppMessages.CloseMonth, StatusCodes.Status409Conflict, null, AppMessages.CloseMonth);
                    }
                }

                int result = await purchaseRepository.DeleteMultiPurchaseQuotation(req.Ids);

                if (result > 0)
                {
                    foreach (var item in req.Ids)
                    {
                        base.objgeneral.InsertSystemLogs(null, null, null, Convert.ToInt64(FeatureTable.PurchaseQuotation), Convert.ToInt64(Activity.Delete), jwt.userid, item, _ipAddress, "User delete Purchase Quotation", LogActionType.UserLog, jwt.companyid);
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
                base.objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.PurchaseQuotation), Convert.ToInt64(Activity.Delete), jwt.userid, 0, _ipAddress, "Error in deleting Purchase Quotation", LogActionType.Exception, jwt.companyid);
                return SetApiResponse(AppMessages.Error, 500, null, ex.Message);
            }
        }
        #endregion
    }
}