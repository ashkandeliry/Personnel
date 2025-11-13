using GetWay.Share.Model.Enums;
using HRBoxLibrary.Helper.Models;

namespace ProjectManagement.Core.Model
{


    public class CreateRefrenceVM
    {
        public Guid TaskReportId { get; set; }

        public string? Title { get; set; }

        public string? Link { get; set; }

        public Guid? AttachmentId { get; set; }

        public string? Description { get; set; } = null;
    }
    public class UpdateRefrenceVM
    {

        public string? Title { get; set; }

        public string? Link { get; set; }

        public Guid? AttachmentId { get; set; }

        public string? Description { get; set; } = null;
    }

    public class RefrenceDTO
    {
        public Guid Id { get; set; }
        public string? ML_Title { get; set; }

        public string? Link { get; set; }

        public string? AttachmentPath { get; set; }

        public string? ML_Description { get; set; }
    }
  
}
    
    
    
    


