using HRBoxLibrary.Helper.Utilities;
using HRBoxLibrary.Helper.Models;
using Service.Core.Service;
using PersonelManagement.Core.Model;
using PersonelManagement.Core.Model.Context;
namespace PersonelManagement.Core.Service
{
	public interface IPermissionRoleLogService : IService<RoleLog,PermissionRoleLogInsertInputVM,BoolResult,PermissionRoleLogUpdateInputVM,BoolResult,object,BoolResult,object,PermissionRoleLogOuputDTO,PermissionRoleLogListFilterVM,PermissionRoleLogOuputDTO>
	{
        public Task CreateAsync(Role dto, CancellationToken cancellationToken);

    }
}

