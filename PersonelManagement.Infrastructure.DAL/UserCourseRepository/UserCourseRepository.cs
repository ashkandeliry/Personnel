using GetWay.Share.Model.GeneralModels.CommonModels;
using HRBoxLibrary.Helper;
using HRBoxLibrary.Helper.Models;
using HRBoxLibrary.Helper.QueryHelper;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Personel.Core.Model;
using PersonelManagement.Core.DataSource;
using PersonelManagement.Core.Model.Context;
using Service.Infrastructure.DAL.Repositories;

namespace PersonelManagement.Infrastructure.DAL;

public class UserCourseRepository : Repository<UserCourse>, IUsersCourseRepository
{
    private readonly IUnitOfWork _unitOfWork;

    public UserCourseRepository(PersonnelDbv20Context dbContext, IHttpContextAccessor httpContextAccessor,
        IConfiguration configuration, IRequestInfo requestInfo, IUnitOfWork unitOfWork) : base(dbContext, requestInfo)
    {
        _unitOfWork = unitOfWork;
    }
    public async Task<SPResult<UsersCourseOuputDTOList>> GetByParam(UsersCourseListFilterVM model)
    {
        var result = await QueryHelper.GetQueryMultipleTwoParamAsync<UsersCourseOuputDTO, ListTotalCountVM>(_unitOfWork, "[dbo].[usp_GetUserCourseByParams]", model);
        return new SPResult<UsersCourseOuputDTOList>()
        {
            isSuccessful = result.isSuccessful,
            errorMessage = result.errorMessage,
            data = new UsersCourseOuputDTOList()
            {
                result = result.dataT,
                totalCount = result.dataG.totalRecords,
            }
        };
    }
}