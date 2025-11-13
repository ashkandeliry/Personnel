using HRBoxLibrary.Helper.Utilities;
using HRBoxLibrary.Helper.Models;
using Service.Core.Service;
using PersonelManagement.Core.Model;
using PersonelManagement.Core.Model.Context;
namespace PersonelManagement.Core.Service
{
	public interface IUsersLogService : IService<UsersLog,UsersLogInsertInputVM,BoolResult,UsersLogUpdateInputVM,BoolResult,object,BoolResult,object,UsersLogOuputDTO,UsersLogListFilterVM,UsersLogOuputDTO>
	{
        public Task CreateAsync(User dto, CancellationToken cancellationToken);
    }
}

