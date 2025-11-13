using HRBoxLibrary.Helper.Utilities;
using HRBoxLibrary.Helper.Models;
using Service.Core.Service;
using PersonelManagement.Core.Model;
using PersonelManagement.Core.Model.Context;
namespace PersonelManagement.Core.Service
{
	public interface IUsersSatisfactionsLogService : IService<UsersSatisfactionsLog,UsersSatisfactionsLogInsertInputVM,BoolResult,UsersSatisfactionsLogUpdateInputVM,BoolResult,object,BoolResult,object,UsersSatisfactionsLogOuputDTO,UsersSatisfactionsLogListFilterVM,UsersSatisfactionsLogOuputDTO>
	{
        public Task CreateAsync(UsersSatisfaction dto, CancellationToken cancellationToken);

    }
}

