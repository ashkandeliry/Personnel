
using System.Collections.Generic;
using HRBoxLibrary.Helper.Models;

namespace PersonelManagement.Core.Model;

public class OrganizationLocationUpdateInputVM 
{
    public int OrganizationId { get; set; }

    public Guid? AttachmentId { get; set; }

    public string Title { get; set; } = null!;

    public string? Url { get; set; }

    public int? CityId { get; set; }

    public string? ManagerName { get; set; }

    public string? Address { get; set; }

    public string? Description { get; set; }

    public string? Lat { get; set; }

    public string? Lang { get; set; }

}
