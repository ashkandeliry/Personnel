using GetWay.Share.Model.Personel.Core.Model;
using HRBoxLibrary.Helper.Enum;
using HRBoxLibrary.Helper.Models;
using HRBoxLibrary.Helper.Utilities;
using PersonelManagement.Core.Model.Context;
using PersonelManagement.Core.Model;
using Service.Core.Service;
using Microsoft.AspNetCore.Mvc;


namespace PersonelManagement.Core.Service
{
    public interface IUserAchivementsService : IService<UserAchivement, CreateUserAchivementsVM, BoolResult, UpdateUserAchivementsVM, BoolResult, object, BoolResult, object, UserAchivementsListVM, UserAchivementsListVM, UserAchivementsListVM>
    {
        public Task<BoolResult> CreateAsync(CreateUserAchivementsVM model, CancellationToken cancellationToken);
        public Task<BoolResult> DeleteAsync(long id, CancellationToken cancellationToken);
        public Task<BoolResult> UpdateAsync(long id, UpdateUserAchivementsVM model, CancellationToken cancellationToken);
        public Task<PagedResult<UserAchivementsDto>> ListAsync(UserAchivementsListVM dto, int? pageSize, int? pageIndex, CancellationToken cancellationToken);
        public Task<UserAchivementsDto> GetAsync(long id, CancellationToken cancellationToken);
    }
}
