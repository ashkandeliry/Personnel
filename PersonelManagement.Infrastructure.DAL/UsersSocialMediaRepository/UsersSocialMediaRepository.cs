using HRBoxLibrary.Helper;
using HRBoxLibrary.Helper.Extensions;
using HRBoxLibrary.Helper.Utilities;
using Microsoft.EntityFrameworkCore;
using PersonelManagement.Core.DataSource;
using PersonelManagement.Core.Model.Context;
using Service.Infrastructure.DAL.Repositories;
namespace PersonelManagement.Infrastructure.DAL
{
    public class UsersSocialMediaRepository : Repository<UsersSocialMedium>, IUsersSocialMediaRepository
    {
        public UsersSocialMediaRepository(PersonnelDbv20Context dbContext, IRequestInfo requestInfo) : base(dbContext, requestInfo)
        {
        }
        public async Task<PagedResult<UsersSocialMedium>> List(int PageIndex, int Pagesize, CancellationToken cancellationToken)
        {
            int TotalCount = 0;
            TotalCount = await Table.Where(w => !w.IsDelete).CountAsync(cancellationToken);
            return await Table.Where(w => !w.IsDelete).GetPagedAsync(PageIndex, Pagesize, TotalCount, cancellationToken);
        }
        public async Task<List<UsersSocialMedium>> GetBySocialMediaId(long SocialMediaId, CancellationToken cancellationToken)
        {
            return await Table.Where(w => w.SocialMediaId == SocialMediaId && w.DeletedOnDate == null).ToListAsync(cancellationToken); 
        }
    }
}

