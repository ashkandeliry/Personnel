using HRBoxLibrary.Helper.Models;
using HRBoxLibrary.Helper.Utilities;
using Personel.Core.Model;
using PersonelManagement.Core.Model.Context;
using Service.Core.DataSource;

namespace PersonelManagement.Core.DataSource
{
    public interface IUserSkillRepository : IRepository<UserSkill>
    {
        Task<PagedResult<UserSkill>> List(int PageIndex, int Pagesize, long UserId, CancellationToken cancellationToken);
        Task<UserSkill?> GetBySkillIdAndUserId(long skillId, long userId, CancellationToken cancellationToken);
        Task<SPResult<UserSkillDTOList>> GetByParams(UserSkillListFilterVm model);
        Task<List<UserSkill>> GetBySkillId(long skillId, CancellationToken cancellationToken);
        Task<List<long>> GetAllActiveIdsAsync(CancellationToken cancellationToken);
        Task<List<UserSkill>> GetAllForElasticsAsync(CancellationToken cancellationToken);
    }
}

