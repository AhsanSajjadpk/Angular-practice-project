using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;
using BL_DLL.Controller;
using BL_DLL.Controller.GeneralLedger;
using BL_DLL.General;
using BL_DLL.GeneralRepo;
using DocumentFormat.OpenXml.Office2010.Excel;
using ERP_BLL.Classes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.VisualBasic.Syntax;
using MODELS_DLL.Models;
using static CoreAngular.Server.Controllers.GeneralController;
using static ERP_BLL.Classes.clsGeneralFunction;

namespace CoreAngular.Server.Controllers.GeneralLedger
{
    [ApiController]
    [Route("Client/[controller]")]
    [EnableCors("AllowAngularDevOrigin")]
    public class GLController : BaseController<GLRepository>
    {
        private readonly GLRepository glRepository;
        public GLController(
        clsGeneralFunction general,
        IHttpContextAccessor httpContextAccessor,
        GLRepository _glRepository)
        : base(general, httpContextAccessor)
        {
            glRepository = _glRepository;
        }


        #region -------------------------- Account Category--------------------
        [Authorize]
        [HttpPost("getAccountCategories")]
        public async Task<IActionResult> GetAccountCategory([FromBody] AccountCategoryFilter filter)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.AccountCategory), Convert.ToInt64(Activity.View), jwt.roleid))
                {
                    var result = await glRepository.getAccountCategories(jwt.companyid, filter);

                    objgeneral.InsertSystemLogs(null, null, null, Convert.ToInt64(FeatureTable.AccountCategory),
                        Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "User view Account Category", "UL", jwt.companyid);

                    return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Fetch);
                }
                else
                {
                    return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status401Unauthorized, null, AppMessages.NoFetchRight);
                }
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.ChartOfAccount), Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "getAccountCategories", "EX", jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }


        [Authorize]
        [HttpGet("getAccountCategory/{id}")]
        public async Task<IActionResult> GetAccountCategory(long id)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.AccountCategory), Convert.ToInt64(Activity.View), jwt.roleid))
                {
                    var result = await glRepository.GetAccountCategory(id);

                    base.objgeneral.InsertSystemLogs(result, null, null, Convert.ToInt64(FeatureTable.AccountCategory),
                        Convert.ToInt64(Activity.View), jwt.userid, result.AccountCategoryID, _ipAddress, "User View AccountCategory", "UL", jwt.companyid);

                    return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Fetch);
                }
                else
                {
                    return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status401Unauthorized, null, AppMessages.NoFetchRight);
                }
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.AccountCategory), Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "GetAccountCategory", "EX", jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpDelete("deleteAccountCategory")]
        public async Task<IActionResult> DeleteAccountCategory([FromBody] AccountCategoryRequest req)
        {
            JWTReturnResponse response = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.AccountCategory), Convert.ToInt64(Activity.Delete), response.roleid))
                {
                    int result = await glRepository.DeleteAccountCategory(req.AccountCategoryID);
                    if (result > 0)
                    {
                        return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Delete);
                    }
                    else
                    {
                        return SetApiResponse(AppMessages.NotFound, StatusCodes.Status404NotFound, null, AppMessages.NotFound);
                    }
                }
                else
                {
                    return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status401Unauthorized, null, AppMessages.NoDeleteRight);
                }
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.AccountCategory), Convert.ToInt64(Activity.Delete), response.userid, 0, _ipAddress, "DeleteAccountCategory", "EX", response.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }
        [Authorize]
        [HttpDelete("deleteMultiple")]
        public async Task<IActionResult> DeleteMultiple([FromBody] DeleteMultipleRequest req)
        {
            var jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            var deletedIds = new List<long>();
            var failedDeletions = new Dictionary<long, string>();

            try
            {
                if (!objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.AccountCategory), Convert.ToInt64(Activity.Delete), jwt.roleid))
                {
                    return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status401Unauthorized, null, AppMessages.NoDeleteRight);
                }

                foreach (var id in req.Ids)
                {
                    string validationMsg = objgeneral.CheckDeleteValidation("AccountCategoryID", id, TableNameEnum.GL_AccountCategory.ToString());
                    if (string.IsNullOrEmpty(validationMsg))
                    {
                        var result = await glRepository.DeleteAccountCategory(id);
                        if (result == -1)
                        {
                            deletedIds.Add(id);
                            objgeneral.InsertSystemLogs(null, null, null, Convert.ToInt64(FeatureTable.AccountCategory), Convert.ToInt64(Activity.Delete), jwt.userid, id, _ipAddress, "User Delete AccountCategory", LogActionType.UserLog, jwt.companyid);
                        }
                        else
                        {
                            failedDeletions.Add(id, "Not found or failed to delete.");
                        }
                    }
                    else
                    {
                        failedDeletions.Add(id, validationMsg);
                    }
                }

                var responseData = new
                {
                    Deleted = deletedIds,
                    Failed = failedDeletions
                };

                if (deletedIds.Count > 0 && failedDeletions.Count == 0)
                {
                    return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, responseData, AppMessages.Delete);
                }
                else if (deletedIds.Count > 0 && failedDeletions.Count > 0)
                {
                    return SetApiResponse(AppMessages.PartialSuccess, StatusCodes.Status207MultiStatus, responseData, "Some records couldn't be deleted.");
                }
                else
                {
                    return SetApiResponse(AppMessages.NotFound, StatusCodes.Status409Conflict, responseData, "No records deleted.");
                }
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.AccountCategory), Convert.ToInt64(Activity.Delete), jwt.userid, req.Ids.FirstOrDefault(), _ipAddress, "DeleteMultipleAccountCategory", LogActionType.Exception, jwt.companyid);

                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpPut("updateAccountCategory")]
        public async Task<IActionResult> UpdateAccountCategory([FromBody] GL_AccountCategory request)
        {
            JWTReturnResponse response = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                request.CompanyID = response.companyid;
                request.ModifiedUserID = response.userid;
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.AccountCategory), Convert.ToInt64(Activity.Delete), response.roleid))
                {
                    string res = objgeneral.CheckDeleteValidation("AccountCategoryID", request.AccountCategoryID, TableNameEnum.GL_AccountCategory.ToString());
                    if (res == "")
                    {
                        int result = await glRepository.updateAccountCategory(request);
                        if (result > 0)
                        {
                            return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Update);
                        }
                        else
                        {
                            return SetApiResponse(AppMessages.NotFound, StatusCodes.Status404NotFound, null, AppMessages.NotFound);
                        }
                    }
                    else
                    {
                        return SetApiResponse(AppMessages.DeleteInUsed, StatusCodes.Status409Conflict, null, res);
                    }
                }
                else
                {
                    return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status401Unauthorized, null, AppMessages.NoDeleteRight);
                }
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.AccountCategory), Convert.ToInt64(Activity.Edit), response.userid, request.AccountCategoryID, _ipAddress, "UpdateAccountCategory", "EX", response.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpPost("createAccountCategory")]
        public async Task<IActionResult> CreateAccountCategory([FromBody] GL_AccountCategory request)
        {
            JWTReturnResponse response = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                request.CompanyID = response.companyid;
                request.CreatedUserID = response.userid;

                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.AccountCategory), Convert.ToInt64(Activity.Create), response.roleid))
                {
                    long result = await glRepository.createAccountCategory(request);
                    if (result > 0)
                    {
                        return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Insert);
                    }
                    else
                    {
                        return SetApiResponse(AppMessages.NotFound, StatusCodes.Status404NotFound, null, AppMessages.NotFound);
                    }
                }
                else
                {
                    return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status401Unauthorized, null, AppMessages.NoCreateRight);
                }
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.AccountCategory), Convert.ToInt64(Activity.Create), response.userid, request.AccountCategoryID, _ipAddress, "createAccountCategory", "EX", response.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        #endregion
        [HttpPost("getBankReconciliation")]
        public async Task<IActionResult> GetBankReconciliation([FromBody] BankReconciliationFilter filter)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.AccountCategory), Convert.ToInt64(Activity.View), jwt.roleid))
                {
                    var result = await glRepository.GetBankReconciliation(filter, jwt.companyid);
                    if (filter?.isCreateLog != false)
                    {
                        base.objgeneral.InsertSystemLogs(result, null, null, Convert.ToInt64(FeatureTable.Bank),
                        Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "User View Bank Reconciliation", LogActionType.UserLog, jwt.companyid);
                    }
                    return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Fetch);
                }
                else
                {
                    return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status401Unauthorized, null, AppMessages.NoFetchRight);
                }
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.AccountCategory), Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "GetAccountCategory", "EX", jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }


        [Authorize]
        [HttpPost("SaveBankReconciliation")]
        public async Task<IActionResult> SaveBankReconciliation([FromBody] List<BankReconciliationResponse> request)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.AccountCategory), Convert.ToInt64(Activity.View), jwt.roleid))
                {
                    var result = await glRepository.SaveBankReconciliation(request, jwt.companyid);

                    base.objgeneral.InsertSystemLogs(result, null, null, Convert.ToInt64(FeatureTable.Bank),
                        Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "User View Bank Reconciliation", "UL", jwt.companyid);

                    return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Fetch);
                }
                else
                {
                    return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status401Unauthorized, null, AppMessages.NoFetchRight);
                }
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.AccountCategory), Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "GetAccountCategory", "EX", jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }
        [Authorize]
        [HttpPost("insertChequeSeries")]
        public async Task<IActionResult> insertChequeSeries([FromBody] List<GEN_tblChequeSeries> cheques)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

            if (cheques == null || !cheques.Any())
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, "Error");


            var dt = new DataTable();
            dt.Columns.AddRange(new[]
            {
            new DataColumn("TranID", typeof(int)),
            new DataColumn("TransactionID", typeof(string)),
            new DataColumn("TransactionDate", typeof(DateTime)),
            new DataColumn("BankID", typeof(long)),
            new DataColumn("ChequePrefix", typeof(string)),
            new DataColumn("ChequeNo", typeof(string)),
            new DataColumn("Remarks", typeof(string)),
            new DataColumn("IsCancel", typeof(bool)),
            new DataColumn("IsUsed", typeof(bool)),
            new DataColumn("Active", typeof(bool)),
            new DataColumn("CompanyID", typeof(long)),
            new DataColumn("CreatedDate", typeof(DateTime)),
            new DataColumn("CreatedUserID", typeof(int)),
            new DataColumn("ModifiedDate", typeof(DateTime)),
            new DataColumn("ModifiedUserID", typeof(int)),
        });

            foreach (var item in cheques)
            {
                dt.Rows.Add(item.TranID, item.TransactionID, item.TransactionDate, item.BankID,
                            item.ChequePrefix, item.ChequeNo, item.Remarks, item.IsCancel, item.IsUsed,
                            item.Active, jwt.companyid, DateTime.Now, jwt.userid,
                            DateTime.Now,
                            jwt.userid);
            }

            var connectionString = GetConnectionString();
            using var connection = new SqlConnection(connectionString);
            await connection.OpenAsync();

            using var bulkCopy = new SqlBulkCopy(connection)
            {
                DestinationTableName = "[dbo].[GEN_tblChequeSeries]",
                BatchSize = 1000
            };

            try
            {
                await bulkCopy.WriteToServerAsync(dt);
                return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, "", AppMessages.Fetch);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Bulk insert failed: {ex.Message}");
            }
        }

        [Authorize]
        [HttpPost("updateChequeSeries")]
        [HttpPut("updateChequeSeries")]
        public async Task<IActionResult> UpdateChequeSeries([FromBody] List<GEN_tblChequeSeries> cheques)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

            if (cheques == null || !cheques.Any())
                return SetApiResponse(AppMessages.Error, StatusCodes.Status400BadRequest, null, "Empty request");

            var result = await glRepository.UpdateChequeSeriesAsync(cheques, jwt.companyid, jwt.userid);

            if (result)
                return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, "", AppMessages.Success);
            else
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, "");
        }

        [Authorize]
        [HttpPost("getChequeSeriesById/{tranid}")]
        public async Task<IActionResult> getChequeSeriesById(long tranid)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                var result = await glRepository.GetChequeSeriesById(tranid, jwt.companyid);

                base.objgeneral.InsertSystemLogs(result, null, null, Convert.ToInt64(FeatureTable.Bank),
                    Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "User View ChequeSeries By ID", LogActionType.UserLog, jwt.companyid);

                return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Fetch);
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.AccountCategory), Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "Get Cheque Series", LogActionType.Exception, jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }
        [Authorize]
        [HttpPost("getChequeSeries/{transactionId}")]
        public async Task<IActionResult> getChequeSeries(string transactionId)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                var result = await glRepository.GetChequeSeries(transactionId, jwt.companyid);

                base.objgeneral.InsertSystemLogs(result, null, null, Convert.ToInt64(FeatureTable.ChequeSeries),
                    Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "User View ChequeSeries By ID", LogActionType.UserLog, jwt.companyid);

                return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Fetch);
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.ChequeSeries), Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "Get Cheque Series", LogActionType.Exception, jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }




        [Authorize]
        [HttpGet("GetChequeSeriesByBank/{bankId}")]
        public async Task<IActionResult> GetChequeSeriesByBank(long bankId)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                var result = await glRepository.GetChequeSeriesByBank(bankId, jwt.companyid);

                base.objgeneral.InsertSystemLogs(result, null, null, Convert.ToInt64(FeatureTable.ChequeSeries),
                    Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "User View ChequeSeries By ID", LogActionType.UserLog, jwt.companyid);

                return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Fetch);
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.ChequeSeries), Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "Get Cheque Series", LogActionType.Exception, jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }
        [Authorize]
        [HttpPost("getAllChequeSeries")]
        public async Task<IActionResult> GetAllChequeSeries([FromBody] ChequeSeriesDTOFilter filter)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

            try
            {
                var result = await glRepository.GetAllChequeSeries(jwt.companyid, filter);

                base.objgeneral.InsertSystemLogs(null, null, null, Convert.ToInt64(FeatureTable.ChequeSeries),
                    Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "User View ChequeSeries", LogActionType.UserLog, jwt.companyid);

                return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Fetch);
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.ChequeSeries),
                    Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "Get Cheque Series", LogActionType.Exception, jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }


        [Authorize]
        [HttpDelete("deleteCheque/{id}")]
        public async Task<IActionResult> deleteCheque(string id)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

            try
            {

                List<GEN_tblChequeSeries> cheqList = await glRepository.GetChequeSeries(id, jwt.companyid);
                foreach (GEN_tblChequeSeries chq in cheqList)
                {
                    if (chq.IsUsed == true)
                    {
                        return SetApiResponse(AppMessages.DeleteInUsed, StatusCodes.Status409Conflict, null, AppMessages.DeleteInUsed);
                    }

                    var result = await glRepository.DeleteChequeSeriesById(id, jwt.companyid);
                    if (result == 0)
                    {
                        objgeneral.InsertSystemLogs(null, null, null, Convert.ToInt64(FeatureTable.ChequeSeries),
                        Convert.ToInt64(Activity.Delete), jwt.userid, 0, _ipAddress, "User Delete Cheque", LogActionType.UserLog, jwt.companyid);

                        return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Delete);
                    }
                    else
                    {
                        return SetApiResponse(AppMessages.NotFound, StatusCodes.Status404NotFound, null, AppMessages.NotFound);
                    }

                }
                return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, "", AppMessages.Delete);
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.ChequeSeries), Convert.ToInt64(Activity.Delete), jwt.userid, 0, _ipAddress, "Delete Cheque", LogActionType.Exception, jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }
        [Authorize]
        [HttpDelete("deleteMultipleCheque")]
        public async Task<IActionResult> deleteMultipleCheque([FromBody] DeleteChequeRequest req)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            var failedDeletes = new List<string>();

            try
            {
                bool chequeisinuse = false;
                foreach (var cheque in req.ChequeNo)
                {
                    List<GEN_tblChequeSeries> cheqList = await glRepository.GetChequeSeries(cheque, jwt.companyid);
                    foreach (GEN_tblChequeSeries chq in cheqList)
                    {
                        if (chq == null)
                        {
                            failedDeletes.Add(chq.ChequeNo);
                            continue;
                        }
                        if (chq.IsUsed == true)
                        {
                            return SetApiResponse(AppMessages.DeleteInUsed, StatusCodes.Status409Conflict, null, AppMessages.DeleteInUsed);
                        }
                    }
                    foreach (GEN_tblChequeSeries chq in cheqList)
                    {
                        int result = await glRepository.DeleteChequeSeriesById(chq.TransactionID.ToString(), jwt.companyid);
                        if (result == 0)
                        {
                            objgeneral.InsertSystemLogs(
                                null, null, null,
                                Convert.ToInt64(FeatureTable.ChequeSeries),
                                Convert.ToInt64(Activity.Delete),
                                jwt.userid, 0,
                                _ipAddress,
                                $"User deleted cheque with ID {chq.ChequeNo}",
                                LogActionType.UserLog,
                                jwt.companyid
                            );
                        }
                        else
                        {
                            failedDeletes.Add(chq.ChequeNo);
                        }
                    }
                }

                if (failedDeletes.Any())
                {
                    return SetApiResponse(AppMessages.Delete, StatusCodes.Status409Conflict, null, AppMessages.Delete);
                }

                return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, true, AppMessages.Delete);
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs(
                    "", null, ex + ex.StackTrace,
                    Convert.ToInt64(FeatureTable.ChequeSeries),
                    Convert.ToInt64(Activity.Delete),
                    jwt.userid, 0,
                    _ipAddress,
                    "Delete Cheque - Exception",
                    LogActionType.Exception,
                    jwt.companyid
                );

                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        public class AccountCategoryRequest()
        {
            public int AccountCategoryID { get; set; }
        }
        public class VoucherTypeRequest
        {
            public int VoucherTypeID { get; set; }
        }
        public class BankReconciliationRequest
        {
            public DateTime StartDate { get; set; }
            public DateTime EndDate { get; set; }
            public string BankStatus { get; set; }
            public long AccountId { get; set; }

        }

        public class DeleteChequeRequest
        {
            public List<string> ChequeNo { get; set; }
        }
    }
}
