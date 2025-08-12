using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Authorization;
using BL_DLL.General;
using static ERP_BLL.Classes.clsGeneralFunction;
using ERP_BLL.Classes;
using BL_DLL.Controller;
using System;
using BL_DLL.GeneralRepo;
using System.Data;
using System.Data.SqlClient;
using MODELS_DLL.Models;

namespace CoreAngular.Server.Controllers.SupplyChain
{
    [ApiController]
    [Route("Client/[controller]")]
    [EnableCors("AllowAngularDevOrigin")]
    public class ReceiptPaymentController : BaseController<ReceiptPaymentRepository>
    {
        private readonly ReceiptPaymentRepository _rpRepository;
        private readonly ClosingRepository closingRepository;

        public ReceiptPaymentController(clsGeneralFunction general, IHttpContextAccessor http, ReceiptPaymentRepository repo, ClosingRepository _closingRepository) : base(general, http)
        {
            _rpRepository = repo;
            closingRepository = _closingRepository;
        }

        [Authorize]
        [HttpPost("getReceiptPayments")]
        public async Task<IActionResult> GetReceiptPayments(ReceiptPaymentFilter filter)
        {
            var jwt = base.objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                if (!base.objgeneral.CheckFeatureHasActivity(filter.FeatureId, (long)Activity.View, jwt.roleid))
                    return SetApiResponse(AppMessages.NotAccess, 200, null, AppMessages.NoFetchRight);
                if (filter?.isCreateLog != false)
                {
                    base.objgeneral.InsertSystemLogs(null, null, null, Convert.ToInt64(FeatureTable.PartyReceipts),
                        Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "User View Party Receipt", LogActionType.UserLog, jwt.companyid);

                }
                var result = await _rpRepository.GetRecPayEntries(filter.FeatureId, jwt.companyid, filter);
                return SetApiResponse(AppMessages.Success, 200, result, AppMessages.Fetch);
            }
            catch (Exception ex)
            {
                base.objgeneral.InsertSystemLogs("", null, ex.Message + ex.StackTrace, filter.FeatureId, (long)Activity.View, jwt.userid, 0, _ipAddress, "User fetch the Payment/Receipt", LogActionType.Exception, jwt.companyid);
                return SetApiResponse(AppMessages.Error, 500, null, ex.Message);
            }
        }

        [Authorize]
        [HttpGet("getReceiptPaymentsByParty/{partyId}/{nature}")]
        public async Task<IActionResult> GetReceiptPaymentsByParty(int partyId, string nature)
        {
            var jwt = base.objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                var result = await _rpRepository.GetRecPayEntriesByParty(partyId, jwt.companyid, nature);
                return SetApiResponse(AppMessages.Success, 200, result, AppMessages.Fetch);
            }
            catch (Exception ex)
            {
                base.objgeneral.InsertSystemLogs("", null, ex.Message + ex.StackTrace, (int)FeatureTable.PartyReceipts, (long)Activity.View, jwt.userid, 0, _ipAddress, "User fetch the Payment/Receipt", LogActionType.Exception, jwt.companyid);
                return SetApiResponse(AppMessages.Error, 500, null, ex.Message);
            }
        }

        [Authorize]
        [HttpGet("getReceiptPaymentsByPartyAdjustment/{tranId}")]
        public async Task<IActionResult> GetReceiptPaymentsByPartyAdjustment(int tranId)
        {
            var jwt = base.objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                var result = await _rpRepository.GetRecPayEntriesByPartyAdjustment(tranId, jwt.companyid);
                return SetApiResponse(AppMessages.Success, 200, result, AppMessages.Fetch);
            }
            catch (Exception ex)
            {
                base.objgeneral.InsertSystemLogs("", null, ex.Message + ex.StackTrace, (int)FeatureTable.PartyReceipts, (long)Activity.View, jwt.userid, 0, _ipAddress, "User fetch the Payment/Receipt", LogActionType.Exception, jwt.companyid);
                return SetApiResponse(AppMessages.Error, 500, null, ex.Message);
            }
        }

        [Authorize]
        [HttpGet("getReceiptPaymentById/{FeatureId}/{tranId}")]
        public IActionResult GetReceiptPaymentById(int FeatureId, long tranId)
        {
            var jwt = base.objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                if (!base.objgeneral.CheckFeatureHasActivity(FeatureId, (long)Activity.View, jwt.roleid))
                    return SetApiResponse(AppMessages.NotAccess, 200, null, AppMessages.NoFetchRight);

                var data = _rpRepository.GetRecPayHeadById(tranId);

                base.objgeneral.InsertSystemLogs(data, null, "", FeatureId, (long)Activity.Edit, jwt.userid, tranId, _ipAddress, "User fetch Receipt/Payment", LogActionType.UserLog, jwt.companyid);

                return SetApiResponse(AppMessages.Success, 200, data, AppMessages.Fetch);
            }
            catch (Exception ex)
            {
                base.objgeneral.InsertSystemLogs("", null, ex.Message + ex.StackTrace, FeatureId, (long)Activity.Delete, jwt.userid, 0, _ipAddress, "User fetch the Payment/Receipt", LogActionType.Exception, jwt.companyid);
                return SetApiResponse(AppMessages.Error, 500, null, ex.Message);
            }
        }

        [Authorize]
        [HttpPost("GetPayableReceivableInvoice/{FeatureId}/{PartyId?}")]
        public async Task<List<GetInvoiceData>> getPayableReceivableInvoice(int FeatureId, int PartyId)
        {
            var jwt = base.objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

            var result = await _rpRepository.GetPayableReceivableInvoice(FeatureId, PartyId, jwt.companyid);

            return result;
        }
        [Authorize]
        [HttpGet("GetPayableReceivableInvoiceByParty/{partyId}/{nature}")]
        public async Task<List<GetInvoiceData>> GetPayableReceivableInvoiceByParty(int partyId, string nature)
        {
            var jwt = base.objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

            var result = await _rpRepository.GetPayableReceivableInvoiceByParty(partyId, nature, jwt.companyid);

            return result;
        }

        [Authorize]
        [HttpGet("GetPayableReceivableInvoiceByPartyAdjustment/{transID}")]
        public async Task<List<GetInvoiceData>> GetPayableReceivableInvoiceByPartyAdjustment(int transID)
        {
            var jwt = base.objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

            var result = await _rpRepository.GetPayableReceivableInvoiceByPartyAdjustment(transID, jwt.companyid);

            return result;
        }
        [Authorize]
        [HttpPost("createReceiptPayment")]
      
        public async Task<IActionResult> CreateReceiptPayment([FromBody] SC_tblRecPayHead entity)
        {
            var jwt = base.objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            if (!base.objgeneral.CheckFeatureHasActivity((long)FeatureTable.PartyReceipts, (long)Activity.Create, jwt.roleid))
                return SetApiResponse(AppMessages.NotAccess, 200, null, AppMessages.NoCreateRight);

            try
            {
                //Check user has valid User Period Setting
                if (!base.objgeneral.ValidateUserPeriod(jwt.companyid, entity.FeatureID, jwt.userid, entity.BranchID, entity.TransactionDate))
                {
                    return SetApiResponse(AppMessages.PeriodNotAllowed, StatusCodes.Status422UnprocessableEntity, null, AppMessages.PeriodNotAllowed);
                }
                long tranId = GetMaxID(TableNames.SC_tblRecPayHead.TableName, TableNames.SC_tblRecPayHead.PrimaryKey);
                entity.TranID = tranId;
                entity.CompanyID = jwt.companyid;
                entity.CreatedUserID = jwt.userid;

                entity.TransactionID = GenerateTransactionID(entity.FeatureID, entity.CompanyID, DateTime.Now, tranId, entity.DocumentTypeID).ToString();

                if (entity.PartyID == 0 || entity.PaymentModeID == 0)
                {
                    return SetApiResponse(AppMessages.ValidationError, StatusCodes.Status422UnprocessableEntity, null, AppMessages.ValidationError);

                }

                bool isClosed = await closingRepository.ExistsClosingForTransactionDate(entity.TransactionDate, jwt.companyid);

                if (isClosed)
                {
                    return SetApiResponse(AppMessages.CloseMonth, StatusCodes.Status409Conflict, null, AppMessages.CloseMonth);
                }
                bool result = await _rpRepository.InsertRecPayEntry(entity);

                List<object> ARPRList = entity.receiptPaymentDetails.Cast<object>().ToList();
                base.objgeneral.InsertSystemLogs(entity, ARPRList, "", entity.FeatureID, (long)Activity.Create, jwt.userid, tranId, _ipAddress, "User created Receipt/Payment", LogActionType.UserLog, jwt.companyid);

                return result ? SetApiResponse(AppMessages.Success, 200, result, AppMessages.Success)
                              : SetApiResponse(AppMessages.AdjustedAmountGreater, 409, null, AppMessages.AdjustedAmountGreater);
            }
            catch (Exception ex)
            {
                base.objgeneral.InsertSystemLogs("", null, ex.Message + ex.StackTrace, entity.FeatureID, (long)Activity.Create, jwt.userid, entity.TranID, _ipAddress, "User create the Payment/Receipt", LogActionType.Exception, jwt.companyid);
                return SetApiResponse(AppMessages.Error, 500, null, ex.Message);
            }
        }

        [Authorize]
        [HttpPut("updateReceiptPayment")]
        public async Task<IActionResult> UpdateReceiptPayment([FromBody] SC_tblRecPayHead entity)
        {
            var jwt = base.objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            if (!base.objgeneral.CheckFeatureHasActivity(entity.FeatureID, (long)Activity.Edit, jwt.roleid))
                return SetApiResponse(AppMessages.NotAccess, 200, null, AppMessages.NoUpdateRight);

            try
            {
                entity.CompanyID = jwt.companyid;
                entity.ModifiedUserID = jwt.userid;

                bool isClosed = await closingRepository.ExistsClosingForTransactionDate(entity.TransactionDate, jwt.companyid);

                if (isClosed)
                {
                    return SetApiResponse(AppMessages.CloseMonth, StatusCodes.Status409Conflict, null, AppMessages.CloseMonth);
                }

                bool result = await _rpRepository.UpdateRecPayEntry(entity);
                List<object> ARPRList = entity.receiptPaymentDetails.Cast<object>().ToList();

                base.objgeneral.InsertSystemLogs(entity, ARPRList, "", entity.FeatureID, (long)Activity.Edit, jwt.userid, entity.TranID, _ipAddress, "User updated Receipt/Payment", LogActionType.UserLog, jwt.companyid);

                return result ? SetApiResponse(AppMessages.Success, 200, result, AppMessages.Update)
                              : SetApiResponse(AppMessages.NotFound, 404, null, AppMessages.NotFound);
            }
            catch (Exception ex)
            {
                base.objgeneral.InsertSystemLogs("", null, ex.Message + ex.StackTrace, entity.FeatureID, (long)Activity.Edit, jwt.userid, entity.TranID, _ipAddress, "User update the Payment/Receipt", LogActionType.Exception, jwt.companyid);
                return SetApiResponse(AppMessages.Error, 500, null, ex.Message);
            }
        }

        [Authorize]
        [HttpDelete("deleteReceiptPayment")]
        public async Task<IActionResult> DeleteReceiptPayment([FromBody] DeleteRequest req)
        {
            var jwt = base.objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            if (!base.objgeneral.CheckFeatureHasActivity(req.FeatureId, (long)Activity.Delete, jwt.roleid))
                return SetApiResponse(AppMessages.NotAccess, 401, null, AppMessages.NoDeleteRight);

            try
            {

                var record = _rpRepository.GetRecPayHeadById(req.TranID);
                bool isClosed = await closingRepository.ExistsClosingForTransactionDate(record.TransactionDate, jwt.companyid);

                if (isClosed)
                {
                    return SetApiResponse(AppMessages.CloseMonth, StatusCodes.Status409Conflict, null, AppMessages.CloseMonth);
                }

                bool result = await _rpRepository.DeleteRecPayEntry(req.TranID);
                base.objgeneral.InsertSystemLogs(req, null, "", req.FeatureId, (long)Activity.Edit, jwt.userid, req.TranID, _ipAddress, "User deleted Receipt/Payment", LogActionType.UserLog, jwt.companyid);

                return result
                    ? SetApiResponse(AppMessages.Success, 200, result, AppMessages.Delete)
                    : SetApiResponse(AppMessages.Error, 409, null, AppMessages.PostedDataLocked);
            }
            catch (Exception ex)
            {
                base.objgeneral.InsertSystemLogs("", null, ex.Message + ex.StackTrace, req.FeatureId, (long)Activity.Delete, jwt.userid, req.TranID, _ipAddress, "User delete the Payment/Receipt", LogActionType.Exception, jwt.companyid);
                return SetApiResponse(AppMessages.Error, 500, null, ex.Message);
            }
        }

        [Authorize]
        [HttpDelete("deleteMultiple")]
        public async Task<IActionResult> DeleteMultipleReceiptPayment([FromBody] DeletePamentMultipleRequest req)
        {
            var jwt = base.objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

            if (!base.objgeneral.CheckFeatureHasActivity(req.FeatureId, (long)Activity.Delete, jwt.roleid))
                return SetApiResponse(AppMessages.NotAccess, 401, null, AppMessages.NoDeleteRight);
            bool result = false;
            try
            {
                foreach (var id in req.Ids)
                {
                    var record = _rpRepository.GetRecPayHeadById(id);
                    if(record ==null)
                    {
                        return SetApiResponse(AppMessages.NotFound, StatusCodes.Status404NotFound, null, AppMessages.NotFound);
                    }
                    bool isClosed = await closingRepository.ExistsClosingForTransactionDate(record.TransactionDate, jwt.companyid);

                    if (isClosed)
                    {
                        return SetApiResponse(AppMessages.CloseMonth, StatusCodes.Status409Conflict, null, AppMessages.CloseMonth);
                    }
                    if(record.PostedTag == true)
                    {
                       return SetApiResponse(AppMessages.PostedDataLocked, 409, null, AppMessages.PostedDataLocked);
                    }

                    result = await _rpRepository.DeleteRecPayEntry(id);
                    base.objgeneral.InsertSystemLogs(req, null, "", req.FeatureId, (long)Activity.Edit, jwt.userid, id, _ipAddress, "User deleted Receipt/Payment", LogActionType.UserLog, jwt.companyid);
                                        
                }
                return result
                        ? SetApiResponse(AppMessages.Success, 200, result, AppMessages.Delete)
                        : SetApiResponse(AppMessages.Error, 409, null, AppMessages.PostedDataLocked);
            }
            catch (Exception ex)
            {
                base.objgeneral.InsertSystemLogs("", null, ex.Message + ex.StackTrace, req.FeatureId, (long)Activity.Delete, jwt.userid,req.Ids.First(), _ipAddress, "User delete the Payment/Receipt", LogActionType.Exception, jwt.companyid);
                return SetApiResponse(AppMessages.Error, 500, null, ex.Message);
            }
        }
               
        
    }
}
