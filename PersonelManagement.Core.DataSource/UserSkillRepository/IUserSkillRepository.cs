using HRBoxLibrary.Helper.Utilities;
using PersonelManagement.Core.Model.Context;
using PersonelManagement.Core.Model;
using Service.Core.DataSource;
using GetWay.Share.Model.Personel.Core.Model.UserSkill.Response;
namespace PersonelManagement.Core.DataSource
{
    public interface IUserSkillRepository : IRepository<UserSkill>
    {
        Task<PagedResult<UserSkill>> List(int PageIndex, int Pagesize, long UserId, CancellationToken cancellationToken);
        Task<UserSkill?> GetBySkillIdAndUserId(long skillId, long userId, CancellationToken cancellationToken);
        Task<List<long?>> GetAllUserSkillAsync(long usreId, int type, CancellationToken cancellationToken);
        Task<List<GetUserSkillPercentResponseDto>> SearchUserSkillByType(long userId, int type, CancellationToken cancellationToken);
    }
}

