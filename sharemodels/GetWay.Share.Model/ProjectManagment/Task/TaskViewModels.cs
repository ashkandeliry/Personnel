using GetWay.Share.Model.Enums;
using HRBoxLibrary.Helper.Models;

namespace ProjectManagement.Core.Model
{
    public class CreateTaskVM
    {
        public Guid? ProjectId { get; set; }
        public string Titel { get; set; }
        public string? Color { get; set; }
        public string Description { get; set; }
        public byte Priority { get; set; }
        public byte Coefficent { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime ExpDate { get; set; }
        public int StimateHur { get; set; }
        public int StimateMin { get; set; }
        public bool ManagerConfirmentionNeed { get; set; }
        public Guid? ParrentId { get; set; }
        public ProjectManagmentStatus Status { get; set; }
        public ProjectManagmentRelatedTasksStatus RelatedTasksStatus { get; set; }

        public List<CreateTaskCheckListVM>? TaskCheckList { get; set; }
        public List<Guid>? Labels { get; set; }
        public Guid? AttachmentId { get; set; }
    }
    public class CreateTaskCheckListVM 
    {
        public Guid? TaskId { get; set; }
        public string ML_Item { get; set; }
        public bool Status { get; set; }
        public int? ExecutionTimeHour { get; set; }
        public int? ExecutionTimeMinut { get; set; }
        public Guid? AttachmentId { get; set; }
        public string ML_Description { get; set; }
       
    }


    public class UpdateTaskVM 
    {
        public Guid Id { get; set; }
        public Guid? ProjectId { get; set; }

        public string? Color { get; set; }
        public string Titel { get; set; }
        public string Description { get; set; }
        public byte? Priority { get; set; }
        public byte? Coefficent { get; set; }
        public string StartDate { get; set; }
        public string ExpDate { get; set; }
        public int? StimateHur { get; set; }
        public int? StimateMin { get; set; }
        public int? ProgressPercent { get; set; }
        public bool ManagerConfirmentionNeed { get; set; }
        public Guid? ParrentId { get; set; }
        public ProjectManagmentStatus Status { get; set; }
        public ProjectManagmentRelatedTasksStatus RelatedTasksStatus { get; set; }
        public Guid? AttachmentId { get; set; }
    }

    public class GetTaskVM 
    {
        public Guid Id { get; set; }
    }
    public class FunctorsTaskListVM 
    {
        public int? Page_Index { get; set; }
        public int? Page_Size { get; set; }
        public Guid ProjectId { get; set; }
        public ProjectManagmentStatus? status { get; set; }
    }
    public class GetPagedListTaskVM 
    {
        public int? Page_Index { get; set; }
        public int? Page_Size { get; set; }
        public Guid? ProjectId { get; set; }
    }
    
    public class TaskByDateDTO
    {
        public Guid Id { get; set; }
        public Guid? ProjectId { get; set; }
        public string? Color { get; set; }
        public string ML_ProjectName { get; set; }
        public string ML_Titel { get; set; }
        public string ML_Description { get; set; }
        public ProjectManagmentForceLevel Priority { get; set; }
        public byte Coefficent { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? ExpDate { get; set; }
        public int? StimateHur { get; set; }
        public int? StimateMin { get; set; }
        public bool ManagerConfirmentionNeed { get; set; }
        public string ML_ParrentTitle { get; set; }
        public ProjectManagmentStatus Status { get; set; }
        public long UserId { get; set; }
        public int? PositionId { get; set; }
        public int OrgId { get; set; }
        public ProjectManagmentRelatedTasksStatus RelatedTasksStatus { get; set; }
        public string RelatedTasksStatusStr { get; set; }
        public Guid? AttachmentId { get; set; }
    }
    public class TaskDTO
    {
        public Guid Id { get; set; }
        public Guid? ProjectId { get; set; }
        public string? Color { get; set; }
        public string ML_ProjectName { get; set; }
        public string ML_Titel { get; set; }
        public string ML_Description { get; set; }
        public ProjectManagmentForceLevel Priority { get; set; }
        public byte Coefficent { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? ExpDate { get; set; }
        public int? StimateHur { get; set; }
        public int? StimateMin { get; set; }
        public bool ManagerConfirmentionNeed { get; set; }
        public string ML_ParrentTitle { get; set; }
        public ProjectManagmentStatus Status { get; set; }
        public long UserId { get; set; }
        public int? PositionId { get; set; }
        public int OrgId { get; set; }
        public ProjectManagmentRelatedTasksStatus RelatedTasksStatus { get; set; }
        public string RelatedTasksStatusStr { get; set; }
        public Guid? AttachmentId { get; set; }

        public List<CreateTaskCheckListVM> TaskCheckList { get; set; }

        public List<TaskReports> taskReports { get; set; }
    }
    
    public class ListTaskDTO
    {
        public Guid Id { get; set; }
        public Guid? ProjectId { get; set; }
        public string? Color { get; set; }
        public string? FunctorName { get; set; }
        public string? FunctorJobName { get; set; }
        public string? ML_ProjectName { get; set; }
        public string? ML_Titel { get; set; }
        public string? ML_Description { get; set; }
        public ProjectManagmentForceLevel Priority { get; set; }
        public byte Coefficent { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? ExpDate { get; set; }
        public int? StimateHur { get; set; }
        public int? StimateMin { get; set; }
        public int? ProgressPercent { get; set; }
        public bool ManagerConfirmentionNeed { get; set; }
        public string ML_ParrentTitle { get; set; }
        public ProjectManagmentStatus Status { get; set; }
        public long UserId { get; set; }
        public int? PositionId { get; set; }
        public int OrgId { get; set; }
        public List<Guid> TasksForLabel { get; set; }
        public ProjectManagmentRelatedTasksStatus RelatedTasksStatus { get; set; }
        public string RelatedTasksStatusStr { get; set; }
        public Guid? AttachmentId { get; set; }
    }

    public class TaskReports
    {
        public int ProgressPercent { get; set; }
        public string ML_Description { get; set; }
        public bool Confirmed { get; set; }
        public int TimeHour { get; set; }
        public int TimeMinute { get; set; }
        public long UserId { get; set; }
        public int? PositionId { get; set; }
        public int OrgId { get; set; }
        public List<ReportRefrence> reportRefrences { get; set; }
    }

    public class ReportRefrence
    {
        public string ML_Title { get; set; }
        public string Link { get; set; }
        public Guid? AttachmentId { get; set; }
        public string ML_Description { get; set; }
    }
}
