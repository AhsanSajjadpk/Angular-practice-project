using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL_DLL.General
{
    public class ApiResponse
    {
        public object? Data { get; set; }
        public string? Message { get; set; }
        public string? MessageStatus { get; set; }
        public int? StatusCode { get; set; }
    }
}
