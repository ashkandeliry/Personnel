using System.Transactions;
using GetWay.Share.Model;
using GetWay.Share.Model.Enums;
using HRBoxLibrary.Helper;
using HRBoxLibrary.Helper.Enum;
using HRBoxLibrary.Helper.Models;
using HRBoxLibrary.Helper.Settings;
using HRBoxLibrary.Helper.Utilities;
using Mapster;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using MultiLanguage.Helper;
using PersonelManagement.Core.DataSource;
using PersonelManagement.Core.Model;
using PersonelManagement.Core.Model.Context;
using PersonelManagement.Core.Service;
using Service.Domain;
namespace PersonelManagement.Domain
{
    public class UserAccessLevelService : Service<UserAccessLevel, UserAccessLevelInsertInputVM, BoolResult, UserAccessLevelUpdateInputVM, BoolResult, object, BoolResult, object, UserAccessLevelOuputDTO, UserAccessLevelListFilterVM, UserAccessLevelOuputDTO>, IUserAccessLevelService
    {
        private readonly IUserAccessLevelRepository _UserAccessLevelRepository;
        private readonly CorePagingSettings _pagingSettings;
        private readonly IMapper _mapper;
        private readonly IRequestInfo _requestInfo;
        private readonly IUserAccessLevelsLogService _userAccessLevelsLogService;
        private readonly IUserOrganizationService _userOrganizationService;
        private readonly IRequestLanguage _requestLanguage;

        public UserAccessLevelService(IUserAccessLevelRepository UserAccessLevelRepository, IOptionsSnapshot<CorePagingSettings> pagingSettings,
            IMapper mapper, IRequestInfo requestInfo, IUserAccessLevelsLogService userAccessLevelsLogService,
            IUserOrganizationService userOrganizationService, IRequestLanguage requestLanguage) : base(UserAccessLevelRepository, mapper)
        {
            _UserAccessLevelRepository = UserAccessLevelRepository;
            _pagingSettings = pagingSettings.Value;
            _mapper = mapper;
            _requestInfo = requestInfo;
            _userAccessLevelsLogService = userAccessLevelsLogService;
            _userOrganizationService = userOrganizationService;
            _requestLanguage = requestLanguage;
        }
        public async Task<BoolResult> CreateAsync(UserAccessLevelInsertInputVM dto, CancellationToken cancellationToken)
        {
            var CheckByUserOrganization = await _userOrganizationService.GetAsync(dto.UserOrganizationId, cancellationToken);
            if (CheckByUserOrganization == null)
                throw new Exception("کد ارگان کاربر مورد نظر معتبر نمیباشد");

            UserAccessLevel obj = dto.Adapt<UserAccessLevel>();
            //UserAccessLevel obj = _mapper.Map<UserAccessLevel>(dto);
            obj.CreatedByUserId = _requestInfo.UserId;
            obj.CreatedOnDate = DateTime.Now;
            obj.IsDelete = false;
            obj.RecordStatus = (byte)RecordStatus.On;

            using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                var result = await _UserAccessLevelRepository.AddEntityAsync(obj, cancellationToken);
                await _userAccessLevelsLogService.CreateAsync(result, cancellationToken);
                transaction.Complete();
            }
            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }

        public async Task<BoolResult> DeleteAsync(long id, CancellationToken cancellationToken)
        {
            var getData = await _UserAccessLevelRepository.GetByIdAsync(cancellationToken, id);
            if (getData == null || getData.DeletedOnDate != null)
                return null;
            getData.DeletedOnDate = DateTime.Now;
            getData.DeletedByUserId = _requestInfo.UserId;
            getData.IsDelete = true;

            using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                await _UserAccessLevelRepository.UpdateAsync(getData, cancellationToken);
                await _userAccessLevelsLogService.CreateAsync(getData, cancellationToken);
                transaction.Complete();
            }

            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }


        public async Task<UserAccessLevelOuputDTO> GetAsync(long id, CancellationToken cancellationToken)
        {
            var getData = await _UserAccessLevelRepository.GetByIdWithIncludesAsync(cancellationToken, new object[] { id }, query => query.Include(o => o.UserOrganization).ThenInclude(oi => oi.User).Include(id => id.UserOrganization).ThenInclude(id => id.Organization));
            if (getData != null && getData.DeletedOnDate == null)
            {
                var fiterData = LanguageManager.FilterByLanguage(getData.UserOrganization.User.FirstName, _requestLanguage.Language);
                if (fiterData != null)
                {
                    var res = getData.Adapt<UserAccessLevelOuputDTO>();
                    res.UserInfo = new UserInfo_On_UserAccessLevelOuputDTO
                    {
                        FirstName = LanguageManager.FilterByLanguage(getData.UserOrganization.User.FirstName, _requestLanguage.Language).data,
                        LastName = LanguageManager.FilterByLanguage(getData.UserOrganization.User.FirstName, _requestLanguage.Language).data,
                        UserId = getData.UserOrganization.User.UserId,
                        Username = getData.UserOrganization.User.Username,
                    };
                    res.Organization = new Organization_On_UserAccessLevelOuputDTO
                    {
                        Id = getData.UserOrganization.Organization.Id,
                        Name = LanguageManager.FilterByLanguage(getData.UserOrganization.Organization.Name, _requestLanguage.Language).data
                    };

                    return res;
                }
                else
                    return null;
            }
            else
                return null;
        }

        public async Task<PagedResult<UserAccessLevelOuputDTO>> ListAsync(UserAccessLevelListFilterVM dto, int? pageSize, int? pageIndex, CancellationToken cancellationToken)
        {
            int PageIndex = pageIndex ?? _pagingSettings.DefaultPage;
            int PageSize = pageSize ?? _pagingSettings.PageSize;

            var getData = await _UserAccessLevelRepository.List(PageIndex, PageSize, cancellationToken);
            if (getData.Results.Count <= 0)
                return null;

            PagedResult<UserAccessLevelOuputDTO> PagedData = new PagedResult<UserAccessLevelOuputDTO>
            {
                CurrentPage = getData.CurrentPage,
                PageCount = getData.PageCount,
                PageSize = getData.PageSize,
                RowCount = getData.RowCount,
                TotalCount = getData.TotalCount
            };
            foreach (var item in getData.Results)
            {
                var fiterData = LanguageManager.FilterByLanguage(item.UserOrganization.User.FirstName, _requestLanguage.Language);
                if (fiterData != null && item.DeletedOnDate == null)
                {
                    var res = getData.Adapt<UserAccessLevelOuputDTO>();
                    res.UserInfo = new UserInfo_On_UserAccessLevelOuputDTO
                    {
                        FirstName = LanguageManager.FilterByLanguage(item.UserOrganization.User.FirstName, _requestLanguage.Language).data,
                        LastName = LanguageManager.FilterByLanguage(item.UserOrganization.User.FirstName,  _requestLanguage.Language).data,
                        UserId = item.UserOrganization.User.UserId,
                        Username = item.UserOrganization.User.Username,
                    };
                    res.Organization = new Organization_On_UserAccessLevelOuputDTO
                    {
                        Id = item.UserOrganization.Organization.Id,
                        Name = LanguageManager.FilterByLanguage(item.UserOrganization.Organization.Name, _requestLanguage.Language).data
                    };
                    PagedData.Results.Add(res);
                }
            }
            return PagedData;

        }

        public async Task<BoolResult> UpdateAsync(long id, UserAccessLevelUpdateInputVM dto, CancellationToken cancellationToken)
        {
            var CheckByUserOrganization = await _userOrganizationService.GetAsync(dto.UserOrganizationId, cancellationToken);
            if (CheckByUserOrganization == null)
                throw new Exception("کد ارگان کاربر مورد نظر معتبر نمیباشد");

            var getData = await _UserAccessLevelRepository.GetByIdAsync(cancellationToken, id);
            if (getData == null || getData.DeletedOnDate != null)
                return null;

            dto.Adapt(getData);
            //getData = dto.Adapt<UserAccessLevel>();

            getData.LastModifiedByUserId = _requestInfo.UserId;

            getData.LastModifiedOnDate = DateTime.Now;

            using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                await _UserAccessLevelRepository.UpdateAsync(getData, cancellationToken);
                await _userAccessLevelsLogService.CreateAsync(getData, cancellationToken);
                transaction.Complete();
            }
            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }


    }
}

