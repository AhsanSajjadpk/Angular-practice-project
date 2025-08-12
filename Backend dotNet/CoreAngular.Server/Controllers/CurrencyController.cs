using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using ERP_BLL.Classes;
using Microsoft.AspNetCore.Http;
using MODELS_DLL.Data;
using BL_DLL.GeneralRepo;
using CoreAngular.Server.Controllers.Configuration;
using static CoreAngular.Server.Controllers.GeneralController;
using MODELS_DLL.Models;

namespace CoreAngular.Server.Controllers
{
    [ApiController]
    [Route("[controller]")]
    [EnableCors("AllowAngularDevOrigin")]
    public class CurrencyController : Controller
    {
        private readonly ILogger<CurrencyController> _logger;
        private readonly CurrencyRepository currencyRepository;
        private readonly clsGeneralFunction objgeneral;
        private readonly IHttpContextAccessor _httpContextAccessor;
        public CurrencyController(clsGeneralFunction general, IHttpContextAccessor httpContextAccessor)
        {
            objgeneral = general;
            currencyRepository = new CurrencyRepository(general);
            _httpContextAccessor = httpContextAccessor;            
        }
        [Authorize]
        [HttpPost("getCurrencies")]
        public async Task<ActionResult<List<GEN_tblCurrency>>> getCurrencies([FromBody] CurrencyFilter filter)
        {
            try
            {
                var list = await currencyRepository.getCurrencies(0, filter);
                return Ok(list);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while fetching currencies.");
                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
            }
        }

        [Authorize]
        [HttpGet("getCurrency/{id}")]
        public async Task<ActionResult<GEN_tblCurrency>> getCurrency(long id)
        {
            try
            {
                var currency = await currencyRepository.GetCurrency(id);

                if (currency == null)
                    return NotFound();

                return Ok(currency);

            }
            catch (Exception ex)
            {

                _logger.LogError(ex, "Error while fetching Currency.");
                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
            }
        }

        [Authorize]
        [HttpDelete("deleteCurrency")]
        public async Task<ActionResult<bool>> DeleteCurrency([FromBody] GEN_tblCurrency request)
        {
            try
            {
                int output = await currencyRepository.deleteCurrency(request);
                return Ok(output != 0);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while deleting Currency.");
                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
            }
        }

        [Authorize]
        [HttpDelete("deleteMultiple")]
        public async Task<ActionResult<bool>> DeleteMultiple([FromBody] DeleteMultipleRequest request)
        {
            try
            {
                int output = await currencyRepository.DeleteMultipleCurrency(request.Ids);
                return Ok(output != 0);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while deleting Currency.");
                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
            }
        }
        [Authorize]
        [HttpPut("updateCurrency")]
        public async Task<ActionResult<bool>> updateCurrency([FromBody] GEN_tblCurrency request)
        {
            try
            {
                int output = await currencyRepository.updateCurrency(request);
                return Ok(output != 0);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while updating Currency.");
                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
            }
        }
        [Authorize]
        [HttpPost("createCurrency")]
        public async Task<ActionResult<bool>> CreateCurrency([FromBody] GEN_tblCurrency request)
        {
            try
            {
                int output = await currencyRepository.createCurrency(request);
                return Ok(output != 0);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while creating Currency.");
                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
            }
        }
    }
}
