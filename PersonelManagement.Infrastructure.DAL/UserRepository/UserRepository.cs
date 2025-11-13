using HRBoxLibrary.Helper;
using HRBoxLibrary.Helper.Extensions;
using HRBoxLibrary.Helper.Models;
using HRBoxLibrary.Helper.QueryHelper;
using HRBoxLibrary.Helper.Utilities;
using Microsoft.EntityFrameworkCore;
using PersonelManagement.Core.DataSource;
using PersonelManagement.Core.Model.Context;
using PersonelManagement.Core.Model.Models.CommonModels;
using Service.Infrastructure.DAL.Repositories;
using System.Linq.Expressions;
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

        public async Task<SPResult<Search_User_List_Model>> SearchUsers(Filter_User_Model model)
        {
            var result = await QueryHelper.GetQueryMultipleTwoParamAsync<Search_User_Model, ListTotalCountVM>(_unitOfWork, "[dbo].[usp_GetUserByParams]", model);
            return new SPResult<Search_User_List_Model>()
            {
                isSuccessful = result.isSuccessful,
                errorMessage = result.errorMessage,
                data = new Search_User_List_Model()
                {
                    result = result.dataT,
                    totalCount = result.dataG.totalRecords
                }
            };
        }


        public async Task<SPResult<Subsidy_User_List_Model>> SearchAllLowerUserPositionsByPositionId(Subsidy_User_Input_Model model)
        {
            var result = await QueryHelper.GetQueryMultipleTwoParamAsync<Subsidy_User_Get_Model, ListTotalCountVM>(_unitOfWork, "[dbo].[usp_GetAllLowerUserPositionsByPositionId]", model);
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
        public async Task<SPResult<Subsidy_UserInfo_List_Model>> GetPersonnelInfo(Subsidy_UserInfo_Input_Model model)
        {
            var result = await QueryHelper.GetQueryAsync<Subsidy_UserInfo_Get_Model>(_unitOfWork, "[dbo].[usp_GetPersonnelInfo]", model);
            return new SPResult<Subsidy_UserInfo_List_Model>()
            {
                isSuccessful = result.isSuccessful,
                errorMessage = result.errorMessage,
                data = new Subsidy_UserInfo_List_Model()
                {
                    result = result.data,
                    totalCount = result.data.Select(x=>x.TotalCount).FirstOrDefault(),
                }
            };
        }
    }
}

