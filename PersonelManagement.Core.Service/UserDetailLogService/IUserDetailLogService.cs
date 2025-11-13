using HRBoxLibrary.Helper.Utilities;
using HRBoxLibrary.Helper.Models;
using Service.Core.Service;
using PersonelManagement.Core.Model;
using PersonelManagement.Core.Model.Context;
namespace PersonelManagement.Core.Service
{
	public interface IUserDetailLogService : IService<UserDetailLog,UserDetailLogInsertInputVM,BoolResult,UserDetailLogUpdateInputVM,BoolResult,object,BoolResult,object,UserDetailLogOuputDTO,UserDetailLogListFilterVM,UserDetailLogOuputDTO>
	{
        public Task CreateAsync(UserDetail dto, CancellationToken cancellationToken);
    }
}

