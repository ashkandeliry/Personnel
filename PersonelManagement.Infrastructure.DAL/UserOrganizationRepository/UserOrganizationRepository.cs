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
    public class UserOrganizationRepository : Repository<UserOrganization>, IUserOrganizationRepository
    {
        private readonly IUnitOfWork _unitOfWork;

        public UserOrganizationRepository(PersonnelDbv20Context dbContext, IRequestInfo requestInfo, IUnitOfWork unitOfWork) : base(dbContext, requestInfo)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<SPResult<UserOrganizationListDTO>> GetByParam(UserOrganizationListFilterVm model)
        {
            var result = await QueryHelper.GetQueryMultipleTwoParamAsync<UserOrganizationOutPutDTO, ListTotalCountVM>(_unitOfWork, "[dbo].[usp_GetUserOrganizationByParams]", model);

            return new SPResult<UserOrganizationListDTO>()
            {
                isSuccessful = result.isSuccessful,
                errorMessage = result.errorMessage,
                data = new UserOrganizationListDTO()
                {
                    result = result.dataT,
                    totalCount = result.dataG.totalRecords,
                }
            };
        }

        public async Task<List<UserOrganization>> GetByUserIdAsync(long UserId, CancellationToken cancellationToken)
        {
            return await Table.Include(i => i.Organization).Where(w => w.UserId == UserId && w.DeletedOnDate == null).ToListAsync(cancellationToken);
        }


        public async Task<UserOrganization> GetByPersonnelCodeAsync(int personnelCode, int organizationId, CancellationToken cancellationToken)
        {
            return await Table.Where(w => w.PersonnelCode == personnelCode && w.OrganizationId == organizationId && w.DeletedOnDate == null).FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<List<UserOrganization>> GetAllForElasticsAsync(CancellationToken cancellationToken)
        {
            return await Table.AsNoTracking().Where(w => w.DeletedOnDate == null).ToListAsync(cancellationToken);
        }
        public async Task<UserOrganization?> GetByUserAndOrganizationId(int OrganizationId, long UserId, CancellationToken cancellationToken)
        {
            return await Table.Where(w => w.UserId == UserId && w.OrganizationId == OrganizationId).FirstOrDefaultAsync();
        }
        public async Task<UserOrganization?> GetByOrganizationId(int OrganizationId, CancellationToken cancellationToken)
        {
            return await Table.Where(w => w.OrganizationId == OrganizationId).FirstOrDefaultAsync();
        }
        public async Task<List<UserOrganization>> GetByOrganizationIdListAsync(int organizationId, CancellationToken cancellationToken)
        {
            return await Table.Where(w => w.OrganizationId == organizationId && w.DeletedOnDate == null).ToListAsync(cancellationToken);
        }
        public async Task<bool> ExistsAsync(long userId, int organizationId, CancellationToken cancellationToken)
        {
            return await Table
                .AnyAsync(uo =>
                    uo.UserId == userId &&
                    uo.OrganizationId == organizationId &&
                    uo.IsDelete == false,
                    cancellationToken
                );
        }
        public async Task<UserOrganization> GetByUserOrganizationId(int userOrganizationId, CancellationToken cancellationToken)
        {
            return await Table.Where(w => w.Id == userOrganizationId && w.DeletedOnDate == null)
                .Include(x => x.Organization).FirstOrDefaultAsync(cancellationToken);
        }
    }
}

