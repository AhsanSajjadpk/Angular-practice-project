using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Data.SqlClient;
using System.Reflection;
using BL_DLL.Controller;
using BL_DLL.Controller.GeneralLedger;
using BL_DLL.Controller.SupplyChain;
using BL_DLL.General;
using BL_DLL.GeneralRepo;
using Dapper;
using ERP_BLL.Classes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Abstractions;
using MODELS_DLL.Models;
using static CoreAngular.Server.Controllers.GeneralController;
using static ERP_BLL.Classes.clsGeneralFunction;

namespace CoreAngular.Server.Controllers.SupplyChain
{
    [ApiController]
    [Route("Client/[controller]")]
    [EnableCors("AllowAngularDevOrigin")]
    public class DebitCreditNoteController : BaseController<DebitCreditNoteRepository>
    {
        private readonly ILogger<DebitCreditNoteRepository> _logger;
        private readonly IConfiguration _configuration;
        private readonly clsGeneralFunction objgeneral;
        private readonly string _connectionString;
        private readonly IConfiguration _localConfig;
        private readonly DebitCreditNoteRepository _dcRepository;
        private readonly ClosingRepository closingRepository;
     

        public DebitCreditNoteController(
            clsGeneralFunction general,
            IHttpContextAccessor http,
            DebitCreditNoteRepository repo,
            ClosingRepository _closingRepository,VoucherRepository voucherRepo, PartyRepository partyRepo, ItemRepository itemRepository, ChartOfAccountRepository chartOfAccountRepository
            , PaymentModeRepository paymentModeRepository, PaymentTermsRepository paymentTermsRepository, TaxRepository taxRepository
            , BranchRepository branchRepository, CostCenterRepository costCenterRepository, ProjectRepository projectRepository,
            DocumentTypeRepository documentTypeRepository, CurrencyRepository currRepo)
            : base(general, http)
        {
            _dcRepository = repo;
            _connectionString = GetConnectionString();
            closingRepository = _closingRepository;
            
        }


        #region ------------------------CRUD Operations--------------------
        [Authorize]
        [HttpPost("getDebitCreditNote")]
        public async Task<IActionResult> GetDebitCreditNote([FromBody] DrCrHeadFilter filter)
        {
            var jwt = base.objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

            try
            {
                if (!base.objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.PartyDebitCreditNote), Convert.ToInt64(Activity.View), jwt.roleid))
                    return SetApiResponse(AppMessages.NotAccess, 200, null, AppMessages.NoFetchRight);

                var list = await _dcRepository.GetDrCrEntries(jwt.companyid, filter);
                if (filter?.isCreateLog != false)
                {
                    base.objgeneral.InsertSystemLogs(null, null, null, Convert.ToInt64(FeatureTable.PartyDebitCreditNote),
                    Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "User View Note", LogActionType.UserLog, jwt.companyid);
                }
                return SetApiResponse(AppMessages.Success, 200, list, AppMessages.Fetch);
            }
            catch (Exception ex)
            {
                base.objgeneral.InsertSystemLogs("",null, ex.Message,Convert.ToInt64(FeatureTable.PartyDebitCreditNote), Convert.ToInt64(Activity.View), jwt.userid, 0,_ipAddress, "Get Debit Credit Note", LogActionType.Exception, jwt.companyid);
                return SetApiResponse(AppMessages.Error, 500, null, ex.Message);
            }
        }

        [Authorize]
        [HttpGet("getDebitCreditNoteById/{id}")]
        public IActionResult getPartyById(long id)
        {
            var jwt = base.objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                if (!base.objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.PartyDebitCreditNote), Convert.ToInt64(Activity.View), jwt.roleid))
                    return SetApiResponse(AppMessages.NotAccess, 200, null, AppMessages.NoFetchRight);

                var list = _dcRepository.GetDrCrHeadById(id);
                base.objgeneral.InsertSystemLogs(list, null, null, Convert.ToInt64(FeatureTable.PartyDebitCreditNote),
                           Convert.ToInt64(Activity.View), jwt.userid, id, _ipAddress, "User View Note", LogActionType.UserLog, jwt.companyid);


                return SetApiResponse(AppMessages.Success, 200, list, AppMessages.Fetch);
            }
            catch (Exception ex)
            {
                base.objgeneral.InsertSystemLogs(null, null, ex.Message, (long)FeatureTable.Party, (long)Activity.View, jwt.userid, 0, _ipAddress, "View Debit/Credit Note ", LogActionType.Exception, jwt.companyid);
                return SetApiResponse(AppMessages.Error, 500, null, ex.Message);
            }
        }
        [Authorize]
        [HttpPost("createDebitCreditNote")]
        public async Task<IActionResult> CreateDebitCreditNote([FromBody] SC_tblDrCrHead req)
        {
            var jwt = base.objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            if (!base.objgeneral.CheckFeatureHasActivity((long)FeatureTable.PartyDebitCreditNote, (long)Activity.Create, jwt.roleid))
                return SetApiResponse(AppMessages.NotAccess, 200, null, AppMessages.NoCreateRight);

            req.CompanyID = jwt.companyid;

            try
            {
                //Check user has valid User Period Setting
                if (!base.objgeneral.ValidateUserPeriod(jwt.companyid, Convert.ToInt64(FeatureTable.PartyDebitCreditNote), jwt.userid, req.BranchID, req.TransactionDate))
                {
                    return SetApiResponse(AppMessages.PeriodNotAllowed, StatusCodes.Status422UnprocessableEntity, null, AppMessages.PeriodNotAllowed);
                }

                long tranId = GetMaxID(TableNames.tblDrCrHead.TableName, TableNames.tblDrCrHead.PrimaryKey);
                req.TranID = tranId;

                req.CreatedUserID = jwt.userid;

                req.TransactionID = GenerateTransactionID(Convert.ToInt64(FeatureTable.PartyDebitCreditNote), req.CompanyID, DateTime.Now, tranId, req.DocumentTypeID);

                bool isClosed = await closingRepository.ExistsClosingForTransactionDate(req.TransactionDate, jwt.companyid);

                if (isClosed)
                {
                    return SetApiResponse(AppMessages.CloseMonth, StatusCodes.Status409Conflict, null, AppMessages.CloseMonth);
                }
                bool rows = await _dcRepository.InsertDrCrEntry(req);

                List<object> objectList = req.SC_tblDrCrDetails.Cast<object>().ToList();

                base.objgeneral.InsertSystemLogs(req, objectList, "", Convert.ToInt64(FeatureTable.PartyDebitCreditNote),
                Convert.ToInt64(Activity.Create), jwt.userid, req.TranID,
                   _ipAddress, "User created the DebitCreditNote", LogActionType.UserLog, jwt.companyid);

                return rows ? SetApiResponse(AppMessages.Success, 200, rows, "Debit/Credit Note created.")
                                : SetApiResponse(AppMessages.NotFound, 404, null, AppMessages.NotFound);
            }
            catch (Exception ex)
            {
                base.objgeneral.InsertSystemLogs(null,null, ex.Message, (long)FeatureTable.Party, (long)Activity.Create, jwt.userid, 0,_ipAddress, "Debit/Credit Note created", LogActionType.Exception, jwt.companyid);
                return SetApiResponse(AppMessages.Error, 500, null, ex.Message);
            }
        }

        [Authorize]
        [HttpPut("updateDebitCreditNote")]
        public async Task<IActionResult> UpdateDebitCreditNote([FromBody] SC_tblDrCrHead req)
        {
            var jwt = base.objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

            if (!base.objgeneral.CheckFeatureHasActivity((long)FeatureTable.PartyDebitCreditNote, (long)Activity.Edit, jwt.roleid))
                return SetApiResponse(AppMessages.NotAccess, 200, null, AppMessages.NoUpdateRight);

            req.CompanyID = jwt.companyid;
            req.ModifiedUserID = jwt.userid;

            try
            {
                req.ModifiedUserID = jwt.userid;
                bool isClosed = await closingRepository.ExistsClosingForTransactionDate(req.TransactionDate, jwt.companyid);

                if (isClosed)
                {
                    return SetApiResponse(AppMessages.CloseMonth, StatusCodes.Status409Conflict, null, AppMessages.CloseMonth);
                }
                bool rows = await _dcRepository.UpdateDrCrEntry(req);

                List<object> objectList = req.SC_tblDrCrDetails.Cast<object>().ToList();

                base.objgeneral.InsertSystemLogs(req, objectList, "", Convert.ToInt64(FeatureTable.PartyDebitCreditNote),
                Convert.ToInt64(Activity.Create), jwt.userid, req.TranID,
                   _ipAddress, "User updated the DebitCreditNote", LogActionType.UserLog, jwt.companyid);

                return rows
                    ? SetApiResponse(AppMessages.Success, 200, rows, AppMessages.Update)
                    : SetApiResponse(AppMessages.NotFound, 404, null, AppMessages.NotFound);
            }
            catch (Exception ex)
            {
                base.objgeneral.InsertSystemLogs(null, null, ex.Message, (long)FeatureTable.Party, (long)Activity.Edit, jwt.userid, 0, _ipAddress, "Debit/Credit Note update", LogActionType.Exception, jwt.companyid);
                return SetApiResponse(AppMessages.Error, 500, null, ex.Message);
            }
        }


        [Authorize]
        [HttpDelete("deleteDebitCreditNote")]
        public async Task<IActionResult> DeleteDebitCreditNote([FromBody] DeleteDrCrRequest req)
        {
            var jwt = base.objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            if (base.objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.PartyDebitCreditNote), Convert.ToInt64(Activity.Delete), jwt.roleid))
            {
                //string res = base.objgeneral.CheckDeleteValidation("TranID", req.TranID, TableNameEnum.SC_tblDrCrHead.ToString());
                //if (res == "")
                //{

                var record = _dcRepository.GetDrCrHeadById(req.TranID);
                bool isClosed = await closingRepository.ExistsClosingForTransactionDate(record.TransactionDate, jwt.companyid);

                if (isClosed)
                {
                    return SetApiResponse(AppMessages.CloseMonth, StatusCodes.Status409Conflict, null, AppMessages.CloseMonth);
                }
                bool result = await _dcRepository.DeleteDrCrEntry(req.TranID);
                if (result)
                {

                    base.objgeneral.InsertSystemLogs(req, null, "", Convert.ToInt64(FeatureTable.PartyDebitCreditNote),
                    Convert.ToInt64(Activity.Create), jwt.userid, req.TranID,
                       _ipAddress, "User deleted the DebitCreditNote", LogActionType.UserLog, jwt.companyid);

                    return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Delete);
                }
                else
                {
                    return SetApiResponse(AppMessages.NotFound, StatusCodes.Status404NotFound, null, AppMessages.NotFound);
                }
                // }
                //else
                // {
                //     return SetApiResponse(AppMessages.DeleteInUsed, StatusCodes.Status409Conflict, null, res);
                // }
            }
            else
            {
                return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status401Unauthorized, null, AppMessages.NoDeleteRight);
            }
        }

        [Authorize]
        [HttpDelete("deleteMultiple")]
        public async Task<IActionResult> deleteMultiple([FromBody] DeleteMultipleRequest req)
        {
            bool result = false;
            var jwt = base.objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            if (base.objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.PartyDebitCreditNote), Convert.ToInt64(Activity.Delete), jwt.roleid))
            {
                foreach (var id in req.Ids)
                {
                    var record = _dcRepository.GetDrCrHeadById(id);
                    bool isClosed = await closingRepository.ExistsClosingForTransactionDate(record.TransactionDate, jwt.companyid);

                    if (isClosed)
                    {
                        return SetApiResponse(AppMessages.CloseMonth, StatusCodes.Status409Conflict, null, AppMessages.CloseMonth);
                    }
                    if (record.PostedTag == true)
                    {
                        return SetApiResponse(AppMessages.PostedDataLocked, StatusCodes.Status409Conflict, null, AppMessages.PostedDataLocked);
                    }

                    result = await _dcRepository.DeleteDrCrEntry(id);
                    if (result)
                    {
                        base.objgeneral.InsertSystemLogs(req, null, "", Convert.ToInt64(FeatureTable.PartyDebitCreditNote),
                        Convert.ToInt64(Activity.Create), jwt.userid, id,
                           _ipAddress, "User deleted the Debit Credit Note", LogActionType.UserLog, jwt.companyid);
                    }
                    else
                    {
                        return SetApiResponse(AppMessages.NotFound, StatusCodes.Status404NotFound, null, AppMessages.NotFound);
                    }
                }
                return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Delete);
            }
            else
            {
                return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status401Unauthorized, null, AppMessages.NoDeleteRight);
            }
        }

        #endregion
      
    }
}