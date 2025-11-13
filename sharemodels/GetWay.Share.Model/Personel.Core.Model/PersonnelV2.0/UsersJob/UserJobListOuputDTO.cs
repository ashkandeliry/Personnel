using System;
using System.Collections.Generic;

namespace PersonelManagement.Core.Model;

public class UserJobListOuputDTO
{
    public long Id { get; set; }    
    public string Title { get; set; } = null!;

    public string CompanyName { get; set; } = null!;
    public string Description { get; set; } = null!;

    public DateTime StartDate { get; set; }

    public string ProvinceName { get; set; } = "";


    public bool? IsApproved { get; set; }
    public bool? IsActiveYet { get; set; }
}
