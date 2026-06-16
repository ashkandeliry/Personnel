using HRBoxLibrary.Helper.Models;
using HRBoxLibrary.Helper.Utilities;
using Personel.Core.Model;
using PersonelManagement.Core.Model.Context;
using Service.Core.Service;


namespace PersonelManagement.Core.Service
{
    public interface IUserJobService : IService<UserJob, UserJobInsertInputVM, BoolResult, UserJobUpdateInputVM, BoolResult, object, BoolResult, object, UserJobOuputDTO, UserJobListFilterVM, UserJobListOuputDTO>
    {
        public Task<LongResult> CreateAsync(UserJobInsertInputVM model, CancellationToken cancellationToken);
        public Task<BoolResult> DeleteAsync(int id, CancellationToken cancellationToken);
        public Task<BoolResult> UpdateAsync(int id, UserJobUpdateInputVM model, CancellationToken cancellationToken);
        public Task<UserJobOuputDTO> GetAsync(int id, CancellationToken cancellationToken);
        public Task<ServiceResult<UserJobOuputDTOList>> GetByParams(UserJobListFilterVM model);

    }
}
