using HRBoxLibrary.Helper.Utilities;
using HRBoxLibrary.Helper.Models;
using Service.Core.Service;
using PersonelManagement.Core.Model;
using PersonelManagement.Core.Model.Context;
namespace PersonelManagement.Core.Service
{
	public interface IPackageLogService : IService<PackageLog,PackageLogInsertInputVM,BoolResult,PackageLogUpdateInputVM,BoolResult,object,BoolResult,object,PackageLogOuputDTO,PackageLogListFilterVM,PackageLogOuputDTO>
	{
        public Task CreateAsync(Package dto, CancellationToken cancellationToken);

    }
}

