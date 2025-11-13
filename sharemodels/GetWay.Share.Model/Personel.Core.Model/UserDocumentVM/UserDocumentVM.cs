using HRBoxLibrary.Helper.Models;

namespace GetWay.Share.Model.Personel.Core.Model;

public class CreateUserDocumentVM
{
    public Guid AttachmentId { get; set; }
    public int DocumentTypeId { get; set; }
}

public class UpdateUserDocumentVM
{
    public int Id { get; set; }
    public Guid AttachmentId { get; set; }
    public int DocumentTypeId { get; set; }
}
public class UserDocumentListVM
{
    public int? pageIndex { get; set; }
    public int? pageSize { get; set; }
}
public class UserDocumentDto
{
    public int Id { get; set; }
    public long UserId { get; set; }
    public string Username { get; set; }
    public string UserLastName { get; set; }
    public string CreationDate { get; set; }
    public string UpdateDate { get; set; }
}