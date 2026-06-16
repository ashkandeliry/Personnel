using HRBoxLibrary.Helper.Utilities;
using HRBoxLibrary.Helper.Models;
using Service.Core.Service;
using PersonelManagement.Core.Model;
using PersonelManagement.Core.Model.Context;
using HRBoxLibrary.Helper.Enum;
using Personel.Core.Model;

namespace PersonelManagement.Core.Service
{
	public interface IOrganizationLocationService : IService<OrganizationLocation,OrganizationLocationInsertInputVM,BoolResult,OrganizationLocationUpdateInputVM,BoolResult,object,BoolResult,object,OrganizationLocationOuputDTO,OrganizationLocationListFilterVM,OrganizationLocationOuputDTO>
	{
        public Task<BoolResult> CreateAsync(OrganizationLocationInsertInputVM dto, CancellationToken cancellationToken);
        public Task<BoolResult> UpdateAsync(long id, OrganizationLocationUpdateInputVM dto, CancellationToken cancellationToken);
        public Task<BoolResult> DeleteAsync(long id, CancellationToken cancellationToken);
        public Task<OrganizationLocationOuputDTO> GetAsync(long id, CancellationToken cancellationToken);
        public Task<PagedResult<OrganizationLocationOuputDTO>> ListAsync(OrganizationLocationListFilterVM dto, int? pageSize, int? pageIndex, CancellationToken cancellationToken);
        public Task<ServiceResult<OrganizationLocationOuputDTOList>> GetByParams(OrganizationLocationListFilterVM model);

    }
}

