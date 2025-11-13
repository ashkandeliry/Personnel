using HRBoxLibrary.Helper.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Salary.Core.Model
{
    public class CreateSalaryLegalRulingCategoryVM
    {
        public string Name { get; set; } = null!;
        public string Code { get; set; } = null!;
        public Guid? ParrentId { get; set; }
        public Guid? TypeId { get; set; }
        public bool Status { get; set; }
        public int? OrganId { get; set; }
    }
    public class UpdateSalaryLegalRulingCategoryVM
    {
        public string Name { get; set; } = null!;
        public string Code { get; set; } = null!;
        public Guid? ParrentId { get; set; }
        public Guid? TypeId { get; set; }
        public bool Status { get; set; }
        public int? OrganId { get; set; }
    }
    public class SalaryLegalRulingCategoryDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;
        public string Code { get; set; } = null!;
        public Guid? ParrentId { get; set; }
        public Guid? TypeId { get; set; }
        public bool Status { get; set; }
        public int? OrganId { get; set; }
    }
    public class GetSalaryLegalRulingCategoryVM
    {
    }
}
