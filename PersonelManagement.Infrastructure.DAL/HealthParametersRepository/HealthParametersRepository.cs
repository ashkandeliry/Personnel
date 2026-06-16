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
    public class HealthParametersRepository : Repository<HealthParameter>, IHealthParametersRepository
    {
        private readonly IUnitOfWork _unitOfWork;
        public HealthParametersRepository(PersonnelDbv20Context dbContext, IRequestInfo requestInfo, IUnitOfWork unitOfWork) : base(dbContext, requestInfo)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<List<HealthParameter>> GetByids(List<int> ids, CancellationToken cancellationToken)
        {
            return await Table.Where(w => ids.Contains(w.Id)).ToListAsync(cancellationToken);
        }


        public async Task<SPResult<HeathParametersOutPutVMList>> GetByParam(HeathParametersFilterVM model)
        {
            var result = await QueryHelper.GetQueryMultipleTwoParamAsync<HeathParametersOutPutVM, ListTotalCountVM>(_unitOfWork, "[dbo].[usp_GetHealthByParams]", model);
            return new SPResult<HeathParametersOutPutVMList>()
            {
                isSuccessful = result.isSuccessful,
                errorMessage = result.errorMessage,
                data = new HeathParametersOutPutVMList()
                {
                    result = result.dataT,
                    totalCount = result.dataG.totalRecords,
                }
            };
        }

        public async Task<List<HealthParameter>> GetByOrganizationId(int organizationId, CancellationToken cancellationToken)
        {
            return await Table.Where(w => w.OrganizationId == organizationId && w.DeletedOnDate == null).ToListAsync(cancellationToken);
        }
        public async Task<HealthParameter> GetByParentId(int parentId, CancellationToken cancellationToken)
        {
            return await Table.Where(w => w.Id == parentId && w.DeletedOnDate == null).FirstOrDefaultAsync(cancellationToken);

        }

    }
}

