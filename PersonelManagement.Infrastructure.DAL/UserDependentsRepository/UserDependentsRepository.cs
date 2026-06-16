using GetWay.Share.Model.GeneralModels.CommonModels;
using HRBoxLibrary.Helper;
using HRBoxLibrary.Helper.Extensions;
using HRBoxLibrary.Helper.Models;
using HRBoxLibrary.Helper.QueryHelper;
using HRBoxLibrary.Helper.Utilities;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Personel.Core.Model;
using PersonelManagement.Core.DataSource;
using PersonelManagement.Core.Model.Context;
using Service.Infrastructure.DAL.Repositories;

namespace PersonelManagement.Infrastructure.DAL;


public class UserDependentsRepository : Repository<UserDependent>, IUserDependentsRepository
{
    private readonly IUnitOfWork _unitOfWork;

    public UserDependentsRepository(PersonnelDbv20Context dbContext, IUnitOfWork unitOfWork, IHttpContextAccessor httpContextAccessor, IConfiguration configuration, IRequestInfo requestInfo) : base(dbContext, requestInfo)
    {
        _unitOfWork = unitOfWork;

    }
    public async Task<PagedResult<UserDependent>> ListAsync(long UserId, int pageIndex, int pageSize, bool? isDependents, bool? isRelatives, CancellationToken cancellationToken = default)
    {
        var query = Table.Where(x => x.UserId == UserId && x.DeletedOnDate == null);

        if (isDependents.HasValue)
            query = query.Where(x => x.IsDependents == isDependents.Value);

        if (isRelatives.HasValue)
            query = query.Where(x => x.IsRelatives == isRelatives.Value);

        int totalCount = await query.CountAsync(cancellationToken);

        return await query.GetPagedAsync(pageIndex, pageSize, totalCount, cancellationToken);
    }
    public async Task<SPResult<UserDependentsOuputDTOList>> GetByParam(UserDependentsListFilterVM model)
    {
        var result = await QueryHelper.GetQueryMultipleTwoParamAsync<UserDependentsOuputDTO, ListTotalCountVM>(_unitOfWork, "[dbo].[usp_GetUserDependentByParams]", model);
        return new SPResult<UserDependentsOuputDTOList>()
        {
            isSuccessful = result.isSuccessful,
            errorMessage = result.errorMessage,
            data = new UserDependentsOuputDTOList()
            {
                result = result.dataT,
                totalCount = result.dataG.totalRecords,
            }
        };
    }
}

