
using GetWay.Share.Model.Personel.Core.Model;
using HRBoxLibrary.Helper.Models;
using HRBoxLibrary.Helper.Utilities;
using PersonelManagement.Core.Model.Context;
using Service.Core.DataSource;

namespace PersonelManagement.Core.DataSource
{
    public interface IAssetPermissionRepository : IRepository<AssetPermission>
    {
        Task<PagedResult<AssetPermission>> List(int PageIndex, int Pagesize, CancellationToken cancellationToken);
        Task<SPResult<AssetPermission_List_Model>> GetByParams(AssetPermissionParam_Input_Model model);
        Task<SPResult<AssetPermission_List_Model>> GetAllUserAssetPermissionByAssetType(AllUserAssetPermission_Input_Model model);
        Task<SPResult<AssetPermission_List_Model>> GetAllPositionAssetPermissionByAssetType(AllPositionAssetPermission_Input_Model model);
        Task<SPResult<AssetPermission_List_Model>> GetAllOrganizationAssetPermissionByAssetType(AllOrganizationAssetPermission_Input_Model model);
    }
}
