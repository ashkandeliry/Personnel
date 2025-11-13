using HRBoxLibrary.Helper.Models;
using PersonelManagement.Core.Model.Context;
using PersonelManagement.Core.Model.Models.SkillModels;
using Service.Core.DataSource;
namespace PersonelManagement.Core.DataSource
{
    public interface ISkillRepository : IRepository<Skill>
    {
        Task<SPResult<Skill_List_Model>> GetByParams(Skill_List_Input_Model model);
    }
}

