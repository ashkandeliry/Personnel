using HRBoxLibrary.Helper.Utilities;
using PersonelManagement.Core.Model.Context;
using PersonelManagement.Core.Model;
using Service.Core.DataSource;
namespace PersonelManagement.Core.DataSource
{
	public interface ITokenRepository : IRepository<Token>
	{
		Task<PagedResult<Token>> List(int PageIndex, int Pagesize, CancellationToken cancellationToken);
        Task<PagedResult<Token>> ListByUserId(long UserId, int pageIndex, int pageSize, CancellationToken cancellationToken);
        Task<List<Token>> ListByUserIdNoPaging(long UserId, CancellationToken cancellationToken);

        Task<PagedResult<Token>> ListByUserOrgId(long UserOrgId, int pageIndex, int pageSize, CancellationToken cancellationToken);
        Task<List<Token>> ListByToken(string Token, CancellationToken cancellationToken);
    }
}

