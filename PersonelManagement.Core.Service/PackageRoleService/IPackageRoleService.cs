using HRBoxLibrary.Helper.Utilities;
using HRBoxLibrary.Helper.Models;
using Service.Core.Service;
using PersonelManagement.Core.Model;
using PersonelManagement.Core.Model.Context;
using HRBoxLibrary.Helper.Enum;
namespace PersonelManagement.Core.Service
{
	public interface IPackageRoleService : IService<PackageRole,PackageRoleInsertInputVM,BoolResult,PackageRoleUpdateInputVM,BoolResult,object,BoolResult,object,PackageRoleOuputDTO,PackageRoleListFilterVM,PackageRoleOuputDTO>
	{
        public Task<BoolResult> CreateAsync(PackageRoleInsertInputVM dto, CancellationToken cancellationToken);
        public Task<BoolResult> DeleteAsync(long id, CancellationToken cancellationToken);
        public Task<PackageRoleOuputDTO> GetAsync(long id, CancellationToken cancellationToken);
        public Task<PagedResult<PackageRoleOuputDTO>> ListAsync(PackageRoleListFilterVM dto, int? pageSize, int? pageIndex, CancellationToken cancellationToken);
        public Task<BoolResult> UpdateAsync(long id, PackageRoleUpdateInputVM dto, CancellationToken cancellationToken);
    }
}

