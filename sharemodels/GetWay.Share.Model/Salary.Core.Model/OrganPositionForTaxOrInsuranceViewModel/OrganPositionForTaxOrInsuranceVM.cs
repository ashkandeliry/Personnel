using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Salary.Core.Model.Enums;

namespace Salary.Core.Model
{
    public class CreateOrganPositionForTaxOrInsuranceVM
    {
        public int? PositionId { get; set; }
        public int OrganId { get; set; }
        public BranchType BranchType { get; set; }
        public Guid BranchId { get; set; }

    }
    public class ChangeActiveOrganPositionForTaxOrInsuranceVM
    {
        public int? PositionId { get; set; }
        public int OrganId { get; set; }
        public BranchType BranchType { get; set; }
        public Guid DisabledBranchId { get; set; }
        public Guid NewBranchId { get; set; }
    }
    public class UpdateOrganPositionForTaxOrInsuranceVM
    {
        public int? PositionId { get; set; }
        public int OrganId { get; set; }
        public bool IsActive { get; set; }
        public BranchType BranchType { get; set; }
        public Guid BranchId { get; set; }
    }
    public class OrganPositionForTaxOrInsuranceDto
    {
        public Guid Id { get; set; }
        public int? PositionId { get; set; }
        public int OrganId { get; set; }
        public bool IsActive { get; set; }
        public BranchType BranchType { get; set; }
        public Guid BranchId { get; set; }
    }
    public class GetOrganPositionForTaxOrInsuranceVM
    {
        public BranchType? BranchType { get; set; }
    }
}
