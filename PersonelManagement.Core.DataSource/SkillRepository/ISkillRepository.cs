
using HRBoxLibrary.Helper.Models;
using PersonelManagement.Core.Model.Context;
using Service.Core.DataSource;
using Personel.Core.Model;

namespace PersonelManagement.Core.DataSource
{
    public interface ISkillRepository : IRepository<Skill>
    {
        Task<SPResult<SkillOutPutDtoList>> GetByParams(SkilListFilterVm model);
    }
}

