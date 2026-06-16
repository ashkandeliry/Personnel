using HRBoxLibrary.Helper.Models;
using Personel.Core.Model;

namespace PersonelManagement.Core.Service
{
	public interface IUsersSatisfactionService //: IService<UsersSatisfaction,UsersSatisfactionInsertInputVM,BoolResult,UsersSatisfactionUpdateInputVM,BoolResult,object,BoolResult,object,UsersSatisfactionOuputDTO,UsersSatisfactionListFilterVM,UsersSatisfactionOuputDTO>
	{
        Task<BoolResult> Create(CreateSatisfactionVM model, CancellationToken cancellationToken);
        Task<List<GetSatisfactionsDTO>> ListByYear_Month(GetSatisfactionsVM model, CancellationToken cancellationToken);
        Task<List<GetSatisfactionsDTO>> ListByYear_Month_UserId(GetSatisfactionsVM model, CancellationToken cancellationToken);
        Task<List<GetSatisfactionsByUserDTO>> ListByYear_Month_Day(GetSatisfactionsVM model, CancellationToken cancellationToken);
        Task<ServiceResult<GetSatisfactionsByUserDTOList>> GetByParams(GetSatisfactionsVM model);

        Task<List<GetSatisfactionsDTO>> ListByYear_Month_OranId(GetSatisfactionsVM model, CancellationToken cancellationToken);
        Task<List<GetSatisfactionsDTO>> ListByYaer_Month_OrganId_UserId(GetSatisfactionsVM model, CancellationToken cancellationToken);
        Task<List<GetSatisfactionsDTO>> ListByYaer_Month_PositionId_OranId(GetSatisfactionsVM model, CancellationToken cancellationToken);
    }
}

