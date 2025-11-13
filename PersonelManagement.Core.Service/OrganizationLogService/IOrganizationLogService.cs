using HRBoxLibrary.Helper.Utilities;
using HRBoxLibrary.Helper.Models;
using Service.Core.Service;
using PersonelManagement.Core.Model;
using PersonelManagement.Core.Model.Context;
namespace PersonelManagement.Core.Service
{
	public interface IOrganizationLogService : IService<OrganizationLog,OrganizationLogInsertInputVM,BoolResult,OrganizationLogUpdateInputVM,BoolResult,object,BoolResult,object,OrganizationLogOuputDTO,OrganizationLogListFilterVM,OrganizationLogOuputDTO>
	{
        public Task CreateAsync(Organization dto, CancellationToken cancellationToken);


    }
}

