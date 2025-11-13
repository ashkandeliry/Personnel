namespace PersonelManagement.Core.Model;
public class UsersSocialMediaInsertInputVM
{
    public long UserId { get; set; }

    public int SocialMediaId { get; set; }

    public string Address { get; set; } = null!;
}