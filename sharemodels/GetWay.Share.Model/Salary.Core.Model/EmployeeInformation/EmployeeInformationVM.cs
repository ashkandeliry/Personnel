using Newtonsoft.Json;

namespace GetWay.Share.Model.Salary.Core.Model
{
    public class EmployeeInformationDTO
    {
        public long UserId { get; set; }
        public long FullName { get; set; }
        //[JsonProperty("FullName")]
        //public long FullName { get; set; }
    }
}
