using BL_DLL.Controller.Configuration;
using BL_DLL.General;
using ERP_BLL.Classes;
using Microsoft.AspNetCore.Mvc;
using MODELS_DLL.Data;

namespace CoreAngular.Server.Controllers
{
    public class BaseController<T> : Controller
    {
        protected readonly clsGeneralFunction objgeneral;
        protected readonly IHttpContextAccessor _httpContextAccessor;
        protected readonly string _ipAddress;

        public BaseController( clsGeneralFunction general, IHttpContextAccessor httpContextAccessor)
        {
            objgeneral = general;
            _httpContextAccessor = httpContextAccessor;
            _ipAddress = httpContextAccessor.HttpContext?.Connection?.RemoteIpAddress?.ToString();            
        }

        [HttpPost("SetApiResponse")]
        public IActionResult SetApiResponse(string msgStatus, int code, Object data, string msg)
        {
            ApiResponse response = new ApiResponse();
            response.MessageStatus = msgStatus;
            response.StatusCode = code;
            response.Data = data;
            response.Message = msg;

            return code switch
            {
                StatusCodes.Status200OK => Ok(response),
                StatusCodes.Status201Created => StatusCode(201, response),
                StatusCodes.Status204NoContent => NoContent(),
                StatusCodes.Status400BadRequest => BadRequest(response),
                StatusCodes.Status404NotFound => NotFound(response),
                StatusCodes.Status401Unauthorized => Unauthorized(response),
                StatusCodes.Status500InternalServerError => StatusCode(500, response),
                _ => StatusCode(code, response)
            };
        }


    }
}
