using GetWay.Share.Model.Personel.Core.Model;
using HRBoxLibrary.Helper.Enum;
using HRBoxLibrary.Helper.Models;
using HRBoxLibrary.Helper.Utilities;
using PersonelManagement.Core.Model.Context;
using PersonelManagement.Core.Model;
using Service.Core.Service;
using Microsoft.AspNetCore.Mvc;
using GetWay.Share.Model.Personel.Core.Model.EducationVM;


namespace PersonelManagement.Core.Service
{
    public interface IUserHealthService : IService<UserHealthRecord, UsersHealthInsertInputVM, BoolResult, UsersHealthUpdateInputVM, BoolResult, object, BoolResult, object, UsersHealthOuputDTO, UsersHealthListFilterVM, UsersHealthOuputDTO>
    {
        public Task<BoolResult> CreateAsync(UsersHealthInsertInputVM model, CancellationToken cancellationToken);
        public Task<BoolResult> DeleteAsync(long id, CancellationToken cancellationToken);
        public Task<BoolResult> UpdateAsync(long id, UsersHealthUpdateInputVM model, CancellationToken cancellationToken);
        public Task<PagedResult<UsersHealthOuputDTO>> ListAsync(UsersHealthListFilterVM dto, int? pageSize, int? pageIndex, CancellationToken cancellationToken);
        public Task<UsersHealthOuputDTO> GetAsync(long id, CancellationToken cancellationToken);
    }
}
