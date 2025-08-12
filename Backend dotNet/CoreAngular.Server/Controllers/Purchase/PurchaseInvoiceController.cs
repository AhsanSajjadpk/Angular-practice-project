using System.Data.SqlClient;
using BL_DLL.General;
using BL_DLL.GeneralRepo;
using BL_DLL.PurchaseRepo;
using DocumentFormat.OpenXml.Office2010.Excel;
using ERP_BLL.Classes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using MODELS_DLL.Models;
using static CoreAngular.Server.Controllers.GeneralController;
using static ERP_BLL.Classes.clsGeneralFunction;

namespace CoreAngular.Server.Controllers.PurchaseInvoice
{
    [ApiController]
    [Route("Client/[controller]")]
    [EnableCors("AllowAngularDevOrigin")]
    public class PurchaseInvoiceController : BaseController<PurchaseInvoiceRepository>
    {
        private readonly ILogger<PurchaseInvoiceRepository> _logger;
        private readonly IConfiguration _configuration;
        private readonly clsGeneralFunction _objgeneral;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly PurchaseInvoiceRepository purchaseRepository;
        private readonly ClosingRepository closingRepository;


        public PurchaseInvoiceController(
            clsGeneralFunction general,
            IHttpContextAccessor http, PurchaseInvoiceRepository _purchaseRepository,
            ClosingRepository _closingRepository)
        : base(general, http)
        {
            purchaseRepository = _purchaseRepository;
            closingRepository = _closingRepository;
        }

        //#region ------------------Invoice Posting-------------------------
        //[Authorize]
        //[HttpPost("PurchaseInvoicePosting")]
        //public async Task<IActionResult> PurchaseInvoicePosting([FromBody] PostingDTO dto)
        //{
        //    string rows = "";
        //    try
        //    {
        //        var jwt = base.objgeneral.GetJWTResponse(base._httpContextAccessor.HttpContext);
        //        if (dto.PostedTag == true)
        //        {

        //            rows = await purchaseRepository.SavePosting(dto.req, jwt.userid, dto.PostedTag, jwt.companyid);
        //        }
        //        else
        //        {
        //            rows = await purchaseRepository.SaveUnPosting(dto.req, jwt.userid, dto.PostedTag, jwt.companyid);
        //        }
        //        return rows != ""
        //                   ? SetApiResponse(AppMessages.Success, 200, rows, "Purchase Invoice posted.")
        //                   : SetApiResponse(AppMessages.NotFound, 404, null, AppMessages.NotFound);
        //    }
        //    catch (Exception ex)
        //    {
        //        return SetApiResponse(AppMessages.Error, 500, null, ex.Message);
        //    }
        //}


        //#endregion

        #region CRUD 

        [Authorize]
        [HttpPost("getPurchaseInvoice")]
        public IActionResult GetPurchaseInvoice([FromBody] PurchaseInvoiceFilter filter)
        {
            var jwt = base.objgeneral.GetJWTResponse(base._httpContextAccessor.HttpContext);

            try
            {
                if (!base.objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.PurchaseInvoice), Convert.ToInt64(Activity.View), jwt.roleid))
                    return SetApiResponse(AppMessages.NotAccess, 200, null, AppMessages.NoFetchRight);

                var list = purchaseRepository.GetPurchaseInvoices(jwt.companyid, filter);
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
        [HttpGet("getPurchaseInvoiceById/{id}")]
        public IActionResult GetPurchaseOrderById(long id)
        {
            var jwt = base.objgeneral.GetJWTResponse(base._httpContextAccessor.HttpContext);
            try
            {
                if (!base.objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.PurchaseInvoice), Convert.ToInt64(Activity.View), jwt.roleid))
                    return SetApiResponse(AppMessages.NotAccess, 200, null, AppMessages.NoFetchRight);

                using var conn = new SqlConnection(GetConnectionString());
                var record = purchaseRepository.GetPurchaseInvoiceHeadById(id);

                if (record == null)
                    return SetApiResponse(AppMessages.NotFound, 404, null, AppMessages.NotFound);

                base.objgeneral.InsertSystemLogs(null, null, null, Convert.ToInt64(FeatureTable.PurchaseInvoice),
                            Convert.ToInt64(Activity.View), jwt.userid, id, _ipAddress, "User View Purchase Invoice", "UL", jwt.companyid);

                return SetApiResponse(AppMessages.Success, 200, record, AppMessages.Fetch);
            }
            catch (Exception ex)
            {
                base.objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.PurchaseInvoice), Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "Error in getting Purchase invoice", "EX", jwt.companyid);
                return SetApiResponse(AppMessages.Error, 500, null, ex.Message);
            }
        }

        [Authorize]
        [HttpPost("createPurchaseInvoice")]
        public async Task<IActionResult> CreatePurchaseInvoice([FromBody] PUR_tblPurchaseInvoiceHead request)
        {
            var jwt = base.objgeneral.GetJWTResponse(base._httpContextAccessor.HttpContext);
            try
            {
                if (!base.objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.PurchaseInvoice), Convert.ToInt64(Activity.Create), jwt.roleid))
                    return SetApiResponse(AppMessages.NotAccess, 200, null, AppMessages.NoCreateRight);

                //Check user has valid User Period Setting
                if (!base.objgeneral.ValidateUserPeriod(jwt.companyid, Convert.ToInt64(FeatureTable.PurchaseInvoice), jwt.userid,request.BranchID, request.TransactionDate))
                {
                    return SetApiResponse(AppMessages.PeriodNotAllowed, StatusCodes.Status422UnprocessableEntity, null, AppMessages.PeriodNotAllowed);
                }

                request.CompanyID = jwt.companyid;
                request.CreatedUserID = jwt.userid;                

                // Async wrapper for blocking GetMaxID
                long purchaseid = await Task.Run(() =>
                    GetMaxID(TableNames.Purchase.TableName, TableNames.Purchase.PrimaryKey)
                );

                request.TranID = purchaseid;

                // Async wrapper for blocking CreateID
                request.TransactionID = GenerateTransactionID(Convert.ToInt64(FeatureTable.PurchaseInvoice), jwt.companyid, DateTime.Now, purchaseid, 0);
                

                List<PUR_tblPurchaseInvoiceDetail> detail = request.PUR_tblPurchaseInvoiceDetails.ToList();
                bool isClosed = await closingRepository.ExistsClosingForTransactionDate(request.TransactionDate, jwt.companyid);

                if (isClosed)
                {
                    return SetApiResponse(AppMessages.CloseMonth, StatusCodes.Status409Conflict, null, AppMessages.CloseMonth);
                }

                // Async wrapper for blocking InsertPurchaseInvoice
                bool rows = await Task.Run(() =>
                    purchaseRepository.InsertPurchaseInvoice(request, jwt.companyid)
                );
                List<object> objectList = request.PUR_tblPurchaseInvoiceDetails.Cast<object>().ToList();
                base.objgeneral.InsertSystemLogs(request, objectList, null, Convert.ToInt64(FeatureTable.PurchaseInvoice),
                          Convert.ToInt64(Activity.Create), jwt.userid, purchaseid, _ipAddress, "User create Purchase Invoice", "UL", jwt.companyid);


                return rows
                    ? SetApiResponse(AppMessages.Success, 200, rows, "Purchase Invoice created.")
                    : SetApiResponse(AppMessages.NotFound, 404, null, AppMessages.NotFound);
            }
            catch (Exception ex)
            {
                base.objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.PurchaseInvoice), Convert.ToInt64(Activity.Create), jwt.userid, 0, _ipAddress, "Error in creating Purchase invoice", "EX", jwt.companyid);
                return SetApiResponse(AppMessages.Error, 500, null, ex.Message);
            }
        }


        [Authorize]
        [HttpPut("updatePurchaseInvoice")]
        public async Task<IActionResult> UpdatePurchaseInvoice([FromBody] PUR_tblPurchaseInvoiceHead request)
        {
            var jwt = base.objgeneral.GetJWTResponse(base._httpContextAccessor.HttpContext);
            try
            {
                if (!base.objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.PurchaseInvoice), Convert.ToInt64(Activity.Edit), jwt.roleid))
                    return SetApiResponse(AppMessages.NotAccess, 200, null, AppMessages.NoUpdateRight);

                request.CompanyID = jwt.companyid;
                request.ModifiedUserID = jwt.userid;
                request.ModifiedDate = DateTime.UtcNow;

                List<PUR_tblPurchaseInvoiceDetail> detail = request.PUR_tblPurchaseInvoiceDetails?.ToList() ?? new List<PUR_tblPurchaseInvoiceDetail>();
                bool isClosed = await closingRepository.ExistsClosingForTransactionDate(request.TransactionDate, jwt.companyid);

                if (isClosed)
                {
                    return SetApiResponse(AppMessages.CloseMonth, StatusCodes.Status409Conflict, null, AppMessages.CloseMonth);
                }

                // Wrap the synchronous repository call in Task.Run
                bool rows = await Task.Run(() =>
                    purchaseRepository.UpdatePurchaseInvoice(request, _ipAddress, jwt.companyid)
                );
                List<object> objectList = request.PUR_tblPurchaseInvoiceDetails.Cast<object>().ToList();
                base.objgeneral.InsertSystemLogs(request, objectList, null, Convert.ToInt64(FeatureTable.PurchaseInvoice),
                          Convert.ToInt64(Activity.Edit), jwt.userid, request.TranID, _ipAddress, "User update Purchase Invoice", "UL", jwt.companyid);

                return rows
                    ? SetApiResponse(AppMessages.Success, 200, rows, AppMessages.Update)
                    : SetApiResponse(AppMessages.NotFound, 404, null, AppMessages.NotFound);
            }
            catch (Exception ex)
            {
                base.objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.PurchaseInvoice), Convert.ToInt64(Activity.Edit), jwt.userid, 0, _ipAddress, "Error in updating Purchase invoice", "EX", jwt.companyid);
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
                if (!base.objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.PurchaseInvoice), Convert.ToInt64(Activity.Delete), jwt.roleid))
                    return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status200OK, null, AppMessages.NoDeleteRight);


                var record = purchaseRepository.GetPurchaseInvoiceHeadById(req.TranID);
                bool isClosed = await closingRepository.ExistsClosingForTransactionDate(record.TransactionDate, jwt.companyid);

                if (isClosed)
                {
                    return SetApiResponse(AppMessages.CloseMonth, StatusCodes.Status409Conflict, null, AppMessages.CloseMonth);
                }

                using var conn = new SqlConnection(GetConnectionString());
                int result = purchaseRepository.DeletePurchaseInvoice(req.TranID, _ipAddress);
                if (result == 0)
                {
                    base.objgeneral.InsertSystemLogs(null, null, null, Convert.ToInt64(FeatureTable.PurchaseInvoice),
                          Convert.ToInt64(Activity.Delete), jwt.userid, req.TranID, _ipAddress, "User delete Purchase Invoice", "UL", jwt.companyid);

                    return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, true, AppMessages.Delete);
                }else if (result == 1)
                {
                    return SetApiResponse(AppMessages.AlreadyInUse, StatusCodes.Status409Conflict, true, AppMessages.AlreadyInUse);
                } else
                {
                    return SetApiResponse(AppMessages.UnknownError, StatusCodes.Status400BadRequest, true, AppMessages.UnknownError);
                }
            }
            catch (Exception ex)
            {   
                base.objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.PurchaseInvoice), Convert.ToInt64(Activity.Delete), jwt.userid, 0, _ipAddress, "Error in deleting Purchase invoice", "EX", jwt.companyid);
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
                if (!base.objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.PurchaseInvoice), Convert.ToInt64(Activity.Delete), jwt.roleid))
                    return SetApiResponse(AppMessages.NotAccess, 200, null, AppMessages.NoDeleteRight);

                foreach (var item in req.Ids)
                {
                    var record = purchaseRepository.GetPurchaseInvoiceHeadById(item);
                    if(record.PostedTag ==true)
                    {
                        return SetApiResponse(AppMessages.PostedDataLocked, StatusCodes.Status409Conflict, null, AppMessages.PostedDataLocked);
                    }
                    bool isClosed = await closingRepository.ExistsClosingForTransactionDate(record.TransactionDate, jwt.companyid);

                    if (isClosed)
                    {
                        return SetApiResponse(AppMessages.CloseMonth, StatusCodes.Status409Conflict, null, AppMessages.CloseMonth);
                    }
                }

                int result = await purchaseRepository.DeleteMultiPurchaseInvoice(req.Ids);

                if (result > 0)
                {
                    foreach (var item in req.Ids)
                    {
                        base.objgeneral.InsertSystemLogs(null, null, null, Convert.ToInt64(FeatureTable.PurchaseInvoice), Convert.ToInt64(Activity.Delete), jwt.userid, item, _ipAddress, "User delete Sales Invoice", "UL", jwt.companyid);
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
                base.objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.PurchaseInvoice), Convert.ToInt64(Activity.Delete), jwt.userid, 0, _ipAddress, "Error in deleting Purchase invoice", "EX", jwt.companyid);
                return SetApiResponse(AppMessages.Error, 500, null, ex.Message);
            }
        }
        

        #endregion

        
    }
}
