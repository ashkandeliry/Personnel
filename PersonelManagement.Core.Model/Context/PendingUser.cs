using System;
using System.Collections.Generic;

namespace PersonelManagement.Core.Model.Context;

public partial class PendingUser
{
    public string? Username { get; set; }

    public string? UserData { get; set; }

    public DateTime? ExpireDate { get; set; }

    public string? OtpCode { get; set; }
}
