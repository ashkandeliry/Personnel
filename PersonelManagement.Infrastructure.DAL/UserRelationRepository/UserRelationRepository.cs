using HRBoxLibrary.Helper.Utilities;
using HRBoxLibrary.Helper.Extensions;
using HRBoxLibrary.Helper;
using Microsoft.EntityFrameworkCore;
using PersonelManagement.Core.DataSource;
using PersonelManagement.Core.Model;
using PersonelManagement.Core.Model.Context;
using Service.Infrastructure.DAL.Repositories;
using static Personel.Core.Model.Enums;
namespace PersonelManagement.Infrastructure.DAL
{
    public class UserRelationRepository : Repository<UserRelation>, IUserRelationRepository
    {
        public UserRelationRepository(PersonnelDbv20Context dbContext, IRequestInfo requestInfo) : base(dbContext, requestInfo)
        {
        }
        public async Task<PagedResult<UserRelation>> List(int PageIndex, int Pagesize, CancellationToken cancellationToken)
        {
            int TotalCount = 0;
            TotalCount = await Table.CountAsync(cancellationToken);
            return await Table.GetPagedAsync(PageIndex, Pagesize, TotalCount, cancellationToken);
        }
        public async Task<List<UserRelation>> GetChildren(long UserId, CancellationToken cancellationToken)
        {
            return await Table.Where(w => w.UserIdFirstSide == UserId && w.RelationType == (byte)UserRelationType.child).ToListAsync(cancellationToken);
        }

    }
}

