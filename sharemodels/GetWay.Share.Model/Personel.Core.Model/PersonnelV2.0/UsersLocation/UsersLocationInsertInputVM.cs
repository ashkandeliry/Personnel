
using System.Collections.Generic;
using HRBoxLibrary.Helper.Models;

namespace PersonelManagement.Core.Model;

public class UsersLocationInsertInputVM 
{
    public long UserId { get; set; }

    public string Title { get; set; } = null!;

    public int? CityId { get; set; }

    public string? Address { get; set; }

    public int? LocationTypeId { get; set; }

    public string? Lat { get; set; }

    public string? Lang { get; set; }

    public string? PostalCode { get; set; }

}
