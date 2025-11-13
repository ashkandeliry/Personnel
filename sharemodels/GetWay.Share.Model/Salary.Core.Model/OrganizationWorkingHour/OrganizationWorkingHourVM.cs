using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Salary.Core.Model
{
    public class OrganizationWorkingHourCreate
    {
        public int OrgId { get; set; }
        public int Year { get; set; }
        public int Month1Hour { get; set; }
        public int Month2Hour { get; set; }
        public int Month3Hour { get; set; }
        public int Month4Hour { get; set; }
        public int Month5Hour { get; set; }
        public int Month6Hour { get; set; }
        public int Month7Hour { get; set; }
        public int Month8Hour { get; set; }
        public int Month9Hour { get; set; }
        public int Month10Hour { get; set; }
        public int Month11Hour { get; set; }
        public int Month12Hour { get; set; }
    }

    public class OrganizationWorkingHourUpdate
    {
        public int OrgId { get; set; }
        public int Year { get; set; }
        public int Month1Hour { get; set; }
        public int Month2Hour { get; set; }
        public int Month3Hour { get; set; }
        public int Month4Hour { get; set; }
        public int Month5Hour { get; set; }
        public int Month6Hour { get; set; }
        public int Month7Hour { get; set; }
        public int Month8Hour { get; set; }
        public int Month9Hour { get; set; }
        public int Month10Hour { get; set; }
        public int Month11Hour { get; set; }
        public int Month12Hour { get; set; }
    }

    public class OrganizationWorkingHourDTO
    {
        public Guid Id { get; set; }
        public int OrgId { get; set; }
        public int Year { get; set; }
        public int Month1Hour { get; set; }
        public int Month2Hour { get; set; }
        public int Month3Hour { get; set; }
        public int Month4Hour { get; set; }
        public int Month5Hour { get; set; }
        public int Month6Hour { get; set; }
        public int Month7Hour { get; set; }
        public int Month8Hour { get; set; }
        public int Month9Hour { get; set; }
        public int Month10Hour { get; set; }
        public int Month11Hour { get; set; }
        public int Month12Hour { get; set; }
    }

    public class GetPagedListOrganizationWorkingHourVM
    {
        public int OrgId { get; set; }

    }
    public class GetListOrganizationWorkingHourVM
    {
        public int Year { get; set; }
        public int OrgId { get; set; }

    }

}
