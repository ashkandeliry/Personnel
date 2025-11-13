using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace PersonelManagement.Core.Model.Context;

public partial class UserJob
{
    public int Id { get; set; }

    public long UserId { get; set; }

    public string Title { get; set; } = null!;

    public string CompanyName { get; set; } = null!;

    public DateTime StartDate { get; set; }
    public decimal Salary { get; set; }

    public string Industry { get; set; } = null!;

    public bool IsActiveYet { get; set; }

    public Guid? WorkSampleFileId { get; set; }

    public string Province { get; set; } = null!;

    public string JobGroup { get; set; } = null!;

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
    public bool? IsApproved { get; set; }


    public virtual User User { get; set; } = null!;
}
