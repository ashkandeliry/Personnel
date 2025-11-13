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
    public interface IUserEducationService : IService<UserEducation, EducationVM, BoolResult, EducationVM, BoolResult, object, BoolResult, object, EducationDto, EducationListVM, EducationDto>
    {
        public Task<BoolResult> CreateAsync(EducationVM model, CancellationToken cancellationToken);
        public Task<BoolResult> DeleteAsync(long id, CancellationToken cancellationToken);
        public Task<BoolResult> UpdateAsync(long id, EducationVM model, CancellationToken cancellationToken);
        public Task<PagedResult<EducationDto>> ListAsync(EducationListVM dto, int? pageSize, int? pageIndex, CancellationToken cancellationToken);
        public Task<EducationDto> GetAsync(long id, CancellationToken cancellationToken);
    }
}
