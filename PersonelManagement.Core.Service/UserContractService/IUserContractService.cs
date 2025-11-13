using GetWay.Share.Model.Personel.Core.Model.UserSkill.Request;
using GetWay.Share.Model.Personel.Core.Model.UserSkill.Response;
using HRBoxLibrary.Helper.Utilities;
using PersonelManagement.Core.Model;
namespace PersonelManagement.Core.Service
{
    public interface IUserContractService //: IService<UserSkill, CreateUserSkillRequestDto, BoolResult, UpdateUserSkillRequestDto, BoolResult, object, BoolResult, object, PagedListUserSkillResponseDto, PagedListUserSkillRequestDto, PagedListUserSkillResponseDto>
    {
        public Task<PagedResult<UsersContractOuputDTO>> ListAsync(UsersContractListFilterVM dto, int? pageSize, int? pageIndex, CancellationToken cancellationToken);
    }
}

