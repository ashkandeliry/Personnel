using GetWay.Share.Model.Personel.Core.Model;
using HRBoxLibrary.Helper.Enum;
using HRBoxLibrary.Helper.Models;
using HRBoxLibrary.Helper.Utilities;
using PersonelManagement.Core.Model.Context;
using PersonelManagement.Core.Model;
using Service.Core.Service;
using Microsoft.AspNetCore.Mvc;
using GetWay.Share.Model.Personel.Core.Model.EducationVM;


namespace PersonelManagement.Core.Service
{
    public interface IUserJobService : IService<UserJob, UserJobInsertInputVM, BoolResult, UserJobUpdateInputVM, BoolResult, object, BoolResult, object, UserJobOuputDTO, UserJobListFilterVM, UserJobListOuputDTO>
    {
        public Task<LongResult> CreateAsync(UserJobInsertInputVM model, CancellationToken cancellationToken);
        public Task<BoolResult> DeleteAsync(long id, CancellationToken cancellationToken);
        public Task<BoolResult> UpdateAsync(long id, UserJobUpdateInputVM model, CancellationToken cancellationToken);
        public Task<PagedResult<UserJobListOuputDTO>> ListAsync(UserJobListFilterVM dto, int? pageSize, int? pageIndex, CancellationToken cancellationToken);
        public Task<UserJobOuputDTO> GetAsync(long id, CancellationToken cancellationToken);
    }
}
