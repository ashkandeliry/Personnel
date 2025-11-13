using GetWay.Share.Model.Personel.Core.Model.PersonnelV2._0.UserDetail;
using HRBoxLibrary.Helper.Utilities;
using PersonelManagement.Core.Model.Context;
using Service.Core.DataSource;
namespace PersonelManagement.Core.DataSource
{
	public interface IUserDetailRepository : IRepository<UserDetail>
	{
		Task<PagedResult<UserDetail>> List(int PageIndex, int Pagesize, CancellationToken cancellationToken);
		Task<UserDetail> GetByUserId(long UserId, CancellationToken cancellationToken);
        Task<PagedResult<SmallUserOutputDto>> SearchByOrganizationIdAndDisplayName(long OrgId, CancellationToken cancellationToken, string DisplayOrRoleName, string OrderBy, int PageIndex, int PageSize, int[] States = null, bool IsDesc = true);
        
    }
}

