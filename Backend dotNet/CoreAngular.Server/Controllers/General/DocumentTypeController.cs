using System.Threading.Tasks;
using BL_DLL.Controller.Configuration;
using BL_DLL.General;
using BL_DLL.GeneralRepo;
using DocumentFormat.OpenXml.Office2010.Excel;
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
    public class DocumentTypeController : BaseController<DocumentTypeRepository>
    {
        private readonly DocumentTypeRepository documentTypeRepository;

        public DocumentTypeController(
            clsGeneralFunction general,
            IHttpContextAccessor httpContextAccessor,
            DocumentTypeRepository _documentTypeRepository)
            : base(general, httpContextAccessor)
        {
            documentTypeRepository = _documentTypeRepository;
        }

        #region -------------- Document Type Setup ---------------------

        [Authorize]
        [HttpPost("getDocumentTypes")]
        public async Task<IActionResult> GetDocumentTypes([FromBody] DocumentTypeFilter filter)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.DocumentType), Convert.ToInt64(Activity.View), jwt.roleid))
                {
                    var result = await documentTypeRepository.GetDocumentTypes(jwt.companyid, filter);
                    if (filter?.isCreateLog != false)
                    {
                        objgeneral.InsertSystemLogs(null, null, null, Convert.ToInt64(FeatureTable.DocumentType),
                        Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "User View Document Types", LogActionType.UserLog, jwt.companyid);
                    }
                    return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Fetch);
                }
                else
                {
                    return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status403Forbidden, null, AppMessages.NoFetchRight);
                }
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.DocumentType), Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "GetDocumentTypes", LogActionType.Exception, jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }


        [Authorize]
        [HttpGet("getDocumentType/{id}")]
        public async Task<IActionResult> GetDocumentTypeById(long id)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.DocumentType), Convert.ToInt64(Activity.View), jwt.roleid))
                {
                    var result = await documentTypeRepository.GetDocumentTypeById(id);
                    if (result != null)
                    {
                        base.objgeneral.InsertSystemLogs(result, null, null, Convert.ToInt64(FeatureTable.DocumentType),
                          Convert.ToInt64(Activity.View), jwt.userid, id, _ipAddress, "User View Document Types", LogActionType.UserLog, jwt.companyid);

                        return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, AppMessages.Fetch);
                    }
                    else
                    {
                        return SetApiResponse(AppMessages.NotFound, StatusCodes.Status404NotFound, null, AppMessages.NotFound);
                    }
                }
                else
                {
                    return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status403Forbidden, null, AppMessages.NoFetchRight);
                }
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.DocumentType), Convert.ToInt64(Activity.View), jwt.userid, id, _ipAddress, "GetDocumentTypeById", LogActionType.Exception, jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpPost("createDocumentType")]
        public async Task<IActionResult> CreateDocumentType([FromBody] GEN_tblDocumentType request)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                request.CompanyID = jwt.companyid;

                
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.DocumentType), Convert.ToInt64(Activity.Create), jwt.roleid))
                {
                    if (string.IsNullOrWhiteSpace(request.DocumentType))
                    {
                        return SetApiResponse(AppMessages.Error, StatusCodes.Status400BadRequest, null, "Document Type cannot be empty.");
                    }
                    long result = await documentTypeRepository.CreateDocumentType(request);
                    if (result > 0)
                    {
                        base.objgeneral.InsertSystemLogs(request, null, null, Convert.ToInt64(FeatureTable.DocumentType),
                          Convert.ToInt64(Activity.Create), jwt.userid, 0, _ipAddress, "User Create Document Type", LogActionType.UserLog, jwt.companyid);

                        return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, result, "Document type created.");
                    }
                    else
                    {
                        return SetApiResponse(AppMessages.NotFound, StatusCodes.Status404NotFound, null, AppMessages.NotFound);
                    }
                }
                else
                {
                    return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status403Forbidden, null, AppMessages.NoCreateRight);
                }
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.DocumentType), Convert.ToInt64(Activity.Create), jwt.userid, 0, _ipAddress, "CreateDocumentType", LogActionType.Exception, jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpPut("updateDocumentType")]
        public async Task<IActionResult> UpdateDocumentType([FromBody] GEN_tblDocumentType request)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                request.CompanyID = jwt.companyid;


                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.DocumentType), Convert.ToInt64(Activity.Edit), jwt.roleid))
                {
                    int result = await documentTypeRepository.UpdateDocumentType(request);
                    if (result > 0)
                    {
                        base.objgeneral.InsertSystemLogs(request, null, null, Convert.ToInt64(FeatureTable.DocumentType),
                          Convert.ToInt64(Activity.Edit), jwt.userid, request.DocumentTypeID, _ipAddress, "User update Document Type", LogActionType.UserLog, jwt.companyid);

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
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.DocumentType), Convert.ToInt64(Activity.Edit), jwt.userid, request.DocumentTypeID, _ipAddress, "UpdateDocumentType", LogActionType.Exception, jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpDelete("deleteDocumentType")]
        public async Task<IActionResult> DeleteDocumentType([FromBody] DeleteDocumentTypeRequest req)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.DocumentType), Convert.ToInt64(Activity.Delete), jwt.roleid))
                {
                    string res = objgeneral.CheckDeleteValidation("DocumentTypeID", req.DocumentTypeID, TableNameEnum.GEN_tblDocumentType.ToString());
                    if (string.IsNullOrEmpty(res))
                    {
                        int result = await documentTypeRepository.DeleteDocumentType(req.DocumentTypeID);
                        if (result > 0)
                        {
                            objgeneral.InsertSystemLogs(null, null, null, Convert.ToInt64(FeatureTable.DocumentType),
                          Convert.ToInt64(Activity.Delete), jwt.userid, req.DocumentTypeID, _ipAddress, "User delete Document Type", LogActionType.UserLog, jwt.companyid);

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
                    return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status403Forbidden, null, AppMessages.NoDeleteRight);
                }
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.DocumentType), Convert.ToInt64(Activity.Delete), jwt.userid, req.DocumentTypeID, _ipAddress, "Delete Document Type", LogActionType.Exception, jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpDelete("deleteMultipleDocumentType")]
        public async Task<IActionResult> DeleteMultipleDocumentType([FromBody] DeleteMultipleRequest req)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            var deletedIds = new List<long>();
            var failedDeletions = new Dictionary<long, string>();

            try
            {
                if (!objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.DocumentType), Convert.ToInt64(Activity.Delete), jwt.roleid))
                {
                    return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status403Forbidden, null, AppMessages.NoDeleteRight);
                }

                foreach (var id in req.Ids)
                {
                    try
                    {
                        string validationMsg = objgeneral.CheckDeleteValidation("DocumentTypeID", id, TableNameEnum.GEN_tblDocumentType.ToString());
                        if (string.IsNullOrEmpty(validationMsg))
                        {
                            int result = await documentTypeRepository.DeleteDocumentType(id);
                            if (result > 0)
                            {
                                deletedIds.Add(id);

                                objgeneral.InsertSystemLogs(null, null, null, Convert.ToInt64(FeatureTable.DocumentType),
                                    Convert.ToInt64(Activity.Delete), jwt.userid, id, _ipAddress,
                                    "User delete Document Type", LogActionType.UserLog, jwt.companyid);
                            }
                            else
                            {
                                failedDeletions.Add(id, AppMessages.NotFound);
                            }
                        }
                        else
                        {
                            failedDeletions.Add(id, validationMsg);
                        }
                    }
                    catch (Exception innerEx)
                    {
                        objgeneral.InsertSystemLogs("", null, innerEx + innerEx.StackTrace,
                            Convert.ToInt64(FeatureTable.DocumentType), Convert.ToInt64(Activity.Delete),
                            jwt.userid, id, _ipAddress, "DeleteMultipleDocumentType",
                            LogActionType.Exception, jwt.companyid);

                        failedDeletions.Add(id, "Exception occurred while deleting.");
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
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace,
                    Convert.ToInt64(FeatureTable.DocumentType), Convert.ToInt64(Activity.Delete),
                    jwt.userid, req.Ids.FirstOrDefault(), _ipAddress, "DeleteMultipleDocumentType",
                    LogActionType.Exception, jwt.companyid);

                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        #endregion
    }

    // You need to create this request model as well:
    public class DeleteDocumentTypeRequest
    {
        public long DocumentTypeID { get; set; }
    }   
}
