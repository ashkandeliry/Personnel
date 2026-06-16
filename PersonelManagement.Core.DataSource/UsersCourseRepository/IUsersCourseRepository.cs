using HRBoxLibrary.Helper.Utilities;
using PersonelManagement.Core.Model.Context;
using PersonelManagement.Core.Model;
using Service.Core.DataSource;
using HRBoxLibrary.Helper.Models;
using Personel.Core.Model;

namespace PersonelManagement.Core.DataSource
{
	public interface IUsersCourseRepository : IRepository<UserCourse>
	{
        Task<SPResult<UsersCourseOuputDTOList>> GetByParam(UsersCourseListFilterVM model);

    }
}

