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
    public class OrganizationRepository : Repository<Organization>, IOrganizationRepository
    {
        private readonly IUnitOfWork _unitOfWork;

        public OrganizationRepository(PersonnelDbv20Context dbContext, IRequestInfo requestInfo, IUnitOfWork unitOfWork) : base(dbContext, requestInfo)
        {
            _unitOfWork = unitOfWork;

        }

        public async Task<List<Organization>> GetByIds(List<int> ids, CancellationToken cancellationToken)
        {
            return await Table.Where(w => ids.Contains(w.Id)).ToListAsync(cancellationToken);
        }

        public async Task<PagedResult<Organization>> List(int PageIndex, int Pagesize, CancellationToken cancellationToken)
        {
            int TotalCount = 0;
            TotalCount = await Table.Where(w => !w.IsDelete).CountAsync(cancellationToken);
            return await Table.Where(w => !w.IsDelete).GetPagedAsync(PageIndex, Pagesize, TotalCount, cancellationToken);
        }
        public async Task<int> GetEmployeeCount(int id, CancellationToken cancellationToken)
        {
            var org = await Table
          .Include(x => x.UserOrganizations)
          .FirstOrDefaultAsync(x => x.Id == id && !x.IsDelete, cancellationToken);
            return org.UserOrganizations.Count(u => !u.IsDelete);
        }
        public async Task<SPResult<OrganizationOuputDTOList>> GetByParam(OrganizationListFilterVM model)
        {
            var result = await QueryHelper.GetQueryMultipleTwoParamAsync<OrganizationOuputDTO, ListTotalCountVM>(_unitOfWork, "[dbo].[usp_GetOrganizationByParams]", model);
            return new SPResult<OrganizationOuputDTOList>()
            {
                isSuccessful = result.isSuccessful,
                errorMessage = result.errorMessage,
                data = new OrganizationOuputDTOList()
                {
                    result = result.dataT,
                    totalCount = result.dataG.totalRecords,
                }
            };
        }
        public async Task<List<Organization>> GetByPackageId(long packageId, CancellationToken cancellationToken)
        {
            return await Table.Where(w => w.PackageId == packageId && w.DeletedOnDate == null).ToListAsync(cancellationToken);
        }
        public async Task IncrementEmployeeCountAsync(int organizationId, CancellationToken cancellationToken)
        {
            await Table
                .Where(o => o.Id == organizationId)
                .ExecuteUpdateAsync(
                    s => s.SetProperty(
                         o => o.EmployeeCount,
                         o => (o.EmployeeCount ?? 0) + 1
                    ),
                    cancellationToken
                );
        }

        public async Task<List<Organization>> GetAllForElasticsAsync(CancellationToken cancellationToken)
        {
            return await Table.AsNoTracking().Where(w => w.DeletedOnDate == null).ToListAsync(cancellationToken);
        }

    }
}

