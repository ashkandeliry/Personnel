using HRBoxLibrary.Helper.Utilities;
using HRBoxLibrary.Helper.Models;
using Service.Core.Service;
using PersonelManagement.Core.Model;
using PersonelManagement.Core.Model.Context;
using HRBoxLibrary.Helper.Enum;
namespace PersonelManagement.Core.Service
{
	public interface IAssetRoleService : IService<AssetRole,AssetRoleInsertInputVM,BoolResult,AssetRoleUpdateInputVM,BoolResult,object,BoolResult,object,AssetRoleOuputDTO,AssetRoleListFilterVM,AssetRoleOuputDTO>
	{
        public Task<BoolResult> CreateAsync(AssetRoleInsertInputVM dto, CancellationToken cancellationToken);
        public Task<BoolResult> DeleteAsync(long id, CancellationToken cancellationToken);
        public Task<AssetRoleOuputDTO> GetAsync(long id, CancellationToken cancellationToken);
        public Task<PagedResult<AssetRoleOuputDTO>> ListAsync(AssetRoleListFilterVM dto, int? pageSize, int? pageIndex, CancellationToken cancellationToken);
        public Task<BoolResult> UpdateAsync(long id, AssetRoleUpdateInputVM dto, CancellationToken cancellationToken);

    }
}

