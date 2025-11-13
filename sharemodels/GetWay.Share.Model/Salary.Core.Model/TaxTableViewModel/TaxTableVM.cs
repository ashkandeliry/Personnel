using HRBoxLibrary.Helper.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Salary.Core.Model
{
    public class CreateTaxTableVM
    {
        public decimal FromPrice { get; set; }
        public decimal ToPrice { get; set; }
        public int ApplyPercent { get; set; }
        public int TaxYear { get; set; }
        public int OrganId { get; set; }
        public DateTime FromDate { get; set; }
    }
    public class GetByOrgIdAndYearVM
    {
        public decimal payment { get; set; }
        public int OrgId { get; set; }
        public int Year { get; set; }
    }
    public class GetByYearVM
    {
        public int Year { get; set; }
    }

    public class UpdateTaxTableVM
    {
        public decimal FromPrice { get; set; }
        public decimal ToPrice { get; set; }
        public int ApplyPercent { get; set; }
        public int TaxYear { get; set; }
        public int OrganId { get; set; }
        public DateTime FromDate { get; set; }

    }
    public class TaxTableDto
    {
        public Guid Id { get; set; }
        public decimal FromPrice { get; set; }
        public decimal ToPrice { get; set; }
        public decimal DefrenceFrom_To { get; set; }
        public int ApplyPercent { get; set; }
        public decimal AppliedPercent { get; set; }
        public int OrganId { get; set; }
        public DateTime FromDate { get; set; }
        public int TaxYear { get; set; }
    }
    public class GetTaxTableVM
    {
    }
}
