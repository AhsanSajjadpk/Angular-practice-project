using BL_DLL.General;
using BL_DLL.GeneralRepo;
using BL_DLL.MessageRepo;
using ERP_BLL.Classes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MODELS_DLL.Models.Messages;
using static ERP_BLL.Classes.clsGeneralFunction;
using static Org.BouncyCastle.Asn1.Cmp.Challenge;

namespace CoreAngular.Server.Controllers.General
{
    [ApiController]
    [Route("Client/[controller]")]
    [EnableCors("AllowAngularDevOrigin")]
    public class MessagesController : BaseController<MessageRepository>
    {
        private readonly MessageRepository _messageRepository;
        private readonly clsEncryption _clsEncryption;

        public MessagesController(
        clsGeneralFunction general,
        IHttpContextAccessor httpContextAccessor,
        MessageRepository messageRepository, clsEncryption clsEncryption)
        : base(general, httpContextAccessor)
        {
            _messageRepository = messageRepository;
            _clsEncryption = clsEncryption;
        }

        [Authorize]
        [HttpGet("getMessagesByUID/{pUID}")]
        public async Task<IActionResult> GetMessagesByUserID(string pUID)
        {
            JWTReturnResponse response = objgeneral.GetJWTResponse(_httpContextAccessor.HttpContext);
            try
            {
                List<object> messages = new List<object>();
                int pCompanyID = response.companyid;
                int pUserID = GetDefaultOneValue<int>(_clsEncryption.EncryptDecryptString(pUID, "D"));

                if (objgeneral.CheckFeatureHasActivity(Convert.ToInt64(FeatureTable.Company), Convert.ToInt64(Activity.View), response.roleid))
                {
                    var result = _messageRepository.GetMessagesByUserID(pCompanyID, pUserID);
                    if (result.Count() > 0)
                    {
                        foreach (var item in result)
                        {
                            string refID = GetDefaultOneValue<string>(_clsEncryption.EncryptDecryptString(item.RefID.ToString(), "E"));
                            string message = GetDefaultOneValue<string>(clsCompressionHelper.DecompressString(item.Message));
                            string recipient = GetDefaultOneValue<string>(_clsEncryption.EncryptDecryptString(item.Recipient, "E"));
                            
                            messages.Add(new { TranID = item.TranID, Type = item.Type, RefID = refID, Message = message, Recipient = recipient });
                        }

                        return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, messages, AppMessages.Fetch);
                    }
                    else
                    {
                        return SetApiResponse(AppMessages.Success, StatusCodes.Status200OK, null, AppMessages.Fetch);
                    }
                }
                else
                {
                    return SetApiResponse(AppMessages.NotAccess, StatusCodes.Status401Unauthorized, null, AppMessages.NoCreateRight);
                }
            }
            catch (Exception ex)
            {
                objgeneral.InsertSystemLogs("", null, ex + ex.StackTrace, Convert.ToInt64(FeatureTable.Company), Convert.ToInt64(Activity.View), response.userid, 0, _ipAddress, "GetCompany", LogActionType.Exception, response.companyid);
                return SetApiResponse(AppMessages.Error, StatusCodes.Status500InternalServerError, null, ex.Message);
            }
        }
    }
}
