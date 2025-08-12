using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Threading.Tasks;
using BL_DLL.AdminRepository;
using BL_DLL.General;
using BL_DLL.GeneralRepo;
using BL_DLL.UserRepo;
using ERP_BLL.Classes;
using Microsoft.AspNetCore.SignalR;

namespace CoreAngular.Server.SignalRHub
{
    public class UserSessionHub : Hub
    {
        public static Dictionary<string, string> ActiveConnections = new();
        public static Dictionary<long, HashSet<string>> CompanyActiveUsers = new();

        private static readonly Dictionary<string, (string ConnectionId, string SessionToken)> _activeUsers = new();

        private readonly UserRoleRepository _userRepository;
        private readonly clsGeneralFunction _clsGeneralFunction;
        private readonly clsEncryption _clsEncryption;
        private readonly CompanyRepository _companyRepository;

        private string CompanyWebsiteURL = "";
        private string SalesEmailAddess = "";
        private string MarketingEmailAddess = "";
        public string messageHtml = "";

        public UserSessionHub(
            UserRoleRepository userRoleRepository,
            clsNetworkUtils clsNetworkUtils,
            clsGeneralFunction clsGeneralFunction,
            Email email,
            clsEncryption clsEncryption,
            FeatureHeadRepository featureHeadRepository, IConfiguration configuration)
        {
            _clsEncryption = clsEncryption;
            _clsGeneralFunction = clsGeneralFunction;
            _userRepository = new UserRoleRepository(clsNetworkUtils, clsGeneralFunction, email, clsEncryption, featureHeadRepository);
            _companyRepository = new CompanyRepository(clsEncryption);

            CompanyWebsiteURL = configuration.GetValue<string>("AppSettings:CompanyWebsiteURL") ?? "";
            SalesEmailAddess = configuration.GetValue<string>("AppSettings:SalesEmailAddess") ?? "";
            MarketingEmailAddess = configuration.GetValue<string>("AppSettings:MarketingEmailAddess") ?? "";
            messageHtml = $@"<p>please contact our Sales & Marketing Department: <br> <b>Email:</b> <a href=""mailto:{SalesEmailAddess}"">{SalesEmailAddess}</a> - or - <a href=""mailto:{MarketingEmailAddess}"">{MarketingEmailAddess}</a><br>
                    <b>Website:</b> <a href=""{CompanyWebsiteURL}"">{CompanyWebsiteURL}</a></p>";
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            var userEntry = ActiveConnections.FirstOrDefault(x => x.Value == Context.ConnectionId);
            if (!string.IsNullOrWhiteSpace(userEntry.Key))
            {
                ActiveConnections.Remove(userEntry.Key);

                long userId = clsGeneralFunction.GetDefaultOneValue<long>(_clsEncryption.EncryptDecryptString(userEntry.Key, "D"));
                var user = await _userRepository.GetUserByUserId(userId);
                if (user != null)
                {
                    long companyId = user.CompanyID;
                    if (CompanyActiveUsers.TryGetValue(companyId, out var connectedUsers))
                    {
                        connectedUsers.Remove(userEntry.Key);

                        if (connectedUsers.Count == 0)
                        {
                            CompanyActiveUsers.Remove(companyId);
                        }
                    }
                }
            }

            await base.OnDisconnectedAsync(exception);
        }

        public async Task Register(string encUserId)
        {
            if (string.IsNullOrWhiteSpace(encUserId)) return;

            long userId = clsGeneralFunction.GetDefaultOneValue<long>(_clsEncryption.EncryptDecryptString(encUserId, "D"));
            var user = await _userRepository.GetUserByUserId(userId);
            if (user == null) return;

            long companyId = user.CompanyID;

            var company = await _companyRepository.GetCompany(companyId);
            if (company == null) return;

            long allowedUsers = clsGeneralFunction.GetDefaultOneValue<long>(company.UC);
            if (allowedUsers == 0)
            {
                await Clients.Client(Context.ConnectionId).SendAsync("RejectLogin", $@"<p>User Count Not Specified.</p> {messageHtml}");
                return;
            }

            if (!CompanyActiveUsers.TryGetValue(companyId, out var connectedUsers))
            {
                connectedUsers = new HashSet<string>();
                CompanyActiveUsers[companyId] = connectedUsers;
            }

            if (connectedUsers.Count >= allowedUsers)
            {
                await Clients.Client(Context.ConnectionId)
                    .SendAsync("RejectLogin", $@"<p>Maximum concurrent users reached.</p> {messageHtml}");
                return;
            }

            if (ActiveConnections.TryGetValue(encUserId, out var oldConnectionId))
            {
                if (oldConnectionId != Context.ConnectionId)
                {
                    await Clients.Client(oldConnectionId).SendAsync("ForceLogout");
                }
            }

            connectedUsers.Add(encUserId);
            ActiveConnections[encUserId] = Context.ConnectionId;
        }

        public Task<bool> CheckUserConnected(string encUserId)
        {
            bool isConnected = ActiveConnections.ContainsKey(encUserId);
            return Task.FromResult(isConnected);
        }

    }
}
