using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlashBank.Domain.DTO
{
    public class ResultService
    {
        public bool success { get; set; } = false;
        public dynamic data { get; set; }
        public string messaje { get; set; }
        public string error { get; set; } = "";
        public string codError { get; set; }
    }
}
