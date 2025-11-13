using HRBoxLibrary.Helper.Utilities;
using HRBoxLibrary.Helper.Models;
using Service.Core.Service;
using PersonelManagement.Core.Model;
using PersonelManagement.Core.Model.Context;
using HRBoxLibrary.Helper.Enum;
namespace PersonelManagement.Core.Service
{
	public interface IAssetTypeService : IService<AssetType,AssetTypeInsertInputVM,BoolResult,AssetTypeUpdateInputVM,BoolResult,object,BoolResult,object,AssetTypeOuputDTO,AssetTypeListFilterVM,AssetTypeOuputDTO>
	{
        public Task<BoolResult> CreateAsync(AssetTypeInsertInputVM dto, CancellationToken cancellationToken);
        public Task<BoolResult> DeleteAsync(long id, CancellationToken cancellationToken);
        public Task<AssetTypeOuputDTO> GetAsync(long id, CancellationToken cancellationToken);
        public Task<PagedResult<AssetTypeOuputDTO>> ListAsync(AssetTypeListFilterVM dto, int? pageSize, int? pageIndex, CancellationToken cancellationToken);
        public Task<BoolResult> UpdateAsync(long id, AssetTypeUpdateInputVM dto, CancellationToken cancellationToken);

    }
}

