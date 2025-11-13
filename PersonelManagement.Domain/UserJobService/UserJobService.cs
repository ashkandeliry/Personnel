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
using Service.Core.Model.Settings;
using BaseInfo.Core.Model;
using GetWay.Share.Model.Models;
namespace PersonelManagement.Domain
{
    public class UserJobService : Service<UserJob, UserJobInsertInputVM, BoolResult, UserJobUpdateInputVM, BoolResult, object, BoolResult, object, UserJobOuputDTO, UserJobListFilterVM, UserJobListOuputDTO>, IUserJobService
    {
        private readonly IUserJobRepository _UserJobRepository;
        private readonly CorePagingSettings _pagingSettings;
        private readonly GetWayServiceSettings _getWayServiceSettings;
        private readonly IMapper _mapper;
        private readonly IRequestInfo _requestInfo;
        private readonly IUserJobLogService _UserJobLogService;
        private readonly IRequestLanguage _requestLanguage;
        private readonly IHttpContextAccessor _httpContextAccessor;


        public UserJobService(IUserJobRepository UserJobRepository, IOptionsSnapshot<CorePagingSettings> pagingSettings, IOptionsSnapshot<GetWayServiceSettings> getWayServiceSettings,
            IMapper mapper, IRequestInfo requestInfo, IUserJobLogService UserJobLogService, IRequestLanguage requestLanguage, IHttpContextAccessor httpContextAccessor) : base(UserJobRepository, mapper)
        {
            _UserJobRepository = UserJobRepository;
            _pagingSettings = pagingSettings.Value;
            _mapper = mapper;
            _requestInfo = requestInfo;
            _UserJobLogService = UserJobLogService;
            _requestLanguage = requestLanguage;
            _httpContextAccessor = httpContextAccessor;
            _getWayServiceSettings = getWayServiceSettings.Value;
        }

        public async Task<LongResult> CreateAsync(UserJobInsertInputVM dto, CancellationToken cancellationToken)
        {
            try
            {
                UserJob objUser = dto.Adapt<UserJob>();
                //UserJob objUser = _mapper.Map<UserJob>(dto);
                objUser.CreatedByUserId = _requestInfo.UserId;
                objUser.LastModifiedByUserId = _requestInfo.UserId;
                objUser.CreatedOnDate = DateTime.Now;
                objUser.LastModifiedOnDate = DateTime.Now;
                //objUser.RecordStatus = (byte)RecordStatus.On;//TODO
                objUser.IsDelete = false;
                objUser.RecordStatus = (byte)RecordStatus.On;
                objUser.Title = LanguageManager.DataModifier(ModifiersActions.Add, _requestLanguage.Language, dto.Title);
                objUser.CompanyName = LanguageManager.DataModifier(ModifiersActions.Add, _requestLanguage.Language, dto.CompanyName);
                objUser.Description = LanguageManager.DataModifier(ModifiersActions.Add, _requestLanguage.Language, dto.Description);
                long id = 0;
                var result = await _UserJobRepository.AddEntityAsync(objUser, cancellationToken);
                id = result.Id;
                return new LongResult { Data = id, Message = SystemGeneralMessage.Success };
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public async Task<BoolResult> DeleteAsync(long id, CancellationToken cancellationToken)
        {
            var getData = await _UserJobRepository.GetByIdWithIncludesAsync(cancellationToken, new object[] { id }, x => x.User);
            if (getData == null || getData.DeletedOnDate != null)
                return null;
            getData.DeletedOnDate = DateTime.Now;
            getData.IsDelete = true;
            getData.DeletedByUserId = _requestInfo.UserId;

            if (getData.User.DeletedOnDate != null || getData.User.IsDelete == true)
                throw new Exception("کاربر مورد نظر حذف شده است و امکان بروزرسانی اطلاعات آن وجود ندارد");

            using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                await _UserJobRepository.UpdateAsync(getData, cancellationToken);
                await _UserJobLogService.CreateAsync(getData, cancellationToken);
                transaction.Complete();
            }

            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }


        public async Task<UserJobOuputDTO> GetAsync(long id, CancellationToken cancellationToken)
        {
            var getData = await _UserJobRepository.GetByIdWithIncludesAsync(cancellationToken, new object[] { id }, x => x.User);
            if (getData == null || getData.DeletedOnDate != null)
            {
                return null;
            }
            var fiterData = LanguageManager.FilterByLanguage(getData.Title, _requestLanguage.Language);
            if (fiterData == null)
            {
                return null;
            }
            var res = getData.Adapt<UserJobOuputDTO>();
            res.Title = LanguageManager.FilterByLanguage(getData.Title, _requestLanguage.Language).data;
            res.Description = LanguageManager.FilterByLanguage(getData.Description, _requestLanguage.Language).data;
            res.CompanyName = LanguageManager.FilterByLanguage(getData.CompanyName, _requestLanguage.Language).data;
            //TODO
            //res.Province = (await RestService.Get<PlaceOuputDTO>(_getWayServiceSettings.AppUrl, $"api/v1/Place/{getData.ProvinceId}", _httpContextAccessor?.HttpContext?.Request.Headers))?.Name ?? "";
            //res.Industry = (await RestService.Get<IndustryOuputDTO>(_getWayServiceSettings.AppUrl, $"api/v1/Industry/{getData.IndustryId}", _httpContextAccessor?.HttpContext?.Request.Headers))?.Name ?? "";
            //res.JobGroup = (await RestService.Get<JobGroupOuputDTO>(_getWayServiceSettings.AppUrl, $"api/v1/JobGroup/{getData.JobGroupId}", _httpContextAccessor?.HttpContext?.Request.Headers))?.Name ?? "";
            return res;
        }


        public async Task<BoolResult> UpdateAsync(long id, UserJobUpdateInputVM dto, CancellationToken cancellationToken)
        {
            var getData = await _UserJobRepository.GetByIdWithIncludesAsync(cancellationToken, new object[] { id }, x => x.User);
            if (getData == null || getData.DeletedOnDate != null)
                return null;
            if (getData.User.DeletedOnDate != null || getData.User.IsDelete == true)
                throw new Exception("کاربر مورد نظر حذف شده است و امکان بروزرسانی اطلاعات آن وجود ندارد");

            //getData = dto.Adapt<UserJob>();
            dto.Adapt(getData);

            getData.LastModifiedByUserId = _requestInfo.UserId;
            getData.LastModifiedOnDate = DateTime.Now;

            if (!string.IsNullOrWhiteSpace(dto.Title))
                getData.Title = LanguageManager.DataModifier(ModifiersActions.Update, _requestLanguage.Language, dto.Title, getData.Title);

            if (!string.IsNullOrWhiteSpace(dto.Description))
                getData.Description = LanguageManager.DataModifier(ModifiersActions.Update, _requestLanguage.Language, dto.Description, getData.Description);

            if (!string.IsNullOrWhiteSpace(dto.CompanyName))
                getData.CompanyName = LanguageManager.DataModifier(ModifiersActions.Update, _requestLanguage.Language, dto.CompanyName, getData.CompanyName);

            using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                await _UserJobRepository.UpdateAsync(getData, cancellationToken);
                await _UserJobLogService.CreateAsync(getData, cancellationToken);
                transaction.Complete();
            }
            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }


        public async Task<PagedResult<UserJobListOuputDTO>> ListAsync(UserJobListFilterVM dto, int? pageIndex, int? pageSize, CancellationToken cancellationToken)
        {
            var PageIndex = pageIndex ?? _pagingSettings.DefaultPage;
            var PageSize = pageSize ?? _pagingSettings.PageSize;
            var data = await _UserJobRepository.ListAsync(PageIndex, PageSize, dto.UserId, cancellationToken);
            var PagedData = new PagedResult<UserJobListOuputDTO>
            {
                CurrentPage = data.CurrentPage,
                PageCount = data.PageCount,
                PageSize = data.PageSize,
                RowCount = data.RowCount,
                TotalCount = data.TotalCount
            };
            //var Places = await RestService.Get<List<PlaceOuputDTO>>(_getWayServiceSettings.AppUrl, $"api/v1/Place/ListByIds?{string.Join('&', data.Results.Select(o => $"ids={o.ProvinceId}"))}", _httpContextAccessor?.HttpContext?.Request.Headers);//TODO

            foreach (var item in data.Results)
            {
                var filterData = LanguageManager.FilterByLanguage(item.Title, _requestLanguage.Language);
                if (filterData == null)
                {
                    continue;
                }
                var res = item.Adapt<UserJobListOuputDTO>();
                res.Title = LanguageManager.FilterByLanguage(item.Title, _requestLanguage.Language).data;
                res.CompanyName = LanguageManager.FilterByLanguage(item.CompanyName, _requestLanguage.Language).data;
                res.Description = LanguageManager.FilterByLanguage(item.Description, _requestLanguage.Language).data;
                //res.ProvinceName = Places.Where(o => o.Id == item.ProvinceId).FirstOrDefault()?.Name;//TODO
                PagedData.Results.Add(res);
            }
            return PagedData;
        }
    }
}

