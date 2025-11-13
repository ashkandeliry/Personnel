using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace HRBoxLibrary.Helper.Models
{
    public class GatewayResultVM//: HttpStatusCodeVM
    {
        public string Data { get; set; }
        public bool IsSuccessed { get; set; } = false;
    }
}
