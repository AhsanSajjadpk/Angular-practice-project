using Microsoft.AspNetCore.Mvc;
using BL_DLL.Controller;
using MODELS_DLL.Models;
using Microsoft.Extensions.Configuration;
using ERP_BLL.Classes;
using Microsoft.Extensions.Logging;
using System.Net;

namespace CoreApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly UserRepository _repository;
        private readonly ILogger<UserController> _logger;

        public UserController(IConfiguration configuration, clsGeneralFunction general, ILogger<UserController> logger)
        {
            _logger = logger;
            _repository = new UserRepository(configuration, general, logger);
        }

        #region User Mapping APIs
        /// <summary>
        /// Get all user mappings for a specific company
        /// </summary>
        [HttpGet]
        [Route("GetUserMappings/{companyId}")]
        [ProducesResponseType(typeof(List<CFG_tblUserMapping>), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public IActionResult GetUserMappings(int companyId)
        {
            try
            {
                var result = _repository.GetUserMappings(companyId);
                if (result == null || !result.Any())
                    return Ok(new List<CFG_tblUserMapping>());

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetUserMappings endpoint for CompanyId {CompanyId}", companyId);
                return StatusCode(500, "An error occurred while processing your request.");
            }
        }

        /// <summary>
        /// Get a specific user mapping by ID
        /// </summary>
        [HttpGet]
        [Route("GetUserMapping/{id}")]
        [ProducesResponseType(typeof(CFG_tblUserMapping), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public IActionResult GetUserMapping(long id)
        {
            try
            {
                var result = _repository.GetUserMappingById(id);
                if (result == null)
                    return NotFound($"User mapping with ID {id} not found.");

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetUserMapping endpoint for ID {TranId}", id);
                return StatusCode(500, "An error occurred while processing your request.");
            }
        }

        /// <summary>
        /// Create a new user mapping
        /// </summary>
        [HttpPost]
        [Route("CreateUserMapping")]
        [ProducesResponseType(typeof(int), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public IActionResult CreateUserMapping([FromBody] CFG_tblUserMapping entity)
        {
            try
            {
                if (entity == null)
                    return BadRequest("User mapping data is required.");

                if (entity.CompanyID <= 0)
                    return BadRequest("Valid CompanyID is required.");

                if (entity.UserID <= 0)
                    return BadRequest("Valid UserID is required.");

                string ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "0.0.0.0";
                var result = _repository.CreateUserMapping(entity, ipAddress);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in CreateUserMapping endpoint");
                return StatusCode(500, "An error occurred while processing your request.");
            }
        }

        /// <summary>
        /// Update an existing user mapping
        /// </summary>
        [HttpPut]
        [Route("UpdateUserMapping")]
        [ProducesResponseType(typeof(int), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public IActionResult UpdateUserMapping([FromBody] CFG_tblUserMapping entity)
        {
            try
            {
                if (entity == null)
                    return BadRequest("User mapping data is required.");

                if (entity.TranID <= 0)
                    return BadRequest("Valid TranID is required.");

                if (entity.CompanyID <= 0)
                    return BadRequest("Valid CompanyID is required.");

                if (entity.UserID <= 0)
                    return BadRequest("Valid UserID is required.");

                string ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "0.0.0.0";
                var result = _repository.UpdateUserMapping(entity, ipAddress);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in UpdateUserMapping endpoint for ID {TranId}", entity.TranID);
                return StatusCode(500, "An error occurred while processing your request.");
            }
        }

        /// <summary>
        /// Delete a user mapping
        /// </summary>
        [HttpDelete]
        [Route("DeleteUserMapping/{id}")]
        [ProducesResponseType(typeof(bool), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public IActionResult DeleteUserMapping(long id)
        {
            try
            {
                if (id <= 0)
                    return BadRequest("Valid ID is required.");

                string ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "0.0.0.0";
                var result = _repository.DeleteUserMapping(id, ipAddress);
                if (!result)
                    return NotFound($"User mapping with ID {id} not found.");

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in DeleteUserMapping endpoint for ID {TranId}", id);
                return StatusCode(500, "An error occurred while processing your request.");
            }
        }
        #endregion
    }
} 