using HRBoxLibrary.Helper.Utilities;
using PersonelManagement.Core.Model.Context;
using PersonelManagement.Core.Model;
using Service.Core.DataSource;
namespace PersonelManagement.Core.DataSource
{
	public interface IUserRelationRepository : IRepository<UserRelation>
	{
		Task<PagedResult<UserRelation>> List(int PageIndex, int Pagesize, CancellationToken cancellationToken);
		Task<List<UserRelation>> GetChildren(long UserId, CancellationToken cancellationToken);

    }
}

