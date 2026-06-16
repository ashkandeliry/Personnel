using HRBoxLibrary.Helper.Utilities;
using PersonelManagement.Core.Model.Context;
using PersonelManagement.Core.Model;
using Service.Core.DataSource;
namespace PersonelManagement.Core.DataSource
{
	public interface IUsersSocialMediaRepository : IRepository<UsersSocialMedium>
	{
		Task<PagedResult<UsersSocialMedium>> List(int PageIndex, int Pagesize, CancellationToken cancellationToken);
		Task<List<UsersSocialMedium>> GetBySocialMediaId(long SocialMediaId, CancellationToken cancellationToken);
	}
}

