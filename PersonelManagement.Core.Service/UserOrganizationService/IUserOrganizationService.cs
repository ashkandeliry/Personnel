using HRBoxLibrary.Helper.Enum;
using HRBoxLibrary.Helper.Models;
using HRBoxLibrary.Helper.Utilities;
using PersonelManagement.Core.Model;
using PersonelManagement.Core.Model.Context;
using Service.Core.Service;
using static PersonelManagement.Core.Model.UserOrganization.UserOrganizationDapper;
using static PersonelManagement.Core.Model.UserPosition.UserPositionDapper;
namespace PersonelManagement.Core.Service
{
    public interface IUserOrganizationService : IService<UserOrganization, UserOrganizationInsertInputVM, BoolResult, UserOrganizationUpdateInputVM, BoolResult, object, BoolResult, object, UserOrganizationOuputDTO, UserOrganizationListFilterVM, UserOrganizationListOuputDTO>
    {
        public Task<BoolResult> CreateAsync(UserOrganizationInsertInputVM dto, CancellationToken cancellationToken);
        public Task<BoolResult> UpdateAsync(long id, UserOrganizationUpdateInputVM dto, CancellationToken cancellationToken);
        public Task<BoolResult> DeleteAsync(long id, CancellationToken cancellationToken);
        public Task<UserOrganizationOuputDTO> GetAsync(long id, CancellationToken cancellationToken);
        public Task<ServiceResult<Subsidy_UserOrganization_List_Output_DTO>> GetByParams(UserOrganization_Dto model);
        public Task<List<UserOrganizationOuputDTO>> ListByOrganizationIdAndDisplaynameAsync(long OrganizationId, string? name, CancellationToken cancellationToken);
        public Task<UserOrganizationOuputDTO> GetByUserAndOrganizationId(long userId, long OrganizationId, CancellationToken cancellationToken);
        public Task<List<UserOrganizationOuputDTO>> ListByUserIdAsync(long userId, CancellationToken cancellationToken);

    }
}

