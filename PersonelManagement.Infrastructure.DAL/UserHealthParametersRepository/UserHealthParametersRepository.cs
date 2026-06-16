using GetWay.Share.Model.GeneralModels.CommonModels;
using HRBoxLibrary.Helper;
using HRBoxLibrary.Helper.Models;
using HRBoxLibrary.Helper.QueryHelper;
using Microsoft.EntityFrameworkCore;
using Personel.Core.Model;
using PersonelManagement.Core.DataSource;
using PersonelManagement.Core.Model.Context;
using Service.Infrastructure.DAL.Repositories;

namespace PersonelManagement.Infrastructure.DAL
{
    public class UserHealthParametersRepository : Repository<UserHealthParameter>, IUserHealthParametersRepository
    {
        private readonly IUnitOfWork _unitOfWork;
        public UserHealthParametersRepository(PersonnelDbv20Context dbContext, IRequestInfo requestInfo, IUnitOfWork unitOfWork) : base(dbContext, requestInfo)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<UserHealthParameter> GetByParamId(int ParamId, CancellationToken cancellationToken)
        {
            return await Table.Where(w => w.DeletedOnDate == null && w.HealthParamId == ParamId).FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<List<UserHealthParameter>> List(UserHealthParametersFilter model, CancellationToken cancellationToken)
        {
            if (model.IsOnDuty != null)
                return await Table.Where(w => w.DeletedOnDate == null && w.UserId == model.UserId && w.IsOnDuty == model.IsOnDuty).ToListAsync(cancellationToken);
            else
                return await Table.Where(w => w.DeletedOnDate == null && w.UserId == model.UserId).ToListAsync(cancellationToken);
        }
        public async Task<List<UserHealthParameter>> GetByHealthParamId(int healthParamId, CancellationToken cancellationToken)
        {
            return await Table.Where(x => x.HealthParamId == healthParamId && x.DeletedOnDate == null).ToListAsync(cancellationToken);
        }

        public async Task<SPResult<UserHealthParametersDetailList>> GetByParam(UserHealthParametersFilter model)
        {
            var result = await QueryHelper.GetQueryMultipleTwoParamAsync<UserHealthParametersDetail, ListTotalCountVM>(_unitOfWork, "[dbo].[usp_GetUserHealthByParams]", model);
            return new SPResult<UserHealthParametersDetailList>()
            {
                isSuccessful = result.isSuccessful,
                errorMessage = result.errorMessage,
                data = new UserHealthParametersDetailList()
                {
                    result = result.dataT,
                    totalCount = result.dataG.totalRecords,
                }
            };
        }
        public async Task<UserHealthParameter> GetParentNamebyHealthId(int parentId, CancellationToken cancellationToken)
        {
            return await Table.Where(x => x.HealthParam.Id == parentId).FirstOrDefaultAsync(cancellationToken);
        }

    }
}

