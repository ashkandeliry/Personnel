using HRBoxLibrary.Helper.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Salary.Core.Model
{
    public class CreateUserTaxesVM
    {
        public int Code { get; set; }
        public string Name { get; set; } = null!;
        public string Phone { get; set; }
        public string Address { get; set; }
        public string Description { get; set; }
    }
    public class UpdateUserTaxesVM
    {
        public int Code { get; set; }
        public string Name { get; set; } = null!;
        public string Phone { get; set; }
        public string Address { get; set; }
        public string Description { get; set; }
    }
    public class UserTaxesDto
    {
        public Guid Id { get; set; }
        public int Code { get; set; }
        public string Name { get; set; } = null!;
        public string Phone { get; set; }
        public string Address { get; set; }
        public string Description { get; set; }
    }
    public class GetUserTaxesVM
    {
    }
}
