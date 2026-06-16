using HRBoxLibrary.Helper.Models;
using HRBoxLibrary.Helper.Utilities;
using Personel.Core.Model;
using PersonelManagement.Core.Model.Context;
using Service.Core.DataSource;

namespace PersonelManagement.Core.DataSource;

public interface IUserAchivementsRepository : IRepository<UserAchivement>
{
    Task<SPResult<UserAchivementsDtoList>> GetByParam(UserAchivementsListVM model);

}