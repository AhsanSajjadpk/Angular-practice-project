using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MODELS_DLL.Models
{
    public class CFG_tblChartDetail
    {
        public long FeatureID { get; set; }
        public string ChartType { get; set; }
        public string Title { get; set; }
        public string SubTitle { get; set; }
        public string IndexAxis { get; set; }
        public string Legends { get; set; }
        public bool Responsive { get; set; }
        public int AnimationDuration { get; set; }
        public bool MaintainAspectRatio { get; set; }
        public string XAxisCaption { get; set; }
        public string YAxisCaption { get; set; }
        public bool XAxisGridlines { get; set; }
        public bool YAxisGridlines { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }
        public int PaddingLeft { get; set; }
        public int PaddingRight { get; set; }
        public int PaddingTop { get; set; }
        public int PaddingBottom { get; set; }
        public string ColorScheme { get; set; }
    }
}
