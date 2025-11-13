using HRBoxLibrary.Helper.Utilities;
using HRBoxLibrary.Helper.Models;
using Service.Core.Service;
using PersonelManagement.Core.Model;
using PersonelManagement.Core.Model.Context;
using HRBoxLibrary.Helper.Enum;
namespace PersonelManagement.Core.Service
{
	public interface IOrganizationService : IService<Organization,OrganizationInsertInputVM,BoolResult,OrganizationUpdateInputVM,BoolResult,object,BoolResult,object,OrganizationOuputDTO,OrganizationListFilterVM,OrganizationOuputDTO>
	{
        public Task<BoolResult> CreateAsync(OrganizationInsertInputVM dto, CancellationToken cancellationToken);
        public Task<LongResult> CreateEntityIdResponseAsync(OrganizationInsertInputVM dto, CancellationToken cancellationToken);
        public Task<BoolResult> UpdateAsync(long id, OrganizationUpdateInputVM dto, CancellationToken cancellationToken);
        public Task<BoolResult> DeleteAsync(long id, CancellationToken cancellationToken);
        public Task<OrganizationOuputDTO> GetAsync(long id, CancellationToken cancellationToken);
        public Task<PagedResult<OrganizationOuputDTO>> ListAsync(OrganizationListFilterVM dto, int? pageSize, int? pageIndex, CancellationToken cancellationToken);

    }
}

