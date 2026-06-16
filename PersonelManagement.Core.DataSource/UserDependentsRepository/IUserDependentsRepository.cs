using HRBoxLibrary.Helper.Utilities;
using PersonelManagement.Core.Model.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Service.Core.DataSource;
using HRBoxLibrary.Helper.Models;
using Personel.Core.Model;

namespace PersonelManagement.Core.DataSource
{
    public interface IUserDependentsRepository : IRepository<UserDependent>
    {
        Task<PagedResult<UserDependent>> ListAsync(long UserId, int PageIndex, int Pagesize, bool? IsDependents, bool? IsRelatives, CancellationToken cancellationToken = default);
        Task<SPResult<UserDependentsOuputDTOList>> GetByParam(UserDependentsListFilterVM model);

    }
}
