using HRBoxLibrary.Helper.Utilities;
using HRBoxLibrary.Helper.Models;
using Service.Core.Service;
using PersonelManagement.Core.Model;
using PersonelManagement.Core.Model.Context;
namespace PersonelManagement.Core.Service
{
	public interface ILocationTypeLogService : IService<LocationTypeLog,LocationTypeLogInsertInputVM,BoolResult,LocationTypeLogUpdateInputVM,BoolResult,object,BoolResult,object,LocationTypeLogOuputDTO,LocationTypeLogListFilterVM,LocationTypeLogOuputDTO>
	{
        public Task CreateAsync(LocationType dto, CancellationToken cancellationToken);
    }
}

