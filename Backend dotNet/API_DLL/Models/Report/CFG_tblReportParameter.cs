using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MODELS_DLL.Models
{
    public class CFG_tblFeatureReportParam
    {
        public long ReportParamID { get; set; }
        public string ReportParamName { get; set; }
        public string ReportParamType { get; set; }
        public string ReportParamValue { get; set; }
        public string GlobalParamName { get; set; }
        public long FeatureID { get; set; }
        public long ParameterID { get; set; }
        public long PMID { get; set; }
        public string TableName { get; set; }
        public string ColumnName { get; set; }
        public string WhereClause { get; set; }

    }
}
