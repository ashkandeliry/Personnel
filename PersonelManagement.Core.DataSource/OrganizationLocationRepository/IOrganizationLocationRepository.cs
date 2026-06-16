using HRBoxLibrary.Helper.Utilities;
using PersonelManagement.Core.Model.Context;
using PersonelManagement.Core.Model;
using Service.Core.DataSource;
using HRBoxLibrary.Helper.Models;
using Personel.Core.Model;

namespace PersonelManagement.Core.DataSource
{
	public interface IOrganizationLocationRepository : IRepository<OrganizationLocation>
	{
		Task<PagedResult<OrganizationLocation>> List(int PageIndex, int Pagesize, CancellationToken cancellationToken);
        Task<SPResult<OrganizationLocationOuputDTOList>> GetByParam(OrganizationLocationListFilterVM model);
        Task<List<OrganizationLocation>> GetByOrganizationId(int organizationId, CancellationToken cancellationToken);

    }
}

