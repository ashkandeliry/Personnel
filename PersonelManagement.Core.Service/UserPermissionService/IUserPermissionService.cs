using GetWay.Share.Model.GeneralModels;
using GetWay.Share.Model.Personel.Core.Model;
using HRBoxLibrary.Helper.Models;
using HRBoxLibrary.Helper.Utilities;
using PersonelManagement.Core.Model.Context;
using Service.Core.Service;
using GetWay.Share.Model.GeneralModels;

namespace PersonelManagement.Core.Service
{
    public interface IUserPermissionService : IService<UserPermission, UserPermissionInsertInputVM, BoolResult, UserPermissionUpdateInputVM, BoolResult, object, BoolResult, object, UserPermissionOutputDTO, UserPermissionListFilterVM, UserPermissionOutputDTO>
    {
        public Task<IntResult> CreateAsync(UserPermissionInsertInputVM dto, CancellationToken cancellationToken);
        public Task<BoolResult> UpdateAsync(long id, UserPermissionUpdateInputVM dto, CancellationToken cancellationToken);
        public Task<BoolResult> DeleteAsync(long id, CancellationToken cancellationToken);
        public Task<PagedResult<UserPermissionOutputDTO>> ListAsync(UserPermissionListFilterVM dto, int? pageSize, int? pageIndex, CancellationToken cancellationToken);
        public Task<UserPermissionOutputDTO> GetAsync(long id, CancellationToken cancellationToken);
        public Task<UserPermissionOutputDTO> GetByTypeAsync(long id, UserPermissionEnum type, CancellationToken cancellationToken);
        public Task<ServiceResult<UserPermissionOutputDTOList>> GetByParams(UserPermissionListFilterVM dto, CancellationToken cancellationToken);
    }
}
