using System.Data.SqlClient;
using BL_DLL.General;
using BL_DLL.GeneralRepo;
using BL_DLL.PurchaseRepo;
using ERP_BLL.Classes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using MODELS_DLL.Models;
using MODELS_DLL.Models.Purchase;
using static ERP_BLL.Classes.clsGeneralFunction;

namespace CoreAngular.Server.Controllers.Purchase
{
    [ApiController]
    [Route("Client/[controller]")]
    [EnableCors("AllowAngularDevOrigin")]
    public class PurchaseInvoiceReturnController : BaseController<PurchaseInvoiceReturnRepository>
    {
        private readonly ILogger<PurchaseInvoiceRepository> _logger;
        private readonly IConfiguration _configuration;
        private readonly clsGeneralFunction _objgeneral;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly PurchaseInvoiceReturnRepository purchaseRepository;
        private readonly ClosingRepository closingRepository;


        public PurchaseInvoiceReturnController(
            clsGeneralFunction general,
            IHttpContextAccessor http, PurchaseInvoiceReturnRepository _purchaseRepository,
            ClosingRepository _closingRepository)
        : base(general, http)
        {
            purchaseRepository = _purchaseRepository;
            closingRepository = _closingRepository;
        }


        #region CRUD 

        [Authorize]
        [HttpPost("getPurchaseInvoiceReturn")]
        public IActionResult GetPurchaseInvoiceReturn([FromBody] PurchaseInvoiceReturnFilter filter)
        {
            var jwt = base.objgeneral.GetJWTResponse(base._httpContextAccessor.HttpContext);

            try
            {
                if (!base.objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.PurchaseInvoiceReturn), Convert.ToInt64(Activity.View), jwt.roleid))
                    return SetApiResponse(AppMessages.NotAccess, 200, null, AppMessages.NoFetchRight);

                var list = purchaseRepository.GetPurchaseInvoiceReturn(jwt.companyid, filter);
                if (filter?.isCreateLog != false)
                {
                    base.objgeneral.InsertSystemLogs(null, null, null, Convert.ToInt64(FeatureTable.PurchaseInvoice),
                    Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "User Get Purchase Invoice", "UL", jwt.companyid);
                }
                return SetApiResponse(AppMessages.Success, 200, list, AppMessages.Fetch);
            }
            catch (Exception ex)
            {
                base.objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace,
                    Convert.ToInt64(FeatureTable.PurchaseInvoice), Convert.ToInt64(Activity.View),
                    jwt.userid, 0, _ipAddress, "Error in getting Purchase invoice", "EX", jwt.companyid);

                return SetApiResponse(AppMessages.Error, 500, null, ex.Message);
            }
        }


        [Authorize]
        [HttpGet("getPurchaseInvoiceReturnById/{id}")]
        public IActionResult GetPurchaseInvoiceReturnById(long id)
        {
            var jwt = base.objgeneral.GetJWTResponse(base._httpContextAccessor.HttpContext);
            try
            {
                if (!base.objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.PurchaseInvoiceReturn), Convert.ToInt64(Activity.View), jwt.roleid))
                    return SetApiResponse(AppMessages.NotAccess, 200, null, AppMessages.NoFetchRight);

                using var conn = new SqlConnection(GetConnectionString());
                var record = purchaseRepository.GetPurchaseInvoiceReturnById(id);

                if (record == null)
                    return SetApiResponse(AppMessages.NotFound, 404, null, AppMessages.NotFound);

                base.objgeneral.InsertSystemLogs(null, null, null, Convert.ToInt64(FeatureTable.PurchaseInvoiceReturn),
                            Convert.ToInt64(Activity.View), jwt.userid, id, _ipAddress, "User View Purchase Invoice", LogActionType.UserLog, jwt.companyid);

                return SetApiResponse(AppMessages.Success, 200, record, AppMessages.Fetch);
            }
            catch (Exception ex)
            {
                base.objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.PurchaseInvoiceReturn), Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "Error in getting Purchase invoice", LogActionType.Exception, jwt.companyid);
                return SetApiResponse(AppMessages.Error, 500, null, ex.Message);
            }
        }

        [Authorize]
        [HttpPost("createPurchaseInvoiceReturn")]
        public async Task<IActionResult> CreatePurchaseInvoiceReturn([FromBody] PUR_tblPurInvReturnHead request)
        {
            var jwt = base.objgeneral.GetJWTResponse(base._httpContextAccessor.HttpContext);
            try
            {
                if (!base.objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.PurchaseInvoiceReturn), Convert.ToInt64(Activity.Create), jwt.roleid))
                    return SetApiResponse(AppMessages.NotAccess, 200, null, AppMessages.NoCreateRight);

                //Check user has valid User Period Setting
                if (!base.objgeneral.ValidateUserPeriod(jwt.companyid, Convert.ToInt64(FeatureTable.PurchaseInvoiceReturn), jwt.userid, request.BranchID, request.TransactionDate))
                {
                    return SetApiResponse(AppMessages.PeriodNotAllowed, StatusCodes.Status422UnprocessableEntity, null, AppMessages.PeriodNotAllowed);
                }

                request.CompanyID = jwt.companyid;
                request.CreatedUserID = jwt.userid;

                // Async wrapper for blocking GetMaxID
                long purchaseid = await Task.Run(() =>
                    GetMaxID(TableNames.PurchaseInvoiceReturn.TableName, TableNames.PurchaseInvoiceReturn.PrimaryKey)
                );

                request.TranID = purchaseid;

                // Async wrapper for blocking CreateID
                request.TransactionID = GenerateTransactionID(Convert.ToInt64(FeatureTable.PurchaseInvoiceReturn), jwt.companyid, DateTime.Now, purchaseid, 0);


                List<PUR_tblPurInvReturnDetail> detail = request.PUR_tblPurInvReturnDetails.ToList();
                bool isClosed = await closingRepository.ExistsClosingForTransactionDate(request.TransactionDate, jwt.companyid);

                if (isClosed)
                {
                    return SetApiResponse(AppMessages.CloseMonth, StatusCodes.Status409Conflict, null, AppMessages.CloseMonth);
                }

                // Async wrapper for blocking InsertPurchaseInvoice
                bool rows = await Task.Run(() =>
                    purchaseRepository.InsertPurchaseInvoiceReturn(request, jwt.companyid)
                );
                List<object> objectList = request.PUR_tblPurInvReturnDetails.Cast<object>().ToList();
                base.objgeneral.InsertSystemLogs(request, objectList, null, Convert.ToInt64(FeatureTable.PurchaseInvoiceReturn),
                          Convert.ToInt64(Activity.Create), jwt.userid, purchaseid, _ipAddress, "User create Purchase Invoice Return", LogActionType.UserLog, jwt.companyid);


                return rows
                    ? SetApiResponse(AppMessages.Success, 200, rows, "Purchase Invoice created.")
                    : SetApiResponse(AppMessages.NotFound, 404, null, AppMessages.NotFound);
            }
            catch (Exception ex)
            {
                base.objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.PurchaseInvoiceReturn), Convert.ToInt64(Activity.Create), jwt.userid, 0, _ipAddress, "Error in creating Purchase invoice", LogActionType.Exception, jwt.companyid);
                return SetApiResponse(AppMessages.Error, 500, null, ex.Message);
            }
        }


        [Authorize]
        [HttpPut("updatePurchaseInvoiceReturn")]
        public async Task<IActionResult> UpdatePurchaseInvoiceReturn([FromBody] PUR_tblPurInvReturnHead request)
        {
            var jwt = base.objgeneral.GetJWTResponse(base._httpContextAccessor.HttpContext);
            try
            {
                if (!base.objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.PurchaseInvoiceReturn), Convert.ToInt64(Activity.Edit), jwt.roleid))
                    return SetApiResponse(AppMessages.NotAccess, 200, null, AppMessages.NoUpdateRight);

                request.CompanyID = jwt.companyid;
                request.ModifiedUserID = jwt.userid;
                request.ModifiedDate = DateTime.UtcNow;

                List<PUR_tblPurInvReturnDetail> detail = request.PUR_tblPurInvReturnDetails?.ToList() ?? new List<PUR_tblPurInvReturnDetail>();
                bool isClosed = await closingRepository.ExistsClosingForTransactionDate(request.TransactionDate, jwt.companyid);

                if (isClosed)
                {
                    return SetApiResponse(AppMessages.CloseMonth, StatusCodes.Status409Conflict, null, AppMessages.CloseMonth);
                }

                // Wrap the synchronous repository call in Task.Run
                bool rows = await Task.Run(() =>
                    purchaseRepository.UpdatePurchaseInvoiceReturn(request, _ipAddress, jwt.companyid)
                );
                List<object> objectList = request.PUR_tblPurInvReturnDetails.Cast<object>().ToList();
                base.objgeneral.InsertSystemLogs(request, objectList, null, Convert.ToInt64(FeatureTable.PurchaseInvoiceReturn),
                          Convert.ToInt64(Activity.Edit), jwt.userid, request.TranID, _ipAddress, "User update Purchase Invoice Return", LogActionType.UserLog, jwt.companyid);

                return rows
                    ? SetApiResponse(AppMessages.Success, 200, rows, AppMessages.Update)
                    : SetApiResponse(AppMessages.NotFound, 404, null, AppMessages.NotFound);
            }
            catch (Exception ex)
            {
                base.objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.PurchaseInvoiceReturn), Convert.ToInt64(Activity.Edit), jwt.userid, 0, _ipAddress, "Error in updating Purchase invoice", LogActionType.Exception, jwt.companyid);
                return SetApiResponse(AppMessages.Error, 500, null, ex.Message);
            }
        }



        [Authorize]
        [HttpDelete("deletePurchaseInvoice")]
        public async Task<IActionResult> DeletePurchaseInvoiceAsync([FromBody] DeletePurchaseInvoiceRequest req)
        {
            var jwt = base.objgeneral.GetJWTResponse(base._httpContextAccessor.HttpContext);
            try
            {
                if (!base.objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.PurchaseInvoiceReturn), Convert.ToInt64(Activity.Delete), jwt.roleid))
                    return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status200OK, null, AppMessages.NoDeleteRight);


                var record = purchaseRepository.GetPurchaseInvoiceReturnById(req.TranID);
                bool isClosed = await closingRepository.ExistsClosingForTransactionDate(record.TransactionDate, jwt.companyid);

                if (isClosed)
                {
                    return SetApiResponse(AppMessages.CloseMonth, StatusCodes.Status409Conflict, null, AppMessages.CloseMonth);
                }

                using var conn = new SqlConnection(GetConnectionString());
                int result = purchaseRepository.DeletePurchaseInvoiceReturn(req.TranID, _ipAddress);
                if (result == 0)
                {
                    base.objgeneral.InsertSystemLogs(null, null, null, Convert.ToInt64(FeatureTable.PurchaseInvoiceReturn),
                          Convert.ToInt64(Activity.Delete), jwt.userid, req.TranID, _ipAddress, "User delete Purchase Invoice Return", LogActionType.UserLog, jwt.companyid);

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
                base.objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.PurchaseInvoiceReturn), Convert.ToInt64(Activity.Delete), jwt.userid, 0, _ipAddress, "Error in deleting Purchase invoice", LogActionType.Exception, jwt.companyid);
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
                if (!base.objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.PurchaseInvoiceReturn), Convert.ToInt64(Activity.Delete), jwt.roleid))
                    return SetApiResponse(AppMessages.NotAccess, 200, null, AppMessages.NoDeleteRight);

                foreach (var item in req.Ids)
                {
                    var record = purchaseRepository.GetPurchaseInvoiceReturnById(item);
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

                int result = await purchaseRepository.DeleteMultiPurchaseInvoiceReturn(req.Ids);

                if (result > 0)
                {
                    foreach (var item in req.Ids)
                    {
                        base.objgeneral.InsertSystemLogs(null, null, null, Convert.ToInt64(FeatureTable.PurchaseInvoiceReturn), Convert.ToInt64(Activity.Delete), jwt.userid, item, _ipAddress, "User delete Sales Invoice", LogActionType.UserLog, jwt.companyid);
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
                base.objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.PurchaseInvoiceReturn), Convert.ToInt64(Activity.Delete), jwt.userid, 0, _ipAddress, "Error in deleting Purchase invoice", LogActionType.Exception, jwt.companyid);
                return SetApiResponse(AppMessages.Error, 500, null, ex.Message);
            }
        }


        #endregion
    }
}