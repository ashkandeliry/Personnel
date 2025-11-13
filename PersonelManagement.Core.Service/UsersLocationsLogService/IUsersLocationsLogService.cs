using HRBoxLibrary.Helper.Utilities;
using HRBoxLibrary.Helper.Models;
using Service.Core.Service;
using PersonelManagement.Core.Model;
using PersonelManagement.Core.Model.Context;
namespace PersonelManagement.Core.Service
{
	public interface IUsersLocationsLogService : IService<UsersLocationsLog,UsersLocationsLogInsertInputVM,BoolResult,UsersLocationsLogUpdateInputVM,BoolResult,object,BoolResult,object,UsersLocationsLogOuputDTO,UsersLocationsLogListFilterVM,UsersLocationsLogOuputDTO>
	{
        public Task CreateAsync(UsersLocation dto, CancellationToken cancellationToken);

    }
}

