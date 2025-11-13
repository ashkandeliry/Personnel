using HRBoxLibrary.Helper.Utilities;
using PersonelManagement.Core.Model.Context;
using PersonelManagement.Core.Model;
using Service.Core.DataSource;
namespace PersonelManagement.Core.DataSource
{
    public interface ISkillRepository : IRepository<Skill>
    {
        Task<PagedResult<Skill>> List(int PageIndex, int Pagesize, CancellationToken cancellationToken);
        Task<PagedResult<Skill>> RootListByType(int type, int PageIndex, int Pagesize, CancellationToken cancellationToken);
        Task<PagedResult<Skill>> ListByParentIdAndType(long parentId, int type, int PageIndex, int Pagesize, CancellationToken cancellationToken);
    }
}

