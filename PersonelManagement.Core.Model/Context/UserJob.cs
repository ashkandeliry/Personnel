using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace PersonelManagement.Core.Model.Context;

public partial class UserJob
{
    public long Id { get; set; }

    public long UserId { get; set; }

    public string Title { get; set; } = null!;

    public string CompanyName { get; set; } = null!;

    public DateTime StartDate { get; set; }
    public decimal Salary { get; set; }

    public long IndustryId { get; set; } 

    public bool IsActiveYet { get; set; }

    public Guid? WorkSampleFileId { get; set; }

    public long ProvinceId { get; set; } 

    public long JobGroupId { get; set; } 

    public bool IsFullTime { get; set; }

    public string? Description { get; set; }

    public DateTime CreatedOnDate { get; set; }

    public long CreatedByUserId { get; set; }

    public long? LastModifiedByUserId { get; set; }

    public DateTime? LastModifiedOnDate { get; set; }

    public long? DeletedByUserId { get; set; }

    public DateTime? DeletedOnDate { get; set; }

    public bool IsDelete { get; set; }

    public long? JobId { get; set; }
    public int? WorkType { get; set; }

    public bool? IsApproved { get; set; }

    public byte RecordStatus { get; set; }

    public virtual User User { get; set; } = null!;
}
