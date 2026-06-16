using HRBoxLibrary.Helper.Utilities;
using PersonelManagement.Core.Model.Context;
using Service.Core.DataSource;
namespace PersonelManagement.Core.DataSource
{
	public interface IUsersLocationRepository : IRepository<UsersLocation>
	{
		Task<PagedResult<UsersLocation>> ListAsync(int PageIndex, int Pagesize, CancellationToken cancellationToken);
        Task<List<UsersLocation>> GetUsersByLocationTypeIdAsync(long locationTypeId, CancellationToken cancellationToken);
        Task<List<UsersLocation>> GetByUserIdAsync(long UserId, CancellationToken cancellationToken);
    }
}

