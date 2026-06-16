using GetWay.Share.Model.Personel.Core.Model;
using HRBoxLibrary.Helper.Models;
using HRBoxLibrary.Helper.Utilities;
using Personel.Core.Model;
using PersonelManagement.Core.Model.Context;
using Service.Core.DataSource;

namespace PersonelManagement.Core.DataSource
{
    public interface IAssetPermissionTypeRepository : IRepository<AssetPermissionType>
    {
        Task<PagedResult<AssetPermissionType>> List(int PageIndex, int Pagesize, CancellationToken cancellationToken);
        Task<AssetPermissionType> GetByAssetTypeAndAssetId(int assetType, int assetId, CancellationToken cancellationToken);
        Task<List<string>> GetAssetName(int assetType,int assetId, CancellationToken cancellationToken);
        Task<SPResult<AssetPermissionTypeOutputDTOList>> GetListByParams(AssetPermissionTypeListFilterVM model, CancellationToken cancellationToken);

    }
}
