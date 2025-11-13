using HRBoxLibrary.Helper.Utilities;
using HRBoxLibrary.Helper.Models;
using Service.Core.Service;
using PersonelManagement.Core.Model;
using PersonelManagement.Core.Model.Context;
using HRBoxLibrary.Helper.Enum;
namespace PersonelManagement.Core.Service
{
    public interface IUsersLocationService : IService<UsersLocation, UsersLocationInsertInputVM, BoolResult, UsersLocationUpdateInputVM, BoolResult, object, BoolResult, object, UsersLocationOuputDTO, UsersLocationListFilterVM, UsersLocationOuputDTO>
    {
        public Task<BoolResult> CreateAsync(UsersLocationInsertInputVM dto, CancellationToken cancellationToken);
        public Task<BoolResult> DeleteAsync(long id, CancellationToken cancellationToken);
        public Task<UsersLocationOuputDTO> GetAsync(long id, CancellationToken cancellationToken);
        public Task<BoolResult> UpdateAsync(long id, UsersLocationUpdateInputVM dto, CancellationToken cancellationToken);
        public Task<PagedResult<UsersLocationOuputDTO>> ListAsync(UsersLocationListFilterVM dto, int? pageSize, int? pageIndex, CancellationToken cancellationToken);
    }
}

