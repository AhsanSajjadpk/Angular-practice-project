using System.ComponentModel;
using Microsoft.Extensions.Configuration;
using static BL_DLL.General.Email;
namespace BL_DLL.General
{
    public class LicenseValidator
    {
        private readonly IConfiguration _configuration;

        private readonly clsNetworkUtils _netUtils;
        //public LicenseValidator(IConfiguration configuration,  clsNetworkUtils netUtils)
        //{
        //    _configuration = configuration;       
        //    _netUtils = netUtils;
        //}
        private readonly LicenseSetting _license;

        public LicenseValidator(LicenseSetting license,clsNetworkUtils networkUtils)
        {
            _license = license;
            _netUtils = networkUtils;
        }

        public string ValidateID()
        {
            string identificationID = string.Empty;
            string licenseKey = string.Empty;

            try
            {
                identificationID = _license.IdentificationID;
                licenseKey = _license.LicenseKey;
            }
            catch (Exception)
            {
                // Optional: log error
            }
            //_netUtils. GetDecryptKEy();
            if (string.IsNullOrEmpty(identificationID) || string.IsNullOrEmpty(licenseKey))
            {
                return _netUtils.GenerateIdentificationID(_netUtils.GetID(), "utO7SleIShYq3+PdAo0nnEevd5/3gCEaYSKzfRQQsAM=");                
            }
            
            //string id = _netUtils.GenerateLisence();
            else
            {
                string tempLicKey = _netUtils.GenerateIdentificationID(identificationID, "utO7SleIShYq3+PdAo0nnEevd5/3gCEaYSKzfRQQsAM=");
                if (licenseKey != tempLicKey)
                {
                    return "Invalid License key";
                }
                else
                {
                    return "Verified";
                }
            }
            
        }
        public class LicenseSetting
        {
            public string IdentificationID { get; set; }
            public string LicenseKey { get; set; }
        }


    }

}