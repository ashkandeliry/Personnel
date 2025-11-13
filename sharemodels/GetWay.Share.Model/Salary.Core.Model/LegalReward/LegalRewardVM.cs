
namespace Salary.Core.Model
{
    public class LegalRewardVM
    {
        public int Year { get; set; }
        public List<LegalRewardInput> Users { get; set; }
    }
    
    public class LegalRewardDTO
    {
        public int Year { get; set; }
        public long UserId { get; set; }
        public int? PositionId { get; set; }
        public int OrganId { get; set; }
        public decimal Price { get; set; }
    }
    public class LegalRewardInput
    {
        public int UserId { get; set; }
        public int PositionId { get; set; }
        public int? JobId { get; set; }
        public int OrganId { get; set; }
    }

    public class LegalRewardResult
    {
        public bool Data { get; set; }
        public int UserId { get; set;}
        public string Message { get; set; }
    }
}
