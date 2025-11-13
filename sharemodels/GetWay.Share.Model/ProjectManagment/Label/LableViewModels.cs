using HRBoxLibrary.Helper.Models;

namespace ProjectManagement.Core.Model
{
    public class CreateLabelVM 
    {

        public string ML_Title { get; set; } = null!;

    }


    public class UpdateLabelVM 
    {
        public string ML_Title { get; set; } = null!;
    }

    public class GetLabelVM
    {
        public Guid Id { get; set; }
    }
    public class GetPagedListLabelVM 
    {
        public int? Page_Index { get; set; }
        public int? Page_Size { get; set; }
    }
    public class LabelDTO
    {
        public Guid Id { get; set; }
        public string ML_Title { get; set; } = null!;
    }
}
