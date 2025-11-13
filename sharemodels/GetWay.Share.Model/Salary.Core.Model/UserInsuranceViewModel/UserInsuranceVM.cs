using HRBoxLibrary.Helper.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Salary.Core.Model
{
    public class CreateUserInsuranceVM
    {
        
        public string Name { get; set; } = null!;
        
        public int Code { get; set; }
        
        public string NationalCode { get; set; } = null!;
        
        public int? ProvinceCode { get; set; }
        
        public int? CityCode { get; set; }
        
        public string? Address { get; set; }
        
        public string? AgentName { get; set; }
        
        public string? AgentNationlCode { get; set; }
        
        public int InsuranceCode { get; set; }
    }
    public class UpdateUserInsuranceVM
    {
        
        public string Name { get; set; } = null!;
        
        public int Code { get; set; }
        
        public string NationalCode { get; set; } = null!;
        
        public int? ProvinceCode { get; set; }
        
        public int? CityCode { get; set; }
        
        public string? Address { get; set; }
        
        public string? AgentName { get; set; }
        
        public string? AgentNationlCode { get; set; }
        
        public int InsuranceCode { get; set; }
    }
    public class UserInsuranceDto
    {
        public Guid Id { get; set; }
        
        public string Name { get; set; } = null!;
        
        public int Code { get; set; }
        
        public string NationalCode { get; set; } = null!;
        
        public int? ProvinceCode { get; set; }
        
        public int? CityCode { get; set; }
        
        public string? Address { get; set; }
        
        public string? AgentName { get; set; }
        
        public string? AgentNationlCode { get; set; }
        
        public int InsuranceCode { get; set; }
    }
    public class GetUserInsuranceVM
    {
    }
}
