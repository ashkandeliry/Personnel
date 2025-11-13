using HRBoxLibrary.Helper.Utilities;
using PersonelManagement.Core.Model.Context;
using PersonelManagement.Core.Model;
using Service.Core.DataSource;
using static Dapper.SqlMapper;
namespace PersonelManagement.Core.DataSource
{
    public interface IPendingUserRepository : IRepository<PendingUser>
    {
        Task<PendingUser?> GetByUsernameAsync(string username, CancellationToken cancellationToken);
    }
}

