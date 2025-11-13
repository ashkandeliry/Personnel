using GetWay.Core.Model;
using GetWay.Share.Model.Enums;
using HRBoxLibrary.Helper;
using HRBoxLibrary.Helper.Extensions;
using HRBoxLibrary.Helper.Models;
using HRBoxLibrary.Helper.QueryHelper;
using HRBoxLibrary.Helper.Utilities;
using Microsoft.EntityFrameworkCore;
using PersonelManagement.Core.DataSource;
using PersonelManagement.Core.Model.Context;
using Service.Infrastructure.DAL.Repositories;
using System.Linq.Expressions;
using System.Reflection;
using static PersonelManagement.Core.Model.Position.PositionDapper;
using static PersonelManagement.Core.Model.User.UserDapper;
namespace PersonelManagement.Infrastructure.DAL
{
    public class UserRepository : Repository<User>, IUserRepository
    {
        private readonly IUnitOfWork _unitOfWork;

        public UserRepository(PersonnelDbv20Context dbContext, IRequestInfo requestInfo, IUnitOfWork unitOfWork) : base(dbContext, requestInfo)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<User?> GetByEmailAddress(string Email, CancellationToken cancellationToken)
        {
            return await Table.Where(w => w.Email == Email).FirstOrDefaultAsync(cancellationToken);
        }


        public async Task<User?> GetByMobileAsync(string Mobile, CancellationToken cancellationToken)
        {
            return await Table.Where(w => w.Mobile == Mobile).FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<User?> GetByNationalCodeAsync(string NationalCode, CancellationToken cancellationToken)
        {
            return await Table.Where(w => w.NationalCode == NationalCode).FirstOrDefaultAsync(cancellationToken);

        }

        public async Task<List<User>> GetByOrganizationId(long OrganizationId, CancellationToken cancellationToken)
        {
            return await Table.Where(w => w.DefaultOrganizationId == OrganizationId).ToListAsync(cancellationToken);
        }


        public async Task<User?> GetByUserName(string UserName, CancellationToken cancellationToken)
        {
            return await Table.Where(w => w.Username == UserName).FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<User?> GetByUserNameAndPassword(string UserName, string Password, CancellationToken cancellationToken)
        {
            return await Table.Where(w => w.Username == UserName && w.Password == Password).FirstOrDefaultAsync(cancellationToken);
        }
        public async Task<User?> GetByUserId(long UserId, CancellationToken cancellationToken, params Expression<Func<User, object>>[] includes)
        {
            return await Table.Where(w => w.UserId == UserId).FirstOrDefaultAsync(cancellationToken);
        }
        public async Task<List<User>> GetByListUserId(List<long> Ids, CancellationToken cancellationToken)
        {
            return await Table.Where(w => Ids.Contains(w.UserId)).ToListAsync(cancellationToken);
        }


        public async Task<PagedResult<User>> List(int pageIndex, int pageSize, CancellationToken cancellationToken, string fullName = "")
        {
            int TotalCount = 0;
            if (string.IsNullOrWhiteSpace(fullName))
            {
                TotalCount = await Table.Where(w => w.IsDelete == false).Include(i => i.UserDetails).CountAsync(cancellationToken);
                return await Table.Where(w => w.IsDelete == false).Include(i => i.UserDetails).GetPagedAsync(pageIndex, pageSize, TotalCount, cancellationToken);
            }
            else
            {
                TotalCount = await Table.Where(w => w.IsDelete == false && w.FirstName.Contains(fullName) || w.LastName.Contains(fullName)).Include(i => i.UserDetails).CountAsync(cancellationToken);
                return await Table.Where(w => w.IsDelete == false && w.FirstName.Contains(fullName) || w.LastName.Contains(fullName)).Include(i => i.UserDetails).GetPagedAsync(pageIndex, pageSize, TotalCount, cancellationToken);
            }
        }

        public async Task<SPResult<Subsidy_User_List_Model>> SearchAllLowerUserPositionsByPositionId(Subsidy_User_Input_Model model)//todo
        {
            var result = await QueryHelper.GetQueryMultipleTwoParamAsync<Subsidy_User_Get_Model, ListTotalCount_Model>(_unitOfWork, "[dbo].[usp_GetAllLowerUserPositionsByPositionId]", model);
            return new SPResult<Subsidy_User_List_Model>()
            {
                isSuccessful = result.isSuccessful,
                errorMessage = result.errorMessage,
                data = new Subsidy_User_List_Model()
                {
                    result = result.dataT,
                    totalCount = result.dataG.totalRecords
                }
            };
        }
        public Task<PagedResult<User>> GetPersonnelInfo(List<GetPersonnelInfoForSalaryFiltersDTO> filters, int pageIndex, int pageSize, CancellationToken cancellationToken)//todo
        {
            throw new NotImplementedException();
        }

        //TODO move to sp

        /*
       
        


        public async Task<PagedResult<User>> GetPersonnelInfo(List<GetPersonnelInfoForSalaryFiltersDTO> filters,int pageIndex,int pageSize,CancellationToken cancellationToken)
        {
            var query = Table
                .Include(u => u.UserDetails)
                .Include(u => u.UserOrganizations)
                .ThenInclude(i=>i.Organization)
                .Include(u => u.UserPositions)
                .ThenInclude(i=>i.Position)
                .Include(u => u.UserJobs)
                .Where(user =>
                    filters.Any(filter =>
                        user.UserId == filter.UserId &&
                        user.CreatedOnDate.Year == filter.Year &&
                        user.CreatedOnDate.Month == filter.Month &&
                        (
                            filter.SectionId == null || filter.Section == null ||
                            (
                                filter.Section == PersonnelBySectionSplitor.Organization &&
                                user.UserOrganizations.Any(o => o.OrganizationId == filter.SectionId)
                            ) ||
                            (
                                filter.Section == PersonnelBySectionSplitor.Job &&
                                user.UserJobs.Any(j => j.IndustryId == filter.SectionId)
                            ) ||
                            (
                                filter.Section == PersonnelBySectionSplitor.Position &&
                                user.UserPositions.Any(p => p.PositionId == filter.SectionId)
                            )
                        )
                    ));

            var totalCount = await query.CountAsync(cancellationToken);

            return await query.GetPagedAsync(pageIndex, pageSize, totalCount, cancellationToken);
        }

        public async Task<List<User>> SearchAllLowerUserPositionsByPositionId(CancellationToken cancellationToken, long positionId, int type = -1, int level = -1, bool IsDeleted = false)
        {
            //string condition = "";
            //if (type >= 0)
            //    condition = " and type=" + type;
            //if (level >= 0)
            //    condition = " and level<" + level;
            // var data= FormattableStringFactory.Create(condition);
            FormattableString query = $@"WITH positionwith AS (
			SELECT a.*
				  FROM Position a
			WHERE Id = {positionId} and IsDeleted={IsDeleted}
			UNION ALL
			SELECT a.*
			FROM Position a JOIN positionwith c ON a.ParentId = c.id and  c.IsDeleted={IsDeleted} and a.IsDeleted={IsDeleted}) 
			select ud.* from UserPosition up inner join
users ud on ud.UserId=up.UserId where up.PositionId in 
 (select Id from positionwith where IsDeleted={IsDeleted}) ";
            return await Entities.FromSql(query).ToListAsync(cancellationToken);
        }
         */
    }
}

