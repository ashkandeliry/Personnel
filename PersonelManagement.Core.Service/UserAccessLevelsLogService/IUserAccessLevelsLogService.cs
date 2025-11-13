using HRBoxLibrary.Helper.Utilities;
using HRBoxLibrary.Helper.Models;
using Service.Core.Service;
using PersonelManagement.Core.Model;
using PersonelManagement.Core.Model.Context;
namespace PersonelManagement.Core.Service
{
	public interface IUserAccessLevelsLogService : IService<UserAccessLevelsLog,UserAccessLevelsLogInsertInputVM,BoolResult,UserAccessLevelsLogUpdateInputVM,BoolResult,object,BoolResult,object,UserAccessLevelsLogOuputDTO,UserAccessLevelsLogListFilterVM,UserAccessLevelsLogOuputDTO>
	{
        public Task CreateAsync(UserAccessLevel dto, CancellationToken cancellationToken);

    }
}

