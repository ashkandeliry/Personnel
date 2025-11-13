using GetWay.Share.Model.Enums;
using HRBoxLibrary.Helper.Models;

namespace ProjectManagement.Core.Model
{
    
    public class TaskLabelDTO
    {
        public Guid TaskId { get; set; }
       
    }
    public class GetPagedListTaskLabelVM
    {
        public int? Page_Index { get; set; }
        public int? Page_Size { get; set; }
        public string LabelName { get; set; } = null!;

    }
    public class TaskRelatedLabelDTO
    {
        public Guid Id { get; set; }
        public Guid? ProjectId { get; set; }
        public string ML_ProjectName { get; set; }
        public string ML_Titel { get; set; }
        public string ML_Description { get; set; }
        public ProjectManagmentForceLevel Priority { get; set; }
        public byte Coefficent { get; set; }
        public string StartDate { get; set; }
        public string ExpDate { get; set; }
        public int? StimateHur { get; set; }
        public int? StimateMin { get; set; }
        public bool ManagerConfirmentionNeed { get; set; }
        public string ML_ParrentTitle { get; set; }
        public ProjectManagmentStatus Status { get; set; }
        public long UserId { get; set; }
        public int? PositionId { get; set; }
        public int OrgId { get; set; }
        public int? ProgressPercent { get; set; }

        public List<CreateTaskCheckListVM> TaskCheckList { get; set; }

        public List<TaskReports> taskReports { get; set; }
    }
}
