using HRBoxLibrary.Helper.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Salary.Core.Model
{
    public class CreateSalaryLegalRulingTypeVM
    {
        public string Name { get; set; } = null!;
        public string Code { get; set; } = null!;
        public Guid? ParrentId { get; set; }
        public bool Status { get; set; }
        public int? OrganId { get; set; }

    }
    public class UpdateSalaryLegalRulingTypeVM
    {
        public string Code { get; set; } = null!;
        public string Name { get; set; } = null!;
        public bool Status { get; set; }
        public Guid? ParrentId { get; set; }
        public int? OrganId { get; set; }
    }
    public class SalaryLegalRulingTypeDto
    {
        public Guid Id { get; set; }
        public string Code { get; set; } = null!;
        public string Name { get; set; } = null!;
        public bool Status { get; set; }
        public DateTime CreationDate { get; set; }
        public Guid? ParrentId { get; set; }
        public int? OrganId { get; set; }
    }
    public class GetSalaryLegalRulingTypeVM
    {
    }
}
