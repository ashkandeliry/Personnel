using GetWay.Share.Model.Personel.Core.Model.PersonnelFinal;
using HRBoxLibrary.Helper.Models;
using HRBoxLibrary.Helper.Utilities;
using Personel.Core.Model;
using PersonelManagement.Core.Model.Context;
using Service.Core.DataSource;
namespace PersonelManagement.Core.DataSource
{
	public interface IUserDetailRepository : IRepository<UserDetail>
	{
		Task<PagedResult<UserDetail>> ListAsync(int PageIndex, int Pagesize, CancellationToken cancellationToken);
		Task<UserDetail> GetByUserIdAsync(long UserId, CancellationToken cancellationToken);
		Task<List<UserDetail>> GetAllForElasticsAsync(CancellationToken cancellationToken);
		Task<SPResult<List<UserDetailOuputDTO>>> GetByParamsAsync(UserDetail_GetByParam_Filter_Model model);
		Task<SPResult<List<UserDetailOuputDTO>>> GetUserDetailBossesInChartAsync(UserDetail_BossesInChart_Filter_Model model);
		Task<SPResult<List<UserDetailOuputDTO>>> GetAllLowerUserPositionsAsync(UserDetail_AllLowerUserPositions_Filter_Model model);
    }
}

