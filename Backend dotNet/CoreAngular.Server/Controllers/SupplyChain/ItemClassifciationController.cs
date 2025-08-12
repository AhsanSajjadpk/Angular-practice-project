using System.Threading.Tasks;
using BL_DLL.General;
using BL_DLL.GeneralRepo;
using BL_DLL.SupplyChainRepo;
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
    public class ItemClassificationController : BaseController<ItemClassificationRepository>
    {
        private readonly ItemClassificationRepository productClassificationRepository;

        public ItemClassificationController(
            clsGeneralFunction general,
            IHttpContextAccessor httpContextAccessor,
            ItemClassificationRepository _productClassificationRepository)
            : base(general, httpContextAccessor)
        {
            productClassificationRepository = _productClassificationRepository;
        }
        #region -------------- Item Classification Setup ---------------------
        [Authorize]
        [HttpPost("getItemClassifications")]
        public async Task<IActionResult> GetProductClassifications([FromBody] ItemClassificationFilter filter)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.ItemClassification), Convert.ToInt64(Activity.View), jwt.companyid))
                {
                    filter.CompanyID = jwt.companyid;

                    var result = await productClassificationRepository.GetPrdClassifications(filter);

                    if (filter?.isCreateLog != false)
                    {
                        objgeneral.InsertSystemLogs(null, null, null,
                            Convert.ToInt64(FeatureTable.ItemClassification),
                            Convert.ToInt64(Activity.View),
                            jwt.userid, 0, _ipAddress,
                            "User View Product Classification", LogActionType.UserLog, jwt.companyid);
                    }

                    return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Fetch);
                }

                return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status403Forbidden, null, "Unauthorized access.");
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace,
                    Convert.ToInt64(FeatureTable.ItemClassification), Convert.ToInt64(Activity.View),
                    jwt.userid, 0, _ipAddress, "GetProductClassifications", "EX", jwt.companyid);

                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpGet("getItemClassification/{id}")]
        public async Task<IActionResult> GetProductClassificationById(long id)
        {
            JWTReturnResponse response = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.ItemClassification), Convert.ToInt64(Activity.View), response.roleid))
                {
                    var result = await productClassificationRepository.GetPrdClassificationByID(id);
                    if (result != null)
                    {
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
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.ItemClassification), Convert.ToInt64(Activity.View), response.userid, 0, _ipAddress, "GetProductClassificationById", "EX", response.companyid);

                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }
        [Authorize]
        [HttpDelete("deleteItemClassification")]
        public async Task<IActionResult> DeleteProductClassification([FromBody] DeleteProductClassificationRequest req)

        {
            JWTReturnResponse response = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.ItemClassification), Convert.ToInt64(Activity.Delete), response.roleid))
                {
                    string res = objgeneral.CheckDeleteValidation("ClassificationID", req.ClassificationID, TableNameEnum.SC_tblItemClassification.ToString());
                    if (res == "")
                    {
                        int result = await productClassificationRepository.DeletePrdClassification(req.ClassificationID);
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
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.ItemClassification), Convert.ToInt64(Activity.Delete), response.userid, 0, _ipAddress, "DeleteProductClassication", "EX", response.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }
        [Authorize]
        [HttpPut("updateItemClassification")]
        public async Task<IActionResult> UpdateProductClassification([FromBody] SC_tblItemClassification request)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                request.CompanyID = jwt.companyid;


                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.ItemClassification), Convert.ToInt64(Activity.Edit), jwt.roleid))
                {
                    int result = await productClassificationRepository.UpdatePrdClassifciation(request);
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
                    return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status403Forbidden, null, AppMessages.NoUpdateRight);
                }
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.ItemClassification), Convert.ToInt64(Activity.Edit), jwt.userid, request.ClassificationID, _ipAddress, "UpdateProductClassification", "EX", jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }
        [Authorize]
        [HttpPost("createItemClassification")]
        public async Task<IActionResult> CreateProductClassification([FromBody] SC_tblItemClassification request)
        {
            JWTReturnResponse response = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                request.CompanyID = response.companyid;


                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.ItemClassification), Convert.ToInt64(Activity.Create), response.roleid))
                {
                    if (string.IsNullOrWhiteSpace(request.ClassificationName))
                    {
                        return SetApiResponse(AppMessages.Error, StatusCodes.Status400BadRequest, null, "Product Classification name cannot be empty.");
                    }
                    long result = await productClassificationRepository.CreatePrdClassification(request);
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
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.ItemClassification), Convert.ToInt64(Activity.Create), response.userid, request.ClassificationID, _ipAddress, "CreateProductClassification", "EX", response.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }
        [Authorize]
        [HttpDelete("deleteMultiple")]
        public async Task<IActionResult> DeleteMultiple([FromBody] DeleteMultipleRequest req)
        {
            JWTReturnResponse response = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);

            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.ItemClassification), Convert.ToInt64(Activity.Delete), response.roleid))
                {
                    int result = await productClassificationRepository.DeleteMultipleItemClassifications(req.Ids);

                    if (result > 0)
                    {
                        objgeneral.InsertSystemLogs(result, null, null,
                            Convert.ToInt64(FeatureTable.ItemClassification),
                            Convert.ToInt64(Activity.Delete),
                            response.userid, req.Ids.First(), _ipAddress,
                            "User Delete Multiple Item Classifications", LogActionType.UserLog, response.companyid);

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

                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace,
                    Convert.ToInt64(FeatureTable.ItemClassification),
                    Convert.ToInt64(Activity.Delete),
                    response.userid, 0, _ipAddress,
                    "DeleteMultipleItemClassifications", LogActionType.Exception, response.companyid);

                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        #endregion

    }
}
