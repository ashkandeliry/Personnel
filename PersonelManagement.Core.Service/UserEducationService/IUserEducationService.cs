using HRBoxLibrary.Helper.Models;
using Personel.Core.Model;

namespace PersonelManagement.Core.Service
{
    public interface IUserEducationService
    {
        public Task<BoolResult> CreateAsync(EducationVM model, CancellationToken cancellationToken);
        public Task<BoolResult> DeleteAsync(int id, CancellationToken cancellationToken);
        public Task<BoolResult> UpdateAsync(int id, EducationVM model, CancellationToken cancellationToken);
        // public Task<PagedResult<EducationDto>> ListAsync(EducationListVM dto, int? pageSize, int? pageIndex, CancellationToken cancellationToken);
        public Task<EducationDto> GetAsync(int id, CancellationToken cancellationToken);
        public Task<ServiceResult<EducationDtoList>> GetByParams(EducationListVM model);

    }
}
