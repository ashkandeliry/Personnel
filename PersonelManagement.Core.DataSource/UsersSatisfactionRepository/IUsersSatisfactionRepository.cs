using HRBoxLibrary.Helper.Utilities;
using PersonelManagement.Core.Model.Context;
using PersonelManagement.Core.Model;
using Service.Core.DataSource;
namespace PersonelManagement.Core.DataSource
{
	public interface IUsersSatisfactionRepository : IRepository<UsersSatisfaction>
	{
		Task<PagedResult<UsersSatisfaction>> List(int PageIndex, int Pagesize, CancellationToken cancellationToken);

		Task<List<UsersSatisfaction>> List(int year, int month, int? userId, CancellationToken cancellationToken);
        Task<List<UsersSatisfaction>> ListByDate(int year, int month, int day, CancellationToken cancellationToken);
    }
}

