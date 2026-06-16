using GetWay.Share.Model.GeneralModels.CommonModels;
using HRBoxLibrary.Helper;
using HRBoxLibrary.Helper.Extensions;
using HRBoxLibrary.Helper.Models;
using HRBoxLibrary.Helper.QueryHelper;
using HRBoxLibrary.Helper.Utilities;
using Microsoft.EntityFrameworkCore;
using Personel.Core.Model;
using PersonelManagement.Core.DataSource;
using PersonelManagement.Core.Model.Context;
using Service.Infrastructure.DAL.Repositories;

namespace PersonelManagement.Infrastructure.DAL
{
    public class UserSkillRepository : Repository<UserSkill>, IUserSkillRepository
    {
        private readonly IUnitOfWork _unitOfWork;
        public UserSkillRepository(PersonnelDbv20Context dbContext, IRequestInfo requestInfo, IUnitOfWork unitOfWork) : base(dbContext, requestInfo)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<PagedResult<UserSkill>> List(int PageIndex, int Pagesize, long UserId, CancellationToken cancellationToken)
        {
            int TotalCount = 0;
            TotalCount = await Table.Where(w => !w.IsDelete && w.UserId == UserId).Include(i => i.Skill).CountAsync(cancellationToken);
            return await Table.Where(w => !w.IsDelete && w.UserId == UserId).Include(i => i.Skill).GetPagedAsync(PageIndex, Pagesize, TotalCount, cancellationToken);
        }
        public async Task<UserSkill?> GetBySkillIdAndUserId(long skillId, long userId, CancellationToken cancellationToken)
        {
            return await Table.Where(w => !w.IsDelete && w.UserId == userId && w.SkillId == skillId).Include(i => i.Skill).FirstOrDefaultAsync(cancellationToken);
        }
        public async Task<List<UserSkill>> GetAllForElasticsAsync(CancellationToken cancellationToken)
        {
            return await Table.AsNoTracking().Where(w => w.DeletedOnDate == null).ToListAsync(cancellationToken);
        }

        public async Task<SPResult<UserSkillDTOList>> GetByParams(UserSkillListFilterVm model)
        {
            var result = await QueryHelper.GetQueryMultipleTwoParamAsync<UserSkillDTO, ListTotalCountVM>(_unitOfWork, "[dbo].[usp_GetUserSkillsByParams]", model);
            return new SPResult<UserSkillDTOList>()
            {
                isSuccessful = result.isSuccessful,
                errorMessage = result.errorMessage,
                data = new UserSkillDTOList()
                {
                    result = result.dataT,
                    totalCount = result.dataG.totalRecords
                }
            };
        }
        public async Task<List<UserSkill>> GetBySkillId(long skillId, CancellationToken cancellationToken)
        {
            return await Table.Where(w => w.SkillId == skillId && w.DeletedOnDate == null).ToListAsync(cancellationToken);
        }
        public async Task<List<long>> GetAllActiveIdsAsync(CancellationToken cancellationToken)
        {
            return await Table
                .Where(x => x.DeletedOnDate == null && x.IsDelete == false)
                .Select(x => x.Id)
                .ToListAsync(cancellationToken);
        }



        //TODO move to sp
        /*
        public async Task<List<GetUserSkillPercentResponseDto>> SearchUserSkillByType(long userId, int type, CancellationToken cancellationToken)
        {


            var userSkillParents = DbContext.Skills
                .Join(Table.Where(us => us.UserId == userId),
                      s => s.Id,
                      us => us.SkillId,
                      (s, us) => s.ParentSkillId)
                .Where(pid => pid != null)
                .GroupBy(pid => pid.Value)
                .Select(g => new { ParentId = g.Key, UserSkillCount = g.Count() });

            var totalsPerParent = DbContext.Skills
                .Where(c => c.ParentSkillId != null)
                .GroupBy(c => c.ParentSkillId.Value)
                .Select(g => new { ParentId = g.Key, Total = g.Count() });

            var result =
                from p in DbContext.Skills
                join pc in userSkillParents on p.Id equals pc.ParentId
                join t in totalsPerParent on p.Id equals t.ParentId
                where p.SkillType == type
                select new GetUserSkillPercentResponseDto
                {
                    Id = p.Id,
                    //ParentSkillId = p.ParentSkillId,
                    Title = p.Title,
                    //Total = t.Total,
                    //UserSkillCount = pc.UserSkillCount,
                    UserPersent = ((float)pc.UserSkillCount / t.Total) * 100
                };

            return await result.ToListAsync(cancellationToken);

        }

        public async Task<List<long?>> GetAllUserSkillAsync(long userId, int type, CancellationToken cancellationToken)
        {
            var query =
              from us in DbContext.UserSkills
              join s in DbContext.Skills on us.SkillId equals s.Id
              where us.UserId == userId && s.SkillType == type
              join s1 in DbContext.Skills on us.SkillId equals s1.Id into ParentId
              from s1 in ParentId.DefaultIfEmpty()
              join s2 in DbContext.Skills on s1.ParentSkillId equals s2.Id into skill2
              from s2 in skill2.DefaultIfEmpty()
              select new
              {
                  UserSkill = us.SkillId,
                  ParentId1 = s1.ParentSkillId,
                  ParentId2 = s2.ParentSkillId
              };
            var data = await query.ToListAsync(cancellationToken);
            return data.SelectMany(u => new[] { u.UserSkill, u.ParentId1, u.ParentId2 }).Where(o => o != null).Distinct().ToList();
        }
         */
        //   public async Task<List<UserSkill>> GetByUserIdAndSkillParentId(long skillParentId, long userId, int type)
        //   {
        //       var skills = DbContext.Skills
        //.Where(s => s.ParentSkillId == skillParentId
        //         && s.SkillType == type
        //         && DbContext.UserSkills.Any(us => us.UserId == userId && us.SkillId == s.Id))
        //.ToList();
        //   }
    }
}

