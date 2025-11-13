using GetWay.Share.Model.Personel.Core.Model.UserSkill.Response;
using HRBoxLibrary.Helper.Models;
using HRBoxLibrary.Helper.Utilities;
using PersonelManagement.Core.Model;
using PersonelManagement.Core.Model.Context;
using Service.Core.Service;
namespace PersonelManagement.Core.Service
{
    public interface IUserSkillService : IService<UserSkill, CreateUserSkillRequestDto, BoolResult, UpdateUserSkillRequestDto, BoolResult, object, BoolResult, object, PagedListUserSkillResponseDto, PagedListUserSkillRequestDto, PagedListUserSkillResponseDto>
    {
        public Task<BoolResult> CreateAsync(CreateUserSkillRequestDto dto, CancellationToken cancellationToken);
        public Task<BoolResult> UpdateAsync(long id, UpdateUserSkillRequestDto dto, CancellationToken cancellationToken);
        public Task<BoolResult> DeleteAsync(long Id, CancellationToken cancellationToken);
        public Task<PagedListUserSkillResponseDto> GetAsync(long id, CancellationToken cancellationToken);
        public Task<List<long?>> GetAllUserSkillAsync(long userId, int type, CancellationToken cancellationToken);
        public Task<PagedResult<PagedListUserSkillResponseDto>> ListAsync(PagedListUserSkillRequestDto dto, int? pageSize, int? pageIndex, CancellationToken cancellationToken);
        Task<List<GetUserSkillPercentResponseDto>> SearchUserSkillByType(long userId, int type, CancellationToken cancellationToken);
    }
}

