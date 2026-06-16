using GetWay.Share.Model.GeneralModels;
using HRBoxLibrary.Helper;
using HRBoxLibrary.Helper.Models;
using HRBoxLibrary.Helper.Settings;
using HRBoxLibrary.Helper.Utilities;
using Mapster;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using MultiLanguage.Helper;
using Personel.Core.Model;
using PersonelManagement.Core.DataSource;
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
        private readonly IUserOrganizationService _userOrganizationService;
        private readonly IRequestLanguage _requestLanguage;

        public UserAccessLevelService(IUserAccessLevelRepository UserAccessLevelRepository, IOptionsSnapshot<CorePagingSettings> pagingSettings,
            IMapper mapper, IRequestInfo requestInfo,
            IUserOrganizationService userOrganizationService, IRequestLanguage requestLanguage) : base(UserAccessLevelRepository, mapper)
        {
            _UserAccessLevelRepository = UserAccessLevelRepository;
            _pagingSettings = pagingSettings.Value;
            _mapper = mapper;
            _requestInfo = requestInfo;
            _userOrganizationService = userOrganizationService;
            _requestLanguage = requestLanguage;
        }
        public async Task<BoolResult> CreateAsync(UserAccessLevelInsertInputVM dto, CancellationToken cancellationToken)
        {
            var CheckByUserOrganization = await _userOrganizationService.GetAsync(dto.UserOrganizationId, cancellationToken);
            if (CheckByUserOrganization == null)
                throw new Exception("172");//کد ارگان کاربر مورد نظر معتبر نمیباشد
            var data = await _userOrganizationService.GetByUserAndOrganizationId(dto.UserId, dto.UserOrganizationId, cancellationToken);
            UserAccessLevel obj = dto.Adapt<UserAccessLevel>();
            //UserAccessLevel obj = _mapper.Map<UserAccessLevel>(dto);
            obj.UserOrganizationId = data.Id;
            obj.CreatedByUserId = _requestInfo.UserId;
            obj.CreatedOnDate = DateTime.Now;
            obj.IsDelete = false;
            obj.RecordStatus = (byte)RecordStatus.On;


            var result = await _UserAccessLevelRepository.AddEntityAsync(obj, cancellationToken);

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


            await _UserAccessLevelRepository.UpdateAsync(getData, cancellationToken);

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
                    res.UserInfo = new UserAccessLevelUserDto
                    {
                        FirstName = LanguageManager.FilterByLanguage(getData.UserOrganization.User.FirstName, _requestLanguage.Language).data,
                        LastName = LanguageManager.FilterByLanguage(getData.UserOrganization.User.FirstName, _requestLanguage.Language).data,
                        UserId = getData.UserOrganization.User.UserId,
                        Username = getData.UserOrganization.User.Username,
                    };
                    res.Organization = new UserAccessLevelOrganizationDto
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

        public async Task<PagedResult<UserAccessLevelOuputDTO>> ListAsync(UserAccessLevelListFilterVM dto, CancellationToken cancellationToken)
        {
            int PageIndex = dto.pageIndex ?? _pagingSettings.DefaultPage;
            int PageSize = dto.pageSize ?? _pagingSettings.PageSize;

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
                    var res = item.Adapt<UserAccessLevelOuputDTO>();
                    res.UserInfo = new UserAccessLevelUserDto
                    {
                        FirstName = LanguageManager.FilterByLanguage(item.UserOrganization.User.FirstName, _requestLanguage.Language).data,
                        LastName = LanguageManager.FilterByLanguage(item.UserOrganization.User.FirstName, _requestLanguage.Language).data,
                        UserId = item.UserOrganization.User.UserId,
                        Username = item.UserOrganization.User.Username,
                    };
                    res.Organization = new UserAccessLevelOrganizationDto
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
                throw new Exception("172");//کد ارگان کاربر مورد نظر معتبر نمیباشد
            var data = await _userOrganizationService.GetByUserAndOrganizationId(dto.UserId, dto.UserOrganizationId, cancellationToken);

            var getData = await _UserAccessLevelRepository.GetByIdAsync(cancellationToken, id);
            if (getData == null || getData.DeletedOnDate != null)
                return null;

            dto.Adapt(getData);
            //getData = dto.Adapt<UserAccessLevel>();
            getData.UserOrganizationId = data.Id;

            getData.LastModifiedByUserId = _requestInfo.UserId;

            getData.LastModifiedOnDate = DateTime.Now;


            await _UserAccessLevelRepository.UpdateAsync(getData, cancellationToken);

            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }


    }
}

