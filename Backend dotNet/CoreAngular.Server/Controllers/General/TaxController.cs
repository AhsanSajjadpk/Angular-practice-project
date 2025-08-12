using System.Threading.Tasks;
using BL_DLL.Controller.Configuration;
using BL_DLL.General;
using BL_DLL.GeneralRepo;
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
    public class TaxController : BaseController<TaxRepository>
    {
        private readonly TaxRepository taxRepository;
        public TaxController(
        clsGeneralFunction general,
        IHttpContextAccessor httpContextAccessor,
        TaxRepository _taxRepository)
        : base(general, httpContextAccessor)
        {
            taxRepository = _taxRepository;
        }

        #region -----------------------Tax Setup-------------------
        [Authorize]
        [HttpPost("getTaxById")]
        public async Task<IActionResult> getTaxById([FromBody] TaxRequest request)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.Tax), Convert.ToInt64(Activity.View), jwt.roleid))
                {
                    var result = await taxRepository.getTaxHeader(jwt.companyid, request.taxId, null);
                    if (result != null)
                    {
                        objgeneral.InsertSystemLogs(null, null, null, Convert.ToInt64(FeatureTable.Tax),
                           Convert.ToInt64(Activity.View), jwt.userid, request.taxId, _ipAddress, "User View Tax", LogActionType.UserLog, jwt.companyid);

                        return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Fetch);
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
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.Tax), Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "getTaxById", LogActionType.Exception, jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpPost("getAllTax")]
        public async Task<IActionResult> GetAllTax([FromBody] TaxFilter filter)
        {
            var jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.Tax), Convert.ToInt64(Activity.View), jwt.roleid))
                {
                    var result = await taxRepository.GetTax(jwt.companyid, filter);
                    if (filter?.isCreateLog != false)
                    {
                        objgeneral.InsertSystemLogs(null, null, null, Convert.ToInt64(FeatureTable.Tax),
                        Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "User View Taxes", LogActionType.UserLog, jwt.companyid);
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
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.Tax),
                    Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "Get All Tax", LogActionType.Exception, jwt.companyid);

                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }


        [Authorize]
        [HttpDelete("deleteTax")]
        public async Task<IActionResult> DeleteTax([FromBody] TaxRequest req)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.Tax), Convert.ToInt64(Activity.Delete), jwt.roleid))
                {
                    string res = objgeneral.CheckDeleteValidation("TaxID", req.taxId, TableNameEnum.GEN_tblTaxHead.ToString());
                    if (res == "")
                    {
                        bool result = await taxRepository.DeleteTax(req.taxId);
                        if (result == true)
                        {
                            objgeneral.InsertSystemLogs(null, null, null, Convert.ToInt64(FeatureTable.Tax),
                            Convert.ToInt64(Activity.Delete), jwt.userid, req.taxId, _ipAddress, "User delete Tax", LogActionType.UserLog, jwt.companyid);

                            return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Delete);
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
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.Tax), Convert.ToInt64(Activity.Delete), jwt.userid, 0, _ipAddress, "User Deleted the Tax", LogActionType.Exception, jwt.companyid);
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
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.Tax), Convert.ToInt64(Activity.Delete), jwt.roleid))
                {
                    int result = await taxRepository.DeleteMultipleTax(req.Ids);
                    if (result > 0)
                    {
                        foreach (var id in req.Ids)
                        {
                            objgeneral.InsertSystemLogs(null, null, null, Convert.ToInt64(FeatureTable.Tax),
                        Convert.ToInt64(Activity.Delete), jwt.userid, id, _ipAddress, "User delete Tax", LogActionType.UserLog, jwt.companyid);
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
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.Tax), Convert.ToInt64(Activity.Delete), jwt.userid, 0, _ipAddress, "User Deleted the Tax", LogActionType.Exception, jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpDelete("deleteTaxDetail")]
        public async Task<IActionResult> deleteTaxDetail([FromBody] TaxDetailRequest req)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.Tax), Convert.ToInt64(Activity.Delete), jwt.roleid))
                {
                    string res = objgeneral.CheckDeleteValidation("TaxDetailID", req.taxDetailId, TableNameEnum.GEN_tblTaxDetail.ToString());
                    if (res == "")
                    {
                        bool result = await taxRepository.DeleteTaxDetail(req.taxDetailId);
                        if (result == true)
                        {
                            objgeneral.InsertSystemLogs(null, null, null, Convert.ToInt64(FeatureTable.Tax),
                            Convert.ToInt64(Activity.Delete), jwt.userid, req.taxDetailId, _ipAddress, "User delete detail Tax", LogActionType.UserLog, jwt.companyid);

                            return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Delete);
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
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.Tax), Convert.ToInt64(Activity.Delete), jwt.userid, 0, _ipAddress, "user deleted Tax Detail", LogActionType.Exception, jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpPost("CreateTaxHeader")]
        public async Task<IActionResult> CreateTaxHeadWithDetails([FromBody] GEN_tblTaxHead request)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                request.CompanyID = jwt.companyid;
                request.CreatedUserID = jwt.userid;

                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.Tax), Convert.ToInt64(Activity.Create), jwt.roleid))
                {
                    if (string.IsNullOrWhiteSpace(request.TaxName))
                    {
                        return SetApiResponse(AppMessages.Error, StatusCodes.Status400BadRequest, null, "Tax name cannot be empty.");
                    }

                    var result = await taxRepository.CreateTaxHeadWithDetails(request);
                    if (result != null)
                    {
                        List<object> objectList = request.GEN_tblTaxDetails.Cast<object>().ToList();

                        objgeneral.InsertSystemLogs(request, objectList, null, Convert.ToInt64(FeatureTable.Tax),
                            Convert.ToInt64(Activity.Create), jwt.userid, request.TaxID, _ipAddress, "User Create Tax", LogActionType.UserLog, jwt.companyid);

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
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.Tax), Convert.ToInt64(Activity.Create), jwt.userid, request.TaxID, _ipAddress, "Create Tax ", LogActionType.Exception, jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpPut("UpdateTaxHeader")]
        public async Task<IActionResult> UpdateTaxHeadWithDetails([FromBody] GEN_tblTaxHead request)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                request.CompanyID = jwt.companyid;
                request.ModifiedUserID = jwt.userid;

                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.Tax), Convert.ToInt64(Activity.Edit), jwt.roleid))
                {
                    var result = await taxRepository.UpdateTaxHeadWithDetails(request);
                    if (result != null)
                    {
                        List<object> objectList = request.GEN_tblTaxDetails.Cast<object>().ToList();

                        objgeneral.InsertSystemLogs(request, objectList, null, Convert.ToInt64(FeatureTable.Tax),
                            Convert.ToInt64(Activity.Edit), jwt.userid, request.TaxID, _ipAddress, "User Update Tax", LogActionType.UserLog, jwt.companyid);

                        return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Update);
                    }
                    else
                    {
                        return SetApiResponse(AppMessages.NotFound, StatusCodes.Status404NotFound, null, AppMessages.NotFound);
                    }
                }
                else
                {
                    return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status401Unauthorized, null, AppMessages.NoUpdateRight);
                }
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.Tax), Convert.ToInt64(Activity.Edit), jwt.userid, request.TaxID, _ipAddress, "User Updated Tax Head With Details", LogActionType.Exception, jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }
        #endregion
        public class TaxRequest
        {
            public long taxId { get; set; }
        }
        public class TaxDetailRequest
        {
            public long taxDetailId { get; set; }
        }
        public class TaxMultipleRequest
        {
            public List<long> Ids { get; set; }
        }
    }
}
