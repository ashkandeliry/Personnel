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

public class UserHealthRepository : Repository<UserHealthRecord>, IUsersHealthRepository
{
    public UserHealthRepository(PersonnelDbv20Context dbContext, IHttpContextAccessor httpContextAccessor, IConfiguration configuration, IRequestInfo requestInfo) : base(dbContext, requestInfo)
    {
    }

    public async Task<PagedResult<UserHealthRecord>> ListAsync(int PageIndex, int Pagesize, long UserId, CancellationToken cancellationToken = default)
    {
        int TotalCount = 0;
        TotalCount = await Table.Where(w => w.UserId == UserId && !w.IsDelete).Include(i => i.User).CountAsync(cancellationToken);
        return await Table.Where(w => w.UserId == UserId && !w.IsDelete).Include(i => i.User).GetPagedAsync(PageIndex, Pagesize , TotalCount, cancellationToken);

    }
}