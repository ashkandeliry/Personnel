using HRBoxLibrary.Helper.Models;
using PersonelManagement.Core.Model;
using PersonelManagement.Core.Model.Context;
using Service.Core.Service;
namespace PersonelManagement.Core.Service
{
    public interface ISkillLogService : IService<SkillLog, CreateSkillRequestDto, BoolResult, UpdateSkillRequestDto, BoolResult,object,BoolResult,object, PagedListSkillResponseDto, PagedListSkillRequestDto, PagedListSkillResponseDto>
	{
        public Task CreateAsync(Skill dto, CancellationToken cancellationToken);
    }
}

