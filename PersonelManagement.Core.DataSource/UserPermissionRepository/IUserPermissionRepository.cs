using GetWay.Share.Model.Personel.Core.Model;
using HRBoxLibrary.Helper.Models;
using HRBoxLibrary.Helper.Utilities;
using PersonelManagement.Core.Model.Context;
using Service.Core.DataSource;

namespace PersonelManagement.Core.DataSource
{
    public interface IUserPermissionRepository : IRepository<UserPermission>
    {
        Task<PagedResult<UserPermission>> List(int PageIndex, int Pagesize, CancellationToken cancellationToken);
        Task<string> GetAssetName(int assetType, long assetId, CancellationToken cancellationToken);
        Task<UserPermission> GetByUserOrganizationId(long userOrganizationId, CancellationToken cancellationToken);
        Task<UserPermission> GetByOrganizationId(int organizationId, CancellationToken cancellationToken);
        Task<UserPermission> GetByPositionId(int positionId, CancellationToken cancellationToken);
        Task<SPResult<UserPermissionOutputDTOList>> GetByParams(UserPermissionListFilterVM dto, CancellationToken cancellationToken);

    }
}
