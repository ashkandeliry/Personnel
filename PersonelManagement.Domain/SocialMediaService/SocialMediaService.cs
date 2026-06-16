using GetWay.Share.Model.GeneralModels;
using GetWay.Share.Model.GeneralModels.CommonModels;
using HRBoxLibrary.Helper;
using HRBoxLibrary.Helper.Enum;
using HRBoxLibrary.Helper.Models;
using HRBoxLibrary.Helper.Settings;
using HRBoxLibrary.Helper.Utilities;
using Mapster;
using MapsterMapper;
using Microsoft.Extensions.Options;
using MultiLanguage.Helper;
using Personel.Core.Model;
using PersonelManagement.Core.DataSource;
using PersonelManagement.Core.Model.Context;
using PersonelManagement.Core.Service;
using Service.Domain;

namespace PersonelManagement.Domain
{
    public class SocialMediaService : Service<SocialMedium, SocialMediaInsertInputVM, BoolResult, SocialMediaUpdateInputVM, BoolResult, object, BoolResult, object, SocialMediaOuputDTO, SocialMediaListFilterVM, SocialMediaOuputDTO>, ISocialMediaService
    {
        private readonly IUsersSocialMediaRepository _UsersSocialMediaRepository;
        private readonly ISocialMediaRepository _PositionRepository;
        private readonly CorePagingSettings _pagingSettings;
        private readonly IMapper _mapper;
        private readonly IRequestInfo _requestInfo;
        private readonly IRequestLanguage _requestLanguage;

        public SocialMediaService(ISocialMediaRepository SocialMediaRepository, IUsersSocialMediaRepository UsersSocialMediaRepository, IOptionsSnapshot<CorePagingSettings> pagingSettings,
            IMapper mapper, IRequestInfo requestInfo, IRequestLanguage requestLanguage) : base(SocialMediaRepository, mapper)
        {
            _PositionRepository = SocialMediaRepository;
            _UsersSocialMediaRepository = UsersSocialMediaRepository;
            _pagingSettings = pagingSettings.Value;
            _mapper = mapper;
            _requestInfo = requestInfo;
            _requestLanguage = requestLanguage;
        }

        public async Task<BoolResult> CreateAsync(SocialMediaInsertInputVM dto, CancellationToken cancellationToken)
        {
            SocialMedium obj = dto.Adapt<SocialMedium>();
            obj.CreatedByUserId = _requestInfo.UserId;
            obj.CreatedOnDate = DateTime.Now;
            obj.IsDelete = false;
            obj.RecordStatus = (byte)RecordStatus.On;
            obj.Title = LanguageManager.DataModifier(ModifiersActions.Add, _requestLanguage.Language, dto.Title);

            var result = await _PositionRepository.AddEntityAsync(obj, cancellationToken);

            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }

        public async Task<BoolResult> DeleteAsync(long id, CancellationToken cancellationToken)
        {
            var getData = await _PositionRepository.GetByIdAsync(cancellationToken, id);
            if (getData == null || getData.DeletedOnDate != null)
                return null;
            var hasDependency = await _UsersSocialMediaRepository.GetBySocialMediaId(id, cancellationToken);
            if (hasDependency.Count > 0)
            {
                throw new Exception("35"); //به علت وجود داده وابسته،امکان حذف نیست
            }
            getData.DeletedOnDate = DateTime.Now;
            getData.DeletedByUserId = _requestInfo.UserId;
            getData.IsDelete = true;

            await _PositionRepository.UpdateAsync(getData, cancellationToken);


            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }


        public async Task<SocialMediaOuputDTO> GetAsync(long id, CancellationToken cancellationToken)
        {
            var getData = await _PositionRepository.GetByIdWithIncludesAsync(cancellationToken, new object[] { id });
            if (getData != null && getData.DeletedOnDate == null)
            {
                var fiterData = LanguageManager.FilterByLanguage(getData.Title, _requestLanguage.Language);
                if (fiterData != null)
                {
                    var res = getData.Adapt<SocialMediaOuputDTO>();
                    res.Title = LanguageManager.FilterByLanguage(getData.Title, _requestLanguage.Language).data;

                    return res;
                }
                else
                    return null;
            }
            else
                return null;
        }

        public async Task<PagedResult<SocialMediaOuputDTO>> ListAsync(PaginationVM dto, CancellationToken cancellationToken)
        {
            int PageIndex = dto.pageIndex ?? _pagingSettings.DefaultPage;
            int PageSize = dto.pageSize ?? _pagingSettings.PageSize;

            var getData = await _PositionRepository.List(PageIndex, PageSize, cancellationToken);
            if (getData.Results.Count <= 0)
                return null;

            PagedResult<SocialMediaOuputDTO> PagedData = new PagedResult<SocialMediaOuputDTO>
            {
                CurrentPage = getData.CurrentPage,
                PageCount = getData.PageCount,
                PageSize = getData.PageSize,
                RowCount = getData.RowCount,
                TotalCount = getData.TotalCount
            };
            foreach (var item in getData.Results)
            {
                var fiterData = LanguageManager.FilterByLanguage(item.Title, _requestLanguage.Language);
                if (fiterData != null && item.DeletedOnDate == null)
                {
                    var data = item.Adapt<SocialMediaOuputDTO>();
                    data.Title = LanguageManager.FilterByLanguage(item.Title, _requestLanguage.Language).data;
                    PagedData.Results.Add(data);
                }
            }
            return PagedData;

        }

        public async Task<BoolResult> UpdateAsync(long id, SocialMediaUpdateInputVM dto, CancellationToken cancellationToken)
        {
            var getData = await _PositionRepository.GetByIdAsync(cancellationToken, id);
            if (getData == null || getData.DeletedOnDate != null)
                return null;


            //getData = dto.Adapt<SocialMedium>();

            var filterData = LanguageManager.FilterByLanguage(getData.Title, _requestLanguage.Language);
            if (filterData != null)
            {
                if (!string.IsNullOrWhiteSpace(dto.Title))
                    getData.Title = LanguageManager.DataModifier(ModifiersActions.Update, _requestLanguage.Language, dto.Title, getData.Title);
            }
            dto.Adapt(getData);


            getData.LastModifiedByUserId = _requestInfo.UserId;

            getData.LastModifiedOnDate = DateTime.Now;


            await _PositionRepository.UpdateAsync(getData, cancellationToken);

            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }

    }
}

