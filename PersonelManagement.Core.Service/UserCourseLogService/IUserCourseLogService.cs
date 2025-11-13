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
    public interface IUserCourseLogService : IService<UserCourseLog, UsersCourseInsertInputVM, BoolResult, UsersCourseUpdateInputVM, BoolResult, object, BoolResult, object, UserCourseOuputDTO, UsersCourseListFilterVM, UserCourseListOuputDTO>
    {
        public Task CreateAsync(UserCourse model, CancellationToken cancellationToken);
    }
}
