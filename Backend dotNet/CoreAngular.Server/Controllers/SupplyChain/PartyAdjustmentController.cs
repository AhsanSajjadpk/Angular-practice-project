using BL_DLL.Controller.Configuration;
using BL_DLL.General;
using ERP_BLL.Classes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using MODELS_DLL.Models;
using static CoreAngular.Server.Controllers.GeneralController;
using static ERP_BLL.Classes.clsGeneralFunction;

namespace CoreAngular.Server.Controllers.Configuration
{
    [ApiController]
    [Route("Client/[controller]")]
    [EnableCors("AllowAngularDevOrigin")]
    public class PartyAdjustmentController : BaseController<PartyAdjustmentRepository>
    {
        private readonly PartyAdjustmentRepository _repository;

        public PartyAdjustmentController(
            clsGeneralFunction general,
            IHttpContextAccessor httpContextAccessor,
            PartyAdjustmentRepository repository)
            : base(general, httpContextAccessor)
        {
            _repository = repository;
        }

        [Authorize]
        [HttpGet("getAdjustments")]
        public IActionResult GetAdjustments()
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                //if (objgeneral.CheckFeatureHasActivity((long)FeatureTable.PartyAdjustment, (long)Activity.View, jwt.roleid))
                //{
                var result = _repository.GetAdjustments(jwt.companyid);
                return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Fetch);
                //}
                //return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status401Unauthorized, null, AppMessages.NoFetchRight);
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, (long)FeatureTable.Party, (long)Activity.View, jwt.userid, 0, _ipAddress, "Get Adjustments", LogActionType.Exception, jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpPost("createAdjustment")]
        public IActionResult CreateAdjustment([FromBody] SC_tblPartyAdjustment[] request)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                int result = _repository.CreateAdjustment(request, jwt.companyid);
                return result > 0
                    ? SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Update)
                    : SetApiResponse(AppMessages.NotFound, StatusCodes.Status404NotFound, null, AppMessages.NotFound);
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, (long)FeatureTable.Party, (long)Activity.Edit, jwt.userid, request[0].TranID, _ipAddress, "Update Adjustment", LogActionType.Exception, jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpGet("getAdjustment/{tranId}")]
        public IActionResult GetAdjustmentById(long tranId)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                var result = _repository.GetAdjustmentById(tranId);
                if (result != null)
                    return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Fetch);

                return SetApiResponse(AppMessages.NotFound, StatusCodes.Status404NotFound, null, AppMessages.NotFound);
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, (long)FeatureTable.Party, (long)Activity.View, jwt.userid, tranId, _ipAddress, "GetAdjustmentById", LogActionType.Exception, jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        //[Authorize]
        //[HttpPut("updateAdjustment")]
        //public IActionResult UpdateAdjustment([FromBody] SC_tblPartyAdjustment request)
        //{
        //    JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
        //    try
        //    {
        //        request.CompanyID = jwt.companyid;
        //        request.ModifiedUserID = jwt.userid;

        //        // if (objgeneral.CheckFeatureHasActivity((long)FeatureTable.PartyAdjustment, (long)Activity.Edit, jwt.roleid))
        //        //{
        //        int result = _repository.UpdateAdjustment(request, _ipAddress);
        //        return result > 0
        //            ? SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Update)
        //            : SetApiResponse(AppMessages.NotFound, StatusCodes.Status404NotFound, null, AppMessages.NotFound);
        //        //}
        //        return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status401Unauthorized, null, AppMessages.NoUpdateRight);
        //    }
        //    catch (Exception ex)
        //    {
        //        objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, (long)FeatureTable.Party, (long)Activity.Edit, jwt.userid, request.TranID, _ipAddress, "UpdateAdjustment", LogActionType.Exception, jwt.companyid);
        //        return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
        //    }
        //}

        //[Authorize]
        //[HttpDelete("deleteAdjustment/{tranId}")]
        //public IActionResult DeleteAdjustment(long tranId)
        //{
        //    JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
        //    try
        //    {
        //        //if (objgeneral.CheckFeatureHasActivity((long)FeatureTable.PartyAdjustment, (long)Activity.Delete, jwt.roleid))
        //        //{
        //            bool result = _repository.DeleteAdjustment(tranId, _ipAddress);
        //            return result
        //                ? SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Delete)
        //                : SetApiResponse(AppMessages.NotFound, StatusCodes.Status404NotFound, null, AppMessages.NotFound);
        //        //}
        //       // return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status401Unauthorized, null, AppMessages.NoDeleteRight);
        //    }
        //    catch (Exception ex)
        //    {
        //        objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, (long)FeatureTable.Party, (long)Activity.Delete, jwt.userid, tranId, _ipAddress, "DeleteAdjustment", LogActionType.Exception, jwt.companyid);
        //        return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
        //    }
        //}
    }
}
