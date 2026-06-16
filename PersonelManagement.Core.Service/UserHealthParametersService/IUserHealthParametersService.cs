using GetWay.Share.Model.Personel.Core.Model;
using HRBoxLibrary.Helper.Models;
using Personel.Core.Model;

namespace PersonelManagement.Core.Service
{
	public interface IUserHealthParametersService
    {
        public Task<BoolResult> CreateAsync(UserHealthParametersInsertInputvm dto, CancellationToken cancellationToken);
        public Task<BoolResult> UpdateAsync(int id, UserHealthParametersUpdateInputvm dto, CancellationToken cancellationToken);
        public Task<BoolResult> DeleteAsync(int id, CancellationToken cancellationToken);
        public Task<List<UserHealthParametersVM>> ListAsync(UserHealthParametersFilter dto, CancellationToken cancellationToken);
        public Task<UserHealthParametersDetail> GetAsync(int id, CancellationToken cancellationToken);
        public Task<ServiceResult<UserHealthParametersDetailList>> GetByParams(UserHealthParametersFilter model);




    }
}

