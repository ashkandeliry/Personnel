using PersonelManagement.Core.Model.Models.CommonModels;

namespace PersonelManagement.Core.Model.Models.SkillModels
{
    public class UserSkillVM : AuditFieldsVM
    {
        public int Id { get; set; }
        public long UserId { get; set; }
        public byte Type { get; set; }
        public int SkillId { get; set; }
        public string Title{ get; set; }
    }


    public class UserSkillDTO: AuditFieldsVM
    {
        public int Id { get; set; }
        public long UserId { get; set; }
        public int SkillId { get; set; }
        public byte Type { get; set; }
        public string Title { get; set; }

    }

    public class UserSkill_List_Input_Model //: PaginationVM
    {
        public byte? Type { get; set; }
        public long? UserId { get; set; }
    }


    public class UserSkill_List_Input_Dal_Model : PaginationVM
    {
        public byte? Type { get; set; }
        public long? UserId { get; set; }
    }
    public class UserSkill_List_Model
    {
        public int totalCount { get; set; }
        public List<UserSkillVM> result { get; set; }

    }

}
