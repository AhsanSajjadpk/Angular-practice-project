using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MODELS_DLL.Models
{
    public partial class GEN_tblDocumentType
    {
        public long DocumentTypeID { get; set; }
        public string DocumentTypeCode { get; set; }
        public string DocumentType { get; set; }
        public long? FeatureID { get; set; }
        public long? VoucherTypeID { get; set; }
        [NotMapped]
        public string? VoucherType { get; set; }
        public string Description { get; set; }
        public long CompanyID { get; set; }
    }
    public class DocumentTypeFilter
    {
        public long? FeatureID { get; set; }
        public string? DocumentTypeCode { get; set; }
        public string? DocumentType { get; set; }
        public string? Description { get; set; }
        public string? VoucherType { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public bool? isCreateLog { get; set; }
    }
    public class DocumentTypeResult
    {
        public List<GEN_tblDocumentType> DocTypes { get; set; }
        public int TotalCount { get; set; }
    }
}
