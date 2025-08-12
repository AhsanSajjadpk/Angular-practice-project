using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace MODELS_DLL.Models
{

    public class GeneralRequest
    {
        public int FeatureID { get; set; }
        public int CompanyID { get; set; }
        public DateTime Date { get; set; }
        public long? PRefID { get; set; }
        public long? DocumentTypeId { get; set; }
    }

    public class GetAccountPostingDTO
    {
        public long featureId { get; set; }
        public List<long> tranid { get; set; }
    }

    public class PostingDTO
    {
        public List<AccountPostingDTO> req { get; set; }
        public bool PostedTag { get; set; }
        public long FeatureID { get; set; }
    }

    public class UploadRequest
    {
        public long FeatureID { get; set; }
        public string TransactionID { get; set; }
        public IFormFile file { get; set; }
    }
    public class DeleteDocumentRequest
    {
        public long DocumentId { get; set; }
    }

    public class DeleteMultipleRequest
    {
        public List<long> Ids { get; set; }
    }

}
