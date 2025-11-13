using HRBoxLibrary.Helper.Models;
using Newtonsoft.Json;

namespace Salary.Core.Model
{
    public class CreateSalaryCostItemVM
    {
        public string Name { get; set; }
        public int? RelatedSubOrgId { get; set; }
        public string? Code { get; set; }
        public int? DepartmentId { get; set; }
        public string? Description { get; set; }
    }
    public class UpdateSalaryCostItemVM
    {
        public string Name { get; set; }
        public int? RelatedSubOrgId { get; set; }
        public string? Code { get; set; }
        public int? DepartmentId { get; set; }
        public string? Description { get; set; }
    }
    public class SalaryCostItemDto
    {
        public Guid Id { get; set; }
        public int OrganizationId { get; set; }
        public string? Name { get; set; }
        public int? RelatedSubOrgId { get; set; }
        public DateTime CreatedOnDate { get; set; }
        public DateTime LastModifiedOnDate { get; set; }
        public long CreatedByUserId { get; set; }
        public long LastModifiedByUserId { get; set; }
        public string? Code { get; set; }
        public int? DepartmentId { get; set; }
        public string? Description { get; set; }
    }
    public class GetPagedListSalaryCostItemVM
    {

    }
}
