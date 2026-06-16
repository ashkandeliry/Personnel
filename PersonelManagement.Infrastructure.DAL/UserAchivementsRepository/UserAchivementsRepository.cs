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

public class UserAchivementsRepository : Repository<UserAchivement>, IUserAchivementsRepository
{
    private readonly IUnitOfWork _unitOfWork;

    public UserAchivementsRepository(PersonnelDbv20Context dbContext, IHttpContextAccessor httpContextAccessor,
        IConfiguration configuration, IRequestInfo requestInfo, IUnitOfWork unitOfWork) : base(dbContext, requestInfo)
    {
        _unitOfWork = unitOfWork;

    }
    public async Task<SPResult<UserAchivementsDtoList>> GetByParam(UserAchivementsListVM model)
    {
        var result = await QueryHelper.GetQueryMultipleTwoParamAsync<UserAchivementsDto, ListTotalCountVM>(_unitOfWork, "[dbo].[usp_GetUserAchivementByParams]", model);
        return new SPResult<UserAchivementsDtoList>()
        {
            isSuccessful = result.isSuccessful,
            errorMessage = result.errorMessage,
            data = new UserAchivementsDtoList()
            {
                result = result.dataT,
                totalCount = result.dataG.totalRecords,
            }
        };
    }
}