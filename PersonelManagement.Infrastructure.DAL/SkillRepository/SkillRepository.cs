using HRBoxLibrary.Helper.Utilities;
using HRBoxLibrary.Helper.Extensions;
using HRBoxLibrary.Helper;
using Microsoft.EntityFrameworkCore;
using PersonelManagement.Core.DataSource;
using PersonelManagement.Core.Model;
using PersonelManagement.Core.Model.Context;
using Service.Infrastructure.DAL.Repositories;

namespace PersonelManagement.Infrastructure.DAL
{
    public class SkillRepository : Repository<Skill>, ISkillRepository
    {
        public SkillRepository(PersonnelDbv20Context dbContext, IRequestInfo requestInfo) : base(dbContext, requestInfo)
        {
        }

        public Task<PagedResult<Skill>> List(int PageIndex, int Pagesize, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        public Task<PagedResult<Skill>> ListByParentIdAndType(long parentId, int type, int PageIndex, int Pagesize, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        public Task<PagedResult<Skill>> RootListByType(int type, int PageIndex, int Pagesize, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        //TODO move to sp
        /*
        public async Task<PagedResult<Skill>> List(int PageIndex, int Pagesize, CancellationToken cancellationToken)
        {
            int TotalCount = 0;
            TotalCount = await Table.CountAsync(cancellationToken);
            return await Table.GetPagedAsync(PageIndex, Pagesize, TotalCount, cancellationToken);
        }
        public async Task<PagedResult<Skill>> RootListByType(int type, int PageIndex, int Pagesize, CancellationToken cancellationToken)
        {
            int TotalCount = 0;
            TotalCount = await Table.Where(o => o.SkillType == type && o.ParentSkillId == null).CountAsync(cancellationToken);
            return await Table.Where(o => o.SkillType == type && o.ParentSkillId == null).GetPagedAsync(PageIndex, Pagesize, TotalCount, cancellationToken);
        }
        public async Task<PagedResult<Skill>> ListByParentIdAndType(long parentId, int type, int PageIndex, int Pagesize, CancellationToken cancellationToken)
        {
            int TotalCount = 0;
            TotalCount = await Table.Where(o => o.SkillType == type && o.ParentSkillId == parentId).CountAsync(cancellationToken);
            return await Table.Where(o => o.SkillType == type && o.ParentSkillId == parentId).GetPagedAsync(PageIndex, Pagesize, TotalCount, cancellationToken);
        }
         
         */
    }
}

