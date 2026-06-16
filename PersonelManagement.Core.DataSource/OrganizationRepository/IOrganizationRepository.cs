using HRBoxLibrary.Helper.Models;
using HRBoxLibrary.Helper.Utilities;
using Personel.Core.Model;
using PersonelManagement.Core.Model.Context;
using Service.Core.DataSource;
namespace PersonelManagement.Core.DataSource
{
	public interface IOrganizationRepository : IRepository<Organization>
	{
		Task<PagedResult<Organization>> List(int PageIndex, int Pagesize, CancellationToken cancellationToken);
		Task<List<Organization>> GetByIds(List<int> ids, CancellationToken cancellationToken);
		Task<int> GetEmployeeCount(int id, CancellationToken cancellationToken);
        Task<SPResult<OrganizationOuputDTOList>> GetByParam(OrganizationListFilterVM model);
		Task<List<Organization>> GetByPackageId (long packageId, CancellationToken cancellationToken);
		Task IncrementEmployeeCountAsync(int organizationId, CancellationToken cancellation);

        Task<List<Organization>> GetAllForElasticsAsync(CancellationToken cancellationToken);

    }
}

