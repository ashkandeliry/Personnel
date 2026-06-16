using GetWay.Share.Model.GeneralModels;
using GetWay.Share.Model.Personel.Core.Model.PersonnelFinal;
using HRBoxLibrary.Helper;
using HRBoxLibrary.Helper.Elastics;
using HRBoxLibrary.Helper.Enum;
using HRBoxLibrary.Helper.Models;
using HRBoxLibrary.Helper.Settings;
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
    public class UserDetailService : BaseService, IUserDetailService
    {
        private readonly IUserDetailRepository _UserDetailRepository;
        private readonly CorePagingSettings _pagingSettings;
        private readonly IMapper _mapper;
        private readonly IRequestInfo _requestInfo;
        private readonly IGenericElasticService<UserDetail> _elasticSearch;
        private readonly IRequestLanguage _requestLanguage;
        public UserDetailService(IUserDetailRepository UserDetailRepository, IOptionsSnapshot<CorePagingSettings> pagingSettings,
            IMapper mapper, IRequestInfo requestInfo, IRequestLanguage requestLanguage, IGenericElasticService<UserDetail> elasticSearch)
        {
            _UserDetailRepository = UserDetailRepository;
            _pagingSettings = pagingSettings.Value;
            _mapper = mapper;
            _requestInfo = requestInfo;
            _requestLanguage = requestLanguage;
            _elasticSearch = elasticSearch;
        }

        public async Task<BoolResult> CreateAsync(UserDetailInputVM dto, CancellationToken cancellationToken)
        {
            var objUser = DataMapping(dto, null, DataMappingMode.Create);
            var result = await _UserDetailRepository.AddEntityAsync(objUser, cancellationToken);
            await new UserDetailElasticsHelper(_elasticSearch, _UserDetailRepository).ElasticIndexer(result, _requestLanguage, cancellationToken);
            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }

        public async Task<BoolResult> DeleteAsync(long id, CancellationToken cancellationToken)
        {
            var getData = await _UserDetailRepository.GetByIdWithIncludesAsync(cancellationToken, new object[] { id }, x => x.User);
            if (getData == null || getData.DeletedOnDate != null)
                return null;
            getData.DeletedOnDate = DateTime.Now;
            getData.IsDelete = true;
            getData.DeletedByUserId = _requestInfo.UserId;

            if (getData.User.DeletedOnDate != null || getData.User.IsDelete == true)
                throw new Exception("173");//کاربر مورد نظر حذف شده است و امکان بروزرسانی اطلاعات آن وجود ندارد

            await _UserDetailRepository.UpdateAsync(getData, cancellationToken);
            await _elasticSearch.DeleteAsync(getData.Id.ToString());
            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }

        public async Task<UserDetailOuputDTO> GetAsync(long id, CancellationToken cancellationToken)
        {
            var es_filter = await new UserDetailElasticsHelper(_elasticSearch, _UserDetailRepository).ElasticFilter(new ElasticUserDetailFilterVM { Id = id });
            if (es_filter != null)
            {
                return GetResponseHandller(es_filter.First());
            }
            var getData = await _UserDetailRepository.GetByIdAsync(cancellationToken, id);
            if (getData != null && getData.DeletedOnDate == null)
            {
                return GetResponseHandller(getData);
            }
            else
                return null;

        }

        public async Task<UserDetailOuputDTO> GetByUserIdAsync(long id, CancellationToken cancellationToken)
        {
            var getData = await _UserDetailRepository.GetByUserIdAsync(id, cancellationToken);
            if (getData != null && getData.DeletedOnDate == null)
            {
                getData.Biography = LanguageManager.FilterByLanguage(getData.Biography, _requestLanguage.Language).data;
                return await GetAsync(getData.Id, cancellationToken);

            }
            else
                return null;
        }

        public async Task<ApiResult<UserDetailOuputDTO>> GetAllUserDetailRelationInChartAsync(UserDetail_GetByParam_Filter_DTO dto)
        {
            try
            {

                var filters = dto.Adapt<UserDetail_GetByParam_Filter_Model>();
                filters.userType = 3;
                var getData = await _UserDetailRepository.GetByParamsAsync(filters);
                //خطا در دریافت اطلاعات
                if (!getData.isSuccessful)
                    throw new Exception("2064");
                var findData = getData.data.FirstOrDefault();
                findData.Biography = LanguageManager.FilterByLanguage(findData.Biography, _requestLanguage.Language).data;
                return ServiceResponseHandler(findData, ApiResultStatusCode.Success, "200");
            }
            catch (Exception ex)
            {
                return ServiceResponseHandler<UserDetailOuputDTO>(null, ApiResultStatusCode.BadRequest, ex.Message);
            }

        }
       
        public async Task<BoolResult> UpdateAsync(long id, UserDetailInputVM dto, CancellationToken cancellationToken)
        {
            var getData = await _UserDetailRepository.GetByIdWithIncludesAsync(cancellationToken, new object[] { id }, x => x.User);
            if (getData == null || getData.DeletedOnDate != null)
                return null;
            if (getData.User.DeletedOnDate != null || getData.User.IsDelete == true)
                throw new Exception("173");//کاربر مورد نظر حذف شده است و امکان بروزرسانی اطلاعات آن وجود ندارد

            getData = DataMapping(dto, getData, DataMappingMode.Update);
            await _UserDetailRepository.UpdateAsync(getData, cancellationToken);
            await new UserDetailElasticsHelper(_elasticSearch, _UserDetailRepository).ElasticIndexer(getData, _requestLanguage, cancellationToken);
            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }

        private UserDetail DataMapping(UserDetailInputVM model, UserDetail? getData, DataMappingMode dataMappingMode)
        {
            getData ??= new UserDetail();

            // حالا Adapt امن است
            model.Adapt(getData);
            if (dataMappingMode == DataMappingMode.Create)
            {
                getData.CreatedByUserId = _requestInfo.UserId;
                getData.CreatedOnDate = DateTime.Now;
                getData.LastModifiedByUserId = null;
                getData.LastModifiedOnDate = null;

                if (!string.IsNullOrWhiteSpace(model.Biography))
                    getData.Biography = LanguageManager.DataModifier(ModifiersActions.Add, _requestLanguage.Language, model.Biography);

            }
            else
            {
                getData.LastModifiedByUserId = _requestInfo.UserId;
                getData.LastModifiedOnDate = DateTime.Now;
                if (!string.IsNullOrWhiteSpace(model.Biography))
                    getData.Biography = LanguageManager.DataModifier(ModifiersActions.Update, _requestLanguage.Language, model.Biography, getData.Biography);
            }
            return getData;
        }

        public async Task<BoolResult> Reindex(CancellationToken cancellationToken)
            => await new UserDetailElasticsHelper(_elasticSearch, _UserDetailRepository).Reindex(_requestLanguage, cancellationToken);

        public async Task<BoolResult> IndexRemove()
            => await new UserDetailElasticsHelper(_elasticSearch, _UserDetailRepository).IndexRemove();


        private UserDetailOuputDTO GetResponseHandller(UserDetail data)
        {
            var fiterData = LanguageManager.FilterByLanguage(data.Biography, _requestLanguage.Language);
            if (fiterData != null)
            {
                var res = data.Adapt<UserDetailOuputDTO>();
                res.Biography = LanguageManager.FilterByLanguage(data.Biography, _requestLanguage.Language).data;
                return res;
            }
            else
                return null;
        }

        public Task<BoolResult> DeleteAllIndicesAsync()
        {
            throw new NotImplementedException();
        }

        public async Task<ApiResult<UserDetailOuputDTO>> GetAllUserDetailAssistantsInChartAsync(UserDetail_GetByParam_Filter_DTO dto)
        {
            try
            {

                var filters = dto.Adapt<UserDetail_GetByParam_Filter_Model>();
                filters.userType = 2;   
                var getData = await _UserDetailRepository.GetByParamsAsync(filters);
                //خطا در دریافت اطلاعات
                if (!getData.isSuccessful)
                    throw new Exception("2064");
                var findData = getData.data.FirstOrDefault();
                findData.Biography = LanguageManager.FilterByLanguage(findData.Biography, _requestLanguage.Language).data;
                return ServiceResponseHandler(findData, ApiResultStatusCode.Success, "200");
            }
            catch (Exception ex)
            {
                return ServiceResponseHandler<UserDetailOuputDTO>(null, ApiResultStatusCode.BadRequest, ex.Message);
            }
        }
      
        
        public async Task<ApiResult<UserDetailOuputDTO>> GetUserDetailBossesInChartAsync(UserDetail_BossesInChart_Filter_DTO dto)
        {
            try
            {

                var filters = dto.Adapt<UserDetail_BossesInChart_Filter_Model>();
                var getData = await _UserDetailRepository.GetUserDetailBossesInChartAsync(filters);
                //خطا در دریافت اطلاعات
                if (!getData.isSuccessful)
                    throw new Exception("2064");
                var findData = getData.data.FirstOrDefault();
                findData.Biography = LanguageManager.FilterByLanguage(findData.Biography, _requestLanguage.Language).data;
                return ServiceResponseHandler(findData, ApiResultStatusCode.Success, "200");
            }
            catch (Exception ex)
            {
                return ServiceResponseHandler<UserDetailOuputDTO>(null, ApiResultStatusCode.BadRequest, ex.Message);
            }
        }
        
        
        public async Task<ApiResult<UserDetailOuputDTO>> GetAllLowerUserPositionsAsync(UserDetail_AllLowerUserPositions_Filter_DTO dto)
        {
            try
            {

                var filters = dto.Adapt<UserDetail_AllLowerUserPositions_Filter_Model>();
                var getData = await _UserDetailRepository.GetAllLowerUserPositionsAsync(filters);
                //خطا در دریافت اطلاعات
                if (!getData.isSuccessful)
                    throw new Exception("2064");
                var findData = getData.data.FirstOrDefault();
                findData.Biography = LanguageManager.FilterByLanguage(findData.Biography, _requestLanguage.Language).data;
                return ServiceResponseHandler(findData, ApiResultStatusCode.Success, "200");
            }
            catch (Exception ex)
            {
                return ServiceResponseHandler<UserDetailOuputDTO>(null, ApiResultStatusCode.BadRequest, ex.Message);
            }
        }
    }
}

