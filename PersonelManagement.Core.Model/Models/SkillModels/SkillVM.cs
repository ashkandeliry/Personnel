using PersonelManagement.Core.Model.Models.CommonModels;

namespace PersonelManagement.Core.Model.Models.SkillModels
{
    public class SkillVM : AuditFieldsVM
    {
        public int Id { get; set; }
        public int ParentSkillId { get; set; }
        public byte SkillType { get; set; }
        public string Title { get; set; }
    }


    public class SkillDTO: AuditFieldsVM
    {
        public int Id { get; set; }
        public int ParentSkillId { get; set; }
        public byte SkillType { get; set; }
        public string Title { get; set; }
    }

    public class Skill_List_Input_Model : PaginationVM
    {
        public int? parentId { get; set; }
        public byte? Type { get; set; }
    }
    public class Skill_List_Model
    {
        public int totalCount { get; set; }
        public List<SkillVM> result { get; set; }

    }

}
