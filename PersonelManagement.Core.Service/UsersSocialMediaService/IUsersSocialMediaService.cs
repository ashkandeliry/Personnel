using HRBoxLibrary.Helper.Utilities;
using HRBoxLibrary.Helper.Models;
using Service.Core.Service;
using PersonelManagement.Core.Model;
using PersonelManagement.Core.Model.Context;
using HRBoxLibrary.Helper.Enum;
using Personel.Core.Model;

namespace PersonelManagement.Core.Service
{
    public interface IUsersSocialMediaService : IService<UsersSocialMedium, UsersSocialMediaInsertInputVM, BoolResult, UsersSocialMediaUpdateInputVM, BoolResult, object, BoolResult, object, UsersSocialMediaOuputDTO, UsersSocialMediaListFilterVM, UsersSocialMediaOuputDTO>
    {
        public Task<BoolResult> CreateAsync(UsersSocialMediaInsertInputVM dto, CancellationToken cancellationToken);
        public Task<BoolResult> UpdateAsync(long id, UsersSocialMediaUpdateInputVM dto, CancellationToken cancellationToken);
        public Task<BoolResult> DeleteAsync(long id, CancellationToken cancellationToken);
        public Task<UsersSocialMediaOuputDTO> GetAsync(long id, CancellationToken cancellationToken);
        public Task<PagedResult<UsersSocialMediaOuputDTO>> ListAsync(UsersSocialMediaListFilterVM dto, CancellationToken cancellationToken);

    }
}

