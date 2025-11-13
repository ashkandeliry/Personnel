using HRBoxLibrary.Helper.Utilities;
using HRBoxLibrary.Helper.Models;
using Service.Core.Service;
using PersonelManagement.Core.Model;
using PersonelManagement.Core.Model.Context;
namespace PersonelManagement.Core.Service
{
	public interface IUserAchivementsLogService : IService<UserAchivementLog, object,BoolResult, object, BoolResult,object,BoolResult,object, object, object, object>
	{
        public Task CreateAsync(UserAchivement dto, CancellationToken cancellationToken);

    }
}

