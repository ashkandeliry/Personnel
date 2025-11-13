using HRBoxLibrary.Helper.Utilities;
using HRBoxLibrary.Helper.Extensions;
using HRBoxLibrary.Helper;
using Microsoft.EntityFrameworkCore;
using PersonelManagement.Core.DataSource;
using PersonelManagement.Core.Model;
using PersonelManagement.Core.Model.Context;
using Service.Infrastructure.DAL.Repositories;
namespace PersonelManagement.Infrastructure.DAL
{
	public class UserSkillLogRepository : Repository<UserSkillLog>, IUserSkillLogRepository
    {
		public UserSkillLogRepository(PersonnelDbv20Context dbContext , IRequestInfo requestInfo) : base(dbContext , requestInfo)
		{
		}
	}
}

