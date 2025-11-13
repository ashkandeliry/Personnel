using HRBoxLibrary.Helper.Utilities;
using HRBoxLibrary.Helper.Models;
using Service.Core.Service;
using PersonelManagement.Core.Model;
using PersonelManagement.Core.Model.Context;
namespace PersonelManagement.Core.Service
{
	public interface IUserRelationsLogService : IService<UserRelationsLog,UserRelationsLogInsertInputVM,BoolResult,UserRelationsLogUpdateInputVM,BoolResult,object,BoolResult,object,UserRelationsLogOuputDTO,UserRelationsLogListFilterVM,UserRelationsLogOuputDTO>
	{
        public Task CreateAsync(UserRelation dto, CancellationToken cancellationToken);

    }
}

