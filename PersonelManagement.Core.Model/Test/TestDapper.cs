using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static PersonelManagement.Core.Model.Position.PositionDapper;

namespace PersonelManagement.Core.Model.Test
{

    public class Subsidy_List_Output_DTO
    {
        public int totalCount { get; set; }
        public List<Subsidy_Get_DTO> result { get; set; }
    }

    public class Subsidy_Get_DTO 
    {
        public int id { get; set; }
        public string description { get; set; }
        public decimal amount { get; set; }
        public int year { get; set; }
        public string letterNo { get; set; }
        public DateTime? letterDate { get; set; }
        public string letterApprover { get; set; }
    }

    public class Test_DTO
    {
        public int? year { get; set; }
        public int? provindceCode { get; set; }
        public int? positionCode { get; set; }
        public int? areaCode { get; set; }
    }

 
    public class Subsidy_List_Input_Model : Pagination_DTO
    {
        public long? id { get; set; }
        public int? year { get; set; }
        public int? provindceCode { get; set; }
        public int? positionCode { get; set; }
        public int? areaCode { get; set; }
    }

    public class Subsidy_Get_Model
    {
        public int id { get; set; }
        public string description { get; set; }
    }
    public class Subsidy_List_Model
    {
        public int totalCount { get; set; }
        public List<Subsidy_Get_Model> result { get; set; }

    }



}
