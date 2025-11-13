using GetWay.Share.Model.Enums;
using HRBoxLibrary.Helper.Models;

namespace ProjectManagement.Core.Model
{
    public class CreateProjectMemberForProjectCreateServiceVM
    {
        public long UserId { get; set; }
        public int? PositionId { get; set; }
        public int OrgId { get; set; }
        public ProjectManagmentRole Role { get; set; }
    }
    
    public class CreateProjectMemberVM
    {
        public Guid ProjectId { get; set; }
        public long UserId { get; set; }
        public int? PositionId { get; set; }
        public int OrgId { get; set; }
        public ProjectManagmentRole Role { get; set; }
    }


    public class UpdateProjectMemberVM
    {
        public Guid ProjectId { get; set; }
        //public string? NationalCode { get; set; }
        public ProjectManagmentRole? Role { get; set; }
        public long UserId { get; set; }
        public int? PositionId { get; set; }
        public int OrgId { get; set; }
    }

    public class GetProjectMemberVM
    {
        public long UserId { get; set; }
        public int? PositionId { get; set; }
        public int OrgId { get; set; }
    }
    public class GetPagedListProjectMemberVM 
    {
        public int? Page_Index { get; set; }
        public int? Page_Size { get; set; }
        public Guid ProjectId { get; set; }
    }
    
    public class ProjectMemberDTO
    {
        public Guid Id { get; set; }
        public string ML_ProjectName { get; set; }
        public Guid ProjectId { get; set; }
        public string Role { get; set; }
        public ProjectManagmentRole RoleCode { get; set; }
        public long UserId { get; set; }
        public int? PositionId { get; set; }

        public int OrgId { get; set; }
    }
   
}
