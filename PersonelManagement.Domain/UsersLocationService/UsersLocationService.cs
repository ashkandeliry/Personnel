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


namespace PersonelManagement.Domain
{
    public class UsersLocationService : IUsersLocationService
    {
        private readonly IUsersLocationRepository _UsersLocationRepository;
        private readonly CorePagingSettings _pagingSettings;
        private readonly IMapper _mapper;
        private readonly IRequestInfo _requestInfo;
        private readonly IRequestLanguage _requestLanguage;

        public UsersLocationService(IUsersLocationRepository UsersLocationRepository, IRequestInfo requestInfo,
            IOptionsSnapshot<CorePagingSettings> pagingSettings, IMapper mapper, IRequestLanguage requestLanguage) 
        {
            _UsersLocationRepository = UsersLocationRepository;
            _pagingSettings = pagingSettings.Value;
            _mapper = mapper;
            _requestInfo = requestInfo;
            _requestLanguage = requestLanguage;

        }

        public async Task<BoolResult> CreateAsync(UsersLocationInsertInputVM dto, CancellationToken cancellationToken)
        {
            var usersLocation = dto.Adapt<UsersLocation>();
            //var usersLocation = _mapper.Map<UsersLocation>(dto);
            usersLocation.CreatedByUserId = _requestInfo.UserId;
            usersLocation.CreatedOnDate = DateTime.Now;
            usersLocation.RecordStatus = (byte)RecordStatus.On;
            usersLocation.IsDelete = false;
            usersLocation.UserId = _requestInfo.UserId;
            usersLocation.Title = LanguageManager.DataModifier(ModifiersActions.Add, _requestLanguage.Language, dto.Title);
            usersLocation.Address = LanguageManager.DataModifier(ModifiersActions.Add, _requestLanguage.Language, dto.Address);


            var result = await _UsersLocationRepository.AddEntityAsync(usersLocation, cancellationToken);

            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }

        public async Task<BoolResult> DeleteAsync(long id, CancellationToken cancellationToken)
        {
            var getData = await _UsersLocationRepository.GetByIdWithIncludesAsync(cancellationToken, new object[] { id }, x => x.User);
            if (getData == null || getData.DeletedOnDate != null)
                return null;
            getData.DeletedOnDate = DateTime.Now;
            getData.IsDelete = true;
            getData.DeletedByUserId = _requestInfo.UserId;

            if (getData.User.DeletedOnDate != null || getData.User.IsDelete == true)
                throw new Exception("173");//کاربر مورد نظر حذف شده است و امکان بروزرسانی اطلاعات آن وجود ندارد


            await _UsersLocationRepository.UpdateAsync(getData, cancellationToken);


            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }


        public async Task<UsersLocationOuputDTO> GetAsync(long id, CancellationToken cancellationToken)
        {
            var getData = await _UsersLocationRepository.GetByIdWithIncludesAsync(cancellationToken, new object[] { id }, o => o.User);
            if (getData != null && getData.DeletedOnDate == null)
            {
                var res = getData.Adapt<UsersLocationOuputDTO>();
                res.Address = LanguageManager.FilterByLanguage(getData.Address, _requestLanguage.Language).data;
                res.Title = LanguageManager.FilterByLanguage(getData.Title, _requestLanguage.Language).data;
                //var res = _mapper.Map<UsersLocationOuputDTO>(getData);
                return res;
            }
            else
                return null;

        }


        public async Task<List<UsersLocationOuputDTO>> GetByUserIdAsync(long id, CancellationToken cancellationToken)
        {
            var getData = await _UsersLocationRepository.GetByUserIdAsync(id, cancellationToken);
            if (getData != null)
            {
                List<UsersLocationOuputDTO> result = new List<UsersLocationOuputDTO>();
                foreach (var item in getData)
                {
                    var res = getData.Adapt<UsersLocationOuputDTO>();
                    res.Address = LanguageManager.FilterByLanguage(item.Address, _requestLanguage.Language).data;
                    res.Title = LanguageManager.FilterByLanguage(item.Title, _requestLanguage.Language).data;
                    result.Add(res);
                }
                return result;
            }
            else
                return null;

        }

        public async Task<PagedResult<UsersLocationOuputDTO>> ListAsync(UsersLocationListFilterVM dto, CancellationToken cancellationToken)
        {
            int PageIndex = dto.pageIndex ?? _pagingSettings.DefaultPage;
            int PageSize = dto.pageSize ?? _pagingSettings.PageSize;

            var getData = await _UsersLocationRepository.ListAsync(PageIndex, PageSize, cancellationToken);
            if (getData.Results.Count <= 0)
                return null;

            var PagedData = new PagedResult<UsersLocationOuputDTO>
            {
                CurrentPage = getData.CurrentPage,
                PageCount = getData.PageCount,
                PageSize = getData.PageSize,
                RowCount = getData.RowCount,
                TotalCount = getData.TotalCount
            };
            foreach (var data in getData.Results)
            {
                var res = data.Adapt<UsersLocationOuputDTO>();
                res.Address = LanguageManager.FilterByLanguage(data.Address, _requestLanguage.Language).data;
                res.Title = LanguageManager.FilterByLanguage(data.Title, _requestLanguage.Language).data;
                PagedData.Results.Add(res);

            }
            return PagedData;
        }

        public async Task<BoolResult> UpdateAsync(long id, UsersLocationUpdateInputVM dto, CancellationToken cancellationToken)
        {
            var getData = await _UsersLocationRepository.GetByIdWithIncludesAsync(cancellationToken, new object[] { id }, x => x.User);
            if (getData == null || getData.DeletedOnDate != null)
                return null;
            if (getData.User.DeletedOnDate != null || getData.User.IsDelete == true)
                throw new Exception("180");//داده مورد نظر حذف شده است و امکان بروزرسانی اطلاعات آن وجود ندارد
            getData.Title = LanguageManager.DataModifier(ModifiersActions.Update, _requestLanguage.Language, dto.Title, getData.Title);
            getData.Address = LanguageManager.DataModifier(ModifiersActions.Update, _requestLanguage.Language, dto.Address, getData.Address);
            //getData = dto.Adapt<UsersLocation>();
            dto.Adapt(getData);

            getData.LastModifiedByUserId = _requestInfo.UserId;
            getData.LastModifiedOnDate = DateTime.Now;
            getData.UserId = _requestInfo.UserId;

            await _UsersLocationRepository.UpdateAsync(getData, cancellationToken);

            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }

    }
}

