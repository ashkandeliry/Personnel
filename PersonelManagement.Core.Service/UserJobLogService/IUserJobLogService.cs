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
    public interface IUserJobLogService : IService<UserJobsLog, UserJobInsertInputVM, BoolResult, UserJobUpdateInputVM, BoolResult, object, BoolResult, object, UserJobOuputDTO, UserJobListFilterVM, UserJobOuputDTO>
    {
        public Task CreateAsync(UserJob model, CancellationToken cancellationToken);
    }
}
