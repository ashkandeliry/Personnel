using HRBoxLibrary.Helper.Utilities;
using HRBoxLibrary.Helper.Models;
using Service.Core.Service;
using PersonelManagement.Core.Model;
using PersonelManagement.Core.Model.Context;
namespace PersonelManagement.Core.Service
{
	public interface IUsersSocialMediaLogService : IService<UsersSocialMediaLog,UsersSocialMediaLogInsertInputVM,BoolResult,UsersSocialMediaLogUpdateInputVM,BoolResult,object,BoolResult,object,UsersSocialMediaLogOuputDTO,UsersSocialMediaLogListFilterVM,UsersSocialMediaLogOuputDTO>
	{
        public Task CreateAsync(UsersSocialMedium dto, CancellationToken cancellationToken);

    }
}

