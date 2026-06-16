

using HRBoxLibrary.Helper;
using HRBoxLibrary.Helper.Extensions;
using HRBoxLibrary.Helper.Utilities;
using Microsoft.EntityFrameworkCore;
using PersonelManagement.Core.DataSource;
using PersonelManagement.Core.Model.Context;
using Service.Infrastructure.DAL.Repositories;
using System.Linq;

namespace PersonelManagement.Infrastructure.DAL
{
    public class PageRepository : Repository<Page>, IPageRepository
    {
        public PageRepository(PersonnelDbv20Context dbContext, IRequestInfo requestInfo) : base(dbContext, requestInfo)
        {
        }

        public async Task<PagedResult<Page>> List(int PageIndex, int Pagesize, CancellationToken cancellationToken)
        {
            int TotalCount = 0;
            TotalCount = await Table.Where(w => !w.IsDelete).CountAsync(cancellationToken);
            return await Table.Where(w => !w.IsDelete).GetPagedAsync(PageIndex, Pagesize, TotalCount, cancellationToken);
        }
        public async Task<List<Page>> GetByIds(List<long> ids, CancellationToken cancellationToken)
        {
            return await Table.Where(w => ids.Contains(w.Id) && w.DeletedOnDate == null).ToListAsync(cancellationToken);
        }
    }
}
