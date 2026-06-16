using GetWay.Share.Model.GeneralModels;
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
    public class UsersSocialMediaService : Service<UsersSocialMedium, UsersSocialMediaInsertInputVM, BoolResult, UsersSocialMediaUpdateInputVM, BoolResult, object, BoolResult, object, UsersSocialMediaOuputDTO, UsersSocialMediaListFilterVM, UsersSocialMediaOuputDTO>, IUsersSocialMediaService
    {
        private readonly IUsersSocialMediaRepository _UsersSocialMediaRepository;
        private readonly CorePagingSettings _pagingSettings;
        private readonly IMapper _mapper;
        private readonly IRequestInfo _requestInfo;
        private readonly IRequestLanguage _requestLanguage;


        public UsersSocialMediaService(IUsersSocialMediaRepository UsersSocialMediaRepository, IOptionsSnapshot<CorePagingSettings> pagingSettings, IMapper mapper, IRequestInfo requestInfo, IRequestLanguage requestLanguage) : base(UsersSocialMediaRepository, mapper)
        {
            _UsersSocialMediaRepository = UsersSocialMediaRepository;
            _pagingSettings = pagingSettings.Value;
            _mapper = mapper;
            _requestInfo = requestInfo;
            _requestLanguage = requestLanguage;
        }

        public async Task<BoolResult> CreateAsync(UsersSocialMediaInsertInputVM dto, CancellationToken cancellationToken)
        {
            UsersSocialMedium obj = dto.Adapt<UsersSocialMedium>();
            //UsersSocialMedium obj = _mapper.Map<UsersSocialMedium>(dto);
            obj.CreatedByUserId = _requestInfo.UserId;
            obj.CreatedOnDate = DateTime.Now;
            obj.IsDelete = false;
            obj.UserId = _requestInfo.UserId;
            obj.RecordStatus = (byte)RecordStatus.On;
            obj.Address = LanguageManager.DataModifier(ModifiersActions.Add, _requestLanguage.Language, dto.Address);


            var result = await _UsersSocialMediaRepository.AddEntityAsync(obj, cancellationToken);

            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }

        public async Task<BoolResult> DeleteAsync(long id, CancellationToken cancellationToken)
        {
            var getData = await _UsersSocialMediaRepository.GetByIdAsync(cancellationToken, id);
            if (getData == null || getData.DeletedOnDate != null)
                return null;
            getData.DeletedOnDate = DateTime.Now;
            getData.DeletedByUserId = _requestInfo.UserId;
            getData.IsDelete = true;


            await _UsersSocialMediaRepository.UpdateAsync(getData, cancellationToken);


            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }


        public async Task<UsersSocialMediaOuputDTO> GetAsync(long id, CancellationToken cancellationToken)
        {
            var getData = await _UsersSocialMediaRepository.GetByIdWithIncludesAsync(cancellationToken, new object[] { id });
            if (getData != null && getData.DeletedOnDate == null)
            {
                var res = getData.Adapt<UsersSocialMediaOuputDTO>();
                res.Address = LanguageManager.FilterByLanguage(getData.Address, _requestLanguage.Language).data;
                //var res = _mapper.Map<UsersSocialMediaOuputDTO>(getData);
                return res;
            }
            else
                return null;
        }

        public async Task<PagedResult<UsersSocialMediaOuputDTO>> ListAsync(UsersSocialMediaListFilterVM dto, CancellationToken cancellationToken)
        {
            int PageIndex = dto.pageIndex ?? _pagingSettings.DefaultPage;
            int PageSize = dto.pageSize ?? _pagingSettings.PageSize;

            var getData = await _UsersSocialMediaRepository.List(PageIndex, PageSize, cancellationToken);
            if (getData.Results.Count <= 0)
                return null;

            PagedResult<UsersSocialMediaOuputDTO> PagedData = new PagedResult<UsersSocialMediaOuputDTO>
            {
                CurrentPage = getData.CurrentPage,
                PageCount = getData.PageCount,
                PageSize = getData.PageSize,
                RowCount = getData.RowCount,
                TotalCount = getData.TotalCount
            };
            foreach (var item in getData.Results)
            {
                var data = item.Adapt<UsersSocialMediaOuputDTO>();
                data.Address = LanguageManager.FilterByLanguage(item.Address, _requestLanguage.Language).data;

                PagedData.Results.Add(data);
            }
            return PagedData;

        }

        public async Task<BoolResult> UpdateAsync(long id, UsersSocialMediaUpdateInputVM dto, CancellationToken cancellationToken)
        {
            var getData = await _UsersSocialMediaRepository.GetByIdAsync(cancellationToken, id);
            if (getData == null || getData.DeletedOnDate != null)
                return null;


            //getData = dto.Adapt<UsersSocialMedium>();
            dto.Adapt(getData);

            getData.LastModifiedByUserId = _requestInfo.UserId;
            getData.UserId = _requestInfo.UserId;
            getData.LastModifiedOnDate = DateTime.Now;
            getData.Id = id;
            getData.Address = LanguageManager.DataModifier(ModifiersActions.Update, _requestLanguage.Language, dto.Address, getData.Address);


            await _UsersSocialMediaRepository.UpdateAsync(getData, cancellationToken);

            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }

    }
}

