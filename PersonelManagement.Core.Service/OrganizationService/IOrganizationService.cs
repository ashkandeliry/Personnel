using HRBoxLibrary.Helper.Models;
using HRBoxLibrary.Helper.Utilities;
using Personel.Core.Model;
using PersonelManagement.Core.Model.Context;
using Service.Core.Service;
namespace PersonelManagement.Core.Service
{
    public interface IOrganizationService : IService<Organization, OrganizationInsertInputVM, BoolResult, OrganizationUpdateInputVM, BoolResult, object, BoolResult, object, OrganizationOuputDTO, OrganizationListFilterVM, OrganizationOuputDTO>
    {
        public Task<BoolResult> CreateAsync(OrganizationInsertInputVM dto, CancellationToken cancellationToken);
        public Task<LongResult> CreateEntityIdResponseAsync(OrganizationInsertInputVM dto, CancellationToken cancellationToken);
        public Task<BoolResult> UpdateAsync(int id, OrganizationUpdateInputVM dto, CancellationToken cancellationToken);
        public Task<BoolResult> DeleteAsync(int id, CancellationToken cancellationToken);
        public Task<OrganizationOuputDTO> GetAsync(int id, CancellationToken cancellationToken);
        public Task<ServiceResult<OrganizationOuputDTOList>> GetByParams(OrganizationListFilterVM model);
        public Task IncrementEmployeeCountAsync(int organizationId, CancellationToken cancellationToken);
        public Task<BoolResult> IndexRemove();
    }



}

