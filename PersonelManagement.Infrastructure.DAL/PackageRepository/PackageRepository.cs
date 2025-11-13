using HRBoxLibrary.Helper.Utilities;
using HRBoxLibrary.Helper.Extensions;
using Microsoft.EntityFrameworkCore;
using PersonelManagement.Core.DataSource;
using PersonelManagement.Core.Model;
using PersonelManagement.Core.Model.Context;
using HRBoxLibrary.Helper;
using Service.Infrastructure.DAL.Repositories;
namespace PersonelManagement.Infrastructure.DAL
{
    public class PackageRepository : Repository<Package>, IPackageRepository
    {
        public PackageRepository(PersonnelDbv20Context dbContext, IRequestInfo requestInfo) : base(dbContext, requestInfo)
        {
        }
        public async Task<PagedResult<Package>> List(int PageIndex, int Pagesize, CancellationToken cancellationToken)
        {
            int TotalCount = 0;
            TotalCount = await Table.CountAsync(cancellationToken);
            return await Table.GetPagedAsync(PageIndex, Pagesize, TotalCount, cancellationToken);
        }
        public async Task<List<Package>> ListByIds(List<long> ids, CancellationToken cancellationToken)
        {
            return await Table.Where(o => ids.Contains(o.Id)).ToListAsync(cancellationToken);
        }
    }
}

