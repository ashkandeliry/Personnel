using HRBoxLibrary.Helper.Utilities;
using HRBoxLibrary.Helper.Extensions;
using HRBoxLibrary.Helper;
using Microsoft.EntityFrameworkCore;
using PersonelManagement.Core.DataSource;
using PersonelManagement.Core.Model;
using PersonelManagement.Core.Model.Context;
using Service.Infrastructure.DAL.Repositories;
namespace PersonelManagement.Infrastructure.DAL
{
    public class UsersSatisfactionRepository : Repository<UsersSatisfaction>, IUsersSatisfactionRepository
    {
        public UsersSatisfactionRepository(PersonnelDbv20Context dbContext, IRequestInfo requestInfo) : base(dbContext, requestInfo)
        {
        }
        public async Task<PagedResult<UsersSatisfaction>> List(int PageIndex, int Pagesize, CancellationToken cancellationToken)
        {
            int TotalCount = 0;
            TotalCount = await Table.CountAsync(cancellationToken);
            return await Table.GetPagedAsync(PageIndex, Pagesize, TotalCount, cancellationToken);
        }

        public async Task<List<UsersSatisfaction>> List(int year, int month, int? userId, CancellationToken cancellationToken)
        {
            if (userId == null)
                return await Table.Where(w => w.CreatedOnDate.Year == year && w.CreatedOnDate.Month == month && w.UserId == userId).Include(i => i.User).ToListAsync(cancellationToken);
            else
                return await Table.Where(w => w.CreatedOnDate.Year == year && w.CreatedOnDate.Month == month && w.UserId == userId).ToListAsync(cancellationToken);
        }

        public async Task<List<UsersSatisfaction>> ListByDate(int year, int month, int day, CancellationToken cancellationToken)
        {
            return await Table.Where(w => w.CreatedOnDate.Year == year && w.CreatedOnDate.Month == month && w.CreatedOnDate.Day == day).Include(i => i.User).ToListAsync(cancellationToken);
        }

    }
}

