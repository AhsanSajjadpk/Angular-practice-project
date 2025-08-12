using System.Collections.Concurrent;
using BL_DLL.General;
using BL_DLL.GeneralRepo;
using BL_DLL.MessageRepo;
using BL_DLL.UserRepo;
using DocumentFormat.OpenXml.Vml.Office;
using ERP_BLL.Classes;
using Microsoft.AspNetCore.SignalR;
using MimeKit;
using MODELS_DLL.Models;
using MODELS_DLL.Models.Messages;
using static ERP_BLL.Classes.clsGeneralFunction;

namespace CoreAngular.Server.SignalRHub
{
    public class ChatHub : Hub
    {
        public static Dictionary<string, string> ActiveConnections = new();

        private readonly UserRoleRepository _userRepository;
        private readonly clsGeneralFunction _clsGeneralFunction;
        private readonly clsEncryption _clsEncryption;
        private readonly CompanyRepository _companyRepository;
        private readonly MessageRepository _messageRepository;

        public ChatHub(
            UserRoleRepository userRoleRepository,
            clsNetworkUtils clsNetworkUtils,
            clsGeneralFunction clsGeneralFunction,
            Email email,
            clsEncryption clsEncryption,
            FeatureHeadRepository featureHeadRepository, MessageRepository messageRepository)
        {
            _clsEncryption = clsEncryption;
            _clsGeneralFunction = clsGeneralFunction;
            _userRepository = new UserRoleRepository(clsNetworkUtils, clsGeneralFunction, email, clsEncryption, featureHeadRepository);
            _companyRepository = new CompanyRepository(clsEncryption);
            _messageRepository = new MessageRepository();
        }

        public override Task OnConnectedAsync()
        {
            var userId = Context.GetHttpContext()?.Request.Query["uId"].ToString();

            if (!string.IsNullOrWhiteSpace(userId))
            {
                ActiveConnections[userId] = Context.ConnectionId;
                Clients.All.SendAsync("UserOnline", userId);
            }

            return base.OnConnectedAsync();
        }

        public override Task OnDisconnectedAsync(Exception? exception)
        {
            var userId = Context.GetHttpContext()?.Request.Query["uId"].ToString();

            if (!string.IsNullOrWhiteSpace(userId))
            {
                ActiveConnections.Remove(userId);
                Clients.All.SendAsync("UserOffline", userId);
            }

            return base.OnDisconnectedAsync(exception);
        }

        public async Task<List<object>> GetAllUsers(string encUserId)
        {
            var users = new List<object>();
            UserFilter filter = new UserFilter();

            long userId = GetDefaultOneValue<long>(_clsEncryption.EncryptDecryptString(encUserId, "D"));
            var user = await _userRepository.GetUserByUserId(userId);
            int companyID = GetDefaultOneValue<int>(user.CompanyID);

            var usersList =  await _userRepository.GetUsers(companyID, filter);

            if (usersList.Users.Any())
            {
                foreach (var userDetail in usersList.Users.Where(x => !x.UserID.Equals(userId)))
                {
                    string id = GetDefaultOneValue<string>(_clsEncryption.EncryptDecryptString(userDetail.UserID.ToString(), "E"));
                    string avatarUrl = !string.IsNullOrWhiteSpace(userDetail?.UserPicture) &&
                        System.IO.File.Exists(userDetail.UserPicture) ? userDetail.UserPicture.ToLower() : "Assets/UserPicture/DefaultAvatar.png";

                    users.Add(new
                    {
                        id = id,
                        name = userDetail?.UserName ?? "Unknown",
                        avatarUrl = avatarUrl,
                        isOnline = ActiveConnections.ContainsKey(id),
                        isRead = false,
                        lastMessageTime = DateTime.UtcNow
                    });
                }
            }

            return users;
        }

        public async Task SendMessage(string toUserId, string message)
        {
            CFG_tblMessage messageModel = new CFG_tblMessage();

            var fromUserId = Context.GetHttpContext()?.Request.Query["uId"].ToString();
            var companyID = Context.GetHttpContext()?.Request.Query["cId"].ToString();
            int pCompanyID = GetDefaultOneValue<int>(_clsEncryption.EncryptDecryptString(companyID, "D"));

            string decryptedToUserId = _clsEncryption.EncryptDecryptString(toUserId, "D");

            messageModel.TranID = GetDefaultOneValue<long>(GetMaxID(TableNames.Messages.TableName, TableNames.Messages.PrimaryKey));
            messageModel.Type = "ChatMessage";
            messageModel.FeatureID = 0;
            messageModel.RefID = GetDefaultOneValue<long>(_clsEncryption.EncryptDecryptString(fromUserId, "D"));
            messageModel.RefNo = "";
            messageModel.Message = GetDefaultOneValue<string>(clsCompressionHelper.CompressString(message));
            messageModel.Recipient = decryptedToUserId;
            messageModel.Status = "P"; // Pending (Unread)
            messageModel.CompanyID = pCompanyID;

            int result = _messageRepository.InsertRow(messageModel);

            if (result > 0 && ActiveConnections.TryGetValue(toUserId, out var receiverConnectionId))
            {
                await Clients.Client(receiverConnectionId)
                    .SendAsync("ReceiveMessage", fromUserId, message);
            }
        }

        public async Task SendUnreadSummaryToClient(string userId, string companyId)
        {
            long pUserID = GetDefaultOneValue<long>(_clsEncryption.EncryptDecryptString(userId, "D"));
            int pCompanyID = GetDefaultOneValue<int>(_clsEncryption.EncryptDecryptString(companyId, "D"));

            var unreadMessages = _messageRepository.GetUnreadMessages(pUserID, pCompanyID); // implement this
            var groupedBySender = unreadMessages
                .GroupBy(m => m.RefID)
                .Select(g => new
                {
                    FromUserId = GetDefaultOneValue<string>(_clsEncryption.EncryptDecryptString(g.Key.ToString(), "E")),
                    Count = g.Count()
                });

            if (ActiveConnections.TryGetValue(userId, out var connectionId))
            {
                await Clients.Client(connectionId)
                    .SendAsync("ReceiveUnreadSummary", groupedBySender);
            }
        }

        public async Task MarkMessagesAsRead(string userId, string fromUserId)
        {
            long recipientId = GetDefaultOneValue<long>(_clsEncryption.EncryptDecryptString(userId, "D"));
            long senderId = GetDefaultOneValue<long>(_clsEncryption.EncryptDecryptString(fromUserId, "D"));

            _messageRepository.MarkMessagesAsRead(recipientId, senderId);

            // Optionally notify sender
            if (ActiveConnections.TryGetValue(fromUserId, out var senderConn))
            {
                await Clients.Client(senderConn).SendAsync("MessagesMarkedAsRead", userId);
            }
        }

        public async Task<List<object>> GetChatHistory(string companyId, string userId, string otherUserId)
        {
            List<object> messages = new List<object>();

            try
            {
                int pCompanyID = GetDefaultOneValue<int>(_clsEncryption.EncryptDecryptString(companyId, "D"));
                int pUserId = GetDefaultOneValue<int>(_clsEncryption.EncryptDecryptString(userId, "D"));
                int pOtherUserId = GetDefaultOneValue<int>(_clsEncryption.EncryptDecryptString(otherUserId, "D"));

                var result = _messageRepository.GetMessagesBetweenUsers(pCompanyID, pUserId, pOtherUserId);

                if (result != null && result.Count > 0)
                {
                    foreach (var item in result)
                    {
                        string refID = GetDefaultOneValue<string>(
                            _clsEncryption.EncryptDecryptString(item.RefID.ToString(), "E"));

                        string recipient = GetDefaultOneValue<string>(
                            _clsEncryption.EncryptDecryptString(item.Recipient.ToString(), "E"));

                        string message = GetDefaultOneValue<string>(
                            clsCompressionHelper.DecompressString(item.Message));

                        messages.Add(new
                        {
                            TranID = item.TranID,
                            Type = item.Type,
                            FeatureID = item.FeatureID,
                            RefID = refID,
                            Recipient = recipient,
                            RefNo = item.RefNo,
                            Message = message,
                            Status = item.Status,
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                // Optional: log error
                messages = new List<object>(); // Return empty on failure
            }

            return messages;
        }


        //public async Task SendMessage(string toUserId, string message)
        //{
        //    CFG_tblMessage messageModel = new CFG_tblMessage();

        //    var fromUserId = Context.GetHttpContext()?.Request.Query["uId"].ToString();
        //    var companyID = Context.GetHttpContext()?.Request.Query["cId"].ToString();
        //    int pCompanyID = GetDefaultOneValue<int>(_clsEncryption.EncryptDecryptString(companyID, "D"));

        //    if (ActiveConnections.TryGetValue(toUserId, out var receiverConnectionId))
        //    {
        //        toUserId = _clsEncryption.EncryptDecryptString(toUserId, "D");

        //        messageModel.TranID = GetDefaultOneValue<long>(GetMaxID(TableNames.Messages.TableName, TableNames.Messages.PrimaryKey));
        //        messageModel.Type = "ChatMessage";
        //        messageModel.FeatureID = 0;
        //        messageModel.RefID = GetDefaultOneValue<long>(_clsEncryption.EncryptDecryptString(fromUserId, "D"));
        //        messageModel.RefNo = "";
        //        messageModel.Message = GetDefaultOneValue<string>(clsCompressionHelper.CompressString(message));
        //        messageModel.Recipient = toUserId;
        //        messageModel.Status = "P";
        //        messageModel.CompanyID = pCompanyID;

        //        int result = _messageRepository.InsertRow(messageModel);

        //        if (result > 0)
        //        {
        //            await Clients.Client(receiverConnectionId)
        //            .SendAsync("ReceiveMessage", fromUserId, message);
        //        }
        //    }
        //}

        public async Task MarkAsRead(string fromUserId)
        {
            var toConnection = ActiveConnections.GetValueOrDefault(fromUserId);
            if (!string.IsNullOrWhiteSpace(toConnection))
            {
                await Clients.Client(toConnection).SendAsync("MessageRead", Context.ConnectionId);
            }
        }
    }

}
