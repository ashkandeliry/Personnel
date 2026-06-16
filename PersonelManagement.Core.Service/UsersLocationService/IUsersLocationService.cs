using HRBoxLibrary.Helper.Models;
using HRBoxLibrary.Helper.Utilities;
using Personel.Core.Model;

namespace PersonelManagement.Core.Service
{
    public interface IUsersLocationService 
    {
        public Task<BoolResult> CreateAsync(UsersLocationInsertInputVM dto, CancellationToken cancellationToken);
        public Task<BoolResult> DeleteAsync(long id, CancellationToken cancellationToken);
        public Task<UsersLocationOuputDTO> GetAsync(long id, CancellationToken cancellationToken);
        public Task<BoolResult> UpdateAsync(long id, UsersLocationUpdateInputVM dto, CancellationToken cancellationToken);
        public Task<PagedResult<UsersLocationOuputDTO>> ListAsync(UsersLocationListFilterVM dto, CancellationToken cancellationToken);
        Task<List<UsersLocationOuputDTO>> GetByUserIdAsync(long id, CancellationToken cancellationToken);
    }
}

