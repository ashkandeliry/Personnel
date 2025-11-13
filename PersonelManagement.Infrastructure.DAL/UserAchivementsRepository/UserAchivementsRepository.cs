using HRBoxLibrary.Helper;
using HRBoxLibrary.Helper.Extensions;
using HRBoxLibrary.Helper.Utilities;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using PersonelManagement.Core.DataSource;
using PersonelManagement.Core.Model.Context;
using Service.Infrastructure.DAL.Repositories;

namespace PersonelManagement.Infrastructure.DAL;

public class UserAchivementsRepository : Repository<UserAchivement>, IUserAchivementsRepository
{
    public UserAchivementsRepository(PersonnelDbv20Context dbContext, IHttpContextAccessor httpContextAccessor, IConfiguration configuration, IRequestInfo requestInfo) : base(dbContext, requestInfo)
    {
    }

    public async Task<PagedResult<UserAchivement>> ListAsync(int? page, int? pageSize, long userId, CancellationToken cancellationToken = default)
    {
        int TotalCount = 0;
        TotalCount = await Table.Where(w => w.UserId == userId && !w.IsDelete).CountAsync(cancellationToken);
        return await Table.Where(w => w.UserId == userId && !w.IsDelete).GetPagedAsync(page ?? 1, pageSize ?? 1, TotalCount, cancellationToken);

    }
}