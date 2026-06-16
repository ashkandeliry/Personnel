using HRBoxLibrary.Helper.Utilities;
using HRBoxLibrary.Helper.Extensions;
using HRBoxLibrary.Helper;
using Microsoft.EntityFrameworkCore;
using PersonelManagement.Core.DataSource;
using PersonelManagement.Core.Model;
using PersonelManagement.Core.Model.Context;
using Service.Infrastructure.DAL.Repositories;
namespace PersonelManagement.Infrastructure.DAL
{
	public class AssetRoleRepository : Repository<AssetRole>, IAssetRoleRepository
	{
		public AssetRoleRepository(PersonnelDbv20Context dbContext , IRequestInfo requestInfo) : base(dbContext , requestInfo)
		{
		}
		public async Task<PagedResult<AssetRole>> List(int PageIndex, int Pagesize, CancellationToken cancellationToken)
		{
			int TotalCount = 0;
			TotalCount = await Table.Where(w=>!w.IsDelete).Include(i=>i.AssetType).CountAsync(cancellationToken);
			return await Table.Where(w => !w.IsDelete).Include(i => i.AssetType).GetPagedAsync(PageIndex, Pagesize, TotalCount, cancellationToken);
		}
        public async Task<List<AssetRole>> GetByAssetTypeId(long assetTypeId, CancellationToken cancellationToken)
        {
            return await Table.Where(w => w.AssetTypeId == assetTypeId && w.DeletedOnDate == null).ToListAsync(cancellationToken);
        }

    }
}

