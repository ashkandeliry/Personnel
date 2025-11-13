using GetWay.Share.Model.Enums;
using HRBoxLibrary.Helper.Models;

namespace ProjectManagement.Core.Model
{



    public class UpdateTaskCheckListVM 
    {
        public string Item { get; set; }
        public bool Status { get; set; }
        public int? ExecutionTimeHour { get; set; }
        public int? ExecutionTimeMinut { get; set; }
        public Guid? AttachmentId { get; set; }
        public string Description { get; set; }
    }

    public class TaskCheckListDTO
    {
        public Guid Id { get; set; }
        public string ML_Item { get; set; }
        public bool Status { get; set; }
        public int? ExecutionTimeHour { get; set; }
        public int? ExecutionTimeMinut { get; set; }
        public string Attachment { get; set; }
        public string ML_Description { get; set; }
    }
    public class GetPagedListTaskCheckListVMVM 
    {
        public Guid TaskId { get; set; }
    }
}
    
    
    
    


