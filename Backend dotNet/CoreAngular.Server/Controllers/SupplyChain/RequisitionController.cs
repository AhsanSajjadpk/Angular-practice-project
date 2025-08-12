using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MODELS_DLL.Models;
using BL_DLL.SupplyChainRepo;
using ERP_BLL.Classes;
using static ERP_BLL.Classes.clsGeneralFunction;
using BL_DLL.General;
using CoreAngular.Server.Controllers;

namespace ERP_API.Controllers.Client
{
    [ApiController]
    [Route("Client/[controller]")]
    [EnableCors("AllowAngularDevOrigin")]
    public class RequisitionController : BaseController<RequisitionRepository>
    {
        private readonly RequisitionRepository requisitionRepo;

        public RequisitionController(
            clsGeneralFunction general,
            IHttpContextAccessor httpContextAccessor,
            RequisitionRepository _requisitionRepo) : base(general, httpContextAccessor)
        {
            requisitionRepo = _requisitionRepo;
        }

        #region -------- Requisition Master --------

        [Authorize]
        [HttpPost("getRequisitions")]
        public async Task<IActionResult> GetRequisitions([FromBody] RequisitionFilter filter)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.Requisition), Convert.ToInt64(Activity.View), jwt.companyid))
                {
                    var result = await requisitionRepo.GetAllRequisitionsWithDetails(jwt.companyid, filter);
                    if (filter?.isCreateLog != false)
                    {
                        objgeneral.InsertSystemLogs(null, null, null,
                            Convert.ToInt64(FeatureTable.Requisition),
                            Convert.ToInt64(Activity.View),
                            jwt.userid, 0, _ipAddress,
                            "User View Requisitions", LogActionType.UserLog, jwt.companyid);
                    }

                    return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Fetch);
                }

                return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status403Forbidden, null, "Unauthorized access.");
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.Requisition), Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "GetRequisitions", LogActionType.Exception, jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpGet("getRequisitionById/{tranID}")]
        public async Task<IActionResult> GetRequisitionByID(long tranID)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.Requisition), Convert.ToInt64(Activity.View), jwt.roleid))
                {
                    var result = await requisitionRepo.GetRequisitionByTranID(tranID);
                    if (result != null)
                        return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Fetch);
                    else
                        return SetApiResponse(AppMessages.NotFound, StatusCodes.Status404NotFound, null, AppMessages.NotFound);
                }

                return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status401Unauthorized, null, AppMessages.NoCreateRight);
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.Requisition), Convert.ToInt64(Activity.View), jwt.userid, tranID, _ipAddress, "GetRequisitionByID", LogActionType.Exception, jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpPost("createRequisition")]
        public async Task<IActionResult> CreateRequisition([FromBody] SC_tblRequisitionHead request)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                request.CompanyID = jwt.companyid;
                request.CreatedUserID = jwt.userid;
                request.ModifiedUserID = jwt.userid;
                long requisitionID = await Task.Run(() =>
                    GetMaxID(TableNames.Requisition.TableName, TableNames.Requisition.PrimaryKey)
                );

                request.TranID = requisitionID;
                request.TransactionID = await Task.Run(() =>
                  GenerateTransactionID(Convert.ToInt64(FeatureTable.Requisition), jwt.companyid, DateTime.Now, requisitionID, 0)
              );

                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.Requisition), Convert.ToInt64(Activity.Create), jwt.roleid))
                {
                    var result = await requisitionRepo.CreateRequisitionWithDetails(request);
                    return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Insert);
                }

                return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status401Unauthorized, null, AppMessages.NoCreateRight);
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.Requisition), Convert.ToInt64(Activity.Create), jwt.userid, request.TranID, _ipAddress, "CreateRequisition", LogActionType.Exception, jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpPut("updateRequisition")]
        public async Task<IActionResult> UpdateRequisition([FromBody] SC_tblRequisitionHead request)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                request.CompanyID = jwt.companyid;
                request.ModifiedUserID = jwt.userid;

                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.Requisition), Convert.ToInt64(Activity.Edit), jwt.roleid))
                {
                    var result = await requisitionRepo.UpdateRequisitionWithDetails(request);
                    return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Update);
                }

                return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status403Forbidden, null, AppMessages.NoUpdateRight);
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.Requisition), Convert.ToInt64(Activity.Edit), jwt.userid, request.TranID, _ipAddress, "UpdateRequisition", LogActionType.Exception, jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpDelete("deleteRequisition/{tranID}")]
        public async Task<IActionResult> DeleteRequisition(long tranID)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.Requisition), Convert.ToInt64(Activity.Delete), jwt.roleid))
                {
                    int result = await requisitionRepo.DeleteRequisitionMaster(tranID);
                    return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Delete);
                }

                return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status401Unauthorized, null, AppMessages.NoDeleteRight);
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.Requisition), Convert.ToInt64(Activity.Delete), jwt.userid, tranID, _ipAddress, "DeleteRequisition", LogActionType.Exception, jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }
        [Authorize]
        [HttpDelete("deleteMultiple")]
        public async Task<IActionResult> DeleteMultiple([FromBody] DeleteMultipleRequest req)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.Requisition), Convert.ToInt64(Activity.Delete), jwt.roleid))
                {
                    int result = await requisitionRepo.DeleteMultipleRequisitionMaster(req.Ids);
                    if (result >= 0)
                    {
                        foreach (var id in req.Ids)
                        {
                            base.objgeneral.InsertSystemLogs(null, null, null, Convert.ToInt64(FeatureTable.Requisition),
                        Convert.ToInt64(Activity.Delete), jwt.userid, id, _ipAddress, "User delete Product Requistion", LogActionType.UserLog, jwt.companyid);
                        }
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
                if (ex.Message == "Delete conflict")
                {
                    return SetApiResponse(AppMessages.DeleteInUsed, StatusCodes.Status409Conflict, null, ex.Message);
                }
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.Requisition), Convert.ToInt64(Activity.Delete), jwt.userid, 0, _ipAddress, "Delete Product Requistion", LogActionType.Exception, jwt.companyid);

                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }
        #endregion
    }
}
