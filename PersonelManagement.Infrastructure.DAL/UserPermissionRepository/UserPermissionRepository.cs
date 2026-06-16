using GetWay.Share.Model.GeneralModels;
using GetWay.Share.Model.GeneralModels.CommonModels;
using GetWay.Share.Model.Personel.Core.Model;
using HRBoxLibrary.Helper;
using HRBoxLibrary.Helper.Extensions;
using HRBoxLibrary.Helper.Models;
using HRBoxLibrary.Helper.QueryHelper;
using HRBoxLibrary.Helper.Utilities;
using Microsoft.EntityFrameworkCore;
using PersonelManagement.Core.DataSource;
using PersonelManagement.Core.Model.Context;
using PersonelManagement.Core.Service;
using Service.Infrastructure.DAL.Repositories;

namespace PersonelManagement.Infrastructure.DAL
{
    public class UserPermissionRepository : Repository<UserPermission>, IUserPermissionRepository
    {
        private readonly IUserService _userService;
        private readonly IPositionService _positionService;
        private readonly IOrganizationService _organizationService;
        private readonly IUserOrganizationService _userOrganizationService;
        private IUnitOfWork _unitOfWork;
        public UserPermissionRepository(PersonnelDbv20Context dbContext, IRequestInfo requestInfo, IUserService userService, IPositionService positionService, IOrganizationService organizationService,
            IUserOrganizationService userOrganizationService, IUnitOfWork unitOfWork) : base(dbContext, requestInfo)
        {
            _userService = userService;
            _positionService = positionService;
            _organizationService = organizationService;
            _userOrganizationService = userOrganizationService;
            _unitOfWork = unitOfWork;
        }
        public async Task<string> GetAssetName(int assetType, long assetId, CancellationToken cancellationToken)
        {
            var assetName = "";
            if (assetType == ((int)UserPermissionEnum.User))
            {
                var userOrganization = await _userOrganizationService.GetById_OrganizationAsync(assetId, cancellationToken);
                if (userOrganization == null)
                    throw new Exception("172");//کد ارگان کاربر مورد نظر معتبر نمیباشد
                var user = await _userService.GetAsync(userOrganization.UserId, cancellationToken);
                assetName = user != null ? user.FirstName + " " + user.LastName : "";
            }
            else if (assetType == ((int)UserPermissionEnum.Position))
            {
                var position = await _positionService.GetAsync((int)assetId, cancellationToken);
                assetName = position != null ? position.Name : "";
            }
            else if (assetType == ((int)UserPermissionEnum.Organization))
            {
                var organization = await _organizationService.GetAsync((int)assetId, cancellationToken);
                assetName = organization != null ? organization.Name : "";
            }
            return assetName;
        }

        public async Task<UserPermission> GetByOrganizationId(int organizationId, CancellationToken cancellationToken)
        {
            return await Table.Where(w => !w.IsDelete && w.OrganizationId == organizationId).FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<UserPermission> GetByPositionId(int positionId, CancellationToken cancellationToken)
        {
            return await Table.Where(w => !w.IsDelete && w.PositionId == positionId).FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<UserPermission> GetByUserOrganizationId(long userOrganizationId, CancellationToken cancellationToken)
        {
            return await Table.Where(w => !w.IsDelete && w.UserOrganizationId == userOrganizationId).FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<PagedResult<UserPermission>> List(int PageIndex, int Pagesize, CancellationToken cancellationToken)
        {
            int TotalCount = 0;
            TotalCount = await Table.Where(w => !w.IsDelete).CountAsync(cancellationToken);
            return await Table.Where(w => !w.IsDelete).GetPagedAsync(PageIndex, Pagesize, TotalCount, cancellationToken);
        }

        public async Task<SPResult<UserPermissionOutputDTOList>> GetByParams(UserPermissionListFilterVM dto, CancellationToken cancellationToken)
        {
            var result = await QueryHelper.GetQueryMultipleTwoParamAsync<UserPermissionOutputDTO, ListTotalCountVM>(_unitOfWork, "[dbo].[usp_GetUserPermissionByParams]", dto);
            return new SPResult<UserPermissionOutputDTOList>
            {
                isSuccessful = result.isSuccessful,
                errorMessage = result.errorMessage,
                data = new UserPermissionOutputDTOList
                {
                    result = result.dataT,
                    totalCount = result.dataG.totalRecords
                }
            };
        }

    }
}
