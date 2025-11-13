using HRBoxLibrary.Helper.Models;
using HRBoxLibrary.Helper.Utilities;
using PersonelManagement.Core.Model;
using PersonelManagement.Core.Model.Context;
using Service.Core.Service;
namespace PersonelManagement.Core.Service
{
    public interface ISkillService : IService<Skill, CreateSkillRequestDto, BoolResult, UpdateSkillRequestDto, BoolResult, object, BoolResult, object, PagedListSkillResponseDto, PagedListSkillRequestDto, PagedListSkillResponseDto>
    {
        public Task<BoolResult> CreateAsync(CreateSkillRequestDto dto, CancellationToken cancellationToken);
        public Task<BoolResult> UpdateAsync(long id, UpdateSkillRequestDto dto, CancellationToken cancellationToken);
        public Task<BoolResult> DeleteAsync(long id, CancellationToken cancellationToken);
        public Task<PagedListSkillResponseDto> GetAsync(long id, CancellationToken cancellationToken);
        public Task<PagedResult<PagedListSkillResponseDto>> ListAsync(PagedListSkillRequestDto dto, int? pageSize, int? pageIndex, CancellationToken cancellationToken);
        public Task<PagedResult<PagedListSkillResponseDto>> ListByParentIdAndType(long parentId, int type, int? pageSize, int? pageIndex, CancellationToken cancellationToken);
        public Task<PagedResult<PagedListSkillResponseDto>> RootListByType(int type, int? pageSize, int? pageIndex, CancellationToken cancellationToken);
    }
}

