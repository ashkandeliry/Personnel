
using HRBoxLibrary.Helper.Models;
using HRBoxLibrary.Helper.Utilities;
using PersonelManagement.Core.Model;
using Personel.Core.Model;

namespace PersonelManagement.Core.Service
{
    public interface ISkillService //: IService<Skill, CreateSkillRequestDto, BoolResult, UpdateSkillRequestDto, BoolResult, object, BoolResult, object, PagedListSkillResponseDto, PagedListSkillRequestDto, PagedListSkillResponseDto>
    {
        public Task<BoolResult> CreateAsync(CreateSkillRequestDto dto, CancellationToken cancellationToken);
        public Task<BoolResult> UpdateAsync(int id, UpdateSkillRequestDto dto, CancellationToken cancellationToken);
        public Task<BoolResult> DeleteAsync(int id, CancellationToken cancellationToken);
        public Task<SkillDTO> GetAsync(int id, CancellationToken cancellationToken);
        public Task<ServiceResult<SkillOutPutDtoList>> ListByParentIdAndType(SkilListFilterVm model);
        public Task<ServiceResult<SkillOutPutDtoList>> RootListByType(SkilListFilterVm model);
        public Task<ServiceResult<SkillOutPutDtoList>> GetByParams(SkilListFilterVm model);

    }
}

