using HRBoxLibrary.Helper.Utilities;
using ProjectManagement.Core.Model;
namespace PersonelManagement.Core.Service
{
    public interface ITaskReportService //: IService<Skill, CreateSkillRequestDto, BoolResult, UpdateSkillRequestDto, BoolResult,object,BoolResult,object, PagedListSkillResponseDto, PagedListSkillRequestDto, PagedListSkillResponseDto>
	{
        public Task<PagedResult<TaskReportOnPersonnelListDTO>> ListAsync(int? pageSize, int? pageIndex, CancellationToken cancellationToken);
    }
}

