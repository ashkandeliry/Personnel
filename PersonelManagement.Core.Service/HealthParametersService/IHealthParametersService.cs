using GetWay.Share.Model.Personel.Core.Model;
using HRBoxLibrary.Helper.Models;
using HRBoxLibrary.Helper.Utilities;
using Personel.Core.Model;

namespace PersonelManagement.Core.Service
{
	public interface IHealthParametersService
	{
        public Task<BoolResult> CreateAsync(HeathParameterInsertInputVM dto, CancellationToken cancellationToken);
        public Task<BoolResult> UpdateAsync(int id, HeathParameterUpdateInputVM dto, CancellationToken cancellationToken);
        public Task<BoolResult> DeleteAsync(int id, CancellationToken cancellationToken);
        public Task<HeathParametersOutPutVM> GetAsync(int id, CancellationToken cancellationToken);
        public Task<ServiceResult<HeathParametersOutPutVMList>> GetByParams(HeathParametersFilterVM model);


    }
}

