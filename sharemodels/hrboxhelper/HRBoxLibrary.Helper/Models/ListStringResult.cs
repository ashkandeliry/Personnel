using System;
using System.Collections.Generic;
using System.Text;

namespace HRBoxLibrary.Helper.Models
{
    public class ListStringResult
    {
        public bool Result { get; set; }

        public List<string> Data { get; set; }

        public string Message { get; set; }
    }
}
