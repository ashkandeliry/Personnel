using HRBoxLibrary.Helper.Utilities;
using HRBoxLibrary.Helper.Models;
using Service.Core.Service;
using PersonelManagement.Core.Model;
using PersonelManagement.Core.Model.Context;
namespace PersonelManagement.Core.Service
{
	public interface ISocialMediaLogService : IService<SocialMediaLog,SocialMediaLogInsertInputVM,BoolResult,SocialMediaLogUpdateInputVM,BoolResult,object,BoolResult,object,SocialMediaLogOuputDTO,SocialMediaLogListFilterVM,SocialMediaLogOuputDTO>
	{
        public Task CreateAsync(SocialMedium dto, CancellationToken cancellationToken);

    }
}

