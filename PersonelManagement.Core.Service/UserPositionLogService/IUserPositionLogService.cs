using HRBoxLibrary.Helper.Utilities;
using HRBoxLibrary.Helper.Models;
using Service.Core.Service;
using PersonelManagement.Core.Model;
using PersonelManagement.Core.Model.Context;
namespace PersonelManagement.Core.Service
{
	public interface IUserPositionLogService : IService<UserPositionLog,UserPositionLogInsertInputVM,BoolResult,UserPositionLogUpdateInputVM,BoolResult,object,BoolResult,object,UserPositionLogOuputDTO,UserPositionLogListFilterVM,UserPositionLogOuputDTO>
	{
        public Task CreateAsync(UserPosition dto, CancellationToken cancellationToken);

    }
}

