namespace PersonelManagement.Core.Model
{
    public class UpdateSkillRequestDto
    {
        public string Title { get; set; }
        public int? ParentSkillId { get; set; }
        public byte Level { get; set; }
    }
}
