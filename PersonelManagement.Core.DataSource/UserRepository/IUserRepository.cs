using GetWay.Core.Model;
using HRBoxLibrary.Helper.Models;
using HRBoxLibrary.Helper.Utilities;
using PersonelManagement.Core.Model.Context;
using Service.Core.DataSource;
using System.Linq.Expressions;
using static PersonelManagement.Core.Model.User.UserDapper;
namespace PersonelManagement.Core.DataSource
{
    public interface IUserRepository : IRepository<User>
    {



        Task<PagedResult<User>> GetPersonnelInfo(List<GetPersonnelInfoForSalaryFiltersDTO> filters, int pageIndex, int pageSize, CancellationToken cancellationToken);
        Task<User?> GetByUserName(string UserName, CancellationToken cancellationToken);
        Task<User?> GetByUserId(long UserId, CancellationToken cancellationToken, params Expression<Func<User, object>>[] includes);
        Task<User?> GetByNationalCodeAsync(string NationalCode, CancellationToken cancellationToken);
        Task<User?> GetByEmailAddress(string Email, CancellationToken cancellationToken);
        Task<User?> GetByMobileAsync(string Mobile, CancellationToken cancellationToken);
        Task<List<User>> GetByListUserId(List<long> Ids, CancellationToken cancellationToken);
        Task<List<User>> GetByOrganizationId(long OrganizationId, CancellationToken cancellationToken);
        Task<PagedResult<User>> List(int pageIndex, int pageSize, CancellationToken cancellationToken, string fullName = null);
        Task<SPResult<Subsidy_User_List_Model>> SearchAllLowerUserPositionsByPositionId(Subsidy_User_Input_Model model);
        Task<User?> GetByUserNameAndPassword(string UserName, string Password, CancellationToken cancellationToken);
    }
}

