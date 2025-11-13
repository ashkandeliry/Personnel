using GetWay.Share.Model.Enums;
using HRBoxLibrary.Helper.Models;

namespace ProjectManagement.Core.Model
{
    public class CreateProjectVM
    {
        public string Name { get; set; }

        public string? Code { get; set; }
        public string? Color { get; set; }

        public bool IsActive { get; set; }

        public Guid? AttachmentId { get; set; }

        public DateTime? StartDate { get; set; }

        public DateTime? ExpireDate { get; set; }

        public string? Description { get; set; }

        public ProjectManagmentForceLevel ForceLevel { get; set; }

        public ProjectManagmentStatus Status { get; set; }

        public List<CreateProjectMemberForProjectCreateServiceVM> Members { get; set; }
    }


    public class UpdateProjectVM
    {
        public string? Code { get; set; }
        public string? Color { get; set; }

        public string Name { get; set; }

        public bool IsActive { get; set; }

        public Guid? AttachmentId { get; set; }

        public DateTime? StartDate { get; set; }

        public DateTime? ExpireDate { get; set; }

        public string? Description { get; set; }

        public ProjectManagmentForceLevel ForceLevel { get; set; }

        public ProjectManagmentStatus Status { get; set; }
    }

    public class GetProjectVM
    {
        public Guid Id { get; set; }
    }
    public class GetPagedListProjectVM 
    {
        public int? Page_Index { get; set; }
        public int? Page_Size { get; set; }
    }
    public class GetPagedListProjectFromanagersVM 
    {
        public int? Page_Index { get; set; }
        public int? Page_Size { get; set; }
        public string ProjetName { get; set; }
        public ProjectManagmentForceLevel ForceLevel { get; set; }
        public ProjectManagmentStatus Status { get; set; }
        public ProjectManagmentRole Role { get; set; }
    }

    public class ProjectProgressReportDTO
    {
        public List<ProjectProgressDetailReportDTO> Detail { get; set; }
        public List<ReportProjectsDTO> Projects { get; set; }

    }
    public class ReportProjectsDTO
    {
        public string Name { get; set; }
        public Guid id { get; set; }
    }
    public class ProjectProgressDetailReportDTO
    {
        public int Month { get; set; }
        public Guid ProjectId { get; set; }
        public int ProgressPercent { get; set; }
    }
    public class ProjectDTO
    {
        public Guid Id { get; set; }

        public string ML_Name { get; set; }

        public string? Code { get; set; }
        public string? Color { get; set; }

        public bool IsActive { get; set; }

        public long OrganId { get; set; }
        public int? PositionId { get; set; }
        public long UserId { get; set; }

        public Guid? ImageAttachmentId { get; set; }

        public DateTime CreationDate { get; set; }

        public DateTime? StartDate { get; set; }

        public DateTime? ExpireDate { get; set; }

        public string? ML_Description { get; set; }

        public ProjectManagmentForceLevel ForceLevel { get; set; }

        public ProjectManagmentStatus Status { get; set; }

        public int ProgressPercent { get; set; }
    }
}
