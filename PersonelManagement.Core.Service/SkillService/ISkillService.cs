using HRBoxLibrary.Helper.Models;
using HRBoxLibrary.Helper.Utilities;
using PersonelManagement.Core.Model;
using PersonelManagement.Core.Model.Context;
using PersonelManagement.Core.Model.Models.SkillModels;
using Service.Core.Service;
namespace PersonelManagement.Core.Service
{
    public interface ISkillService //: IService<Skill, CreateSkillRequestDto, BoolResult, UpdateSkillRequestDto, BoolResult, object, BoolResult, object, PagedListSkillResponseDto, PagedListSkillRequestDto, PagedListSkillResponseDto>
    {
        public Task<BoolResult> CreateAsync(CreateSkillRequestDto dto, CancellationToken cancellationToken);
        public Task<BoolResult> UpdateAsync(int id, UpdateSkillRequestDto dto, CancellationToken cancellationToken);
        public Task<BoolResult> DeleteAsync(int id, CancellationToken cancellationToken);
        public Task<SkillDTO> GetAsync(int id, CancellationToken cancellationToken);
        public Task<PagedResult<SkillDTO>> ListAsync(int? pageSize, int? pageIndex);
        public Task<PagedResult<SkillDTO>> ListByParentIdAndType(int parentId, byte type, int? pageSize, int? pageIndex);
        public Task<PagedResult<SkillDTO>> RootListByType(byte type, int? pageSize, int? pageIndex);
    }
}

