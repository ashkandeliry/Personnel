using HRBoxLibrary.Helper.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Salary.Core.Model.Enums;

namespace Salary.Core.Model
{
    public class ThanwatVM
    {
        public DateTime fromDate { get; set; }
        
        public DateTime toDate { get; set; }
        
        public List<ThanwatInput> Users { get; set; }
    }
    
    public class ThanwatDTO
    {
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public long UserId { get; set; }
        public int? PositionId { get; set; }
        public int OrganId { get; set; }
        public decimal Price { get; set; }
    }
    public class ThanwatInput
    {
        public int UserId { get; set; }
        public int PositionId { get; set; }
        public int? JobId { get; set; }
        public int OrganId { get; set; }
    }

    public class ThanwatResult
    {
        public bool Data { get; set; }
        public int UserId { get; set;}
        public string Message { get; set; }
    }
}
