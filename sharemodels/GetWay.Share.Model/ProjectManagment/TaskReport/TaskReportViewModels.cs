using GetWay.Share.Model.Enums;
using HRBoxLibrary.Helper.Models;

namespace ProjectManagement.Core.Model
{
    public class CreateTaskReportVM 
    {
        public Guid TaskId { get; set; }
        public int ProgressPercent { get; set; }
        public string Description { get; set; }
        public int TimeHour { get; set; }
        public int TimeMinute { get; set; }

    }

    public class UpdateManagerConfirmentionTaskReportVM
    {
        public Guid Id { get; set; }
        public bool Confirmed { get; set; }
    }

    public class UpdateTaskReportVM 
    {
        public Guid TaskId { get; set; }
        public int ProgressPercent { get; set; }
        public string Description { get; set; }
        public int TimeHour { get; set; }
        public int TimeMinute { get; set; }
    }

    public class GetTaskReportVM
    {
        public Guid Id { get; set; }
    }
    public class GetPagedListTaskReportVM 
    {
        public int? Page_Index { get; set; }
        public int? Page_Size { get; set; }
        public Guid TaskId { get; set; }
    }
    public class TaskReportDTO
    {
        public Guid Id { get; set; }
        public Guid TaskId { get; set; }
        public int ProgressPercent { get; set; }
        public string ML_Description { get; set; }
        public int TimeHour { get; set; }
        public int TimeMinute { get; set; }
        public bool Confirmed { get; set; }
    }
    public class TaskReportOnPersonnelListDTO
    {
        public int? FileId { get; set; }
        public string FullName { get; set; }
        public string OrganizationName { get; set; }
        public int Price { get; set; }
        public int ProgressPercent { get; set; }
        public ProjectManagmentStatus Status { get; set; }
        public string TaskTitle { get; set; }
        public string TaskType { get; set; }
    }
}
