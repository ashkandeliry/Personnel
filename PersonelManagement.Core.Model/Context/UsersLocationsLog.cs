using System;
using System.Collections.Generic;

namespace PersonelManagement.Core.Model.Context;

public partial class UsersLocationsLog
{
    public long Id { get; set; }

    public long RecordId { get; set; }

    public long UserId { get; set; }

    public string Title { get; set; } = null!;

    public int? CityId { get; set; }

    public string? Address { get; set; }

    public int? LocationTypeId { get; set; }

    public string? Lat { get; set; }

    public string? Lang { get; set; }

    public string? PostalCode { get; set; }

    public DateTime CreatedOnDate { get; set; }

    public long CreatedByUserId { get; set; }

    public long? LastModifiedByUserId { get; set; }

    public DateTime? LastModifiedOnDate { get; set; }

    public long? DeletedByUserId { get; set; }

    public DateTime? DeletedOnDate { get; set; }

    public byte RecordStatus { get; set; }

    public bool IsDelete { get; set; }
}
