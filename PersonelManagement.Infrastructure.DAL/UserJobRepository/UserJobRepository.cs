using GetWay.Share.Model.GeneralModels.CommonModels;
using HRBoxLibrary.Helper;
using HRBoxLibrary.Helper.Models;
using HRBoxLibrary.Helper.QueryHelper;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Personel.Core.Model;
using PersonelManagement.Core.DataSource;
using PersonelManagement.Core.Model.Context;
using Service.Infrastructure.DAL.Repositories;

namespace PersonelManagement.Infrastructure.DAL;

public class UserJobRepository : Repository<UserJob>, IUserJobRepository
{
    private readonly IRequestInfo _requestInfo;
    private readonly IUnitOfWork _unitOfWork;

    public UserJobRepository(PersonnelDbv20Context dbContext, IUnitOfWork unitOfWork, IHttpContextAccessor httpContextAccessor, IConfiguration configuration, IRequestInfo requestInfo) : base(dbContext, requestInfo)
    {
        _requestInfo = requestInfo;
        _unitOfWork = unitOfWork;

    }



    public async Task<SPResult<UserJobOuputDTOList>> GetByParam(UserJobListFilterVM model)
    {
        var result = await QueryHelper.GetQueryMultipleTwoParamAsync<UserJobOuputDTO, ListTotalCountVM>(_unitOfWork, "[dbo].[usp_GetUserJobByParams]", model);
        return new SPResult<UserJobOuputDTOList>()
        {
            isSuccessful = result.isSuccessful,
            errorMessage = result.errorMessage,
            data = new UserJobOuputDTOList()
            {
                result = result.dataT,
                totalCount = result.dataG.totalRecords,
            }
        };
    }
    public async Task<List<UserJob>> GetByUserOrganizationId(long userOrganizationId, CancellationToken cancellationToken)
    {
        return await Table.Where(w => w.UserOrganizationId == userOrganizationId && w.DeletedOnDate == null).ToListAsync(cancellationToken);
    }

}