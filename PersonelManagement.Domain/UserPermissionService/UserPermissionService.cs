using GetWay.Share.Model.GeneralModels;
using GetWay.Share.Model.Personel.Core.Model;
using HRBoxLibrary.Helper;
using HRBoxLibrary.Helper.Models;
using HRBoxLibrary.Helper.Settings;
using HRBoxLibrary.Helper.Utilities;
using Mapster;
using MapsterMapper;
using Microsoft.Extensions.Options;
using Personel.Core.Model;
using PersonelManagement.Core.DataSource;
using PersonelManagement.Core.Model.Context;
using PersonelManagement.Core.Service;
using Service.Core.DataSource;
using Service.Domain;
using System.Transactions;
using GetWay.Share.Model.GeneralModels;

namespace PersonelManagement.Domain
{
    public class UserPermissionService : Service<UserPermission, UserPermissionInsertInputVM, BoolResult, UserPermissionUpdateInputVM, BoolResult, object, BoolResult, object, UserPermissionOutputDTO, UserPermissionListFilterVM, UserPermissionOutputDTO>, IUserPermissionService
    {
        private readonly IUserPermissionRepository _userPermissionRepository;
        private readonly IRequestInfo _requestInfo;
        private readonly CorePagingSettings _pagingSettings;
        private readonly IPositionService _positionService;
        private readonly IUserOrganizationService _userOrganizationService;
        private readonly IOrganizationService _organizationService;

        public UserPermissionService(IRepository<UserPermission> repository, IMapper mapper, IUserPermissionRepository resourcePermissionRepository, IRequestInfo requestInfo, IOptionsSnapshot<CorePagingSettings> pagingSettings, IPositionService positionService, IUserOrganizationService userOrganizationService, IOrganizationService organizationService) : base(repository, mapper)
        {
            _requestInfo = requestInfo;
            _userPermissionRepository = resourcePermissionRepository;
            _pagingSettings = pagingSettings.Value;
            _positionService = positionService;
            _userOrganizationService = userOrganizationService;
            _organizationService = organizationService;
        }

        public async Task<IntResult> CreateAsync(UserPermissionInsertInputVM dto, CancellationToken cancellationToken)
        {
            UserPermission obj = dto.Adapt<UserPermission>();
            obj.PositionId = null;
            obj.OrganizationId = null;
            obj.UserOrganizationId = null;

            if (dto.UserOrganizationId > 0)
            {
                var userInfo = await _userOrganizationService.GetAsync((long)dto.UserOrganizationId, cancellationToken);
                if (userInfo == null)
                    throw new Exception("167");//کاربر یافت نشد
                obj.UserOrganizationId = dto.UserOrganizationId;
            }
            else if (dto.PositionId > 0)
            {
                var positionInfo = await _positionService.GetAsync(dto.PositionId.Value, cancellationToken);
                if (positionInfo == null)
                    throw new Exception("175");//پوزیشن مورد نظر معتبر نمیباشد
                obj.PositionId = dto.PositionId;
            }
            else if (dto.OrganizationId > 0)
            {
                var orgInfo = await _organizationService.GetAsync(dto.OrganizationId.Value, cancellationToken);
                if (orgInfo == null)
                    throw new Exception("146");//سازمان یافت نشد
                obj.OrganizationId = dto.OrganizationId;
            }

            obj.CreatedByUserId = _requestInfo.UserId;
            obj.CreatedOnDate = DateTime.Now;
            obj.RecordStatus = (byte)RecordStatus.On;

            var result = await _userPermissionRepository.AddEntityAsync(obj, cancellationToken);
            return new IntResult { Data = (int)result.Id, Message = SystemGeneralMessage.Success };
        }

        public async Task<BoolResult> DeleteAsync(long id, CancellationToken cancellationToken)
        {
            var getData = await _userPermissionRepository.GetByIdAsync(cancellationToken, id);
            if (getData == null || getData.DeletedOnDate != null)
                return null;
            getData.DeletedOnDate = DateTime.Now;
            getData.DeletedByUserId = _requestInfo.UserId;
            getData.IsDelete = true;

            using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                await _userPermissionRepository.UpdateAsync(getData, cancellationToken);
                transaction.Complete();
            }

            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }

        public async Task<UserPermissionOutputDTO> GetAsync(long id, CancellationToken cancellationToken)
        {
            var getData = await _userPermissionRepository.GetByIdAsync(cancellationToken, id);

            if (getData != null && getData.DeletedOnDate == null)
            {
                var assetName = "";
                var result = getData.Adapt<UserPermissionOutputDTO>();
                if (result.UserOrganizationId > 0)
                {
                    result.AssetType = UserPermissionEnum.User.ToString();
                    assetName = await _userPermissionRepository.GetAssetName(((int)UserPermissionEnum.User), (long)result.UserOrganizationId, cancellationToken);
                }
                else if (result.PositionId > 0)
                {
                    result.AssetType = UserPermissionEnum.Position.ToString();
                    assetName = await _userPermissionRepository.GetAssetName(((int)UserPermissionEnum.Position), (long)result.PositionId, cancellationToken);
                }
                else if (result.OrganizationId > 0)
                {
                    result.AssetType = UserPermissionEnum.Organization.ToString();
                    assetName = await _userPermissionRepository.GetAssetName(((int)UserPermissionEnum.Organization), (long)result.OrganizationId, cancellationToken);
                }
                result.AssetName = assetName;
                return result;
            }
            else
                return null;
        }

        public async Task<UserPermissionOutputDTO> GetByTypeAsync(long id, UserPermissionEnum assetType, CancellationToken cancellationToken)
        {
            if(assetType == UserPermissionEnum.User)
            {
                var userPermission = await _userPermissionRepository.GetByUserOrganizationId(id, cancellationToken);
                var data = userPermission.Adapt<UserPermissionOutputDTO>();
                return data;
            }
            else if(assetType == UserPermissionEnum.Position)
            {
                var positionPermission = await _userPermissionRepository.GetByPositionId((int)id, cancellationToken);
                var data = positionPermission.Adapt<UserPermissionOutputDTO>();
                return data;
            }
            else if(assetType == UserPermissionEnum.Organization)
            {
                var organizationPermission = await _userPermissionRepository.GetByOrganizationId((int)id, cancellationToken);
                var data = organizationPermission.Adapt<UserPermissionOutputDTO>();
                return data;
            }
            return null;
        }

        public async Task<PagedResult<UserPermissionOutputDTO>> ListAsync(UserPermissionListFilterVM dto, int? pageSize, int? pageIndex, CancellationToken cancellationToken)
        {
            int PageIndex = pageIndex ?? _pagingSettings.DefaultPage;
            int PageSize = pageSize ?? _pagingSettings.PageSize;

            var getData = await _userPermissionRepository.List(PageIndex, PageSize, cancellationToken);
            if (getData.Results.Count <= 0)
                return null;

            PagedResult<UserPermissionOutputDTO> PagedData = new PagedResult<UserPermissionOutputDTO>
            {
                CurrentPage = getData.CurrentPage,
                PageCount = getData.PageCount,
                PageSize = getData.PageSize,
                RowCount = getData.RowCount,
                TotalCount = getData.TotalCount
            };
            foreach (var item in getData.Results)
            {
                var data = item.Adapt<UserPermissionOutputDTO>();
                var assetName = "";
                if (data.UserOrganizationId > 0)
                {
                    data.AssetType = UserPermissionEnum.User.ToString();
                    assetName = await _userPermissionRepository.GetAssetName(((int)UserPermissionEnum.User), (long)data.UserOrganizationId, cancellationToken);
                }
                else if (data.PositionId > 0)
                {
                    data.AssetType = UserPermissionEnum.Position.ToString();
                    assetName = await _userPermissionRepository.GetAssetName(((int)UserPermissionEnum.Position), (long)data.PositionId, cancellationToken);
                }
                else if (data.OrganizationId > 0)
                {
                    data.AssetType = UserPermissionEnum.Organization.ToString();
                    assetName = await _userPermissionRepository.GetAssetName(((int)UserPermissionEnum.Organization), (long)data.OrganizationId, cancellationToken);
                }
                data.AssetName = assetName;
                PagedData.Results.Add(data);
            }
            return PagedData;
        }

        public async Task<ServiceResult<UserPermissionOutputDTOList>> GetByParams(UserPermissionListFilterVM dto,CancellationToken cancellationToken)
        {
            var result = new ServiceResult<UserPermissionOutputDTOList>();

            int PageIndex = dto?.pageIndex ?? _pagingSettings.DefaultPage;
            int PageSize = dto?.pageSize ?? _pagingSettings.PageSize;

            var getData = await _userPermissionRepository.GetByParams(dto, cancellationToken);

            if (getData.data.totalCount <= 0)
                return null;

            var output = new List<UserPermissionOutputDTO>();

            foreach (var item in getData.data.result )
            {
                var data = item.Adapt<UserPermissionOutputDTO>();
                var assetName = "";

                if (data.UserOrganizationId > 0)
                {
                    data.AssetType = UserPermissionEnum.User.ToString();
                    assetName = await _userPermissionRepository.GetAssetName((int)UserPermissionEnum.User, (long)data.UserOrganizationId, cancellationToken);
                }
                else if (data.PositionId > 0)
                {
                    data.AssetType = UserPermissionEnum.Position.ToString();
                    assetName = await _userPermissionRepository.GetAssetName((int)UserPermissionEnum.Position, (long)data.PositionId, cancellationToken);
                }
                else if (data.OrganizationId > 0)
                {
                    data.AssetType = UserPermissionEnum.Organization.ToString();
                    assetName = await _userPermissionRepository.GetAssetName((int)UserPermissionEnum.Organization, (long)data.OrganizationId, cancellationToken);
                }

                data.AssetName = assetName;
                output.Add(data);
            }
            return new ServiceResult<UserPermissionOutputDTOList>()
            {
                data = new UserPermissionOutputDTOList()
                {
                    result = output,
                    totalCount = getData.data.totalCount,
                },
                isSuccessful = getData.isSuccessful,
                errorMessage = getData.errorMessage,
            };
        }



        public async Task<BoolResult> UpdateAsync(long id, UserPermissionUpdateInputVM dto, CancellationToken cancellationToken)
        {
            var getData = await _userPermissionRepository.GetByIdAsync(cancellationToken, id);
            if (getData == null || getData.DeletedOnDate != null)
                return null;

            getData.PositionId = null;
            getData.OrganizationId = null;
            getData.UserOrganizationId = null;

            if (dto.UserOrganizationId > 0)
            {
                var userInfo = await _userOrganizationService.GetByUserOrganizationId(dto.UserOrganizationId.Value, cancellationToken);
                if (userInfo == null)
                    throw new Exception("167");//کاربر یافت نشد
                getData.UserOrganizationId = dto.UserOrganizationId;
            }
            else if (dto.PositionId > 0)
            {
                var positionInfo = await _positionService.GetAsync(dto.PositionId.Value, cancellationToken);
                if (positionInfo == null)
                    throw new Exception("175");//پوزیشن مورد نظر معتبر نمیباشد
                getData.PositionId = dto.PositionId;
            }
            else if (dto.OrganizationId > 0)
            {
                var orgInfo = await _organizationService.GetAsync(dto.OrganizationId.Value, cancellationToken);
                if (orgInfo == null)
                    throw new Exception("146");//سازمان یافت نشد
                getData.OrganizationId = dto.OrganizationId;
            }
            getData.LastModifiedByUserId = _requestInfo.UserId;
            getData.LastModifiedOnDate = DateTime.Now;
            getData.ExpireDate = dto.ExpireDate;

            using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                await _userPermissionRepository.UpdateAsync(getData, cancellationToken);
                transaction.Complete();
            }
            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }
    }
}