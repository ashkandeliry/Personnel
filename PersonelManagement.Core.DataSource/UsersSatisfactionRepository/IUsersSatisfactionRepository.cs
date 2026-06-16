using HRBoxLibrary.Helper.Utilities;
using PersonelManagement.Core.Model.Context;
using PersonelManagement.Core.Model;
using Service.Core.DataSource;
using HRBoxLibrary.Helper.Models;
using Personel.Core.Model;

namespace PersonelManagement.Core.DataSource
{
	public interface IUsersSatisfactionRepository : IRepository<UsersSatisfaction>
	{
		Task<PagedResult<UsersSatisfaction>> List(int PageIndex, int Pagesize, CancellationToken cancellationToken);

		Task<List<UsersSatisfaction>> ListByYear_Month_UserId(int year, int month, long? userId, CancellationToken cancellationToken);
		Task<List<UsersSatisfaction>> ListByYaer_Month_OrganId_UserId(int year, int month, int orgId,long? userId, CancellationToken cancellationToken);
		Task<List<UsersSatisfaction>> ListByYear_Month_OranId(int year, int month, int orgId, CancellationToken cancellationToken);
        Task<List<UsersSatisfaction>> ListByYear_Month_Day(int year, int month, int day, CancellationToken cancellationToken);
        Task<List<UsersSatisfaction>> ListByYaer_Month_PositionId_OranId(int year, int month, int positionId,int organizationId, CancellationToken cancellationToken);
        Task<SPResult<GetSatisfactionsByUserDTOList>> GetByParam(GetSatisfactionsVM model);

    }
}

