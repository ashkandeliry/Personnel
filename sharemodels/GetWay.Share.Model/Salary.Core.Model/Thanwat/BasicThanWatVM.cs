using GetWay.Share.Model.Enums;
using HRBoxLibrary.Helper.Enum;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Salary.Core.Model
{
    public class BasicThanWatVM
    {
        public long UserId { get; set; }
        public int OrganId { get; set; }
        public int? JobId { get; set; }
        public int? PositionID { get; set; }
        public bool TimerMode { get; set; }
    }
}
