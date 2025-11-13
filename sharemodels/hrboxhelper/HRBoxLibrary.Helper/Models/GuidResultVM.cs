using System;
using System.Collections.Generic;
using System.Text;

namespace HRBoxLibrary.Helper.Models
{
    public class GuidResult
    {
        public bool Success { get; set; }
        public Guid Data { get; set; }

        public string? Message { get; set; }
    }
}
