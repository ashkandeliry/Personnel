using HRBoxLibrary.Helper.Utilities;
using HRBoxLibrary.Helper.Models;
using Service.Core.Service;
using PersonelManagement.Core.Model;
using PersonelManagement.Core.Model.Context;
namespace PersonelManagement.Core.Service
{
	public interface IAssetRoleLogService : IService<AssetRoleLog,AssetRoleLogInsertInputVM,BoolResult,AssetRoleLogUpdateInputVM,BoolResult,object,BoolResult,object,AssetRoleLogOuputDTO,AssetRoleLogListFilterVM,AssetRoleLogOuputDTO>
	{
        public Task CreateAsync(AssetRole dto, CancellationToken cancellationToken);

    }
}

