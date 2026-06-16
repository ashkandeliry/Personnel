using HRBoxLibrary.Helper.Models;
using Personel.Core.Model;

namespace PersonelManagement.Core.Service
{
    public interface IUserOrganizationService :  IElasticSearchService
    {
        public Task<BoolResult> CreateAsync(UserOrganizationInsertInputVM dto, CancellationToken cancellationToken);
        public Task<BoolResult> UpdateAsync(long id, UserOrganizationUpdateInputVM dto, CancellationToken cancellationToken);
        public Task<BoolResult> DeleteAsync(long id, CancellationToken cancellationToken);
        public Task<UserOrganizationOuputDTO> GetAsync(long id, CancellationToken cancellationToken);
        public Task<UserOrganizationOuputDTO> GetById_OrganizationAsync(long id, CancellationToken cancellationToken);
        public Task<ServiceResult<UserOrganizationListDTO>> GetByParams(UserOrganizationListFilterVm model);
        public Task<List<UserOrganizationOuputDTO>> ListByOrganizationIdAndDisplaynameAsync(int OrganizationId, string? name, CancellationToken cancellationToken);
        public Task<UserOrganizationOuputDTO> GetByUserAndOrganizationId(long userId, int OrganizationId, CancellationToken cancellationToken);
        public Task<UserOrganizationOuputDTO> GetByUserOrganizationId(int userOrganizationId, CancellationToken cancellationToken);
        public Task<List<UserOrganizationOuputDTO>> ListByUserIdAsync(long userId, CancellationToken cancellationToken);
        public Task<long?> GetByPersonnelCodeAsync(int code, int organizationId, CancellationToken cancellationToken);
    }
}

