using GetWay.Share.Model.Personel.Core.Model;
using HRBoxLibrary.Helper.Models;
using HRBoxLibrary.Helper.Utilities;
using Personel.Core.Model;
using PersonelManagement.Core.Model.Context;
using Service.Core.Service;


namespace PersonelManagement.Core.Service
{
    public interface IAssetPermissionTypeService : IService<AssetPermissionType, AssetPermissionTypeInsertInputVM, BoolResult, AssetPermissionTypeUpdateInputVM, BoolResult, object, BoolResult, object, AssetPermissionTypeOutputDTO, AssetPermissionTypeListFilterVM, AssetPermissionTypeOutputDTO>
    {
        public Task<BoolResult> CreateAsync(AssetPermissionTypeInsertInputVM dto, CancellationToken cancellationToken);
        public Task<BoolResult> UpdateAsync(long id, AssetPermissionTypeUpdateInputVM dto, CancellationToken cancellationToken);
        public Task<BoolResult> DeleteAsync(long id, CancellationToken cancellationToken);
        public Task<PagedResult<AssetPermissionTypeOutputDTO>> ListAsync(AssetPermissionTypeListFilterVM dto, int? pageSize, int? pageIndex, CancellationToken cancellationToken);
        public Task<AssetPermissionTypeOutputDTO> GetAsync(long id, CancellationToken cancellationToken);
        public Task<AssetPermissionTypeOutputDTO> GetByAssetTypeAndAssetIdAsync(int assetType,int assetId, CancellationToken cancellationToken);
        public Task<ServiceResult<AssetPermissionTypeOutputDTOList>> GetByParams(AssetPermissionTypeListFilterVM dto, CancellationToken cancellationToken);

    }
}
