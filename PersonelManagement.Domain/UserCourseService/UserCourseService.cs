using HRBoxLibrary.Helper.Utilities;
using HRBoxLibrary.Helper.Models;
using HRBoxLibrary.Helper.Settings;
using Microsoft.Extensions.Options;
using HRBoxLibrary.Helper.Extensions;
using Service.Domain;
using MapsterMapper;
using PersonelManagement.Core.Service;
using PersonelManagement.Core.DataSource;
using PersonelManagement.Core.Model.Context;
using PersonelManagement.Core.Model;
using HRBoxLibrary.Helper;
using GetWay.Share.Model.Enums;
using MultiLanguage.Helper;
using HRBoxLibrary.Helper.Enum;
using System.Transactions;
using GetWay.Share.Model;
using Mapster;
using HRBoxLibrary.Helper.ApiTools;
using Microsoft.AspNetCore.Http;
using BaseInfo.Core.Model;
using Service.Core.Model.Settings;
namespace PersonelManagement.Domain
{
    public class UserCourseService : Service<UserCourse, UsersCourseInsertInputVM, BoolResult, UsersCourseUpdateInputVM, BoolResult, object, BoolResult, object, UserCourseOuputDTO, UsersCourseListFilterVM, UserCourseListOuputDTO>, IUserCourseService
    {
        private readonly IUsersCourseRepository _UserCourseRepository;
        private readonly CorePagingSettings _pagingSettings;
        private readonly IMapper _mapper;
        private readonly IRequestInfo _requestInfo;
        private readonly IUserCourseLogService _UserCourseLogService;
        private readonly IRequestLanguage _requestLanguage;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly GetWayServiceSettings _getWayServiceSettings;

        public UserCourseService(IUsersCourseRepository UserCourseRepository, IOptionsSnapshot<CorePagingSettings> pagingSettings,
            IMapper mapper, IRequestInfo requestInfo, IUserCourseLogService UserCourseLogService, IRequestLanguage requestLanguage,
            IHttpContextAccessor httpContextAccessor, IOptionsSnapshot<GetWayServiceSettings> getWayServiceSettings) : base(UserCourseRepository, mapper)
        {
            _UserCourseRepository = UserCourseRepository;
            _pagingSettings = pagingSettings.Value;
            _mapper = mapper;
            _requestInfo = requestInfo;
            _UserCourseLogService = UserCourseLogService;
            _requestLanguage = requestLanguage;
            _httpContextAccessor = httpContextAccessor;
            _getWayServiceSettings = getWayServiceSettings.Value;
        }

        public async Task<BoolResult> CreateAsync(UsersCourseInsertInputVM dto, CancellationToken cancellationToken)
        {
            UserCourse objUser = dto.Adapt<UserCourse>();
            objUser.CreatedByUserId = _requestInfo.UserId;
            objUser.LastModifiedByUserId = _requestInfo.UserId;
            objUser.CreatedOnDate = DateTime.Now;
            objUser.LastModifiedOnDate = DateTime.Now;
            //objUser.RecordStatus = (byte)RecordStatus.On;//TODO
            objUser.IsDelete = false;
            objUser.Description = LanguageManager.DataModifier(ModifiersActions.Add, _requestLanguage.Language, dto.Description);
            objUser.Title = LanguageManager.DataModifier(ModifiersActions.Add, _requestLanguage.Language, dto.Title);

            using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                var result = await _UserCourseRepository.AddEntityAsync(objUser, cancellationToken);
                transaction.Complete();
            }
            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }

        public async Task<BoolResult> DeleteAsync(long id, CancellationToken cancellationToken)
        {
            var getData = await _UserCourseRepository.GetByIdWithIncludesAsync(cancellationToken, new object[] { id }, x => x.User);
            if (getData == null || getData.DeletedOnDate != null)
                return null;
            getData.DeletedOnDate = DateTime.Now;
            getData.IsDelete = true;
            getData.DeletedByUserId = _requestInfo.UserId;

            if (getData.User.DeletedOnDate != null || getData.User.IsDelete == true)
                throw new Exception("کاربر مورد نظر حذف شده است و امکان بروزرسانی اطلاعات آن وجود ندارد");

            using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                await _UserCourseRepository.UpdateAsync(getData, cancellationToken);
                await _UserCourseLogService.CreateAsync(getData, cancellationToken);
                transaction.Complete();
            }

            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }


        public async Task<UserCourseOuputDTO> GetAsync(long id, CancellationToken cancellationToken)
        {
            var getData = await _UserCourseRepository.GetByIdWithIncludesAsync(cancellationToken, new object[] { id }, x => x.User);
            if (getData != null && getData.DeletedOnDate == null)
            {
                var fiterData = LanguageManager.FilterByLanguage(getData.Title, _requestLanguage.Language);
                if (fiterData == null)
                {
                    return null;
                }
                var res = getData.Adapt<UserCourseOuputDTO>();
                res.Description = LanguageManager.FilterByLanguage(getData.Description, _requestLanguage.Language).data;
                res.Title = LanguageManager.FilterByLanguage(getData.Title, _requestLanguage.Language).data;
                return res;
            }
            else
                return null;

        }


        public async Task<BoolResult> UpdateAsync(long id, UsersCourseUpdateInputVM dto, CancellationToken cancellationToken)
        {
            var getData = await _UserCourseRepository.GetByIdWithIncludesAsync(cancellationToken, new object[] { id }, x => x.User);
            if (getData == null || getData.DeletedOnDate != null)
                return null;
            if (getData.User.DeletedOnDate != null || getData.User.IsDelete == true)
                throw new Exception("کاربر مورد نظر حذف شده است و امکان بروزرسانی اطلاعات آن وجود ندارد");

            //getData = dto.Adapt<UserCourse>();
            dto.Adapt(getData);
            getData.LastModifiedByUserId = _requestInfo.UserId;
            getData.LastModifiedOnDate = DateTime.Now;

            if (!string.IsNullOrWhiteSpace(dto.Description))
                getData.Description = LanguageManager.DataModifier(ModifiersActions.Update, _requestLanguage.Language, dto.Description, getData.Description);

            using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                await _UserCourseRepository.UpdateAsync(getData, cancellationToken);
                await _UserCourseLogService.CreateAsync(getData, cancellationToken);
                transaction.Complete();
            }
            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }


        public async Task<PagedResult<UserCourseListOuputDTO>> ListAsync(UsersCourseListFilterVM dto, int? pageSize, int? pageIndex, CancellationToken cancellationToken)
        {
            var PageIndex = pageIndex ?? _pagingSettings.DefaultPage;
            var PageSize = pageSize ?? _pagingSettings.PageSize;
            var data = await _UserCourseRepository.ListAsync(PageIndex, PageSize, dto.UserId, cancellationToken);
            PagedResult<UserCourseListOuputDTO> PagedData = new PagedResult<UserCourseListOuputDTO>
            {
                CurrentPage = data.CurrentPage,
                PageCount = data.PageCount,
                PageSize = data.PageSize,
                RowCount = data.RowCount,
                TotalCount = data.TotalCount
            };

            foreach (var item in data.Results)
            {
                var filterData = LanguageManager.FilterByLanguage(item.Title, _requestLanguage.Language);
                if (filterData != null)
                {
                    var res = item.Adapt<UserCourseListOuputDTO>();
                    //res.CourseName = (await RestService.Get<PlaceOuputDTO>(_getWayServiceSettings.AppUrl, $"api/v1/Course/{item.CourseId}", _httpContextAccessor?.HttpContext?.Request.Headers))?.Name ?? "";//TODO
                    res.Title = LanguageManager.FilterByLanguage(item.Title, _requestLanguage.Language).data;
                    res.Description = LanguageManager.FilterByLanguage(item.Description, _requestLanguage.Language).data;
                    PagedData.Results.Add(res);
                }
            }
            return PagedData;
        }

    }
}

