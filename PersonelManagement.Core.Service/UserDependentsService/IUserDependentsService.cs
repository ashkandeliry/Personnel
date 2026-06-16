using GetWay.Share.Model.Personel.Core.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HRBoxLibrary.Helper.Enum;
using HRBoxLibrary.Helper.Models;
using HRBoxLibrary.Helper.Utilities;
using PersonelManagement.Core.Model.Context;
using PersonelManagement.Core.Model;
using Service.Core.Service;
using Microsoft.AspNetCore.Mvc;
using Personel.Core.Model;

namespace PersonelManagement.Core.Service
{
    public interface IUserDependentsService : IService<UserDependent, UserDependentsInsertInputVM, BoolResult, UserDependentsUpdateInputVM, BoolResult, object, BoolResult, object, UserDependentsOuputDTO, UserDependentsListFilterVM, UserDependentsOuputDTO>
    {
        public Task<BoolResult> CreateAsync(UserDependentsInsertInputVM model, CancellationToken cancellationToken);
        public Task<BoolResult> DeleteAsync(long id, CancellationToken cancellationToken);
        public Task<BoolResult> UpdateAsync(long id, UserDependentsUpdateInputVM model, CancellationToken cancellationToken);
        public Task<UserDependentsOuputDTO> GetAsync(long id, CancellationToken cancellationToken);
        public Task<ServiceResult<UserDependentsOuputDTOList>> GetByParams(UserDependentsListFilterVM model);

    }
}

