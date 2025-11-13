using HRBoxLibrary.Helper;
using HRBoxLibrary.Helper.Extensions;
using HRBoxLibrary.Helper.Utilities;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using PersonelManagement.Core.DataSource;
using PersonelManagement.Core.Model.Context;
using Service.Infrastructure.DAL.Repositories;

namespace PersonelManagement.Infrastructure.DAL;

public class UserEducationLogRepository : Repository<UserEducationLog>, IUserEducationLogRepository
{
    public UserEducationLogRepository(PersonnelDbv20Context dbContext, IHttpContextAccessor httpContextAccessor, IConfiguration configuration, IRequestInfo requestInfo) : base(dbContext, requestInfo)
    {
    }
}