using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FormGenerator.Core.Model
{
    public class CreateFactorVM
    {
        public string Name { get; set; }
        public string FriendlyName { get; set; }
        public int Type { get; set; }
        public string GeneralComment { get; set; }
        public int OrganizationId { get; set; }
    }
    public class UpdateFactorVM
    {
        public string Name { get; set; }
        public string FriendlyName { get; set; }
        public int Type { get; set; }
        public string GeneralComment { get; set; }
        public int OrganizationId { get; set; }
    }
    public class GetFactorDto
    {
        public Guid Id { get; set; }
        public DateTime CreatedOnDate { get; set; }
        public int CreatedByUserId { get; set; }
        public DateTime? LastModifiedOnDate { get; set; }
        public int? LastModifiedByUserId { get; set; }
        public string Name { get; set; }
        public string FriendlyName { get; set; }
        public int? Type { get; set; }
        public string GeneralComment { get; set; }
    }

    public class GetFactorListVM
    {
        public int OrganizationId { get; set; }
    }

}
