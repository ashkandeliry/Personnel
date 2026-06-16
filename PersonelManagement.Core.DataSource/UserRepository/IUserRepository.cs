using HRBoxLibrary.Helper.Models;
using HRBoxLibrary.Helper.Utilities;
using Personel.Core.Model;
using PersonelManagement.Core.Model.Context;
using Service.Core.DataSource;

namespace PersonelManagement.Core.DataSource
{
    public interface IUserRepository : IRepository<User>
    {
        Task<SPResult<Search_User_List_Model>> SearchUsers(Filter_User_Model model);
        Task<User?> GetByUserName(string UserName, CancellationToken cancellationToken);
        Task<User?> GetByUserId(long UserId, CancellationToken cancellationToken);
        Task<User?> GetByNationalCodeAsync(string NationalCode, CancellationToken cancellationToken);
        Task<User?> GetByEmailAddress(string Email, CancellationToken cancellationToken);
        Task<User?> GetByMobileAsync(string Mobile, CancellationToken cancellationToken);
        Task<List<User>> GetByListUserId(List<long> Ids, CancellationToken cancellationToken);
        Task<List<User>> GetByOrganizationId(int OrganizationId, CancellationToken cancellationToken);
        Task<PagedResult<User>> List( int pageIndex, int pageSize, CancellationToken cancellationToken, string fullName = null);
        Task<SPResult<User_List_Model>> SearchAllLowerUserPositionsByPositionId(User_Input_Model model);
        Task<User?> GetByUserNameAndPassword(string UserName, string Password, CancellationToken cancellationToken);
        Task<SPResult<UserInfo_List_Model>> GetPersonnelInfo(UsersInfo_Input_Model model);
        Task<SPResult<UserOuputDTOList>> GetByParam(UserListFilterVM model);
        Task<List<User>> GetAllForElasticsAsync(CancellationToken cancellationToken);
        Task<SPResult<Search_User_List_Model>> GetUsersByPositionIdAsync(Filter_UserByPosition_Model model);
    }
}

