namespace PersonelManagement.Core.Model;

public class DocumentInsertInputByCodeVM
{
    public int DocumentTypeCode { get; set; }
    public long UserId { get; set; }

    public Guid FileId { get; set; }
    public string? Title { get; set; }

}