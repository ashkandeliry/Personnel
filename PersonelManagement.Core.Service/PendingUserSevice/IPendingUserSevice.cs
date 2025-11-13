using HRBoxLibrary.Helper.Utilities;
using HRBoxLibrary.Helper.Models;
using Service.Core.Service;
using PersonelManagement.Core.Model;
using PersonelManagement.Core.Model.Context;
using HRBoxLibrary.Helper.Enum;
namespace PersonelManagement.Core.Service
{
    public interface IPendingUserSevice : IService<PendingUser, PendingUser, BoolResult, PendingUser, BoolResult, object, BoolResult, object, PendingUser, PendingUser, PendingUser>
    {
        public Task<PendingUser?> GetByUserName(string username, CancellationToken cancellationToken);
    }
}

