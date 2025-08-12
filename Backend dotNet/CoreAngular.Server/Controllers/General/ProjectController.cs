using System.Threading.Tasks;
using BL_DLL.Controller.Configuration;
using BL_DLL.Controller.SupplyChain;
using BL_DLL.General;
using BL_DLL.GeneralRepo;
using ERP_BLL.Classes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using MODELS_DLL.Data;
using MODELS_DLL.Models;
using static CoreAngular.Server.Controllers.GeneralController;
using static ERP_BLL.Classes.clsGeneralFunction;

namespace CoreAngular.Server.Controllers.Configuration
{
    [ApiController]
    [Route("Client/[controller]")]
    [EnableCors("AllowAngularDevOrigin")]
    public class ProjectController : BaseController<ProjectRepository>
    {
        private readonly ProjectRepository projectRepository;
        public ProjectController(
        clsGeneralFunction general,
        IHttpContextAccessor httpContextAccessor,
        ProjectRepository _projectRepository)
        : base(general, httpContextAccessor)
        {
            projectRepository = _projectRepository;
        }

        #region -------------------Projects---------------------------------
        [Authorize]
        [HttpPost("getProjects")]
        public async Task<IActionResult> GetProjects([FromBody] ProjectFilter filter)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.Projects), Convert.ToInt64(Activity.View), jwt.roleid))
                {
                    var result = await projectRepository.getProjects(jwt.companyid, filter);
                    if (filter?.isCreateLog != false)
                    {
                        objgeneral.InsertSystemLogs(null, null, null, Convert.ToInt64(FeatureTable.Projects),
                        Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "User Get Projects", LogActionType.UserLog, jwt.companyid);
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
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.Projects), Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "Get Projects", LogActionType.Exception, jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }


        [Authorize]
        [HttpGet("getProject/{id}")]
        public async Task<IActionResult> GetProject(long id)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.Projects), Convert.ToInt64(Activity.View), jwt.roleid))
                {
                    var result = await projectRepository.GetProjectById(id);
                    if (result != null)
                    {
                        base.objgeneral.InsertSystemLogs(null, null, null, Convert.ToInt64(FeatureTable.Projects),
                            Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "User View Projects", LogActionType.UserLog, jwt.companyid);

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
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.Projects), Convert.ToInt64(Activity.View), jwt.userid, 0, _ipAddress, "GetProjectById",  "EX", jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpDelete("deleteProject")]
        public async Task<IActionResult> DeleteProject([FromBody] DeleteProjectRequest req)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.Projects), Convert.ToInt64(Activity.Delete), jwt.roleid))
                {
                    string res = objgeneral.CheckDeleteValidation("ProjectID", req.projectId, TableNameEnum.GEN_tblProject.ToString());
                    if (res == "")
                    {
                        int result = await projectRepository.DeleteProject(req.projectId);
                        if (result > 0)
                        {
                            base.objgeneral.InsertSystemLogs(null, null, null, Convert.ToInt64(FeatureTable.Projects),
                            Convert.ToInt64(Activity.Delete), jwt.userid, req.projectId, _ipAddress, "User delete Project", LogActionType.UserLog, jwt.companyid);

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
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.Projects), Convert.ToInt64(Activity.Delete), jwt.userid, 0, _ipAddress, "DeleteProject", "EX", jwt.companyid);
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
                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.Projects), Convert.ToInt64(Activity.Delete), jwt.roleid))
                {
                    int result = await projectRepository.DeleteMultipleProject(req.Ids);
                    if (result > 0)
                    {
                        foreach (var id in req.Ids)
                        {
                            objgeneral.InsertSystemLogs(null, null, null, Convert.ToInt64(FeatureTable.Projects),
                        Convert.ToInt64(Activity.Delete), jwt.userid, id, _ipAddress, "User Delete Projects", LogActionType.UserLog, jwt.companyid);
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

                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.Projects), Convert.ToInt64(Activity.Delete), jwt.userid, req.Ids.First(), _ipAddress, "Delete Project", LogActionType.Exception, jwt.companyid);

                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        [Authorize]
        [HttpPut("updateProject")]
        public async Task<IActionResult> UpdateProject([FromBody] GEN_tblProject request)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                request.CompanyID = jwt.companyid;
                request.ModifiedUserID = jwt.userid;

                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.Projects), Convert.ToInt64(Activity.Edit), jwt.roleid))
                {
                    if (request.IsDefault == true)
                    {
                        int val = objgeneral.SetIsDefaultFalse(request.CompanyID, "Project");
                    }

                    int result = await projectRepository.UpdateProject(request);
                    if (result > 0)
                    {
                        base.objgeneral.InsertSystemLogs(request, null, null, Convert.ToInt64(FeatureTable.Projects),
                            Convert.ToInt64(Activity.Edit), jwt.userid, request.ProjectID, _ipAddress, "User update Projects", LogActionType.UserLog, jwt.companyid);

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
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.Projects), Convert.ToInt64(Activity.Edit), jwt.userid, request.ProjectID, _ipAddress, "Update Project", LogActionType.Exception, jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }            
        }

        [Authorize]
        [HttpPost("createProject")]
        public async Task<IActionResult> CreateProject([FromBody] GEN_tblProject request)
        {
            JWTReturnResponse jwt = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                request.CompanyID = jwt.companyid;
                request.CreatedUserID = jwt.userid;

                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.Projects), Convert.ToInt64(Activity.Create), jwt.roleid))
                {
                    if (string.IsNullOrWhiteSpace(request.ProjectName))
                    {
                        return SetApiResponse(AppMessages.Error, StatusCodes.Status400BadRequest, null, "Project name cannot be empty.");
                    }
                    if (request.IsDefault == true)
                    {
                        int val = objgeneral.SetIsDefaultFalse(request.CompanyID, "Project");
                    }
                    int result = await projectRepository.createProject(request);
                    if (result > 0)
                    {
                        base.objgeneral.InsertSystemLogs(request, null, null, Convert.ToInt64(FeatureTable.Projects),
                            Convert.ToInt64(Activity.Create), jwt.userid, request.ProjectID, _ipAddress, "User Create Projects", LogActionType.UserLog, jwt.companyid);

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
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.Projects), Convert.ToInt64(Activity.Create), jwt.userid, request.ProjectID, _ipAddress, "User Create Project", LogActionType.Exception, jwt.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }

        #endregion

    }
}
