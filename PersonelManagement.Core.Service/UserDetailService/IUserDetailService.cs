using HRBoxLibrary.Helper.Utilities;
using HRBoxLibrary.Helper.Models;
using Service.Core.Service;
using PersonelManagement.Core.Model;
using PersonelManagement.Core.Model.Context;
using HRBoxLibrary.Helper.Enum;
using GetWay.Core.Model;
namespace PersonelManagement.Core.Service
{
    public interface IUserDetailService : IService<UserDetail, UserDetailInsertInputVM, BoolResult, UserDetailUpdateInputVM, BoolResult, object, BoolResult, object, UserDetailOuputDTO, UserDetailListFilterVM, UserDetailOuputDTO>
    {
        public Task<BoolResult> CreateAsync(UserDetailInsertInputVM dto, CancellationToken cancellationToken);
        public Task<BoolResult> DeleteAsync(long id, CancellationToken cancellationToken);
        public Task<UserDetailOuputDTO> GetAsync(long id, CancellationToken cancellationToken);
        public Task<UserDetailOuputDTO> GetByUserIdAsync(long id, CancellationToken cancellationToken);
        public Task<UserDetail> GetUserDetailByUserIdAsync(long id, CancellationToken cancellationToken);
        public Task<BoolResult> UpdateAsync(long id, UserDetailUpdateInputVM dto, CancellationToken cancellationToken);
        public Task<List<SmallUserDto>> GetAllEmployee(string states, string name, CancellationToken cancellationToken);

    }
}

