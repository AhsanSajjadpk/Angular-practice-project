using System.Threading.Tasks;
using BL_DLL.Controller.SupplyChain;
using BL_DLL.General;
using ERP_BLL.Classes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using MODELS_DLL.Models;
using static CoreAngular.Server.Controllers.GeneralController;
using static ERP_BLL.Classes.clsGeneralFunction;

namespace CoreAngular.Server.Controllers.SupplyChain
{
    [ApiController]
    [Route("Client/[controller]")]
    [EnableCors("AllowAngularDevOrigin")]
    public class PartyCategoryController : BaseController<PartyCategoryRepository>
    {
        private readonly PartyCategoryRepository partyCategoryRepository;

        public PartyCategoryController(
            clsGeneralFunction general,
            IHttpContextAccessor httpContextAccessor,
            PartyCategoryRepository _partyCategoryRepository)
            : base(general, httpContextAccessor)
        {
            partyCategoryRepository = _partyCategoryRepository;
        }

        #region -------------------Party Category Setup---------------------------------

        [Authorize]
        [HttpPost("getPartyCategories")]
        public async Task<IActionResult> GetPartyCategories([FromBody] PartyCategoryFilter filter)
        {
            var jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                if (objgeneral.CheckFeatureHasActivity((long)FeatureTable.PartyCategory, (long)Activity.View, jwt.roleid))
                {
                    var result = await partyCategoryRepository.GetPartyCategories(jwt.companyid, filter);

                    if (filter?.isCreateLog != false)
                    {
                        base.objgeneral.InsertSystemLogs(null, null, null, Convert.ToInt64(FeatureTable.PartyCategory),
                            Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "User View Party Category", LogActionType.UserLog, jwt.companyid);
                    }

                    return SetApiResponse(AppMessages.Success, 200, result, AppMessages.Fetch);
                }

                return SetApiResponse(AppMessages.NotAccess, 200, null, AppMessages.NoFetchRight);
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs(
                    "", null, ex + ex.StackTrace,
                    (long)FeatureTable.PartyCategory, (long)Activity.View,
                    jwt.userid, 0, _ipAddress, "GetPartyCategories", LogActionType.Exception, jwt.companyid);
                return SetApiResponse(AppMessages.Error, 500, null, ex.Message);
            }
        }

        [Authorize]
        [HttpGet("getPartyCategoryById/{id}")]
        public async Task<IActionResult> GetPartyCategoryById(long id)
        {
            var jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                if (objgeneral.CheckFeatureHasActivity((long)FeatureTable.PartyCategory, (long)Activity.View, jwt.roleid))
                {
                    var result = await partyCategoryRepository.GetPartyCategoryById(id);
                    if (result != null)
                    {
                        base.objgeneral.InsertSystemLogs(null, null, null, Convert.ToInt64(FeatureTable.PartyCategory),
                                Convert.ToInt64(Activity.View), jwt.userid, id, _ipAddress, "User View Party Category", LogActionType.UserLog, jwt.companyid);

                        return SetApiResponse(AppMessages.Success, 200, result, AppMessages.Fetch);
                    }
                    return SetApiResponse(AppMessages.NotFound, 404, null, AppMessages.NotFound);
                }
                return SetApiResponse(AppMessages.NotAccess, 200, null, AppMessages.NoFetchRight);
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs(
                    "", null, ex + ex.StackTrace,
                    (long)FeatureTable.PartyCategory, (long)Activity.View,
                    jwt.userid, id, _ipAddress, "Get Party Category ById", LogActionType.Exception, jwt.companyid);
                return SetApiResponse(AppMessages.Error, 500, null, ex.Message);
            }
        }

        [Authorize]
        [HttpDelete("deletePartyCategory")]
        public async Task<IActionResult> DeletePartyCategory([FromBody] DeletePartyCategoryRequest req)
        {
            var jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.PartyCategory), Convert.ToInt64(Activity.Delete), jwt.roleid))
                {
                    string res = objgeneral.CheckDeleteValidation("PartyCategoryId", req.PartyCategoryId, TableNameEnum.SC_tblPartyCategory.ToString());
                    if (res == "")
                    {
                        bool result = await partyCategoryRepository.DeletePartyCategory(req.PartyCategoryId);
                        if (result == true)
                        {
                            base.objgeneral.InsertSystemLogs(null, null, null, Convert.ToInt64(FeatureTable.PartyCategory),
                                Convert.ToInt64(Activity.Delete), jwt.userid, req.PartyCategoryId, _ipAddress, "User delete Party Category", LogActionType.UserLog, jwt.companyid);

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
                objgeneral.InsertSystemLogs(
                    "", null, ex + ex.StackTrace,
                    (long)FeatureTable.PartyCategory, (long)Activity.Delete,
                    jwt.userid, req.PartyCategoryId, _ipAddress, "Delete Party Category", LogActionType.Exception, jwt.companyid);
                return SetApiResponse(AppMessages.Error, 500, null, ex.Message);
            }
        }

        [Authorize]
        [HttpDelete("deleteMultiple")]
        public async Task<IActionResult> DeleteMultiplePartyCategory([FromBody] DeleteMultipleRequest Ids)
        {
            var jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                string res = "";
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.PartyCategory), Convert.ToInt64(Activity.Delete), jwt.roleid))
                {
                    foreach (var id in Ids.Ids)
                    {
                        res = objgeneral.CheckDeleteValidation("PartyCategoryId", id, TableNameEnum.SC_tblPartyCategory.ToString());
                        if (res != "")
                        {
                            return SetApiResponse(AppMessages.DeleteInUsed, StatusCodes.Status409Conflict, null, res);
                        }
                    }
                    int result = await partyCategoryRepository.DeleteMultiplePartyCategory(Ids.Ids);
                    if (result > 0)
                    {
                        foreach (var id in Ids.Ids)
                        {
                            base.objgeneral.InsertSystemLogs(null, null, null, Convert.ToInt64(FeatureTable.PartyCategory),
                            Convert.ToInt64(Activity.Delete), jwt.userid, id, _ipAddress, "User delete Party Category", LogActionType.UserLog, jwt.companyid);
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
                objgeneral.InsertSystemLogs(
                    "", null, ex + ex.StackTrace,
                    (long)FeatureTable.PartyCategory, (long)Activity.Delete,
                    jwt.userid, Ids.Ids.First(), _ipAddress, "Delete Party Category", LogActionType.Exception, jwt.companyid);
                return SetApiResponse(AppMessages.Error, 500, null, ex.Message);
            }
        }

        [Authorize]
        [HttpPut("updatePartyCategory")]
        public async Task<IActionResult> UpdatePartyCategory([FromBody] SC_TblPartyCategory request)
        {
            var jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                request.CompanyID = jwt.companyid;
                request.ModifiedUserID = jwt.userid;

                if (objgeneral.CheckFeatureHasActivity((long)FeatureTable.PartyCategory, (long)Activity.Edit, jwt.roleid))
                {
                    int result = await partyCategoryRepository.UpdatePartyCategory(request);

                    base.objgeneral.InsertSystemLogs(request, null, null, Convert.ToInt64(FeatureTable.PartyCategory),
                                Convert.ToInt64(Activity.Edit), jwt.userid, 0, _ipAddress, "User update Party Category", LogActionType.UserLog, jwt.companyid);

                    return result > 0
                        ? SetApiResponse(AppMessages.Success, 200, result, AppMessages.Update)
                        : SetApiResponse(AppMessages.NotFound, 404, null, AppMessages.NotFound);
                }
                return SetApiResponse(AppMessages.NotAccess, 200, null, AppMessages.NoUpdateRight);
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs(
                    "", null, ex + ex.StackTrace,
                    (long)FeatureTable.PartyCategory, (long)Activity.Edit,
                    jwt.userid, request.PartyCategoryID, _ipAddress, "User Update Party Category", LogActionType.Exception, jwt.companyid);
                return SetApiResponse(AppMessages.Error, 500, null, ex.Message);
            }
        }

        [Authorize]
        [HttpPost("createPartyCategory")]
        public async Task<IActionResult> CreatePartyCategory([FromBody] SC_TblPartyCategory request)
        {
            var jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                request.CompanyID = jwt.companyid;
                request.CreatedUserID = jwt.userid;

                if (objgeneral.CheckFeatureHasActivity((long)FeatureTable.PartyCategory, (long)Activity.Create, jwt.roleid))
                {
                    int result = await partyCategoryRepository.CreatePartyCategory(request);
                    base.objgeneral.InsertSystemLogs(request, null, null, Convert.ToInt64(FeatureTable.PartyCategory),
                                Convert.ToInt64(Activity.Create), jwt.userid, 0, _ipAddress, "User update Party Category", LogActionType.UserLog, jwt.companyid);

                    return result > 0
                        ? SetApiResponse(AppMessages.Success, 200, result, "Party Category created.")
                        : SetApiResponse(AppMessages.NotFound, 404, null, AppMessages.NotFound);
                }
                return SetApiResponse(AppMessages.NotAccess, 200, null, AppMessages.NoCreateRight);
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs(
                    "", null, ex + ex.StackTrace,
                    (long)FeatureTable.PartyCategory, (long)Activity.Create,
                    jwt.userid, 0, _ipAddress, "CreatePartyCategory", LogActionType.Exception, jwt.companyid);
                return SetApiResponse(AppMessages.Error, 500, null, ex.Message);
            }
        }


        #endregion
    }
}
