using HRBoxLibrary.Helper.Utilities;
using HRBoxLibrary.Helper.Models;
using Service.Core.Service;
using PersonelManagement.Core.Model;
using PersonelManagement.Core.Model.Context;
namespace PersonelManagement.Core.Service
{
	public interface IPackageRoleLogService : IService<PackageRoleLog,PackageRoleLogInsertInputVM,BoolResult,PackageRoleLogUpdateInputVM,BoolResult,object,BoolResult,object,PackageRoleLogOuputDTO,PackageRoleLogListFilterVM,PackageRoleLogOuputDTO>
	{
        public Task CreateAsync(PackageRole dto, CancellationToken cancellationToken);
    }
}

