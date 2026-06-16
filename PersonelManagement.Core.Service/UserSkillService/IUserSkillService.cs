using HRBoxLibrary.Helper.Models;
using Personel.Core.Model;

namespace PersonelManagement.Core.Service
{
    public interface IUserSkillService : IElasticSearchService
    {
        public Task<BoolResult> CreateAsync(CreateUserSkillRequestDto dto, CancellationToken cancellationToken);
        public Task<BoolResult> UpdateAsync(long id, CreateUserSkillRequestDto dto, CancellationToken cancellationToken);
        public Task<BoolResult> DeleteAsync(long Id, CancellationToken cancellationToken);
        public Task<UserSkillDTO> GetAsync(long id, CancellationToken cancellationToken);

        //public Task<PagedResult<UserSkillDTO>> ListAsync(UserSkillOutPut dto, int? pageSize, int? pageIndex);
        public Task<ServiceResult<UserSkillDTOList>> GetByParams(UserSkillListFilterVm model);
    }
}

