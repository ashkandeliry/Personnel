using HRBoxLibrary.Helper.Utilities;
using PersonelManagement.Core.Model.Context;
using Service.Core.DataSource;

namespace PersonelManagement.Core.DataSource;

public interface IUserAchivementsRepository : IRepository<UserAchivement>
{
    Task<PagedResult<UserAchivement>> ListAsync(int? page, int? pageSize,long userId,CancellationToken cancellationToken);
}