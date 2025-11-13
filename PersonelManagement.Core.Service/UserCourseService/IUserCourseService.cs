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
    public interface IUserCourseService : IService<UserCourse, UsersCourseInsertInputVM, BoolResult, UsersCourseUpdateInputVM, BoolResult, object, BoolResult, object, UserCourseOuputDTO, UsersCourseListFilterVM, UserCourseListOuputDTO>
    {
        public Task<BoolResult> CreateAsync(UsersCourseInsertInputVM model, CancellationToken cancellationToken);
        public Task<BoolResult> DeleteAsync(long id, CancellationToken cancellationToken);
        public Task<BoolResult> UpdateAsync(long id, UsersCourseUpdateInputVM model, CancellationToken cancellationToken);
        public Task<PagedResult<UserCourseListOuputDTO>> ListAsync(UsersCourseListFilterVM dto, int? pageSize, int? pageIndex, CancellationToken cancellationToken);
        public Task<UserCourseOuputDTO> GetAsync(long id, CancellationToken cancellationToken);
    }
}
