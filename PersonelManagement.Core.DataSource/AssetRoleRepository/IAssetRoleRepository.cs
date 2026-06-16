using HRBoxLibrary.Helper.Utilities;
using PersonelManagement.Core.Model.Context;
using PersonelManagement.Core.Model;
using Service.Core.DataSource;
namespace PersonelManagement.Core.DataSource
{
	public interface IAssetRoleRepository : IRepository<AssetRole>
	{
		Task<PagedResult<AssetRole>> List(int PageIndex, int Pagesize, CancellationToken cancellationToken);
        Task<List<AssetRole>> GetByAssetTypeId(long assetTypeId, CancellationToken cancellationToken);

    }
}

