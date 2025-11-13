using HRBoxLibrary.Helper.Utilities;
using HRBoxLibrary.Helper.Models;
using Service.Core.Service;
using PersonelManagement.Core.Model;
using PersonelManagement.Core.Model.Context;
namespace PersonelManagement.Core.Service
{
	public interface IPositionLogService : IService<PositionLog,PositionLogInsertInputVM,BoolResult,PositionLogUpdateInputVM,BoolResult,object,BoolResult,object,PositionLogOuputDTO,PositionLogListFilterVM,PositionLogOuputDTO>
	{
        public Task CreateAsync(Position dto, CancellationToken cancellationToken);

    }
}

