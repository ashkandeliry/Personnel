using HRBoxLibrary.Helper.Utilities;
using HRBoxLibrary.Helper.Models;
using Service.Core.Service;
using PersonelManagement.Core.Model;
using PersonelManagement.Core.Model.Context;
namespace PersonelManagement.Core.Service
{
    public interface IOrganizationLocationsLogService : IService<OrganizationLocationsLog, OrganizationLocationsLogInsertInputVM, BoolResult, OrganizationLocationsLogUpdateInputVM, BoolResult, object, BoolResult, object, OrganizationLocationsLogOuputDTO, OrganizationLocationsLogListFilterVM, OrganizationLocationsLogOuputDTO>
    {
        public Task CreateAsync(OrganizationLocation dto, CancellationToken cancellationToken);

    }
}

