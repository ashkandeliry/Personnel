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
    public interface IUserHealthLogService : IService<UserHealthRecordLog, UsersHealthInsertInputVM, BoolResult, UsersHealthUpdateInputVM, BoolResult, object, BoolResult, object, UsersHealthOuputDTO, UsersHealthListFilterVM, UsersHealthOuputDTO>
    {
        public Task CreateAsync(UserHealthRecord model, CancellationToken cancellationToken);
    }
}
