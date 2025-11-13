using HRBoxLibrary.Helper.Utilities;
using PersonelManagement.Core.Model.Context;
using PersonelManagement.Core.Model;
using Service.Core.DataSource;
using GetWay.Share.Model.Personel.Core.Model.UserSkill.Response;
using HRBoxLibrary.Helper.Models;
using PersonelManagement.Core.Model.Models.SkillModels;

namespace PersonelManagement.Core.DataSource
{
    public interface IUserSkillRepository : IRepository<UserSkill>
    {
        Task<PagedResult<UserSkill>> List(int PageIndex, int Pagesize, long UserId, CancellationToken cancellationToken);
        Task<UserSkill?> GetBySkillIdAndUserId(long skillId, long userId, CancellationToken cancellationToken);
        Task<SPResult<UserSkill_List_Model>> GetByParams(UserSkill_List_Input_Dal_Model model);

    }
}

