using HRBoxLibrary.Helper.Models;
using Personel.Core.Model;
using PersonelManagement.Core.Model.Context;
using Service.Core.DataSource;

namespace PersonelManagement.Core.DataSource
{
    public interface IUserOrganizationRepository : IRepository<UserOrganization>
    {
        Task<List<UserOrganization>> GetByUserIdAsync(long UserId, CancellationToken cancellationToken);
        //Task<SPResult<UserOrganizationListDTO>> GetByParam(UserOrganizationListFilterVm model);
        Task<UserOrganization?> GetByUserAndOrganizationId(int OrganizationId, long UserId, CancellationToken cancellationToken);
        Task<UserOrganization?> GetByOrganizationId(int OrganizationId, CancellationToken cancellationToken);
        Task<SPResult<UserOrganizationListDTO>> GetByParam(UserOrganizationListFilterVm model);
        Task<List<UserOrganization>> GetByOrganizationIdListAsync(int organizationId,CancellationToken cancellationToken);
        Task<UserOrganization> GetByUserOrganizationId(int userOrganizationId, CancellationToken cancellationToken);
        Task<bool> ExistsAsync(long userId, int organizationId, CancellationToken cancellationToken);
        Task<UserOrganization> GetByPersonnelCodeAsync(int personnelCode, int organizationId, CancellationToken cancellationToken);
        Task<List<UserOrganization>> GetAllForElasticsAsync(CancellationToken cancellationToken);
    }
}

