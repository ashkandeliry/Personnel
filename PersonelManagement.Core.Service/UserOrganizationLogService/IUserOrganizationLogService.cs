using HRBoxLibrary.Helper.Utilities;
using HRBoxLibrary.Helper.Models;
using Service.Core.Service;
using PersonelManagement.Core.Model;
using PersonelManagement.Core.Model.Context;
namespace PersonelManagement.Core.Service
{
	public interface IUserOrganizationLogService : IService<UserOrganizationLog,UserOrganizationLogInsertInputVM,BoolResult,UserOrganizationLogUpdateInputVM,BoolResult,object,BoolResult,object,UserOrganizationLogOuputDTO,UserOrganizationLogListFilterVM,UserOrganizationLogOuputDTO>
	{
        public Task CreateAsync(UserOrganization dto, CancellationToken cancellationToken);

    }
}

