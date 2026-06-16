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
using System.Data.Entity;

namespace PersonelManagement.Infrastructure.DAL;

public class UserEducationRepository : Repository<UserEducation>, IUserEducationRepository
{
    private readonly IUnitOfWork _unitOfWork;
    public UserEducationRepository(PersonnelDbv20Context dbContext, IUnitOfWork unitOfWork, IHttpContextAccessor httpContextAccessor, IConfiguration configuration, IRequestInfo requestInfo) : base(dbContext, requestInfo)
    {
        _unitOfWork = unitOfWork;

    }

    public async Task<List<UserEducation>> GetAllForElasticsAsync(CancellationToken cancellationToken)
    {
        return await Table.AsNoTracking().Where(w => w.DeletedOnDate == null).ToListAsync(cancellationToken);
    }

    public async Task<SPResult<EducationDtoList>> GetByParam(EducationListVM model)
    {
        var result = await QueryHelper.GetQueryMultipleTwoParamAsync<EducationDto, ListTotalCountVM>(_unitOfWork, "[dbo].[usp_GetUserEducationByParams]", model);
        return new SPResult<EducationDtoList>()
        {
            isSuccessful = result.isSuccessful,
            errorMessage = result.errorMessage,
            data = new EducationDtoList()
            {
                result = result.dataT,
                totalCount = result.dataG.totalRecords,
            }
        };
    }
}



