using HRBoxLibrary.Helper.Utilities;
using HRBoxLibrary.Helper.Models;
using Service.Core.Service;
using PersonelManagement.Core.Model;
using PersonelManagement.Core.Model.Context;
using GetWay.Share.Model.Personel.Core.Model;
namespace PersonelManagement.Core.Service
{
	public interface IUsersSatisfactionService : IService<UsersSatisfaction,UsersSatisfactionInsertInputVM,BoolResult,UsersSatisfactionUpdateInputVM,BoolResult,object,BoolResult,object,UsersSatisfactionOuputDTO,UsersSatisfactionListFilterVM,UsersSatisfactionOuputDTO>
	{
        Task<BoolResult> Create(CreateSatisfactionVM model, CancellationToken cancellationToken);
        Task<List<GetSatisfactionsDTO>> ListByMonthAndYear(GetSatisfactionsVM model, CancellationToken cancellationToken);
        Task<List<GetSatisfactionsDTO>> ListByMonthAndYearAndUserId(GetSatisfactionsVM model, CancellationToken cancellationToken);
        Task<List<GetSatisfactionsByUserDTO>> ListByMonthAndYearAndDay(GetSatisfactionsVM model, CancellationToken cancellationToken);
    }
}

