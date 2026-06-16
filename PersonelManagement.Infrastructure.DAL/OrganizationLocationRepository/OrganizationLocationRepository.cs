using GetWay.Share.Model.GeneralModels.CommonModels;
using HRBoxLibrary.Helper;
using HRBoxLibrary.Helper.Extensions;
using HRBoxLibrary.Helper.Models;
using HRBoxLibrary.Helper.QueryHelper;
using HRBoxLibrary.Helper.Utilities;
using Microsoft.EntityFrameworkCore;
using Personel.Core.Model;
using PersonelManagement.Core.DataSource;
using PersonelManagement.Core.Model.Context;
using Service.Infrastructure.DAL.Repositories;

namespace PersonelManagement.Infrastructure.DAL
{
    public class OrganizationLocationRepository : Repository<OrganizationLocation>, IOrganizationLocationRepository
    {
        private readonly IUnitOfWork _unitOfWork;

        public OrganizationLocationRepository(PersonnelDbv20Context dbContext, IRequestInfo requestInfo, IUnitOfWork unitOfWork) : base(dbContext, requestInfo)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<PagedResult<OrganizationLocation>> List(int PageIndex, int Pagesize, CancellationToken cancellationToken)
        {
            int TotalCount = 0;
            TotalCount = await Table.Where(w => !w.IsDelete).Include(i => i.Organization).CountAsync(cancellationToken);
            return await Table.Where(w => !w.IsDelete).Include(i => i.Organization).GetPagedAsync(PageIndex, Pagesize, TotalCount, cancellationToken);
        }
        public async Task<SPResult<OrganizationLocationOuputDTOList>> GetByParam(OrganizationLocationListFilterVM model)
        {
            var result = await QueryHelper.GetQueryMultipleTwoParamAsync<OrganizationLocationOuputDTO, ListTotalCountVM>(_unitOfWork, "[dbo].[usp_GetOrganizationLocationByParams]", model);
            return new SPResult<OrganizationLocationOuputDTOList>()
            {
                isSuccessful = result.isSuccessful,
                errorMessage = result.errorMessage,
                data = new OrganizationLocationOuputDTOList()
                {
                    result = result.dataT,
                    totalCount = result.dataG.totalRecords,
                }
            };
        }
        public async Task<List<OrganizationLocation>> GetByOrganizationId(int organizationId, CancellationToken cancellationToken)
        {
            return await Table.Where(x => x.OrganizationId == organizationId && x.DeletedOnDate == null).ToListAsync(cancellationToken);
        }
    }
}

