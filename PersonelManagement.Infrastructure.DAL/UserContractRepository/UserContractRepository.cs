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
	public class UserContractRepository : Repository<UserContract>, IUserContractRepository
    {
		public UserContractRepository(PersonnelDbv20Context dbContext , IRequestInfo requestInfo) : base(dbContext , requestInfo)
		{
		}

        public async Task<PagedResult<UserContract>> List(int PageIndex, int Pagesize , long UserId, CancellationToken cancellationToken)
        {
            int TotalCount = 0;
            TotalCount = await Table.Where(w=>!w.IsDelete && w.UserId == UserId).Include(i=>i.User).CountAsync(cancellationToken);
            return await Table.Where(w => !w.IsDelete && w.UserId == UserId).Include(i => i.User).GetPagedAsync(PageIndex, Pagesize, TotalCount, cancellationToken);
        }
    }
}

