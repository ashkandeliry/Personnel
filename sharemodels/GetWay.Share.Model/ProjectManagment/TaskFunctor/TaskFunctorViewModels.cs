using GetWay.Share.Model.Enums;
using HRBoxLibrary.Helper.Models;

namespace ProjectManagement.Core.Model
{
    public class CreateTaskFunctorVM //: MultiLanguageVM
    {
        public Guid TaskId { get; set; }

        public long UserId { get; set; }

        public int OrgId { get; set; }

        public int? PositionId { get; set; }

    }


    public class UpdateTaskFunctorVM //: MultiLanguageVM
    {
        public Guid TaskId { get; set; }

        public long UserId { get; set; }

        public int OrgId { get; set; }

        public int? PositionId { get; set; }
    }

    public class GetTaskFunctorVM
    {
        public Guid Id { get; set; }
    }
    public class GetPagedListTaskFunctorVM //: MultiLanguageVM
    {
        public int? Page_Index { get; set; }
        public int? Page_Size { get; set; }
        public Guid TaskId { get; set; }
    }
    public class TaskFunctorDTO
    {
        public Guid Id { get; set; }
        public Guid TaskId { get; set; }

        public long UserId { get; set; }

        public int OrgId { get; set; }

        public int? PositionId { get; set; }
    }
}
