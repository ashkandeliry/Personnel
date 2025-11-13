namespace PersonelManagement.Core.Model;
public class UsersSocialMediaUpdateInputVM
{
    public long UserId { get; set; }

    public int SocialMediaId { get; set; }

    public string Address { get; set; } = null!;
}