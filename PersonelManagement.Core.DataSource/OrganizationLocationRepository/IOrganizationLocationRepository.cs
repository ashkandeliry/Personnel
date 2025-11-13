using HRBoxLibrary.Helper.Utilities;
using PersonelManagement.Core.Model.Context;
using PersonelManagement.Core.Model;
using Service.Core.DataSource;
namespace PersonelManagement.Core.DataSource
{
	public interface IOrganizationLocationRepository : IRepository<OrganizationLocation>
	{
		Task<PagedResult<OrganizationLocation>> List(int PageIndex, int Pagesize, CancellationToken cancellationToken);
	}
}

