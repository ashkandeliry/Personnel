using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRBoxLibrary.Helper
{
    public interface IRequestInfo
    {
        int UserId { get; }

        int OrganizationId { get; }

        int PositionId { get; }

        DateTime ModifyDate { get; }
    }
}
