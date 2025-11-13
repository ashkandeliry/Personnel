using HRBoxLibrary.Helper.Utilities;
using HRBoxLibrary.Helper.Models;
using Service.Core.Service;
using PersonelManagement.Core.Model;
using PersonelManagement.Core.Model.Context;
using HRBoxLibrary.Helper.Enum;
namespace PersonelManagement.Core.Service
{
	public interface IPackageService : IService<Package,PackageInsertInputVM,BoolResult,PackageUpdateInputVM,BoolResult,object,BoolResult,object,PackageOuputDTO,PackageListFilterVM,PackageOuputDTO>
	{
        public Task<BoolResult> CreateAsync(PackageInsertInputVM dto, CancellationToken cancellationToken);
        public Task<BoolResult> DeleteAsync(long id, CancellationToken cancellationToken);
        public Task<PackageOuputDTO> GetAsync(long id, CancellationToken cancellationToken);
        public Task<PagedResult<PackageOuputDTO>> ListAsync(PackageListFilterVM dto, int? pageSize, int? pageIndex, CancellationToken cancellationToken);
        public Task<BoolResult> UpdateAsync(long id, PackageUpdateInputVM dto, CancellationToken cancellationToken);

    }
}

