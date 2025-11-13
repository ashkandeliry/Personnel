using HRBoxLibrary.Helper.Utilities;
using HRBoxLibrary.Helper.Models;
using Service.Core.Service;
using PersonelManagement.Core.Model;
using PersonelManagement.Core.Model.Context;
namespace PersonelManagement.Core.Service
{
	public interface IAssetTypeLogService : IService<AssetTypeLog,AssetTypeLogInsertInputVM,BoolResult,AssetTypeLogUpdateInputVM,BoolResult,object,BoolResult,object,AssetTypeLogOuputDTO,AssetTypeLogListFilterVM,AssetTypeLogOuputDTO>
	{
        public Task CreateAsync(AssetType dto, CancellationToken cancellationToken);
    }
}

