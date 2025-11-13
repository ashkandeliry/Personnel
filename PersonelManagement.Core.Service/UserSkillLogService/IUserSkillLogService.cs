using GetWay.Share.Model.Personel.Core.Model.UserSkill.Response;
using HRBoxLibrary.Helper.Models;
using PersonelManagement.Core.Model;
using PersonelManagement.Core.Model.Context;
using Service.Core.Service;
namespace PersonelManagement.Core.Service
{
    public interface IUserSkillLogService : IService<UserSkillLog, CreateUserSkillRequestDto, BoolResult, UpdateUserSkillRequestDto, BoolResult,object,BoolResult,object, PagedListUserSkillResponseDto, PagedListUserSkillRequestDto, PagedListUserSkillResponseDto>
	{
        public Task CreateAsync(UserSkill dto, CancellationToken cancellationToken);
    }
}

