using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MODELS_DLL.Models
{
    public class EncryptionSettings
    {
        public string AesPassKey { get; set; }
        public string AesPassIV { get; set; }
        public string AesStringKey { get; set; }
        public string AesStringIV { get; set; }
        public string AesQSKey { get; set; }
        public string AesQSIV { get; set; }
    }
}
