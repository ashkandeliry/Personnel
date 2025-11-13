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
	public class OrganizationLocationsLogRepository : Repository<OrganizationLocationsLog>, IOrganizationLocationsLogRepository
	{
		public OrganizationLocationsLogRepository(PersonnelDbv20Context dbContext , IRequestInfo requestInfo) : base(dbContext , requestInfo)
		{
		}
		public async Task<PagedResult<OrganizationLocationsLog>> List(int PageIndex, int Pagesize, CancellationToken cancellationToken)
		{
			int TotalCount = 0;
			TotalCount = await Table.CountAsync(cancellationToken);
			return await Table.GetPagedAsync(PageIndex, Pagesize, TotalCount, cancellationToken);
		}
	}
}

