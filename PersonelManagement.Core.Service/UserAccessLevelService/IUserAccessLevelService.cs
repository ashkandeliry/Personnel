using HRBoxLibrary.Helper.Utilities;
using HRBoxLibrary.Helper.Models;
using Service.Core.Service;
using PersonelManagement.Core.Model;
using PersonelManagement.Core.Model.Context;
using HRBoxLibrary.Helper.Enum;
namespace PersonelManagement.Core.Service
{
    public interface IUserAccessLevelService : IService<UserAccessLevel, UserAccessLevelInsertInputVM, BoolResult, UserAccessLevelUpdateInputVM, BoolResult, object, BoolResult, object, UserAccessLevelOuputDTO, UserAccessLevelListFilterVM, UserAccessLevelOuputDTO>
    {
        public Task<BoolResult> CreateAsync(UserAccessLevelInsertInputVM dto, CancellationToken cancellationToken);
        public Task<BoolResult> UpdateAsync(long id, UserAccessLevelUpdateInputVM dto, CancellationToken cancellationToken);
        public Task<BoolResult> DeleteAsync(long id, CancellationToken cancellationToken);
        public Task<UserAccessLevelOuputDTO> GetAsync(long id, CancellationToken cancellationToken);
        public Task<PagedResult<UserAccessLevelOuputDTO>> ListAsync(UserAccessLevelListFilterVM dto, int? pageSize, int? pageIndex, CancellationToken cancellationToken);

    }
}

