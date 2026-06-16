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

        public async Task<List<User>> GetByOrganizationId(int OrganizationId, CancellationToken cancellationToken)
        {
            return await Table.Where(w => w.DefaultOrganizationId == OrganizationId).ToListAsync(cancellationToken);
        }

        public async Task<List<User>> GetAllForElasticsAsync(CancellationToken cancellationToken)
        {
            return await Table.AsNoTracking().Where(w => w.DeletedOnDate == null).ToListAsync(cancellationToken);
        }
        public async Task<User?> GetByUserName(string UserName, CancellationToken cancellationToken)
        {
            return await Table.Where(w => w.Username == UserName).FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<User?> GetByUserNameAndPassword(string UserName, string Password, CancellationToken cancellationToken)
        {
            return await Table.Where(w => w.Username == UserName && w.Password == Password).FirstOrDefaultAsync(cancellationToken);
        }
        public async Task<User?> GetByUserId(long userId, CancellationToken cancellationToken)
        {
            return await Table.Where(w => w.UserId == userId).FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<List<User>> GetByListUserId(List<long> Ids, CancellationToken cancellationToken)
        {
            return await Table.Where(w => Ids.Contains(w.UserId) && w.DeletedOnDate == null).ToListAsync(cancellationToken);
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
       
        
        public async Task<SPResult<Search_User_List_Model>> GetUsersByPositionIdAsync(Filter_UserByPosition_Model model)
        {
            var result = await QueryHelper.GetQueryMultipleTwoParamAsync<Search_User_Model, ListTotalCountVM>(_unitOfWork, "[dbo].[usp_GetUsersByPositionId]", model);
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


        public async Task<SPResult<User_List_Model>> SearchAllLowerUserPositionsByPositionId(User_Input_Model model)
        {
            var result = await QueryHelper.GetQueryMultipleTwoParamAsync<User_Get_Model, ListTotalCountVM>(_unitOfWork, "[dbo].[usp_GetAllLowerUserPositionsByPositionId]", model);
            return new SPResult<User_List_Model>()
            {
                isSuccessful = result.isSuccessful,
                errorMessage = result.errorMessage,
                data = new User_List_Model()
                {
                    result = result.dataT,
                    totalCount = result.dataG.totalRecords
                }
            };
        }
        public async Task<SPResult<UserInfo_List_Model>> GetPersonnelInfo(UsersInfo_Input_Model model)
        {
            var result = await QueryHelper.GetQueryAsync<UserInfo_Get_Model>(_unitOfWork, "[dbo].[usp_GetPersonnelInfo]", model);
            return new SPResult<UserInfo_List_Model>()
            {
                isSuccessful = result.isSuccessful,
                errorMessage = result.errorMessage,
                data = new UserInfo_List_Model()
                {
                    result = result.data,
                    totalCount = result.data.Select(x => x.TotalCount).FirstOrDefault(),
                }
            };
        }
        public async Task<SPResult<UserOuputDTOList>> GetByParam(UserListFilterVM model)
        {
            var result = await QueryHelper.GetQueryMultipleTwoParamAsync<UserOuputDTO, ListTotalCountVM>(_unitOfWork, "dbo.usp_GetUserByParams", model);
            return new SPResult<UserOuputDTOList>()
            {
                isSuccessful = result.isSuccessful,
                errorMessage = result.errorMessage,
                data = new UserOuputDTOList()
                {
                    result = result.dataT,
                    totalCount = result.dataG.totalRecords,
                }
            };
        }
    }
}

